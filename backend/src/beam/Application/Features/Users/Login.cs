using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Auth;
using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Configurations.Extensions.FluentValidation;
using Beam.Entities.Users;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;

namespace Beam.Application.Features.Users;

internal record LoginDto(string Email, string Password);

internal class LoginEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Auth;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router.MapPost($"{Group}/login", Login).WithName(nameof(Login)).WithTags(Group);
        // .Produces<AuthResponse>()
        // .ProducesValidationProblem()
        // .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    internal async Task<Results<Ok<AuthResponse>, BadRequest<ErrorResponse>>> Login(
        LoginDto request,
        UserManager<User> userManager,
        SignInManager<User> signInManager,
        IJwtProvider jwtProvider,
        ICookieService cookieService,
        HttpContext httpContext,
        CancellationToken cancellationToken
    )
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return UserErrors.InvalidLoginDetails();

        if (!await userManager.IsEmailConfirmedAsync(user))
            return UserErrors.EmailNotConfirmed();

        var signInResult = await signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            false
        );
        if (!signInResult.Succeeded)
            return UserErrors.InvalidLoginDetails();

        var (jwt, jwtExpirationTime) = jwtProvider.GenerateTokenAsync(user);
        var refreshToken = jwtProvider.GenerateRefreshToken();

        user.RefreshTokens.Add(refreshToken);

        await userManager.UpdateAsync(user);

        cookieService.SetAuthCookies(
            jwt,
            jwtExpirationTime,
            refreshToken.Token,
            refreshToken.ExpiryDate
        );

        var result = new AuthResponse(
            jwt,
            jwtExpirationTime,
            refreshToken.Token,
            refreshToken.ExpiryDate,
            user.Adapt<UserInfo>()
        );
        return TypedResults.Ok(result);
    }
}

internal class LoginQueryValidator : AbstractValidator<LoginDto>
{
    public LoginQueryValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();

        RuleFor(x => x.Password).NotEmpty().ValidPassword();
    }
}
