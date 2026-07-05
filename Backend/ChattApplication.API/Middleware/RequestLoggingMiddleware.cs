using System.Diagnostics;



namespace ChattApplication.API.Middleware;


public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;


public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    _next = next;
    _logger = logger;
}

public async Task InvokeAsync(HttpContext context)
{
    var stopwatch = Stopwatch.StartNew();
    var requestId = Guid.NewGuid().ToString("N")[..8];
    var method = context.Request.Method;
    var path = context.Request.Path;
    var userId = context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "Anonymous";

    _logger.LogInformation("[{RequestId}] {Method} {Path} - User: {UserId}", requestId, method, path, userId);

    try
    {
        await _next(context);
    }
    finally
    {
        stopwatch.Stop();
        var statusCode = context.Response.StatusCode;
        var elapsed = stopwatch.ElapsedMilliseconds;

        var logLevel = statusCode >= 500 ? LogLevel.Error
                     : statusCode >= 400 ? LogLevel.Warning
                     : LogLevel.Information;

        _logger.Log(logLevel,
            "[{RequestId}] {Method} {Path} - {StatusCode} - {ElapsedMs}ms - User: {UserId}",
            requestId, method, path, statusCode, elapsed, userId);
    }
}

}

