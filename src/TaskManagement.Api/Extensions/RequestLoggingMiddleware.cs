using System.Diagnostics;

namespace TaskManagement.Api.Extensions;

public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            await next(context);          // run the rest of the pipeline
        }
        finally                           // always runs, even after an exception
        {
            stopwatch.Stop();

            var statusCode = context.Response.StatusCode;
            var level = statusCode switch
            {
                >= 500 => LogLevel.Error,         // our fault
                >= 400 => LogLevel.Warning,       // the client's mistake
                _ => LogLevel.Information         // success
            };

            logger.Log(level, "HTTP {Method} {Path} responded {StatusCode} in {Elapsed} ms",
                context.Request.Method, context.Request.Path, statusCode, stopwatch.ElapsedMilliseconds);
        }
    }
}