using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace SoloSafe.API.Middleware
{
    /// <summary>
    /// Global exception handling middleware.
    /// Catches unhandled exceptions and returns RFC 7807 ProblemDetails responses.
    /// </summary>
    public class ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger) : IMiddleware
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "Unhandled exception. Path: {Path}, Method: {Method}, TraceId: {TraceId}",
                    context.Request.Path, context.Request.Method, context.TraceIdentifier);

                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            if (context.Response.HasStarted)
                return Task.CompletedTask;

            // FluentValidation hataları için özel RFC 7807 extension'ı kullanılır
            if (ex is ValidationException ve)
                return WriteValidationProblem(context, ve);

            var (status, title, detail) = ex switch
            {
                // Legacy catch'ler — Devices/Alarms feature'ları hâlâ exception fırlatıyor.
                // Result pattern'e migrate olunca bu blok daralacak.
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Not Found", ex.Message),
                UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Forbidden", "Bu işlemi yapma yetkiniz yoktur."),
                InvalidOperationException => (StatusCodes.Status409Conflict, "Conflict", ex.Message),
                ArgumentException => (StatusCodes.Status400BadRequest, "Bad Request", ex.Message),

                // Unhandled — iç detay client'a sızdırılmaz, sadece log'da
                _ => (StatusCodes.Status500InternalServerError,
                      "Internal Server Error",
                      "Sunucu hatası oluştu. Lütfen daha sonra tekrar deneyiniz.")
            };

            return WriteProblem(context, status, title, detail);
        }

        private static Task WriteProblem(HttpContext context, int status, string title, string detail)
        {
            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail
            };
            problem.Extensions["traceId"] = context.TraceIdentifier;
            problem.Extensions["timestamp"] = DateTime.UtcNow;

            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";
            return context.Response.WriteAsJsonAsync(problem, JsonOptions);
        }

        private static Task WriteValidationProblem(HttpContext context, ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            var problem = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Bir veya daha fazla doğrulama hatası oluştu."
            };
            problem.Extensions["traceId"] = context.TraceIdentifier;
            problem.Extensions["timestamp"] = DateTime.UtcNow;

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/problem+json";
            return context.Response.WriteAsJsonAsync(problem, JsonOptions);
        }
    }
}