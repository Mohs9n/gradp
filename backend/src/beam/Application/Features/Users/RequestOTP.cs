using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Abstractions.Services.Auth;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Entities.Users;
using Beam.Services.Infrastructure.Email;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Users;

internal record OTPRequest(OTPType Type, string? Email);

internal class OTPRequestHandler : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Auth;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPost($"{Group}/request-otp", CreateOTP)
            .WithName(nameof(CreateOTP))
            .WithTags(Group);
            // .ProducesValidationProblem()
            // .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    private async Task<Results<Ok, NotFound<ErrorResponse>>> CreateOTP(
        OTPRequest request,
        IUserService userService,
        IOTPService otpService,
        UserManager<User> userManager,
        IEmailService emailService,
        CancellationToken cancellationToken
    )
    {
        var user = request.Type switch
        {
            OTPType.Email => await userManager.FindByEmailAsync(request.Email!),
            _ => null,
        };

        if (user is null)
            return UserErrors.UserNotFound();

        var otp = request.Type switch
        {
            OTPType.Email => otpService.CreateOTP(OTPType.Email),
            _ => null,
        };

        user.OTP = otp;

        await userManager.UpdateAsync(user);

        switch (request.Type)
        {
            case OTPType.Email:
                var emailRequest = new ConfirmationEmailRequest(user.Email!, user.Fullname, otp!.Code);
                await emailService.QueueEmailAsync(emailRequest);
                break;
        }

        return TypedResults.Ok();
    }
}

internal class OTPRequestValidator : AbstractValidator<OTPRequest>
{
    public OTPRequestValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Email).NotEmpty().EmailAddress().When(x => x.Type == OTPType.Email);
    }
}
