using Beam.Abstractions;
using Beam.Abstractions.Endpoints;
using Beam.Configurations.Endpoints;
using Beam.Services.Auth.Authorization;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Beam.Configurations.Extensions;

public static class EndpointExtensions
{
    public static IServiceCollection AddEndpoints(this IServiceCollection services)
    {
        var serviceDescriptors = AssemblyReference
            .Assembly.DefinedTypes.Where(type =>
                type is { IsAbstract: false, IsInterface: false }
                && type.IsAssignableTo(typeof(IEndpoint))
            )
            .Select(type => ServiceDescriptor.Transient(typeof(IEndpoint), type))
            .ToArray();

        services.TryAddEnumerable(serviceDescriptors);

        return services;
    }

    public static IApplicationBuilder MapEndpoints(
        this WebApplication app,
        RouteGroupBuilder? routeGroupBuilder = null
    )
    {
        var endpointGroups = app.Services.GetRequiredService<IEnumerable<IEndpoint>>();

        IEndpointRouteBuilder builder = routeGroupBuilder is null ? app : routeGroupBuilder;

        var mainGroup = builder.MapGroup("/api").AddEndpointFilter<GlobalValidationFilter>();

        foreach (var group in endpointGroups)
        {
            group.MapEndpoint(mainGroup);
        }

        return app;
    }

    public static RouteHandlerBuilder RequireCustomAuthorization(
        this RouteHandlerBuilder builder,
        bool requireAuthentication = true,
        params AuthAttribute[] requirements
    )
    {
        var policyBuilder = new AuthorizationPolicyBuilder();

        if (requireAuthentication)
        {
            policyBuilder.RequireAuthenticatedUser();
        }

        policyBuilder.AddRequirements(new CustomAuthorizationRequirement(requirements));

        return builder.RequireAuthorization(policyBuilder.Build());
    }

    public static RouteHandlerBuilder WithValidator<T>(this RouteHandlerBuilder builder)
        where T : class
    {
        return builder.AddEndpointFilter(
            async (context, next) =>
            {
                var validator = context.HttpContext.RequestServices.GetService<IValidator<T>>();
                if (validator is null)
                    return await next(context);

                var entity = context.Arguments.FirstOrDefault(x => x?.GetType() == typeof(T)) as T;
                if (entity is null)
                    return await next(context);

                var validationResult = await validator.ValidateAsync(entity);
                if (!validationResult.IsValid)
                {
                    var errors = CreateExtensionsFromValidationResult(validationResult);
                    return TypedResults.Problem(
                        statusCode: StatusCodes.Status400BadRequest,
                        title: "Validation.Failure",
                        detail: "One or more validation errors occurred.",
                        extensions: errors
                    );
                    /* return Results.ValidationProblem(validationResult.ToDictionary()); */
                }
                return await next(context);
            }
        );
    }
    
    private static IEnumerable<KeyValuePair<string, object?>>? CreateExtensionsFromValidationResult(ValidationResult validationResult)
    {
        if (validationResult.IsValid)
        {
            return null;
        }

        var errors = validationResult.Errors
            .GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key, object? (group) => group.Select(error => error.ErrorMessage).ToArray()
            );

        return errors.Select(kvp => new KeyValuePair<string, object?>(kvp.Key, kvp.Value));
    }
}

public class CustomAuthorizationRequirement : IAuthorizationRequirement
{
    public Dictionary<RequirementType, List<string>> Requirements { get; }

    public CustomAuthorizationRequirement(IEnumerable<AuthAttribute> requirements)
    {
        Requirements = requirements
            .GroupBy(r => r.Type)
            .ToDictionary(g => g.Key, g => g.Select(r => r.Value).ToList());
    }
}
