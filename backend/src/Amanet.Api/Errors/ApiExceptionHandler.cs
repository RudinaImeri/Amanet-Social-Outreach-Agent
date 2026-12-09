using Amanet.Application.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Amanet.Api.Errors;

public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title, detail) = exception switch
        {
            EntityNotFoundException => (StatusCodes.Status404NotFound, "Resource not found", exception.Message),
            CapabilityNotConfiguredException => (StatusCodes.Status503ServiceUnavailable, "Capability unavailable", exception.Message),
            ExternalProviderException => (StatusCodes.Status502BadGateway, "External provider error", exception.Message),
            ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request", exception.Message),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Invalid state transition", exception.Message),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, "Invalid request", "The request could not be parsed."),
            _ => (StatusCodes.Status500InternalServerError, "Unexpected server error", "The request could not be completed.")
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled API exception for {Path}", httpContext.Request.Path);
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
