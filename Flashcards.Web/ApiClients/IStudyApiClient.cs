using Flashcards.Contracts.ModelDtos;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Calls the study endpoints of the API for the current user. Callers only see these use cases, never URLs or
///     status codes.
/// </summary>
public interface IStudyApiClient
{
    /// <summary>
    ///     Gets all cards of a box of the current user that are due today, including overdue cards, in the order of
    ///     the API (by due date, then by question).
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     The due cards of the box (an empty list if no card is due), or <see cref="ApiError.NotFound" /> if the box
    ///     does not exist or belongs to another user.
    /// </returns>
    Task<ApiResult<IReadOnlyList<CardDto>>> GetDueCardsAsync(Guid boxId, CancellationToken cancellationToken);

    /// <summary>
    ///     Records an answer to a due card of the current user.
    /// </summary>
    /// <param name="cardId">The unique identifier of the card.</param>
    /// <param name="isCorrect">Whether the card was answered correctly.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     The card with its new learning level and due date, <see cref="ApiError.NotFound" /> if the card does not
    ///     exist or its box belongs to another user, or <see cref="ApiError.Conflict" /> if the card is not due today.
    /// </returns>
    Task<ApiResult<CardDto>> AnswerAsync(Guid cardId, bool isCorrect, CancellationToken cancellationToken);
}
