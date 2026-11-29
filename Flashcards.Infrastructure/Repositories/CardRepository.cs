using Flashcards.Application.Abstractions;
using Flashcards.Domain.Model;
using Flashcards.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Flashcards.Infrastructure.Repositories;

/// <summary>
///     Provides Entity Framework Core based persistence for <see cref="CardModel" /> entities.
/// </summary>
/// <param name="dbContext">The request-scoped database context.</param>
internal class CardRepository(FlashcardsDbContext dbContext) : ICardRepository
{
    /// <summary>
    /// Adds a new card to the database and saves the changes.
    /// </summary>
    /// <param name="value">The card to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task AddAsync(CardModel value, CancellationToken cancellationToken = default)
    {
        dbContext.Cards.Add(value);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Removes a card from the database and saves the changes.
    /// </summary>
    /// <param name="value">The card to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task DeleteAsync(CardModel value, CancellationToken cancellationToken = default)
    {
        dbContext.Cards.Remove(value);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Saves the changes made to a card. A card that is not tracked by the context is attached and marked as modified.
    /// </summary>
    /// <param name="value">The card to update.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task UpdateAsync(CardModel value, CancellationToken cancellationToken = default)
    {
        if (dbContext.Entry(value).State == EntityState.Detached)
            dbContext.Cards.Update(value);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Gets all cards of a box, sorted by question, but only if the box belongs to the given user.
    /// The cards are not tracked for changes.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The cards of the box, or an empty list if the box has no cards, does not exist or belongs to another user.</returns>
    public async Task<IReadOnlyList<CardModel>> GetByBoxAsync(Guid boxId, string userId,
        CancellationToken cancellationToken = default)
    {
        return await OwnedBy(userId)
            .AsNoTracking()
            .Where(c => c.BoxId == boxId)
            .OrderBy(c => c.Question)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets all cards of a box that are due on the given date, including overdue cards, sorted by due date,
    /// but only if the box belongs to the given user. The cards are not tracked for changes.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="today">The date to compare the due dates with.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The due cards of the box, or an empty list if no card is due, the box does not exist or belongs to another user.</returns>
    public async Task<IReadOnlyList<CardModel>> GetDueAsync(Guid boxId, string userId, DateOnly today,
        CancellationToken cancellationToken = default)
    {
        return await OwnedBy(userId)
            .AsNoTracking()
            .Where(c => c.BoxId == boxId && c.DueDate <= today)
            .OrderBy(c => c.DueDate)
            .ThenBy(c => c.Question)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets a card by its unique identifier, but only if its box belongs to the given user. The card is tracked for changes.
    /// </summary>
    /// <param name="cardId">The unique identifier of the card.</param>
    /// <param name="userId">The identifier of the user who must own the box of the card.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The card, or <c>null</c> if no card with this identifier exists or its box belongs to another user.</returns>
    public async Task<CardModel?> GetOwnedAsync(Guid cardId, string userId,
        CancellationToken cancellationToken = default)
    {
        return await OwnedBy(userId)
            .FirstOrDefaultAsync(c => c.Id == cardId, cancellationToken);
    }

    /// <summary>
    /// Builds a query that only contains cards whose box belongs to the given user.
    /// The ownership check is translated into a subquery, so it runs in the same database query.
    /// </summary>
    /// <param name="userId">The identifier of the user who must own the box of the cards.</param>
    /// <returns>A query over the cards of the user.</returns>
    private IQueryable<CardModel> OwnedBy(string userId)
    {
        return dbContext.Cards
            .Where(c => dbContext.Boxes.Any(b => b.Id == c.BoxId && b.UserId == userId));
    }
}
