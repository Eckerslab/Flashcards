using System.Net;
using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;

namespace Flashcards.Web.Tests.ApiClients;

/// <summary>
///     Contains unit tests for <see cref="CardApiClient" />. A stub handler plays the API, so the tests check which
///     requests the client sends and how it turns the responses into results.
/// </summary>
public class CardApiClientTest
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
    ///     A 400 body with a field error as the API sends it for an empty question.
    /// </summary>
    private const string ValidationJson =
        """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Question":["The Question field is required."]}}""";

    /// <summary>
    ///     The identifier of the box used in the tests.
    /// </summary>
    private static readonly Guid BoxId = Guid.Parse("4f6c1f9e-3a0b-4c55-9d1e-2b7a8c9d0e1f");

    /// <summary>
    ///     The identifier of the card used in the tests.
    /// </summary>
    private static readonly Guid CardId = Guid.Parse("9b2d7c4a-1e3f-4a5b-8c6d-0e1f2a3b4c5d");

    /// <summary>
    ///     A single card as the API returns it.
    /// </summary>
    private static readonly string CardJson =
        $$"""{"id":"{{CardId}}","boxId":"{{BoxId}}","question":"hola","answer":"hallo","level":0,"dueDate":"2026-12-16","lastAnsweredOn":null,"lastAnswerWasCorrect":null}""";

    /// <summary>
    ///     A valid request to create or edit a card.
    /// </summary>
    private static readonly CardRequestDto Request = new() { Question = "hola", Answer = "hallo" };

    /// <summary>
    ///     Verifies that the cards of a box are requested from the card collection of the box and read from the
    ///     response.
    /// </summary>
    [Fact]
    public async Task GetByBoxAsync_WithCards_ReturnsCards()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.OK, $"[{CardJson}]");
        CardApiClient client = new(handler.CreateClient());

        ApiResult<IReadOnlyList<CardDto>> result = await client.GetByBoxAsync(BoxId, CancellationToken.None);

        Assert.True(result.IsSuccess);
        CardDto card = Assert.Single(result.Value!);
        Assert.Equal(CardId, card.Id);
        Assert.Equal(BoxId, card.BoxId);
        Assert.Equal("hola", card.Question);
        Assert.Equal(new DateOnly(2026, 12, 16), card.DueDate);
        AssertRequest(handler, HttpMethod.Get, $"/api/boxes/{BoxId}/cards");
    }

    /// <summary>
    ///     Verifies that the cards of an unknown or foreign box return <see cref="ApiError.NotFound" />.
    /// </summary>
    [Fact]
    public async Task GetByBoxAsync_WithUnknownBox_ReturnsNotFound()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        CardApiClient client = new(handler.CreateClient());

        ApiResult<IReadOnlyList<CardDto>> result = await client.GetByBoxAsync(BoxId, CancellationToken.None);

        Assert.Equal(ApiError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that an existing card is returned as a successful result.
    /// </summary>
    [Fact]
    public async Task GetAsync_WithExistingCard_ReturnsCard()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.OK, CardJson);
        CardApiClient client = new(handler.CreateClient());

        ApiResult<CardDto> result = await client.GetAsync(CardId, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("hallo", result.Value?.Answer);
        AssertRequest(handler, HttpMethod.Get, $"/api/cards/{CardId}");
    }

    /// <summary>
    ///     Verifies that an unknown or foreign card returns <see cref="ApiError.NotFound" />.
    /// </summary>
    [Fact]
    public async Task GetAsync_WithUnknownCard_ReturnsNotFound()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        CardApiClient client = new(handler.CreateClient());

        ApiResult<CardDto> result = await client.GetAsync(CardId, CancellationToken.None);

        Assert.Equal(ApiError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that a new card is posted as JSON to the card collection of the box and the created card is
    ///     returned.
    /// </summary>
    [Fact]
    public async Task CreateAsync_WithValidCard_PostsJsonAndReturnsCreatedCard()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.Created, CardJson);
        CardApiClient client = new(handler.CreateClient());

        ApiResult<CardDto> result = await client.CreateAsync(BoxId, Request, CancellationToken.None);

        Assert.Equal(CardId, result.Value?.Id);
        AssertRequest(handler, HttpMethod.Post, $"/api/boxes/{BoxId}/cards");
        Assert.Equal("""{"question":"hola","answer":"hallo"}""", handler.LastRequestBody);
    }

    /// <summary>
    ///     Verifies that a 400 of the API becomes <see cref="ApiError.Validation" /> with the field errors.
    /// </summary>
    [Fact]
    public async Task CreateAsync_WithInvalidQuestion_ReturnsValidationErrors()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.BadRequest, ValidationJson, ProblemJson);
        CardApiClient client = new(handler.CreateClient());

        ApiResult<CardDto> result = await client.CreateAsync(BoxId,
            new CardRequestDto { Question = "", Answer = "hallo" }, CancellationToken.None);

        Assert.Equal(ApiError.Validation, result.Error);
        Assert.Equal(["The Question field is required."], result.ValidationErrors["Question"]);
    }

    /// <summary>
    ///     Verifies that creating a card in an unknown or foreign box returns <see cref="ApiError.NotFound" />.
    /// </summary>
    [Fact]
    public async Task CreateAsync_WithUnknownBox_ReturnsNotFound()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        CardApiClient client = new(handler.CreateClient());

        ApiResult<CardDto> result = await client.CreateAsync(BoxId, Request, CancellationToken.None);

        Assert.Equal(ApiError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that a successful edit sends a PUT to the card and returns success.
    /// </summary>
    [Fact]
    public async Task EditAsync_WithExistingCard_ReturnsSuccess()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NoContent);
        CardApiClient client = new(handler.CreateClient());

        ApiResult result = await client.EditAsync(CardId, Request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        AssertRequest(handler, HttpMethod.Put, $"/api/cards/{CardId}");
        Assert.Equal("""{"question":"hola","answer":"hallo"}""", handler.LastRequestBody);
    }

    /// <summary>
    ///     Verifies that editing an unknown or foreign card returns <see cref="ApiError.NotFound" />.
    /// </summary>
    [Fact]
    public async Task EditAsync_WithUnknownCard_ReturnsNotFound()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        CardApiClient client = new(handler.CreateClient());

        ApiResult result = await client.EditAsync(CardId, Request, CancellationToken.None);

        Assert.Equal(ApiError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that a successful delete sends a DELETE to the card and returns success.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_WithExistingCard_ReturnsSuccess()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NoContent);
        CardApiClient client = new(handler.CreateClient());

        ApiResult result = await client.DeleteAsync(CardId, CancellationToken.None);

        Assert.True(result.IsSuccess);
        AssertRequest(handler, HttpMethod.Delete, $"/api/cards/{CardId}");
    }

    /// <summary>
    ///     Verifies that deleting an unknown or foreign card returns <see cref="ApiError.NotFound" />.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_WithUnknownCard_ReturnsNotFound()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        CardApiClient client = new(handler.CreateClient());

        ApiResult result = await client.DeleteAsync(CardId, CancellationToken.None);

        Assert.Equal(ApiError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that a 409 for a call without value returns <see cref="ApiError.Conflict" /> instead of throwing,
    ///     so the response reader treats 409 the same way for every client.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_WithConflict_ReturnsConflict()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.Conflict);
        CardApiClient client = new(handler.CreateClient());

        ApiResult result = await client.DeleteAsync(CardId, CancellationToken.None);

        Assert.Equal(ApiError.Conflict, result.Error);
    }

    /// <summary>
    ///     Checks the method and the path of the last request the stub received.
    /// </summary>
    /// <param name="handler">The stub that played the API.</param>
    /// <param name="method">The expected HTTP method.</param>
    /// <param name="path">The expected absolute path of the request.</param>
    private static void AssertRequest(StubHttpMessageHandler handler, HttpMethod method, string path)
    {
        Assert.NotNull(handler.LastRequest);
        Assert.Equal(method, handler.LastRequest.Method);
        Assert.Equal(path, handler.LastRequest.RequestUri?.AbsolutePath);
    }
}
