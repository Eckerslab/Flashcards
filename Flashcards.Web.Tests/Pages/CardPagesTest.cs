using System.Net;
using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;

namespace Flashcards.Web.Tests.Pages;

/// <summary>
///     Contains integration tests that request the card pages through the whole pipeline: attribute routing,
///     antiforgery, status code pages and the rendering of the views.
/// </summary>
public class CardPagesTest(WebPagesFactory factory) : IClassFixture<WebPagesFactory>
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
    ///     A question that would open a dialog in the browser if it were rendered as HTML.
    /// </summary>
    private const string ScriptQuestion = "<script>alert(1)</script>";

    /// <summary>
    ///     Verifies that card texts are rendered as encoded text, so a script in a question never runs (XSS).
    /// </summary>
    [Fact]
    public async Task GetIndex_WithScriptInQuestion_RendersEncodedText()
    {
        Guid boxId = ArrangeBoxWithCard(ScriptQuestion);
        HttpClient client = factory.CreateClient();

        string html = await client.GetStringAsync($"/Boxes/{boxId}/Cards");

        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", html);
        Assert.DoesNotContain(ScriptQuestion, html);
    }

    /// <summary>
    ///     Verifies that the list renders the box name, the card and a link to its delete confirmation instead of a
    ///     form that deletes at once.
    /// </summary>
    [Fact]
    public async Task GetIndex_WithCard_RendersCardAndLinkToDeleteConfirmation()
    {
        Guid boxId = ArrangeBoxWithCard("hola");
        Guid cardId = factory.CardApiClient.GetByBoxResult.Value![0].Id;
        HttpClient client = factory.CreateClient();

        string html = await client.GetStringAsync($"/Boxes/{boxId}/Cards");

        Assert.Contains("Spanish", html);
        Assert.Contains("hola", html);
        Assert.Contains($"href=\"/Cards/Edit/{cardId}\"", html);
        Assert.Contains($"href=\"/Cards/Delete/{cardId}\"", html);
        Assert.DoesNotContain($"action=\"/Cards/Delete/{cardId}\"", html);
        Assert.Contains($"href=\"/Boxes/{boxId}/Cards/Create\"", html);
    }

    /// <summary>
    ///     Verifies that the card list of an unknown or foreign box shows the 404 page with status 404.
    /// </summary>
    [Fact]
    public async Task GetIndex_WithUnknownBox_ShowsNotFoundPage()
    {
        factory.BoxApiClient.GetResult = ApiResult<BoxDto>.NotFound();
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync($"/Boxes/{Guid.NewGuid()}/Cards");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains(NotFoundHeading, await response.Content.ReadAsStringAsync());
    }

    /// <summary>
    ///     Verifies that the edit page of an unknown or foreign card shows the 404 page with status 404.
    /// </summary>
    [Fact]
    public async Task GetEdit_WithUnknownCard_ShowsNotFoundPage()
    {
        factory.CardApiClient.GetResult = ApiResult<CardDto>.NotFound();
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync($"/Cards/Edit/{Guid.NewGuid()}");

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

        HttpResponseMessage response = await client.PostAsync($"/Cards/Delete/{Guid.NewGuid()}",
            new FormUrlEncodedContent([]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    ///     Verifies that the confirmation page shows the card encoded, posts to the delete action with an antiforgery
    ///     token and the box to return to, and deletes nothing by itself, for example when a link preview or a crawler
    ///     opens it.
    /// </summary>
    [Fact]
    public async Task GetDelete_WithExistingCard_RendersProtectedConfirmationForm()
    {
        Guid boxId = Guid.NewGuid();
        Guid cardId = Guid.NewGuid();
        factory.CardApiClient.GetResult = ApiResult<CardDto>.Success(new CardDto
        {
            Id = cardId,
            BoxId = boxId,
            Question = ScriptQuestion,
            Answer = "hallo",
            DueDate = new DateOnly(2026, 12, 16)
        });
        int changeCallCountBefore = factory.CardApiClient.ChangeCallCount;
        HttpClient client = factory.CreateClient();

        string html = await client.GetStringAsync($"/Cards/Delete/{cardId}");

        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", html);
        Assert.DoesNotContain(ScriptQuestion, html);
        Assert.Contains($"action=\"/Cards/Delete/{cardId}\"", html);
        Assert.Contains($"name=\"boxId\" value=\"{boxId}\"", html);
        Assert.Contains(RequestTokenFieldName, html);
        Assert.Equal(changeCallCountBefore, factory.CardApiClient.ChangeCallCount);
    }

    /// <summary>
    ///     Verifies that the confirmation page of an unknown or foreign card shows the 404 page with status 404.
    /// </summary>
    [Fact]
    public async Task GetDelete_WithUnknownCard_ShowsNotFoundPage()
    {
        factory.CardApiClient.GetResult = ApiResult<CardDto>.NotFound();
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync($"/Cards/Delete/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains(NotFoundHeading, await response.Content.ReadAsStringAsync());
    }

    /// <summary>
    ///     Verifies that the box list links every box to its card list.
    /// </summary>
    [Fact]
    public async Task GetBoxIndex_WithBox_LinksToCardList()
    {
        Guid boxId = Guid.NewGuid();
        factory.BoxApiClient.Boxes = [new BoxDto { Id = boxId, Name = "Spanish" }];
        HttpClient client = factory.CreateClient();

        string html = await client.GetStringAsync("/Boxes");

        Assert.Contains($"href=\"/Boxes/{boxId}/Cards\"", html);
    }

    /// <summary>
    ///     Lets the fake clients return a box named "Spanish" with a single card.
    /// </summary>
    /// <param name="question">The question of the card.</param>
    /// <returns>The unique identifier of the box.</returns>
    private Guid ArrangeBoxWithCard(string question)
    {
        Guid boxId = Guid.NewGuid();
        factory.BoxApiClient.GetResult = ApiResult<BoxDto>.Success(new BoxDto { Id = boxId, Name = "Spanish" });
        factory.CardApiClient.GetByBoxResult = ApiResult<IReadOnlyList<CardDto>>.Success(
        [
            new CardDto
            {
                Id = Guid.NewGuid(),
                BoxId = boxId,
                Question = question,
                Answer = "hallo",
                DueDate = new DateOnly(2026, 12, 16)
            }
        ]);
        return boxId;
    }
}
