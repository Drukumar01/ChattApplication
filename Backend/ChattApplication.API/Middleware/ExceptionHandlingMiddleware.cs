using System.Text.Json;
using ChattApplication.Domain.Exceptions;



namespace ChattApplication.API.Middleware;


public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;


public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    _next = next;
    _logger = logger;
}

public async Task InvokeAsync(HttpContext context)
{
    try
    {
        await _next(context);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "An unhandled exception occurred.");
        await HandleExceptionAsync(context, ex);
    }
}

private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
{
    context.Response.ContentType = "application/json";

    var response = exception switch
    {
        NotFoundException notFound => new
        {
            StatusCode = notFound.StatusCode,
            Code = notFound.Code,
            Message = notFound.Message
        },
        UnauthorizedException unauthorized => new
        {
            StatusCode = unauthorized.StatusCode,
            Code = unauthorized.Code,
            Message = unauthorized.Message
        },
        ForbiddenException forbidden => new
        {
            StatusCode = forbidden.StatusCode,
            Code = forbidden.Code,
            Message = forbidden.Message
        },
        ConflictException conflict => new
        {
            StatusCode = conflict.StatusCode,
            Code = conflict.Code,
            Message = conflict.Message
        },
        ValidationException validation => new
        {
            StatusCode = validation.StatusCode,
            Code = validation.Code,
            Message = validation.Message
        },
        UnauthorizedAccessException => new
        {
            StatusCode = 401,
            Code = "UNAUTHORIZED",
            Message = "You are not authorized."
        },
        ArgumentException arg => new
        {
            StatusCode = 400,
            Code = "BAD_REQUEST",
            Message = arg.Message
        },
        _ => new
        {
            StatusCode = 500,
            Code = "INTERNAL_SERVER_ERROR",
            Message = "An unexpected error occurred. Please try again later."
        }
    };

    context.Response.StatusCode = response.StatusCode;

    var json = JsonSerializer.Serialize(new
    {
        Success = false,
        response.Code,
        response.Message,
        Timestamp = DateTime.UtcNow
    }, new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    });

    await context.Response.WriteAsync(json);
}

}