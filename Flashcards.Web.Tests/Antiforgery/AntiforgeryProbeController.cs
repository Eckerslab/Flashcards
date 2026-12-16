using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Web.Tests.Antiforgery;

/// <summary>
///     Provides a GET and a POST endpoint that only exist in the tests. The web application has no form yet, so this
///     controller stands in for the later form actions to show that the global antiforgery filter protects them.
/// </summary>
[Route(Route)]
public class AntiforgeryProbeController(IAntiforgery antiforgery) : Controller
{
    /// <summary>
    ///     The route of both probe endpoints.
    /// </summary>
    public const string Route = "antiforgery-probe";

    /// <summary>
    ///     Issues an antiforgery token pair: the cookie token is set in the response, the request token is returned in
    ///     the body, just like the form tag helper would write it into the hidden form field.
    /// </summary>
    /// <returns>The request token as plain text.</returns>
    [HttpGet]
    public IActionResult Get()
    {
        AntiforgeryTokenSet tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return Content(tokens.RequestToken ?? string.Empty);
    }

    /// <summary>
    ///     Accepts a form post. The action itself does not validate anything, so a rejected request proves that the
    ///     global filter did it.
    /// </summary>
    /// <returns>An empty 200 response.</returns>
    [HttpPost]
    public IActionResult Post()
    {
        return Ok();
    }
}
