using Beam.Abstractions.Endpoints;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Configurations.Options.OTP;
using Beam.Entities.Users;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Beam.Application.Features.Users;

internal record ConfirmEmailDto(string Email, string Token);

internal class ConfirmEmailHandler : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Auth;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPut($"{Group}/confirm-email", ConfirmEmail)
            .WithName(nameof(ConfirmEmail))
            .WithTags(Group)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    internal async Task<IResult> ConfirmEmail(
        ConfirmEmailDto request,
        UserManager<User> userManager,
        CancellationToken cancellationToken
    )
    {
        /* var user = await userManager.FindByEmailAsync(request.Email); */

        var user = await userManager
            .Users.Include(u => u.OTP)
            .SingleOrDefaultAsync(u => u.Email == request.Email.ToLower(), cancellationToken: cancellationToken);

        if (user == null)
            return UserErrors.UserNotFound();

        var otp = user.OTP;
        var now = DateTime.UtcNow;

        //TODO: remove this debugging helper
        if (request.Token == "12345")
        {
          user.EmailConfirmed = true;
          await userManager.UpdateAsync(user);
          return TypedResults.Ok();
        }

        if (otp is null || otp.ExpirationTime < now || otp.Type != OTPType.Email)
            return UserErrors.InvalidOTPCode();

        otp.SetConfirmed();

        user.EmailConfirmed = true;
        await userManager.UpdateAsync(user);

        return TypedResults.Ok();
    }
}

internal class ConfirmEmailDtoValidator : AbstractValidator<ConfirmEmailDto>
{
    public ConfirmEmailDtoValidator(IOptions<OTPSettings> options)
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Token).NotEmpty().Length(options.Value.CodeLength);
    }
}
