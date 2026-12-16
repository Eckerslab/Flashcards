using Flashcards.Contracts.ModelDtos;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Calls the card endpoints of the API for the current user. Callers only see these use cases, never URLs or
///     status codes.
/// </summary>
public interface ICardApiClient
{
    /// <summary>
    ///     Gets all cards of a box of the current user.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     The cards of the box (an empty list if the box has no cards), or <see cref="ApiError.NotFound" /> if the
    ///     box does not exist or belongs to another user.
    /// </returns>
    Task<ApiResult<IReadOnlyList<CardDto>>> GetByBoxAsync(Guid boxId, CancellationToken cancellationToken);

    /// <summary>
    ///     Gets a single card of the current user.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     The card, or <see cref="ApiError.NotFound" /> if it does not exist or its box belongs to another user.
    /// </returns>
    Task<ApiResult<CardDto>> GetAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    ///     Creates a new card in a box of the current user.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="request">The question and answer of the new card.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     The created card, <see cref="ApiError.Validation" /> with the field errors, or
    ///     <see cref="ApiError.NotFound" /> if the box does not exist or belongs to another user.
    /// </returns>
    Task<ApiResult<CardDto>> CreateAsync(Guid boxId, CardRequestDto request, CancellationToken cancellationToken);

    /// <summary>
    ///     Changes the question and answer of a card of the current user.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <param name="request">The new question and answer of the card.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     Success, <see cref="ApiError.Validation" /> with the field errors, or <see cref="ApiError.NotFound" /> if
    ///     the card does not exist or its box belongs to another user.
    /// </returns>
    Task<ApiResult> EditAsync(Guid id, CardRequestDto request, CancellationToken cancellationToken);

    /// <summary>
    ///     Deletes a card of the current user.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     Success, or <see cref="ApiError.NotFound" /> if the card does not exist or its box belongs to another user.
    /// </returns>
    Task<ApiResult> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
