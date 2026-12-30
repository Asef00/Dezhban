using Microsoft.AspNetCore.Mvc;
using Mission.Application.Common.Exceptions;
using Mission.Domain.Exceptions;

namespace Mission.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "An unhandled exception occurred while processing {Path}",
                context.Request.Path);

            if (context.Response.HasStarted)
                throw;

            var (statusCode, title, detail) = exception switch
            {
                NotFoundException =>
                    (StatusCodes.Status404NotFound,
                     "Resource not found",
                     exception.Message),

                DomainException =>
                    (StatusCodes.Status400BadRequest,
                     "Business rule violation",
                     exception.Message),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "Internal server error",
                     "An unexpected error occurred.")
            };

            context.Response.Clear();
            context.Response.StatusCode = statusCode;

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            await context.Response.WriteAsJsonAsync(
                problem,
                cancellationToken: context.RequestAborted);
        }
    }
}