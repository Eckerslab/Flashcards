using Flashcards.Application.Abstractions;
using Flashcards.Domain.Model;
using Flashcards.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Flashcards.Infrastructure.Repositories;

/// <summary>
///     Provides Entity Framework Core based persistence for <see cref="BoxModel" /> entities.
/// </summary>
/// <param name="dbContext">The request-scoped database context.</param>
internal class BoxRepository(FlashcardsDbContext dbContext) : IBoxRepository
{
    /// <summary>
    /// Adds a new box to the database and saves the changes.
    /// </summary>
    /// <param name="value">The box to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task AddAsync(BoxModel value, CancellationToken cancellationToken = default)
    {
        dbContext.Boxes.Add(value);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Removes a box from the database and saves the changes.
    /// </summary>
    /// <param name="value">The box to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task DeleteAsync(BoxModel value, CancellationToken cancellationToken = default)
    {
        dbContext.Boxes.Remove(value);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Saves the changes made to a box. A box that is not tracked by the context is attached and marked as modified.
    /// </summary>
    /// <param name="value">The box to update.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public async Task UpdateAsync(BoxModel value, CancellationToken cancellationToken = default)
    {
        if (dbContext.Entry(value).State == EntityState.Detached)
            dbContext.Boxes.Update(value);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Gets all boxes of a user, sorted by name. The boxes are not tracked for changes.
    /// </summary>
    /// <param name="userId">The identifier of the user who owns the boxes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The boxes of the user, or an empty list if the user has no boxes.</returns>
    public async Task<IReadOnlyList<BoxModel>> GetByUserAsync(string userId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Boxes
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderBy(b => b.Name)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets a box by its unique identifier, but only if it belongs to the given user. The box is tracked for changes.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The box, or <c>null</c> if no box with this identifier exists or it belongs to another user.</returns>
    public async Task<BoxModel?> GetOwnedAsync(Guid boxId, string userId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Boxes
            .FirstOrDefaultAsync(b => b.Id == boxId && b.UserId == userId, cancellationToken);
    }
}
