using Flashcards.Domain.Model;

namespace Flashcards.Application.Abstractions;

/// <summary>
///     Defines the persistence operations for <see cref="CardModel" /> entities.
/// </summary>
public interface ICardRepository : IBaseRepository<CardModel>
{
    /// <summary>
    /// Gets all cards of a box, sorted by question, but only if the box belongs to the given user.
    /// The cards are not tracked for changes.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The cards of the box, or an empty list if the box has no cards, does not exist or belongs to another user.</returns>
    public Task<IReadOnlyList<CardModel>> GetByBoxAsync(Guid boxId, string userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all cards of a box that are due on the given date, including overdue cards, sorted by due date,
    /// but only if the box belongs to the given user. The cards are not tracked for changes.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="today">The date to compare the due dates with.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The due cards of the box, or an empty list if no card is due, the box does not exist or belongs to another user.</returns>
    public Task<IReadOnlyList<CardModel>> GetDueAsync(Guid boxId, string userId, DateOnly today,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a card by its unique identifier, but only if its box belongs to the given user. The card is tracked for changes.
    /// </summary>
    /// <param name="cardId">The unique identifier of the card.</param>
    /// <param name="userId">The identifier of the user who must own the box of the card.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The card, or <c>null</c> if no card with this identifier exists or its box belongs to another user.</returns>
    public Task<CardModel?> GetOwnedAsync(Guid cardId, string userId, CancellationToken cancellationToken = default);
}
