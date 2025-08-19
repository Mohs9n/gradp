using System.Text.Json.Serialization;

namespace Beam.Abstractions.Requests;

public record ErrorResponse
{
    public string ErrorCode { get; set; }
    public string Message { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Dictionary<string, object?>? Details { get; set; }

    public ErrorResponse(string errorCode, string message, Dictionary<string, object?>? details = null)
    {
        Message = message;
        ErrorCode = errorCode;
        Details = details;
    }

    public static ErrorResponse ToErrorResponse(string errorCode, string message, Dictionary<string, object?>? details = null)
    {
        return new ErrorResponse(errorCode, message, details);
    }
}

public static class ErrorResponseExtensions
{
    public static ErrorResponse ToErrorResponse(this List<string> details, string errorCode, string message)
    {
        return new ErrorResponse(errorCode, message, new Dictionary<string, object?> { { "errors", details } });
    }
}