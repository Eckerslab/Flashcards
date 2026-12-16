using System.Net;
using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;

namespace Flashcards.Web.Tests.ApiClients;

/// <summary>
///     Contains unit tests for <see cref="StudyApiClient" />. A stub handler plays the API, so the tests check which
///     requests the client sends and how it turns the responses into results.
/// </summary>
public class StudyApiClientTest
{
    /// <summary>
    ///     The media type the API uses for problem details.
    /// </summary>
    private const string ProblemJson = "application/problem+json";

    /// <summary>
    ///     A 404 body as the API sends it.
    /// </summary>
    private const string NotFoundJson =
        """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.5","title":"The resource was not found.","status":404}""";

    /// <summary>
    ///     A 409 body as the API sends it for a card that is not due.
    /// </summary>
    private const string ConflictJson =
        """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.10","title":"The card is not due.","status":409}""";

    /// <summary>
    ///     The identifier of the box used in the tests.
    /// </summary>
    private static readonly Guid BoxId = Guid.Parse("4f6c1f9e-3a0b-4c55-9d1e-2b7a8c9d0e1f");

    /// <summary>
    ///     The identifier of the card used in the tests.
    /// </summary>
    private static readonly Guid CardId = Guid.Parse("9b2d7c4a-1e3f-4a5b-8c6d-0e1f2a3b4c5d");

    /// <summary>
    ///     A card after a correct answer as the API returns it.
    /// </summary>
    private static readonly string CardJson =
        $$"""{"id":"{{CardId}}","boxId":"{{BoxId}}","question":"hola","answer":"hallo","level":1,"dueDate":"2026-12-17","lastAnsweredOn":"2026-12-16","lastAnswerWasCorrect":true}""";

    /// <summary>
    ///     Verifies that the due cards are requested from the due card collection of the box and read from the
    ///     response.
    /// </summary>
    [Fact]
    public async Task GetDueCardsAsync_WithDueCards_ReturnsCards()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.OK, $"[{CardJson}]");
        StudyApiClient client = new(handler.CreateClient());

        ApiResult<IReadOnlyList<CardDto>> result = await client.GetDueCardsAsync(BoxId, CancellationToken.None);

        Assert.True(result.IsSuccess);
        CardDto card = Assert.Single(result.Value!);
        Assert.Equal(CardId, card.Id);
        Assert.Equal("hola", card.Question);
        AssertRequest(handler, HttpMethod.Get, $"/api/boxes/{BoxId}/due-cards");
    }

    /// <summary>
    ///     Verifies that the due cards of an unknown or foreign box return <see cref="ApiError.NotFound" />.
    /// </summary>
    [Fact]
    public async Task GetDueCardsAsync_WithUnknownBox_ReturnsNotFound()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        StudyApiClient client = new(handler.CreateClient());

        ApiResult<IReadOnlyList<CardDto>> result = await client.GetDueCardsAsync(BoxId, CancellationToken.None);

        Assert.Equal(ApiError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that an answer is posted to the answers of the card with <c>isCorrect</c> in the body and that the
    ///     updated card is read from the response.
    /// </summary>
    [Fact]
    public async Task AnswerAsync_WithDueCard_PostsAnswerAndReturnsCard()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.OK, CardJson);
        StudyApiClient client = new(handler.CreateClient());

        ApiResult<CardDto> result = await client.AnswerAsync(CardId, true, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(1, result.Value.Level);
        Assert.Equal(new DateOnly(2026, 12, 17), result.Value.DueDate);
        AssertRequest(handler, HttpMethod.Post, $"/api/cards/{CardId}/answers");
        Assert.Equal("""{"isCorrect":true}""", handler.LastRequestBody);
    }

    /// <summary>
    ///     Verifies that an answer to an unknown or foreign card returns <see cref="ApiError.NotFound" />.
    /// </summary>
    [Fact]
    public async Task AnswerAsync_WithUnknownCard_ReturnsNotFound()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        StudyApiClient client = new(handler.CreateClient());

        ApiResult<CardDto> result = await client.AnswerAsync(CardId, false, CancellationToken.None);

        Assert.Equal(ApiError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that an answer to a card that is not due returns <see cref="ApiError.Conflict" /> instead of
    ///     throwing.
    /// </summary>
    [Fact]
    public async Task AnswerAsync_WithCardNotDue_ReturnsConflict()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.Conflict, ConflictJson, ProblemJson);
        StudyApiClient client = new(handler.CreateClient());

        ApiResult<CardDto> result = await client.AnswerAsync(CardId, true, CancellationToken.None);

        Assert.Equal(ApiError.Conflict, result.Error);
        Assert.Null(result.Value);
    }

    /// <summary>
    ///     Verifies that an unexpected error of the API is not hidden as a result but thrown.
    /// </summary>
    [Fact]
    public async Task AnswerAsync_WithServerError_ThrowsHttpRequestException()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.InternalServerError);
        StudyApiClient client = new(handler.CreateClient());

        await Assert.ThrowsAsync<HttpRequestException>(() =>
            client.AnswerAsync(CardId, true, CancellationToken.None));
    }

    /// <summary>
    ///     Asserts that the handler received a request with the given method and path.
    /// </summary>
    /// <param name="handler">The handler that played the API.</param>
    /// <param name="method">The expected HTTP method.</param>
    /// <param name="path">The expected absolute path.</param>
    private static void AssertRequest(StubHttpMessageHandler handler, HttpMethod method, string path)
    {
        Assert.NotNull(handler.LastRequest);
        Assert.Equal(method, handler.LastRequest.Method);
        Assert.Equal(path, handler.LastRequest.RequestUri?.AbsolutePath);
    }
}
