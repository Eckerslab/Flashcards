using System.Net;
using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;

namespace Flashcards.Web.Tests.ApiClients;

/// <summary>
///     Contains unit tests for <see cref="BoxApiClient" />. A stub handler plays the API, so the tests check which
///     requests the client sends and how it turns the responses into results.
/// </summary>
public class BoxApiClientTest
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
    ///     A 400 body with a field error as the API sends it for an empty box name.
    /// </summary>
    private const string ValidationJson =
        """{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1","title":"One or more validation errors occurred.","status":400,"errors":{"Name":["The Name field is required."]}}""";

    /// <summary>
    ///     The identifier of the box used in the tests.
    /// </summary>
    private static readonly Guid BoxId = Guid.Parse("4f6c1f9e-3a0b-4c55-9d1e-2b7a8c9d0e1f");

    /// <summary>
    ///     A single box as the API returns it.
    /// </summary>
    private static readonly string BoxJson = $$"""{"id":"{{BoxId}}","name":"Spanish"}""";

    /// <summary>
    ///     Verifies that all boxes are requested from the box collection and read from the response.
    /// </summary>
    [Fact]
    public async Task GetAllAsync_WithBoxes_ReturnsBoxes()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.OK,
            $$"""[{{BoxJson}},{"id":"{{Guid.NewGuid()}}","name":"Latin"}]""");
        BoxApiClient client = new(handler.CreateClient());

        IReadOnlyList<BoxDto> boxes = await client.GetAllAsync(CancellationToken.None);

        Assert.Equal(["Spanish", "Latin"], boxes.Select(box => box.Name));
        AssertRequest(handler, HttpMethod.Get, "/api/boxes");
    }

    /// <summary>
    ///     Verifies that an existing box is returned as a successful result.
    /// </summary>
    [Fact]
    public async Task GetAsync_WithExistingBox_ReturnsBox()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.OK, BoxJson);
        BoxApiClient client = new(handler.CreateClient());

        ApiResult<BoxDto> result = await client.GetAsync(BoxId, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(BoxId, result.Value.Id);
        Assert.Equal("Spanish", result.Value.Name);
        AssertRequest(handler, HttpMethod.Get, $"/api/boxes/{BoxId}");
    }

    /// <summary>
    ///     Verifies that a 404 of the API becomes <see cref="ApiError.NotFound" /> instead of an exception.
    /// </summary>
    [Fact]
    public async Task GetAsync_WithUnknownBox_ReturnsNotFound()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        BoxApiClient client = new(handler.CreateClient());

        ApiResult<BoxDto> result = await client.GetAsync(BoxId, CancellationToken.None);

        Assert.Equal(ApiError.NotFound, result.Error);
        Assert.Null(result.Value);
        Assert.Empty(result.ValidationErrors);
    }

    /// <summary>
    ///     Verifies that a new box is posted as camelCase JSON and the created box is returned.
    /// </summary>
    [Fact]
    public async Task CreateAsync_WithValidName_PostsJsonAndReturnsCreatedBox()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.Created, BoxJson);
        BoxApiClient client = new(handler.CreateClient());

        ApiResult<BoxDto> result = await client.CreateAsync(new BoxRequestDto { Name = "Spanish" },
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(BoxId, result.Value.Id);
        AssertRequest(handler, HttpMethod.Post, "/api/boxes");
        Assert.Equal("""{"name":"Spanish"}""", handler.LastRequestBody);
    }

    /// <summary>
    ///     Verifies that a 400 of the API becomes <see cref="ApiError.Validation" /> with the field errors, so a
    ///     controller can show them next to the fields.
    /// </summary>
    [Fact]
    public async Task CreateAsync_WithInvalidName_ReturnsValidationErrors()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.BadRequest, ValidationJson, ProblemJson);
        BoxApiClient client = new(handler.CreateClient());

        ApiResult<BoxDto> result = await client.CreateAsync(new BoxRequestDto { Name = "" }, CancellationToken.None);

        Assert.Equal(ApiError.Validation, result.Error);
        Assert.Null(result.Value);
        Assert.Equal(["The Name field is required."], result.ValidationErrors["Name"]);
    }

    /// <summary>
    ///     Verifies that a successful rename sends a PUT to the box and returns success.
    /// </summary>
    [Fact]
    public async Task RenameAsync_WithExistingBox_ReturnsSuccess()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NoContent);
        BoxApiClient client = new(handler.CreateClient());

        ApiResult result = await client.RenameAsync(BoxId, new BoxRequestDto { Name = "Latin" },
            CancellationToken.None);

        Assert.True(result.IsSuccess);
        AssertRequest(handler, HttpMethod.Put, $"/api/boxes/{BoxId}");
        Assert.Equal("""{"name":"Latin"}""", handler.LastRequestBody);
    }

    /// <summary>
    ///     Verifies that renaming an unknown box returns <see cref="ApiError.NotFound" />.
    /// </summary>
    [Fact]
    public async Task RenameAsync_WithUnknownBox_ReturnsNotFound()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        BoxApiClient client = new(handler.CreateClient());

        ApiResult result = await client.RenameAsync(BoxId, new BoxRequestDto { Name = "Latin" },
            CancellationToken.None);

        Assert.Equal(ApiError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that an invalid new name returns <see cref="ApiError.Validation" /> with the field errors.
    /// </summary>
    [Fact]
    public async Task RenameAsync_WithInvalidName_ReturnsValidationErrors()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.BadRequest, ValidationJson, ProblemJson);
        BoxApiClient client = new(handler.CreateClient());

        ApiResult result = await client.RenameAsync(BoxId, new BoxRequestDto { Name = "" }, CancellationToken.None);

        Assert.Equal(ApiError.Validation, result.Error);
        Assert.Equal(["The Name field is required."], result.ValidationErrors["Name"]);
    }

    /// <summary>
    ///     Verifies that a successful delete sends a DELETE to the box and returns success.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_WithExistingBox_ReturnsSuccess()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NoContent);
        BoxApiClient client = new(handler.CreateClient());

        ApiResult result = await client.DeleteAsync(BoxId, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Empty(result.ValidationErrors);
        AssertRequest(handler, HttpMethod.Delete, $"/api/boxes/{BoxId}");
    }

    /// <summary>
    ///     Verifies that deleting an unknown box returns <see cref="ApiError.NotFound" />.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_WithUnknownBox_ReturnsNotFound()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        BoxApiClient client = new(handler.CreateClient());

        ApiResult result = await client.DeleteAsync(BoxId, CancellationToken.None);

        Assert.Equal(ApiError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that a status without a defined result throws, so the request ends on the error page.
    /// </summary>
    [Fact]
    public async Task GetAsync_WithServerError_ThrowsHttpRequestException()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.InternalServerError);
        BoxApiClient client = new(handler.CreateClient());

        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAsync(BoxId, CancellationToken.None));
    }

    /// <summary>
    ///     Verifies that the box list has no defined error result, so even a 404 throws.
    /// </summary>
    [Fact]
    public async Task GetAllAsync_WithNotFound_ThrowsHttpRequestException()
    {
        StubHttpMessageHandler handler = new(HttpStatusCode.NotFound, NotFoundJson, ProblemJson);
        BoxApiClient client = new(handler.CreateClient());

        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetAllAsync(CancellationToken.None));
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
