using System.Diagnostics;
namespace BackendController.Services;
public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var watch = Stopwatch.StartNew();
        try { await next(context); }
        finally
        {
            watch.Stop();
            logger.LogInformation("HTTP {Method} {Path} -> {StatusCode} en {ElapsedMs} ms",
                context.Request.Method, context.Request.Path, context.Response.StatusCode, watch.ElapsedMilliseconds);
        }
    }
}
