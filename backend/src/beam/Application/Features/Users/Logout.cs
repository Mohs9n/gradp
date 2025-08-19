using Beam.Abstractions.Endpoints;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Auth;
using Beam.Application.Features.Users.Shared.Errors;
using Beam.Configurations.Extensions;
using Beam.Entities.Users;
using Beam.Services.Auth.Authorization;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Beam.Application.Features.Users;

internal record LogoutDto(string? RefreshToken = null);

internal class LogoutEndpoint : IEndpoint
{
    public string Group { get; init; } = EndpointGroupNames.Auth;

    public void MapEndpoint(IEndpointRouteBuilder router)
    {
        router
            .MapPost($"{Group}/logout", Logout)
            .RequireCustomAuthorization(true, AuthRequirements.RequireProfileNotComplete())
            .WithName(nameof(Logout))
            .WithTags(Group);
    }

    internal async Task<Results<Ok, NotFound<ErrorResponse>>> Logout(
        LogoutDto? request,
        UserManager<User> userManager,
        ICurrentUserProvider currentUserProvider,
        SignInManager<User> signInManager,
        ICookieService cookieService,
        HttpContext context,
        CancellationToken cancellationToken
    )
    {
        var currentUser = currentUserProvider.GetCurrentUser();

        // Load refresh tokens for the user
        var user = await userManager
            .Users.Include(u => u.RefreshTokens)
            .SingleOrDefaultAsync(u => u.Id == currentUser.Id, cancellationToken);

        if (user == null)
            return UserErrors.UserNotFound();

        // Get refresh token from body or cookie
        string? refreshToken = request?.RefreshToken;

        if (
            string.IsNullOrEmpty(refreshToken)
            && context.Request.Cookies.TryGetValue("beam_remember", out string? cookieRefreshToken)
        )
        {
            refreshToken = cookieRefreshToken;
        }

        if (
            user.RefreshTokens != null
            && user.RefreshTokens.Count > 0
            && !string.IsNullOrEmpty(refreshToken)
        )
        {
            // Find the specific refresh token
            var token = user.RefreshTokens.FirstOrDefault(t => t.Token == refreshToken);

            // If token found and not already revoked, revoke it
            if (token != null && token.IsActive)
            {
                token.Revoke();
                await userManager.UpdateAsync(user);
            }
        }

        // Clear authentication cookies
        cookieService.ClearAuthCookies();

        return TypedResults.Ok();
    }
}
