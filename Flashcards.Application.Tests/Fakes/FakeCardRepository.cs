using Flashcards.Application.Abstractions;
using Flashcards.Domain.Model;

namespace Flashcards.Application.Tests.Fakes;

/// <summary>
///     Provides an in-memory implementation of <see cref="ICardRepository" /> with the same ownership check, filtering
///     and sorting as the real repository. The ownership is checked through the boxes in the shared store.
/// </summary>
/// <param name="store">The in-memory store that holds the boxes and cards.</param>
internal sealed class FakeCardRepository(FakeStore store) : ICardRepository
{
    /// <summary>
    /// Adds a new card to the store.
    /// </summary>
    /// <param name="value">The card to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task AddAsync(CardModel value, CancellationToken cancellationToken = default)
    {
        store.Cards.Add(value);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Removes a card from the store.
    /// </summary>
    /// <param name="value">The card to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task DeleteAsync(CardModel value, CancellationToken cancellationToken = default)
    {
        store.Cards.Remove(value);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Does nothing, because the store holds the changed card instance itself.
    /// </summary>
    /// <param name="value">The card to update.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task UpdateAsync(CardModel value, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Gets all cards of a box, sorted by question, but only if the box belongs to the given user.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The cards of the box, or an empty list if the box has no cards, does not exist or belongs to another user.</returns>
    public Task<IReadOnlyList<CardModel>> GetByBoxAsync(Guid boxId, string userId,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CardModel> cards = OwnedBy(userId)
            .Where(c => c.BoxId == boxId)
            .OrderBy(c => c.Question, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return Task.FromResult(cards);
    }

    /// <summary>
    /// Gets all cards of a box that are due on the given date, including overdue cards, sorted by due date and then
    /// by question, but only if the box belongs to the given user.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="today">The date to compare the due dates with.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The due cards of the box, or an empty list if no card is due, the box does not exist or belongs to another user.</returns>
    public Task<IReadOnlyList<CardModel>> GetDueAsync(Guid boxId, string userId, DateOnly today,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<CardModel> cards = OwnedBy(userId)
            .Where(c => c.BoxId == boxId && c.DueDate <= today)
            .OrderBy(c => c.DueDate)
            .ThenBy(c => c.Question, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return Task.FromResult(cards);
    }

    /// <summary>
    /// Gets a card by its unique identifier, but only if its box belongs to the given user.
    /// </summary>
    /// <param name="cardId">The unique identifier of the card.</param>
    /// <param name="userId">The identifier of the user who must own the box of the card.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The card, or <c>null</c> if no card with this identifier exists or its box belongs to another user.</returns>
    public Task<CardModel?> GetOwnedAsync(Guid cardId, string userId, CancellationToken cancellationToken = default)
    {
        CardModel? card = OwnedBy(userId).FirstOrDefault(c => c.Id == cardId);
        return Task.FromResult(card);
    }

    /// <summary>
    /// Gets only the cards whose box belongs to the given user.
    /// </summary>
    /// <param name="userId">The identifier of the user who must own the box of the cards.</param>
    /// <returns>The cards of the user.</returns>
    private IEnumerable<CardModel> OwnedBy(string userId)
    {
        return store.Cards.Where(c => store.Boxes.Any(b => b.Id == c.BoxId && b.UserId == userId));
    }
}
