using System.Security.Claims;
using System.Text.Json;
using Beam.Abstractions.Requests;
using Beam.Abstractions.Services.Application;
using Beam.Configurations.Extensions;
using Microsoft.AspNetCore.Authorization;

namespace Beam.Services.Auth.Authorization;

internal class CustomAuthorizationHandler(IHttpContextAccessor httpContextAccessor) : AuthorizationHandler<CustomAuthorizationRequirement>
{
    private readonly HttpContext _httpContext = httpContextAccessor.HttpContext!;
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CustomAuthorizationRequirement requirement
    )
    {
        var user = context.User;
        var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var email = user.FindFirst(ClaimTypes.Email)?.Value;

        if (userId == null)
        {
            await Task.CompletedTask;
            return;
        }

        if (email == null)
        {
            await Task.CompletedTask;
            return;
        }

        bool needsProfileNotCompleted = false;

        // TODO: maybe handle each requirement type separately for better error messages
        foreach (var reqGroup in requirement.Requirements)
        {
            bool isAuthorized = reqGroup.Key switch
            {
                RequirementType.Role => reqGroup.Value.Any(user.IsInRole),
                _ => true
            };

            needsProfileNotCompleted = reqGroup.Key == RequirementType.ProfileNotComplete;

            if (!isAuthorized)
            {
                if (_httpContext != null)
                {
                    _httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
                    _httpContext.Response.ContentType = "application/json";

                    var errorResponse = new ErrorResponse
                    (
                        "UserErrors.NotAuthorized",
                        "You are not authorized to access this resource."
                    );

                    // Write response (important: must use `WriteAsync` to prevent pipeline errors)
                    await _httpContext.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
                }

                context.Fail();
                await Task.CompletedTask;
                return;
            }
        }

        if (user.HasClaim("profile_completed", "false") && !needsProfileNotCompleted)
        {
            if (_httpContext != null)
            {
                _httpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
                _httpContext.Response.ContentType = "application/json";

                var errorResponse = new ErrorResponse
                (
                    "UserErrors.ProfileNotCompleted",
                    "Your profile must be completed before accessing more system features.",
                      new Dictionary<string, object?>
                        {
                            { "userRole", user.FindFirst(ClaimTypes.Role)?.Value }
                        }
                );

                // Write response (important: must use `WriteAsync` to prevent pipeline errors)
                await _httpContext.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
            }

            context.Fail();
            await Task.CompletedTask;
            return;
        }


        context.Succeed(requirement);
        await Task.CompletedTask;
        return;
    }
}
