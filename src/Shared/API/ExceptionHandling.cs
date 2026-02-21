using System.Net;
using System.Text.Json;
using FluentValidation;
using NearMiss.Reporting.Shared.Domain;

namespace NearMiss.Reporting.Shared.API;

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
        try { await _next(context); }
        catch (Exception ex) { await HandleExceptionAsync(context, ex); }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "An unhandled exception occurred");
        var response = context.Response;
        response.ContentType = "application/json";

        var errorResponse = exception switch
        {
            ValidationException v => new ErrorResponse { Title = "Validation Failed", Status = 400, Errors = v.Errors.GroupBy(e => e.PropertyName).ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()) },
            DomainException d => new ErrorResponse { Title = "Business Rule Violation", Status = 400, Detail = d.Message },
            ArgumentException a => new ErrorResponse { Title = "Invalid Argument", Status = 400, Detail = a.Message },
            KeyNotFoundException => new ErrorResponse { Title = "Not Found", Status = 404, Detail = "Resource not found." },
            _ => new ErrorResponse { Title = "Error", Status = 500, Detail = "An unexpected error occurred." }
        };

        response.StatusCode = errorResponse.Status;
        await response.WriteAsync(JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}

public class ErrorResponse
{
    public string Title { get; set; } = string.Empty;
    public int Status { get; set; }
    public string? Detail { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}

public static class ExceptionHandlingExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app) =>
        app.UseMiddleware<ExceptionHandlingMiddleware>();
}
