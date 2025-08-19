using Beam.Services.Auth.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace Beam.Configurations.Extensions;

public static class RouteGroupBuilderExtensions
{
    public static RouteGroupBuilder RequireCustomAuthorization(
        this RouteGroupBuilder group,
        bool requireAuthentication = true,
        params AuthAttribute[] requirements
    )
    {
        group.AddEndpointFilter(
            async (context, next) =>
            {
                var endpoint = context.HttpContext.GetEndpoint();
                if (endpoint == null)
                    return await next(context);
                var authBuilder = new AuthorizationPolicyBuilder();
                if (requireAuthentication)
                {
                    authBuilder.RequireAuthenticatedUser();
                }
                authBuilder.AddRequirements(new CustomAuthorizationRequirement(requirements));
                var policy = authBuilder.Build();

                var authService =
                    context.HttpContext.RequestServices.GetRequiredService<IAuthorizationService>();
                var authResult = await authService.AuthorizeAsync(context.HttpContext.User, policy);

                if (!authResult.Succeeded)
                {
                    return Results.Forbid();
                }
                return await next(context);
            }
        );

        return group;
    }
}
