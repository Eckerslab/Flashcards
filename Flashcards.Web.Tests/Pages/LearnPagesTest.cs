using System.Net;
using System.Text.RegularExpressions;
using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;

namespace Flashcards.Web.Tests.Pages;

/// <summary>
///     Contains integration tests that request the study page through the whole pipeline: attribute routing,
///     antiforgery, model binding, status code pages and the rendering of the view.
/// </summary>
public class LearnPagesTest(WebPagesFactory factory) : IClassFixture<WebPagesFactory>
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
    ///     Verifies that the page shows the question, hides the answer in a native disclosure element and offers both
    ///     answer buttons in a form protected by an antiforgery token.
    /// </summary>
    [Fact]
    public async Task GetIndex_WithDueCard_RendersQuestionHiddenAnswerAndProtectedForm()
    {
        (Guid boxId, Guid cardId) = ArrangeBoxWithDueCard("hola");
        HttpClient client = factory.CreateClient();

        string html = await client.GetStringAsync($"/Learn/{boxId}");

        Assert.Contains("Spanish", html);
        Assert.Contains("hola", html);
        Assert.Matches(new Regex("<details[^>]*>\\s*<summary[^>]*>Antwort anzeigen</summary>[\\s\\S]*hallo[\\s\\S]*</details>"),
            html);
        Assert.Contains($"action=\"/Learn/{boxId}/Answer\"", html);
        Assert.Contains($"name=\"CardId\" value=\"{cardId}\"", html);
        Assert.Contains("name=\"IsCorrect\" value=\"true\"", html);
        Assert.Contains("name=\"IsCorrect\" value=\"false\"", html);
        Assert.Contains(RequestTokenFieldName, html);
    }

    /// <summary>
    ///     Verifies that the completion view is shown if no card is due.
    /// </summary>
    [Fact]
    public async Task GetIndex_WithoutDueCards_RendersCompletionView()
    {
        (Guid boxId, Guid _) = ArrangeBoxWithDueCard("hola");
        factory.StudyApiClient.DueCardsResult = ApiResult<IReadOnlyList<CardDto>>.Success([]);
        HttpClient client = factory.CreateClient();

        string html = await client.GetStringAsync($"/Learn/{boxId}");

        Assert.Contains("Für heute fertig", html);
        Assert.DoesNotContain("<details", html);
    }

    /// <summary>
    ///     Verifies that card texts are rendered as encoded text, so a script in a question never runs (XSS).
    /// </summary>
    [Fact]
    public async Task GetIndex_WithScriptInQuestion_RendersEncodedText()
    {
        (Guid boxId, Guid _) = ArrangeBoxWithDueCard(ScriptQuestion);
        HttpClient client = factory.CreateClient();

        string html = await client.GetStringAsync($"/Learn/{boxId}");

        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", html);
        Assert.DoesNotContain(ScriptQuestion, html);
    }

    /// <summary>
    ///     Verifies that the study page of an unknown or foreign box shows the 404 page with status 404.
    /// </summary>
    [Fact]
    public async Task GetIndex_WithUnknownBox_ShowsNotFoundPage()
    {
        factory.BoxApiClient.GetResult = ApiResult<BoxDto>.NotFound();
        HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.GetAsync($"/Learn/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains(NotFoundHeading, await response.Content.ReadAsStringAsync());
    }

    /// <summary>
    ///     Verifies that an answer without an antiforgery token is rejected before the API is called.
    /// </summary>
    [Fact]
    public async Task PostAnswer_WithoutToken_ReturnsBadRequest()
    {
        HttpClient client = factory.CreateClient();
        int answerCallsBefore = factory.StudyApiClient.AnswerCallCount;

        HttpResponseMessage response = await client.PostAsync($"/Learn/{Guid.NewGuid()}/Answer",
            new FormUrlEncodedContent([
                new KeyValuePair<string, string>("CardId", Guid.NewGuid().ToString()),
                new KeyValuePair<string, string>("IsCorrect", "true")
            ]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(answerCallsBefore, factory.StudyApiClient.AnswerCallCount);
    }

    /// <summary>
    ///     Verifies that an answer with a valid token but without <c>IsCorrect</c> is rejected with 400 instead of
    ///     being recorded as a wrong answer.
    /// </summary>
    [Fact]
    public async Task PostAnswer_WithTokenButWithoutIsCorrect_ReturnsBadRequest()
    {
        (Guid boxId, Guid cardId) = ArrangeBoxWithDueCard("hola");
        HttpClient client = factory.CreateClient();
        string requestToken = await ReadRequestTokenAsync(client, boxId);
        int answerCallsBefore = factory.StudyApiClient.AnswerCallCount;

        HttpResponseMessage response = await client.PostAsync($"/Learn/{boxId}/Answer",
            new FormUrlEncodedContent([
                new KeyValuePair<string, string>(RequestTokenFieldName, requestToken),
                new KeyValuePair<string, string>("CardId", cardId.ToString())
            ]));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(answerCallsBefore, factory.StudyApiClient.AnswerCallCount);
    }

    /// <summary>
    ///     Verifies that the box list and the card list link to the study page of the box.
    /// </summary>
    [Fact]
    public async Task GetBoxAndCardLists_WithBox_LinkToStudyPage()
    {
        (Guid boxId, Guid _) = ArrangeBoxWithDueCard("hola");
        factory.BoxApiClient.Boxes = [new BoxDto { Id = boxId, Name = "Spanish" }];
        factory.CardApiClient.GetByBoxResult = ApiResult<IReadOnlyList<CardDto>>.Success([]);
        HttpClient client = factory.CreateClient();

        string boxesHtml = await client.GetStringAsync("/Boxes");
        string cardsHtml = await client.GetStringAsync($"/Boxes/{boxId}/Cards");

        Assert.Contains($"href=\"/Learn/{boxId}\"", boxesHtml);
        Assert.Contains($"href=\"/Learn/{boxId}\"", cardsHtml);
    }

    /// <summary>
    ///     Lets the fake clients return a box named "Spanish" with a single due card.
    /// </summary>
    /// <param name="question">The question of the card.</param>
    /// <returns>The unique identifiers of the box and the card.</returns>
    private (Guid BoxId, Guid CardId) ArrangeBoxWithDueCard(string question)
    {
        Guid boxId = Guid.NewGuid();
        Guid cardId = Guid.NewGuid();
        factory.BoxApiClient.GetResult = ApiResult<BoxDto>.Success(new BoxDto { Id = boxId, Name = "Spanish" });
        factory.StudyApiClient.DueCardsResult = ApiResult<IReadOnlyList<CardDto>>.Success(
        [
            new CardDto
            {
                Id = cardId,
                BoxId = boxId,
                Question = question,
                Answer = "hallo",
                DueDate = new DateOnly(2026, 12, 16)
            }
        ]);
        return (boxId, cardId);
    }

    /// <summary>
    ///     Loads the study page and reads the request token from its answer form. The client keeps the matching
    ///     antiforgery cookie.
    /// </summary>
    /// <param name="client">The client that keeps the cookies.</param>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <returns>The request token of the form.</returns>
    private static async Task<string> ReadRequestTokenAsync(HttpClient client, Guid boxId)
    {
        string html = await client.GetStringAsync($"/Learn/{boxId}");
        Match match = Regex.Match(html, $"name=\"{RequestTokenFieldName}\" type=\"hidden\" value=\"([^\"]+)\"");
        Assert.True(match.Success, "The study page contains no request token.");
        return match.Groups[1].Value;
    }
}
