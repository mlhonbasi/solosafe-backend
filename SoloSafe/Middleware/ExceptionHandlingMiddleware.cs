using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SoloSafe.API.Middleware
{
    /// <summary>
    /// Global exception handling middleware.
    /// Tüm unhandled exceptions'ları yakalar ve standart hata response'u döner.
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
                // Log the exception with full context
                logger.LogError(ex, "Unhandled exception occurred. Path: {Path}, Method: {Method}",
                    context.Request.Path, context.Request.Method);

                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // Response zaten başladıysa (headers sent) işlem yapamayız
            if (context.Response.HasStarted)
            {
                return Task.CompletedTask;
            }

            var (status, message, title) = ex switch
            {
                KeyNotFoundException =>
                    (HttpStatusCode.NotFound, ex.Message, "Not Found"),

                UnauthorizedAccessException =>
                    (HttpStatusCode.Forbidden, "Bu işlemi yapma yetkiniz yoktur.", "Access Denied"),

                InvalidOperationException =>
                    (HttpStatusCode.Conflict, ex.Message, "Conflict"),

                ArgumentException =>
                    (HttpStatusCode.BadRequest, ex.Message, "Invalid Argument"),

                ValidationException ve =>
                    (HttpStatusCode.BadRequest, ve.Message, "Validation Failed"),

                _ => (HttpStatusCode.InternalServerError,
                    "Sunucu hatası oluştu. Lütfen daha sonra tekrar deneyiniz.",
                    "Internal Server Error")
            };

            var errorResponse = new ErrorResponse
            {
                Title = title,
                Message = message,
                StatusCode = (int)status,
                Timestamp = DateTime.UtcNow,
                TraceId = context.TraceIdentifier // Request'i izlemek için
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)status;

            return context.Response.WriteAsJsonAsync(errorResponse, JsonOptions);
        }
        /// <summary>
        /// Standart hata response modeli.
        /// </summary>
        private class ErrorResponse
        {
            /// <summary>Hata başlığı</summary>
            public string Title { get; set; } = string.Empty;

            /// <summary>Detaylı hata mesajı</summary>
            public string Message { get; set; } = string.Empty;

            /// <summary>HTTP status code</summary>
            public int StatusCode { get; set; }

            /// <summary>Hata oluşturma zamanı</summary>
            public DateTime Timestamp { get; set; }

            /// <summary>Request'i izlemek için unique identifier</summary>
            public string TraceId { get; set; } = string.Empty;
        }
    }

    /// <summary>
    /// Custom validation exception.
    /// </summary>
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
        public ValidationException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}