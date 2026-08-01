using System.Security.Claims;

namespace SmsGatewayEnterprise.Api.Middleware;

public sealed class ApiKeyAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _expectedApiKey;

    public ApiKeyAuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _expectedApiKey = configuration["ApiSettings:ApiKey"] ?? string.Empty;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (string.IsNullOrWhiteSpace(_expectedApiKey))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue("X-Api-Key", out var suppliedApiKey) || suppliedApiKey != _expectedApiKey)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        var claimsIdentity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, "MobileClient") }, "ApiKey");
        context.User = new ClaimsPrincipal(claimsIdentity);
        await _next(context);
    }
}
