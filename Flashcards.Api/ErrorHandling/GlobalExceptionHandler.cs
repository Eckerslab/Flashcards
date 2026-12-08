using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Api.ErrorHandling;

/// <summary>
///     Handles every exception that no other part of the API catches. It logs the exception and answers with a short
///     500 <see cref="ProblemDetails" /> that contains neither the message nor the stack trace of the exception.
///     The <c>traceId</c> of the response links it to the log entry.
/// </summary>
/// <param name="problemDetailsService">The service that writes problem details to the response.</param>
/// <param name="logger">The logger that records the unhandled exception.</param>
public sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    /// <summary>
    ///     Logs the exception and writes a 500 problem details response. Since .NET 10 the exception handler
    ///     middleware no longer logs an exception that a handler has handled, so this handler logs it itself.
    /// </summary>
    /// <param name="httpContext">The context of the request that failed.</param>
    /// <param name="exception">The exception that was not handled.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns><c>true</c> if the response was written; otherwise, <c>false</c>.</returns>
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception while processing {Method} {Path}.",
            httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        ProblemDetails problemDetails = new()
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "An unexpected error occurred."
        };

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception
        });
    }
}
