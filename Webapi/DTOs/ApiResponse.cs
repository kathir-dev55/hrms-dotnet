namespace WebApi.DTOs;

/// <summary>
/// Standard envelope every controller action returns, so API consumers can
/// rely on one shape whether a call succeeded or failed.
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; init; }
    public string? Message { get; init; }
    public T? Data { get; init; }

    public static ApiResponse<T> SuccessResponse(T data, string? message = null) =>
        new() { Success = true, Data = data, Message = message };

    public static ApiResponse<T> FailureResponse(string message) =>
        new() { Success = false, Message = message };
}
