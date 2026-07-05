namespace ChattApplication.Application.Helpers;



public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public List<string>? Errors { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;


public static ApiResponse<T> SuccessResponse(T data, string message = "Operation completed successfully.")
    => new() { Success = true, Message = message, Data = data };

public static ApiResponse<T> FailureResponse(string message, List<string>? errors = null)
    => new() { Success = false, Message = message, Errors = errors };

public static ApiResponse<T> ErrorResponse(string message, List<string>? errors = null)
    => new() { Success = false, Message = message, Errors = errors };

}