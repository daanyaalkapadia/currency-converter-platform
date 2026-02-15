using System.Diagnostics;

namespace CurrencyConverter.Middleware;

public class ObservabilityMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ObservabilityMiddleware> _logger;

    public ObservabilityMiddleware(RequestDelegate next, ILogger<ObservabilityMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var correlationId = Guid.NewGuid().ToString();
        context.Items["CorrelationId"] = correlationId;

        var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        var clientId = context.User?.FindFirst("client_id")?.Value ?? "Anonymous";
        var method = context.Request.Method;
        var endpoint = context.Request.Path;

        _logger.LogInformation(
            "Request started: CorrelationId={CorrelationId}, ClientIP={ClientIP}, ClientId={ClientId}, Method={Method}, Endpoint={Endpoint}",
            correlationId, clientIp, clientId, method, endpoint
        );

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var statusCode = context.Response.StatusCode;
            var responseTime = stopwatch.ElapsedMilliseconds;

            _logger.LogInformation(
                "Request completed: CorrelationId={CorrelationId}, ClientIP={ClientIP}, ClientId={ClientId}, Method={Method}, Endpoint={Endpoint}, StatusCode={StatusCode}, ResponseTime={ResponseTime}ms",
                correlationId, clientIp, clientId, method, endpoint, statusCode, responseTime
            );
        }
    }
}
