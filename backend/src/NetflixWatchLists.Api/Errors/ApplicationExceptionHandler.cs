using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using NetflixWatchLists.Application.Exceptions;

namespace NetflixWatchLists.Api.Errors;

public sealed class ApplicationExceptionHandler(
    ILogger<ApplicationExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, title, detail) = exception switch
        {
            ApplicationValidationException => (
                StatusCodes.Status400BadRequest,
                "Invalid request.",
                exception.Message),
            NotFoundException => (
                StatusCodes.Status404NotFound,
                "Resource not found.",
                exception.Message),
            ConflictException => (
                StatusCodes.Status409Conflict,
                "Request conflict.",
                exception.Message),
            UnauthorizedAccessException => (
                StatusCodes.Status401Unauthorized,
                "Unauthorized.",
                exception.Message),
            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.",
                (string?)null)
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception while processing {Path}.", httpContext.Request.Path);
        }
        else
        {
            logger.LogWarning(
                "Request to {Path} failed with status code {StatusCode}: {Detail}",
                httpContext.Request.Path,
                statusCode,
                detail);
        }

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/problem+json";
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
