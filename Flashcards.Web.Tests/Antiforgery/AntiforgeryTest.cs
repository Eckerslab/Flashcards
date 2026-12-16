using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Flashcards.Web.Tests.Antiforgery;

/// <summary>
///     Contains integration tests that verify that the web application rejects every unsafe request without a valid
///     antiforgery token pair, without the action having to ask for it.
/// </summary>
public class AntiforgeryTest(AntiforgeryProbeFactory factory) : IClassFixture<AntiforgeryProbeFactory>
{
    /// <summary>
    ///     The name of the hidden form field that the form tag helper writes the request token into.
    /// </summary>
    private const string RequestTokenFieldName = "__RequestVerificationToken";

    /// <summary>
    ///     Verifies that a POST without cookie and without form field is rejected.
    /// </summary>
    [Fact]
    public async Task Post_WithoutToken_ReturnsBadRequest()
    {
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.PostAsync(AntiforgeryProbeController.Route,
            new FormUrlEncodedContent([]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    ///     Verifies that a POST with the cookie and the matching request token, as a form of the application sends
    ///     it, is accepted.
    /// </summary>
    [Fact]
    public async Task Post_WithValidTokenPair_ReturnsOk()
    {
        HttpClient client = factory.CreateClient();
        string requestToken = await client.GetStringAsync(AntiforgeryProbeController.Route);

        HttpResponseMessage response = await client.PostAsync(AntiforgeryProbeController.Route,
            CreateForm(requestToken));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    ///     Verifies that a POST with a valid request token but without the cookie is rejected. This is the situation
    ///     of a foreign site that copied a token but cannot make the browser send the matching cookie.
    /// </summary>
    [Fact]
    public async Task Post_WithRequestTokenButWithoutCookie_ReturnsBadRequest()
    {
        HttpClient client = factory.CreateClient(new WebApplicationFactoryClientOptions { HandleCookies = false });
        string requestToken = await client.GetStringAsync(AntiforgeryProbeController.Route);

        HttpResponseMessage response = await client.PostAsync(AntiforgeryProbeController.Route,
            CreateForm(requestToken));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    ///     Verifies that safe requests are not checked, so pages can still be opened without a token.
    /// </summary>
    [Fact]
    public async Task Get_WithoutToken_ReturnsOk()
    {
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync(AntiforgeryProbeController.Route);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    ///     Creates a form body that contains only the request token.
    /// </summary>
    /// <param name="requestToken">The request token issued by the application.</param>
    /// <returns>The form body.</returns>
    private static FormUrlEncodedContent CreateForm(string requestToken)
    {
        return new FormUrlEncodedContent([new KeyValuePair<string, string>(RequestTokenFieldName, requestToken)]);
    }
}
