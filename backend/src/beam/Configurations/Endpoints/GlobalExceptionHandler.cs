using System.Diagnostics;
using Beam.Abstractions.Requests;
using Microsoft.AspNetCore.Diagnostics;

namespace Beam.Configurations.Endpoints;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;
        logger.LogError(
            exception,
            "Could not process request on Machine {MachineName}, TraceId: {TraceId}",
            Environment.MachineName,
            traceId
        );

        var (statusCode, errorCode, message) = GetErrorDetails(exception);

        await TypedResults
            .Json<ErrorResponse>(
                new (errorCode, message, new Dictionary<string, object?> { { "traceId", traceId } }),
                statusCode: statusCode
            )
            .ExecuteAsync(httpContext);

        return true;
    }

    private static (int statusCode, string errorEode, string message) GetErrorDetails(
        Exception exception
    )
    {
        return exception switch
        {
            _ => (
                StatusCodes.Status500InternalServerError,
                "Server:InternalError",
                "Internal Server Error"
            ),
        };
    }
}
