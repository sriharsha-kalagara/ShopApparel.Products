using System.Diagnostics;

namespace ShopApparel.Products.API.Middleware;

public sealed class GlobalTraceMiddleware(RequestDelegate next, ILogger<GlobalTraceMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var activity = Activity.Current;
        var traceId = activity?.TraceId.ToString() ?? context.TraceIdentifier;

        context.Response.Headers["X-Trace-Id"] = traceId;

        using (logger.BeginScope(new Dictionary<string, object>
        {
            ["TraceId"] = traceId,
            ["SpanId"] = activity?.SpanId.ToString() ?? string.Empty
        }))
        {
            activity?.SetTag("app.request.trace_id", traceId);
            activity?.SetTag("app.request.route", context.Request.Path.Value);

            await next(context);
        }
    }
}

public static class GlobalTraceMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalTracing(this IApplicationBuilder app) =>
        app.UseMiddleware<GlobalTraceMiddleware>();
}
