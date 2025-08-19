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
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Users;

internal record CompleteDoctorProfileDto(
    string NationalId,
    string PictureUrl,
    string HospitalName,
    string LocationDescription,
    TimeSpan WorkStart,
    TimeSpan WorkEnd,
    string Specialization,
    string Qualifications,
    int YearsOfExperience,
    decimal ConsultationFee,
    string Biography
);

internal class CompleteDoctorProfileEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Users;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPut($"{Group}/complete-doctor-profile", CompleteDoctorProfile)
            .RequireCustomAuthorization(true, AuthRequirements.RequireRole(Roles.Doctor), AuthRequirements.RequireProfileNotComplete())
            .WithName(nameof(CompleteDoctorProfile))
            .WithOpenApi(o =>
            {
                o.Summary = "Complete Doctor Profile";
                return o;
            })
            .Produces<DoctorDto>()
            .Produces<ErrorResponse>(statusCode: StatusCodes.Status400BadRequest)
            .WithTags(Group);
    }

    public async Task<IResult> CompleteDoctorProfile(
        CompleteDoctorProfileDto request,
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
            
        if (user.Role != Roles.Doctor)
            return UserErrors.InvalidRole();
            
        var doctor = user as Doctor;
        if (doctor is null)
            return UserErrors.InvalidRole();

        // Update doctor profile
        request.Adapt(doctor);
        
        // Mark profile as completed
        doctor.IsProfileCompleted = true;

        var result = await userManager.UpdateAsync(doctor);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(x => x.Description).ToList().ToErrorResponse("User:ProfileCompletionFailed", "Failed to complete doctor profile");
            return TypedResults.BadRequest(errors);
        }

        return TypedResults.Ok(doctor.Adapt<DoctorDto>());
    }
}

internal class CompleteDoctorProfileValidator : AbstractValidator<CompleteDoctorProfileDto>
{
    public CompleteDoctorProfileValidator()
    {
        RuleFor(x => x.NationalId)
            .NotEmpty()
            .Length(5, 50);

        RuleFor(x => x.PictureUrl)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.HospitalName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.LocationDescription)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.WorkStart)
            .NotEmpty();

        RuleFor(x => x.WorkEnd)
            .NotEmpty()
            .Must((model, workEnd) => workEnd > model.WorkStart)
            .WithMessage("Work end time must be after work start time");

        RuleFor(x => x.Specialization)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Qualifications)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.YearsOfExperience)
            .GreaterThanOrEqualTo(0)
            .LessThan(100);

        RuleFor(x => x.ConsultationFee)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Biography)
            .NotEmpty()
            .MaximumLength(2000);
    }
}