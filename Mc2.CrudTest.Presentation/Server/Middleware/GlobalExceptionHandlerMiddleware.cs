using Mc2.CrudTest.Core.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace Mc2.CrudTest.Presentation.Server.Middleware
{
    public class GlobalExceptionHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

        public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unhandled exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var code = HttpStatusCode.InternalServerError;
            var message = "An error occurred while processing your request.";

            switch (exception)
            {
                case ValidationException validationEx:
                    code = HttpStatusCode.BadRequest;
                    message = validationEx.Message;
                    break;

                case DuplicateCustomerException duplicateEx:
                    code = HttpStatusCode.Conflict;
                    message = duplicateEx.Message;
                    break;

                case CustomerNotFoundException notFoundEx:
                    code = HttpStatusCode.NotFound;
                    message = notFoundEx.Message;
                    break;

                case ArgumentNullException nullEx:
                    code = HttpStatusCode.BadRequest;
                    message = nullEx.Message;
                    break;

                case ArgumentException argEx:
                    code = HttpStatusCode.BadRequest;
                    message = argEx.Message;
                    break;
            }


            var result = JsonSerializer.Serialize(new
            {
                error = message,
                statusCode = (int)code,
                timestamp = DateTime.UtcNow
            }, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;

            return context.Response.WriteAsync(result);
        }
    }

    public static class GlobalExceptionHandlerMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<GlobalExceptionHandlerMiddleware>();
        }
    }
}

