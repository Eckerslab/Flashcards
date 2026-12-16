using Flashcards.Contracts.ModelDtos;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Calls the box endpoints of the API over HTTP. The <see cref="HttpClient" /> comes from
///     <see cref="IHttpClientFactory" /> with the base address and timeout from <see cref="FlashcardsApiOptions" />.
/// </summary>
/// <param name="httpClient">The configured client for the API.</param>
public class BoxApiClient(HttpClient httpClient) : IBoxApiClient
{
    /// <summary>
    ///     The path of the box endpoints, relative to the base address of the API.
    /// </summary>
    private const string BoxesPath = "api/boxes";

    /// <inheritdoc />
    public async Task<IReadOnlyList<BoxDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.GetAsync(BoxesPath, cancellationToken);
        return await ApiResponseReader.ReadValueAsync<List<BoxDto>>(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ApiResult<BoxDto>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.GetAsync(BoxPath(id), cancellationToken);
        return await ApiResponseReader.ReadAsync<BoxDto>(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ApiResult<BoxDto>> CreateAsync(BoxRequestDto request, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync(BoxesPath, request,
            ApiResponseReader.JsonOptions, cancellationToken);
        return await ApiResponseReader.ReadAsync<BoxDto>(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ApiResult> RenameAsync(Guid id, BoxRequestDto request, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.PutAsJsonAsync(BoxPath(id), request,
            ApiResponseReader.JsonOptions, cancellationToken);
        return await ApiResponseReader.ReadAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ApiResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.DeleteAsync(BoxPath(id), cancellationToken);
        return await ApiResponseReader.ReadAsync(response, cancellationToken);
    }

    /// <summary>
    ///     Builds the path of a single box, relative to the base address of the API.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <returns>The relative path of the box.</returns>
    private static string BoxPath(Guid id)
    {
        return $"{BoxesPath}/{id}";
    }
}
