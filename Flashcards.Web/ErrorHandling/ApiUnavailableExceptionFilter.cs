using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Flashcards.Web.ErrorHandling;

/// <summary>
///     Turns a failed call to the API into a page that says the server is not available, instead of an unhandled
///     exception. Handles every <see cref="HttpRequestException" /> (no connection or an unexpected status code) and a
///     <see cref="TaskCanceledException" /> caused by the timeout of the client. A cancellation by the browser is not
///     handled, because nobody is left to see a page.
/// </summary>
/// <param name="logger">The logger that records the failed call.</param>
public class ApiUnavailableExceptionFilter(ILogger<ApiUnavailableExceptionFilter> logger) : IExceptionFilter
{
    /// <summary>
    ///     The name of the view shown when the API is not available.
    /// </summary>
    public const string ViewName = "ApiUnavailable";

    /// <summary>
    ///     Replaces the exception with the <see cref="ViewName" /> view and status 503 if the API call failed.
    /// </summary>
    /// <param name="context">The context of the exception thrown by the action.</param>
    public void OnException(ExceptionContext context)
    {
        if (!IsApiFailure(context))
            return;

        logger.LogWarning(context.Exception, "The API call of {Path} failed.", context.HttpContext.Request.Path);

        context.Result = new ViewResult
        {
            ViewName = ViewName,
            StatusCode = StatusCodes.Status503ServiceUnavailable,
            ViewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), context.ModelState)
        };
        context.ExceptionHandled = true;
    }

    /// <summary>
    ///     Decides whether the exception comes from a failed API call and not from a request the browser cancelled.
    /// </summary>
    /// <param name="context">The context of the exception thrown by the action.</param>
    /// <returns><c>true</c> if the exception should be shown as an unavailable API, otherwise <c>false</c>.</returns>
    private static bool IsApiFailure(ExceptionContext context)
    {
        return context.Exception switch
        {
            HttpRequestException => true,
            TaskCanceledException => !context.HttpContext.RequestAborted.IsCancellationRequested,
            _ => false
        };
    }
}
