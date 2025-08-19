using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Auth;
using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Configurations.Extensions.FluentValidation;
using Beam.Entities.Users;
using Beam.Services.Infrastructure.Email;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Users;

internal record RegisterDto(
    string Firstname,
    string Lastname,
    string Email,
    string Password,
    string ConfirmPassword,
    string Role
);

internal class RegisterEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Auth;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPost($"{Group}/register", Register)
            .WithName(nameof(Register))
            .WithOpenApi(o =>
            {
                o.Summary = "Register New User";
                return o;
            })
            .WithTags(Group);
    }

    public async Task<Results<Created<UserRegistrationResponseDto>, BadRequest<ErrorResponse>>> Register(
        RegisterDto request,
        UserManager<User> userManager,
        IOTPService otpService,
        IEmailService emailService,
        CancellationToken cancellationToken
    )
    {
        if (await userManager.FindByEmailAsync(request.Email) is not null)
            return UserErrors.EmailAlreadyInUse();

        // Validate role
        if (request.Role != Roles.Patient && request.Role != Roles.Doctor)
            return UserErrors.InvalidRole();

        // Create a basic user
        User user;

        if (request.Role == Roles.Patient)
        {
            user = new Patient
            {
                Firstname = request.Firstname,
                Lastname = request.Lastname,
                Email = request.Email,
                UserName = request.Email,
                Role = request.Role
            };
        }
        else // Doctor
        {
            user = new Doctor
            {
                Firstname = request.Firstname,
                Lastname = request.Lastname,
                Email = request.Email,
                UserName = request.Email,
                Role = request.Role
            };
        }

        var result = await userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(x => x.Description).ToList().ToErrorResponse("User:RegistrationFailed", "Failed to create user");
            return TypedResults.BadRequest(errors);
        }

        var otp = otpService.CreateOTP(OTPType.Email);
        user.OTP = otp;

        await userManager.UpdateAsync(user);

        var emailRequest = new ConfirmationEmailRequest(user.Email!, user.Fullname, otp!.Code);

        await emailService.QueueEmailAsync(emailRequest);

        // Return basic user info with ID so it can be used for completing the profile
        var response = new UserRegistrationResponseDto(
            user.Id,
            user.Email!,
            user.Fullname,
            user.Role,
            "Please complete your profile and verify your email"
        );

        return TypedResults.Created($"/{Group}/profile/{user.Id}", response);
    }
}

internal class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().ValidPassword();
        RuleFor(x => x.Firstname).NotEmpty().Length(2, 50);
        RuleFor(x => x.Lastname).NotEmpty().Length(2, 50);
        RuleFor(x => x.ConfirmPassword).Equal(x => x.Password);
        RuleFor(x => x.Role).NotEmpty().Must(role => role == Roles.Patient || role == Roles.Doctor)
            .WithMessage("Role must be either 'Patient' or 'Doctor'");
    }
}

// DTO for registration response
public record UserRegistrationResponseDto(
    string Id,
    string Email,
    string Fullname,
    string Role,
    string Message
);