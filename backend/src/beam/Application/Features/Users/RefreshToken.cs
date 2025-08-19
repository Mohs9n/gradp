using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Auth;
using Beam.Application.Features.Users.Shared.DTOs;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Entities.Users;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Beam.Application.Features.Users;

internal record RefreshTokenDto(string? AccessToken = null, string? RefreshToken = null);

internal class RefreshTokenEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Auth;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPost($"{Group}/refresh-token", RefreshAccessToken)
            .WithName(nameof(RefreshAccessToken))
            .WithOpenApi()
            .WithTags(Group)
            .Produces<AuthResponse>()
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);
    }

    public async Task<IResult> RefreshAccessToken(
        RefreshTokenDto? request,
        IJwtProvider jwtProvider,
        UserManager<User> userManager,
        HttpContext httpContext,
        CancellationToken cancellationToken
    )
    {
        string? refreshToken = request?.RefreshToken;

        // If not provided in request body, try to get from cookies
        if (
            string.IsNullOrEmpty(refreshToken)
            && httpContext.Request.Cookies.TryGetValue(
                "beam_remember",
                out string? cookieRefreshToken
            )
        )
        {
            refreshToken = cookieRefreshToken;
        }

        // If still missing required tokens, return error
        if (string.IsNullOrEmpty(refreshToken))
        {
            return UserErrors.InvalidRefreshToken();
        }

        try
        {
            var user = await userManager
                .Users.Include(u => u.RefreshTokens)
                .SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == refreshToken));

            if (user is null)
                return UserErrors.UserNotFound();

            var oldRefreshToken = user.RefreshTokens.SingleOrDefault(t => t.Token == refreshToken);

            if (oldRefreshToken is null || oldRefreshToken.IsExpired)
                return UserErrors.InvalidRefreshToken();

            var (newJwt, newJwtExpirationTime) = jwtProvider.GenerateTokenAsync(user);
            var newRefreshToken = jwtProvider.GenerateRefreshToken();

            oldRefreshToken.Revoke(newRefreshToken.Token);

            user.RefreshTokens.Add(newRefreshToken);
            await userManager.UpdateAsync(user);

            // Set secure HTTP-only cookies with the new tokens
            SetTokenCookies(
                httpContext,
                newJwt,
                newJwtExpirationTime,
                newRefreshToken.Token,
                newRefreshToken.ExpiryDate
            );

            var result = new AuthResponse(
                newJwt,
                newJwtExpirationTime,
                newRefreshToken.Token,
                newRefreshToken.ExpiryDate,
                user.Adapt<UserInfo>()
            );

            return TypedResults.Ok(result);
        }
        catch (SecurityTokenException)
        {
            return UserErrors.InvalidToken();
        }
    }

    private static void SetTokenCookies(
        HttpContext httpContext,
        string accessToken,
        DateTime accessTokenExpiry,
        string refreshToken,
        DateTime refreshTokenExpiry
    )
    {
        var accessTokenCookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/",
            // Domain = "localhost",
            // Expires = accessTokenExpiry,
            MaxAge = accessTokenExpiry - DateTime.UtcNow,
        };

        // Set access token cookie
        httpContext.Response.Cookies.Append("beam_access", accessToken, accessTokenCookieOptions);

        // Set refresh token cookie
        var refreshTokenCookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/",
            // Domain = "localhost",
            // Expires = refreshTokenExpiry,
            MaxAge = refreshTokenExpiry - DateTime.UtcNow,
        };
        httpContext.Response.Cookies.Append(
            "beam_remember",
            refreshToken,
            refreshTokenCookieOptions
        );
    }
}

