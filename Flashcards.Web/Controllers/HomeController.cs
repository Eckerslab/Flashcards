using System.Diagnostics;
using Flashcards.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Web.Controllers;

/// <summary>
///     Provides the start page, the error page and the status code page of the web application.
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    ///     Shows the start page.
    /// </summary>
    /// <returns>The start page view.</returns>
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>
    ///     Shows a neutral error page after an unhandled exception outside of Development.
    ///     The response is never cached, so a later successful request does not show a stale error.
    ///     POST is accepted as well, because the exception handler re-executes this action with the HTTP method of the
    ///     failed request.
    /// </summary>
    /// <returns>The error page view with the identifier of the failed request.</returns>
    [HttpGet]
    [HttpPost]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ErrorViewModel errorViewModel = new()
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        };
        return View(errorViewModel);
    }

    /// <summary>
    ///     Shows a page for an error status code without content, for example 404 for an unknown URL or a box that
    ///     does not exist. The status code pages middleware re-executes this action with the HTTP method of the failed
    ///     request, so POST is accepted as well. The antiforgery check is skipped, because a request rejected for a
    ///     missing token would otherwise fail again here and show no page.
    /// </summary>
    /// <param name="statusCode">The status code of the failed request.</param>
    /// <returns>The status page view.</returns>
    [HttpGet("Home/Status/{statusCode:int}")]
    [HttpPost("Home/Status/{statusCode:int}")]
    [IgnoreAntiforgeryToken]
    public IActionResult Status(int statusCode)
    {
        StatusViewModel statusViewModel = new()
        {
            StatusCode = statusCode
        };
        return View(statusViewModel);
    }
}
