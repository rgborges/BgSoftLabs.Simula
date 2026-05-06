using BgSoftLabs.Simula.Application.Interfaces;
using BgSoftLabs.Simula.Domain.Exceptions;

namespace BgSoftLabs.Simula.API.Middleware;

public class ApiKeyMiddleware
{
    private const string ApiKeyHeader = "X-API-Key";
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiKeyMiddleware> _logger;

    public ApiKeyMiddleware(RequestDelegate next, ILogger<ApiKeyMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IUsageService usageService)
    {
        if (!context.Request.Headers.TryGetValue(ApiKeyHeader, out var apiKeyValue))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = "API key is required. Pass it via the X-API-Key header." });
            return;
        }

        var apiKey = apiKeyValue.ToString().Trim();

        try
        {
            var client = await usageService.ValidateAndConsumeAsync(apiKey, context.RequestAborted);
            context.Items["ClientId"] = client.Id;
            await _next(context);
        }
        catch (InvalidApiKeyException ex)
        {
            _logger.LogWarning("Invalid API key attempt: {Message}", ex.Message);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
        catch (ApiKeyExpiredException ex)
        {
            _logger.LogWarning("Expired API key attempt: {Message}", ex.Message);
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
        catch (InsufficientCreditsException ex)
        {
            _logger.LogWarning("Insufficient credits for client: {Message}", ex.Message);
            context.Response.StatusCode = StatusCodes.Status402PaymentRequired;
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
    }
}
