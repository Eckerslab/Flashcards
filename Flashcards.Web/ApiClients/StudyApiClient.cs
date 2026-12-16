using Flashcards.Contracts.ModelDtos;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Calls the study endpoints of the API over HTTP. The <see cref="HttpClient" /> comes from
///     <see cref="IHttpClientFactory" /> with the base address and timeout from <see cref="FlashcardsApiOptions" />.
/// </summary>
/// <param name="httpClient">The configured client for the API.</param>
public class StudyApiClient(HttpClient httpClient) : IStudyApiClient
{
    /// <inheritdoc />
    public async Task<ApiResult<IReadOnlyList<CardDto>>> GetDueCardsAsync(Guid boxId,
        CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await httpClient.GetAsync(DueCardsPath(boxId), cancellationToken);
        return await ApiResponseReader.ReadAsync<IReadOnlyList<CardDto>>(response, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ApiResult<CardDto>> AnswerAsync(Guid cardId, bool isCorrect,
        CancellationToken cancellationToken)
    {
        AnswerCardRequestDto request = new() { IsCorrect = isCorrect };
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync(AnswersPath(cardId), request,
            ApiResponseReader.JsonOptions, cancellationToken);
        return await ApiResponseReader.ReadAsync<CardDto>(response, cancellationToken);
    }

    /// <summary>
    ///     Builds the path of the due cards of a box, relative to the base address of the API.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <returns>The relative path of the due cards of the box.</returns>
    private static string DueCardsPath(Guid boxId)
    {
        return $"api/boxes/{boxId}/due-cards";
    }

    /// <summary>
    ///     Builds the path of the answers to a card, relative to the base address of the API.
    /// </summary>
    /// <param name="cardId">The unique identifier of the card.</param>
    /// <returns>The relative path of the answers to the card.</returns>
    private static string AnswersPath(Guid cardId)
    {
        return $"api/cards/{cardId}/answers";
    }
}
