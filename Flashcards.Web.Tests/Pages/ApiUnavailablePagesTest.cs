using System.Net;

namespace Flashcards.Web.Tests.Pages;

/// <summary>
///     Contains integration tests that request a page through the whole pipeline while the API cannot be reached. The
///     class has its own <see cref="BoxPagesFactory" />, so the failing fake does not affect other page tests.
/// </summary>
public class ApiUnavailablePagesTest(BoxPagesFactory factory) : IClassFixture<BoxPagesFactory>
{
    /// <summary>
    ///     The heading of the page shown when the API is not available.
    /// </summary>
    private const string UnavailableHeading = "Server nicht erreichbar";

    /// <summary>
    ///     Verifies that the box list shows the unavailable page with status 503 when the API refuses the connection.
    /// </summary>
    [Fact]
    public async Task GetIndex_WithUnreachableApi_ShowsUnavailablePage()
    {
        factory.BoxApiClient.GetAllException = new HttpRequestException("Connection refused.");
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/Boxes");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Contains(UnavailableHeading, await response.Content.ReadAsStringAsync());
    }
}
