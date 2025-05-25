using Mc2.CrudTest.Presentation.Server.Application._BASE.Extensions.Exceptions;
using Mc2.CrudTest.Presentation.Server.Domain._BASE;
using Microsoft.AspNetCore.Diagnostics;

namespace Mc2.CrudTest.Presentation.Server.Application._BASE.Interceptors;

public class AppExceptionHandler
    (ILogger<AppExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(
            "Error Message: {exceptionMessage}, Time of occurrence {time}",
            exception.Message, DateTime.UtcNow);

        (string Detail, string Title, int StatusCode) = exception switch
        {
            InvalidOperationException =>
            (
                exception.Message,
                exception.GetType().Name,
                context.Response.StatusCode = StatusCodes.Status500InternalServerError
            ),
            BadHttpRequestException =>
            (
                exception.Message,
                exception.GetType().Name,
                context.Response.StatusCode = StatusCodes.Status400BadRequest
            ),
            DomainException =>
            (
               exception.Message,
               exception.GetType().Name,
               context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity
            ),
            NotFoundException =>
           (
               exception.Message,
               exception.GetType().Name,
               context.Response.StatusCode = StatusCodes.Status404NotFound
           ),
            UnprocessableEntityException =>
            (
               exception.Message,
               exception.GetType().Name,
               context.Response.StatusCode = StatusCodes.Status422UnprocessableEntity
            ),
            _ =>
            (
                exception.Message,
                exception.GetType().Name,
                context.Response.StatusCode = context.Response.StatusCode
            )
        };

        await Results.Problem(Detail, statusCode: StatusCode, title: Title)
                 .ExecuteAsync(context);
        return true;
    }
}