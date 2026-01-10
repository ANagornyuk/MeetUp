using Microsoft.Extensions.Logging;

namespace MeetUp.API.Middlewares;

public class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlerMiddleware> _logger;

    public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext httpContext)
    {
        try
        {
            // Call the next middleware in the pipeline
            await _next(httpContext);
        }
        catch (Exception ex)
        {
            // Log the exception
            // var errorId = Guid.NewGuid();
            // _logger.LogError(ex, $"[{errorId}] Unhandled exception: {ex.Message}");
            //
            // // Set the response details
            // httpContext.Response.ContentType = "application/json";
            // httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            //
            // // Create a standard ProblemDetails response (recommended by RFC 9457)
            // var problemDetails = new ProblemDetails
            // {
            //     Status = (int)HttpStatusCode.InternalServerError,
            //     Title = "An error occurred while processing your request.",
            //     Detail = $"Please contact support with the error ID: {errorId}",
            //     Type = "datatracker.ietf.org" // Link to RFC standard
            // };

            // Serialize the response
            // await httpContext.Response.WriteAsJsonAsync(problemDetails);
        }
    }
}

public static class ExceptionHandlerMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandlerMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlerMiddleware>();
    }
}