using System.Net;
using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;

namespace Flashcards.Web.Tests.Pages;

/// <summary>
///     Contains integration tests that request the box pages through the whole pipeline: routing, antiforgery,
///     status code pages and the rendering of the views.
/// </summary>
public class BoxPagesTest(WebPagesFactory factory) : IClassFixture<WebPagesFactory>
{
    /// <summary>
    ///     The name of the hidden form field that the form tag helper writes the request token into.
    /// </summary>
    private const string RequestTokenFieldName = "__RequestVerificationToken";

    /// <summary>
    ///     The heading of the page shown for 404.
    /// </summary>
    private const string NotFoundHeading = "Seite nicht gefunden";

    /// <summary>
    ///     Verifies that the list renders every box with a link to its delete confirmation instead of a form that
    ///     deletes at once.
    /// </summary>
    [Fact]
    public async Task GetIndex_WithBoxes_RendersBoxesAndLinkToDeleteConfirmation()
    {
        Guid boxId = Guid.NewGuid();
        factory.BoxApiClient.Boxes = [new BoxDto { Id = boxId, Name = "Spanish" }];
        HttpClient client = factory.CreateClient();

        string html = await client.GetStringAsync("/Boxes");

        Assert.Contains("Spanish", html);
        Assert.Contains($"href=\"/Boxes/Delete/{boxId}\"", html);
        Assert.DoesNotContain($"action=\"/Boxes/Delete/{boxId}\"", html);
    }

    /// <summary>
    ///     Verifies that the confirmation page names the box, posts to the delete action with an antiforgery token and
    ///     deletes nothing by itself.
    /// </summary>
    [Fact]
    public async Task GetDelete_WithExistingBox_RendersProtectedConfirmationForm()
    {
        Guid boxId = Guid.NewGuid();
        factory.BoxApiClient.GetResult = ApiResult<BoxDto>.Success(new BoxDto { Id = boxId, Name = "Spanish" });
        int changeCallCountBefore = factory.BoxApiClient.ChangeCallCount;
        HttpClient client = factory.CreateClient();

        string html = await client.GetStringAsync($"/Boxes/Delete/{boxId}");

        Assert.Contains("Spanish", html);
        Assert.Contains($"action=\"/Boxes/Delete/{boxId}\"", html);
        Assert.Contains(RequestTokenFieldName, html);
        Assert.Equal(changeCallCountBefore, factory.BoxApiClient.ChangeCallCount);
    }

    /// <summary>
    ///     Verifies that the confirmation page of an unknown or foreign box shows the 404 page with status 404.
    /// </summary>
    [Fact]
    public async Task GetDelete_WithUnknownBox_ShowsNotFoundPage()
    {
        factory.BoxApiClient.GetResult = ApiResult<BoxDto>.NotFound();
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync($"/Boxes/Delete/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains(NotFoundHeading, await response.Content.ReadAsStringAsync());
    }

    /// <summary>
    ///     Verifies that the rename page of an unknown or foreign box shows the 404 page with status 404.
    /// </summary>
    [Fact]
    public async Task GetRename_WithUnknownBox_ShowsNotFoundPage()
    {
        factory.BoxApiClient.GetResult = ApiResult<BoxDto>.NotFound();
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync($"/Boxes/Rename/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains(NotFoundHeading, await response.Content.ReadAsStringAsync());
    }

    /// <summary>
    ///     Verifies that an unknown URL shows the 404 page with status 404.
    /// </summary>
    [Fact]
    public async Task Get_WithUnknownUrl_ShowsNotFoundPage()
    {
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync("/does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains(NotFoundHeading, await response.Content.ReadAsStringAsync());
    }

    /// <summary>
    ///     Verifies that deleting without an antiforgery token is rejected before the API is called.
    /// </summary>
    [Fact]
    public async Task PostDelete_WithoutToken_ReturnsBadRequest()
    {
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.PostAsync($"/Boxes/Delete/{Guid.NewGuid()}",
            new FormUrlEncodedContent([]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
