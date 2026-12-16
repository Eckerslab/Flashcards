using Flashcards.Contracts.ModelDtos;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Calls the card endpoints of the API over HTTP. The <see cref="HttpClient" /> comes from
///     <see cref="IHttpClientFactory" /> with the base address and timeout from <see cref="FlashcardsApiOptions" />.
/// </summary>
/// <param name="httpClient">The configured client for the API.</param>
public class CardApiClient(HttpClient httpClient) : ICardApiClient
{
    /// <summary>
    ///     The path of the card endpoints, relative to the base address of the API.
    /// </summary>
    private const string CardsPath = "api/cards";

    /// <inheritdoc />
    public async Task<ApiResult<IReadOnlyList<CardDto>>> GetByBoxAsync(Guid boxId,
        CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.GetAsync(CardsOfBoxPath(boxId), cancellationToken);
        return await ApiResponseReader.ReadAsync<IReadOnlyList<CardDto>>(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ApiResult<CardDto>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.GetAsync(CardPath(id), cancellationToken);
        return await ApiResponseReader.ReadAsync<CardDto>(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ApiResult<CardDto>> CreateAsync(Guid boxId, CardRequestDto request,
        CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync(CardsOfBoxPath(boxId), request,
            ApiResponseReader.JsonOptions, cancellationToken);
        return await ApiResponseReader.ReadAsync<CardDto>(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ApiResult> EditAsync(Guid id, CardRequestDto request, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.PutAsJsonAsync(CardPath(id), request,
            ApiResponseReader.JsonOptions, cancellationToken);
        return await ApiResponseReader.ReadAsync(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ApiResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.DeleteAsync(CardPath(id), cancellationToken);
        return await ApiResponseReader.ReadAsync(response, cancellationToken);
    }

    /// <summary>
    ///     Builds the path of the cards of a box, relative to the base address of the API.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <returns>The relative path of the cards of the box.</returns>
    private static string CardsOfBoxPath(Guid boxId)
    {
        return $"api/boxes/{boxId}/cards";
    }

    /// <summary>
    ///     Builds the path of a single card, relative to the base address of the API.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <returns>The relative path of the card.</returns>
    private static string CardPath(Guid id)
    {
        return $"{CardsPath}/{id}";
    }
}
