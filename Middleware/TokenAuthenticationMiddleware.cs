using Microsoft.AspNetCore.Mvc;

public sealed class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly string _requiredToken;

    public TokenAuthenticationMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _requiredToken = configuration["Security:BearerToken"] ?? "demo-secret-token";
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (ShouldAuthenticate(context) && !IsValidToken(context, _requiredToken))
        {
            await WriteUnauthorizedAsync(context);
            return;
        }

        await _next(context);
    }

    private static bool ShouldAuthenticate(HttpContext context)
    {
        return context.Request.Path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsValidToken(HttpContext context, string expectedToken)
    {
        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            return false;
        }

        var header = authHeader.ToString();
        if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var token = header["Bearer ".Length..].Trim();
        return string.Equals(token, expectedToken, StringComparison.Ordinal);
    }

    private static async Task WriteUnauthorizedAsync(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "Authentication required.",
            Detail = "A valid bearer token is required to access this API.",
            Instance = context.Request.Path,
            Type = "https://httpstatuses.com/401"
        };

        await context.Response.WriteAsJsonAsync(problem);
    }
}
