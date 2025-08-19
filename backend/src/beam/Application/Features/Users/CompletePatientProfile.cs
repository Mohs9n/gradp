using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Auth;
using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Configurations.Extensions;
using Beam.Entities.Users;
using Beam.Services.Auth.Authorization;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Users;

internal record CompletePatientProfileDto(
    DateTime DateOfBirth,
    string Gender,
    string? AllergiesDescription,
    string? ChronicDiseasesDescription,
    string EmergencyContactName,
    string EmergencyContactPhone
);

internal class CompletePatientProfileEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Users;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPut($"{Group}/complete-patient-profile", CompletePatientProfile)
            .RequireCustomAuthorization(
                true,
                AuthRequirements.RequireRole(Roles.Patient),
                AuthRequirements.RequireProfileNotComplete()
            )
            .WithName(nameof(CompletePatientProfile))
            .WithOpenApi(o =>
            {
                o.Summary = "Complete Patient Profile";
                return o;
            })
            .WithTags(Group);
    }

    public async Task<IResult> CompletePatientProfile(
        CompletePatientProfileDto request,
        ICurrentUserProvider currentUserProvider,
        UserManager<User> userManager,
        CancellationToken cancellationToken
    )
    {
        var currentUser = currentUserProvider.GetCurrentUser();
        var userId = currentUser.Id;
        if (userId is null)
            return UserErrors.Unauthorized();

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
            return UserErrors.UserNotFound();

        if (user.Role != Roles.Patient || user is not Patient patient)
            return UserErrors.InvalidRole();

        // Update patient profile
        request.Adapt(patient);

        // Mark profile as completed
        patient.IsProfileCompleted = true;

        var result = await userManager.UpdateAsync(patient);
        if (!result.Succeeded)
        {
            var errors = result
                .Errors.Select(x => x.Description)
                .ToList()
                .ToErrorResponse(
                    "User:ProfileCompletionFailed",
                    "Failed to complete patient profile"
                );
            return TypedResults.BadRequest(errors);
        }

        return TypedResults.Ok(patient.Adapt<PatientDto>());
    }
}

internal class CompletePatientProfileValidator : AbstractValidator<CompletePatientProfileDto>
{
    public CompletePatientProfileValidator()
    {
        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .LessThan(DateTime.Today)
            .WithMessage("Date of birth must be in the past");

        RuleFor(x => x.Gender).NotEmpty().Length(1, 20);

        RuleFor(x => x.AllergiesDescription).MaximumLength(500);

        RuleFor(x => x.ChronicDiseasesDescription).MaximumLength(500);

        RuleFor(x => x.EmergencyContactName).NotEmpty().Length(2, 200);

        RuleFor(x => x.EmergencyContactPhone)
            .Matches(@"^(\+|0)[0-9]{8,15}$")
            .WithMessage("Invalid phone number format");
    }
}

