using Beam.Abstractions.Requests;
using FluentValidation;
using FluentValidation.Results;

namespace Beam.Configurations.Endpoints;

public class GlobalValidationFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        var argumentToValidate = context.Arguments.FirstOrDefault(arg =>
            arg != null && HasValidator(context.HttpContext.RequestServices, arg.GetType())
        );

        if (argumentToValidate == null)
            return await next(context);
        var validatorType = typeof(IValidator<>).MakeGenericType(argumentToValidate.GetType());
        var validator = context.HttpContext.RequestServices.GetService(validatorType) as IValidator;

        if (validator == null)
            return await next(context);

        var validationContext = new ValidationContext<object>(argumentToValidate);
        var validationResult = await validator.ValidateAsync(validationContext);

        if (!validationResult.IsValid)
        {
            var errors = CreateExtensionsFromValidationResult(validationResult);
            return TypedResults.Json<ErrorResponse>(
                new ("Validation:Failure", "One or more validation errors occurred.", errors),
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        return await next(context);
    }

    private static bool HasValidator(IServiceProvider services, Type type)
    {
        var validatorType = typeof(IValidator<>).MakeGenericType(type);
        return services.GetService(validatorType) != null;
    }

    private static Dictionary<string, object?>? CreateExtensionsFromValidationResult(
        ValidationResult validationResult
    )
    {
        if (validationResult.IsValid)
        {
            return null;
        }

        var errors = validationResult
            .Errors.GroupBy(error => error.PropertyName)
            .ToDictionary(
                group => group.Key,
                object? (group) => group.Select(error => error.ErrorMessage).ToArray()
            );

        return errors;
    }
}

