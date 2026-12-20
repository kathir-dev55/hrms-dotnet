namespace WebApi.DTOs;

/// <summary>
/// Shape returned for HTTP 400 responses when FluentValidation rejects a
/// request, keyed by property name so clients can highlight specific fields.
/// </summary>
public class ValidationErrorResponse
{
    public bool Success { get; init; } = false;
    public string Message { get; init; } = "Validation failed.";
    public IDictionary<string, string[]> Errors { get; init; } = new Dictionary<string, string[]>();
}
