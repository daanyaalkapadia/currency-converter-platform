using CurrencyConverter.Models.DTOs;
using System.Net;
using System.Text.Json;

namespace CurrencyConverter.Middleware;

public class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlerMiddleware> _logger;

    public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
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
        catch (BadHttpRequestException ex)
        {
            await HandleExceptionAsync(context, ex, HttpStatusCode.BadRequest);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex, HttpStatusCode.InternalServerError);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception, HttpStatusCode statusCode)
    {
        var correlationId = context.Items["CorrelationId"]?.ToString() ?? "Unknown";
        
        _logger.LogError(exception, 
            "Error occurred: CorrelationId={CorrelationId}, Message={Message}", 
            correlationId, exception.Message
        );

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = new ErrorResponse(
            exception.Message,
            (int)statusCode,
            correlationId
        );

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
