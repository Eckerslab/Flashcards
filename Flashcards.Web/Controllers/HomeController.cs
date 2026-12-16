using System.Diagnostics;
using Flashcards.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Web.Controllers;

/// <summary>
///     Provides the start page and the error page of the web application.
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
}
