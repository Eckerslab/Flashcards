using Flashcards.Web.ErrorHandling;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging.Abstractions;

namespace Flashcards.Web.Tests.ErrorHandling;

/// <summary>
///     Contains unit tests for <see cref="ApiUnavailableExceptionFilter" />.
/// </summary>
public class ApiUnavailableExceptionFilterTest
{
    /// <summary>
    ///     The filter under test.
    /// </summary>
    private readonly ApiUnavailableExceptionFilter filter =
        new(NullLogger<ApiUnavailableExceptionFilter>.Instance);

    /// <summary>
    ///     Verifies that a failed HTTP request is replaced by the unavailable view with status 503.
    /// </summary>
    [Fact]
    public void OnException_WithHttpRequestException_ShowsUnavailableView()
    {
        ExceptionContext context = CreateContext(new HttpRequestException("Connection refused."));

        filter.OnException(context);

        ViewResult view = Assert.IsType<ViewResult>(context.Result);
        Assert.Equal(ApiUnavailableExceptionFilter.ViewName, view.ViewName);
        Assert.Equal(StatusCodes.Status503ServiceUnavailable, view.StatusCode);
        Assert.True(context.ExceptionHandled);
    }

    /// <summary>
    ///     Verifies that the timeout of the client is replaced by the unavailable view.
    /// </summary>
    [Fact]
    public void OnException_WithTimeout_ShowsUnavailableView()
    {
        ExceptionContext context = CreateContext(new TaskCanceledException("The request timed out."));

        filter.OnException(context);

        Assert.IsType<ViewResult>(context.Result);
        Assert.True(context.ExceptionHandled);
    }

    /// <summary>
    ///     Verifies that a request cancelled by the browser is not handled.
    /// </summary>
    [Fact]
    public void OnException_WithAbortedRequest_LeavesExceptionUnhandled()
    {
        using CancellationTokenSource aborted = new();
        aborted.Cancel();
        ExceptionContext context = CreateContext(new TaskCanceledException(), aborted.Token);

        filter.OnException(context);

        Assert.Null(context.Result);
        Assert.False(context.ExceptionHandled);
    }

    /// <summary>
    ///     Verifies that an exception that has nothing to do with the API is not handled.
    /// </summary>
    [Fact]
    public void OnException_WithOtherException_LeavesExceptionUnhandled()
    {
        ExceptionContext context = CreateContext(new InvalidOperationException());

        filter.OnException(context);

        Assert.Null(context.Result);
        Assert.False(context.ExceptionHandled);
    }

    /// <summary>
    ///     Creates the context of an exception thrown by an action.
    /// </summary>
    /// <param name="exception">The exception thrown by the action.</param>
    /// <param name="requestAborted">The token that tells whether the browser cancelled the request.</param>
    /// <returns>The exception context for the filter.</returns>
    private static ExceptionContext CreateContext(Exception exception, CancellationToken requestAborted = default)
    {
        DefaultHttpContext httpContext = new()
        {
            RequestAborted = requestAborted
        };
        ActionContext actionContext = new(httpContext, new RouteData(), new ActionDescriptor());
        return new ExceptionContext(actionContext, [])
        {
            Exception = exception
        };
    }
}
