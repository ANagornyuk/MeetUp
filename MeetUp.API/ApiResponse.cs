namespace MeetUp.API;

public class ApiResponse<T>
{
    public bool Success { get; init; }
    public int StatusCode { get; init; }
    public string? Message { get; init; }
    public T? Data { get; init; }

    // Static methods for easy creation of success responses
    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new() { Success = true, StatusCode = StatusCodes.Status200OK, Data = data, Message = message };

    // Static method for easy creation of error responses
    public static ApiResponse<T> Fail(string message, int statusCode = StatusCodes.Status400BadRequest) =>
        new() { Success = false, StatusCode = statusCode, Message = message };
}