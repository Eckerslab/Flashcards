using Flashcards.Application.Abstractions;
using Flashcards.Domain.Model;

namespace Flashcards.Application.Tests.Fakes;

/// <summary>
///     Provides an in-memory implementation of <see cref="IBoxRepository" /> with the same filtering, sorting and
///     cascade delete behavior as the real repository.
/// </summary>
/// <param name="store">The in-memory store that holds the boxes and cards.</param>
internal sealed class FakeBoxRepository(FakeStore store) : IBoxRepository
{
    /// <summary>
    /// Adds a new box to the store.
    /// </summary>
    /// <param name="value">The box to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task AddAsync(BoxModel value, CancellationToken cancellationToken = default)
    {
        store.Boxes.Add(value);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Removes a box and all of its cards from the store, like the cascade delete of the database.
    /// </summary>
    /// <param name="value">The box to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task DeleteAsync(BoxModel value, CancellationToken cancellationToken = default)
    {
        store.Boxes.Remove(value);
        store.Cards.RemoveAll(c => c.BoxId == value.Id);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Does nothing, because the store holds the changed box instance itself.
    /// </summary>
    /// <param name="value">The box to update.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task UpdateAsync(BoxModel value, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Gets all boxes of a user, sorted by name without regard to case, like the default SQL Server collation.
    /// </summary>
    /// <param name="userId">The identifier of the user who owns the boxes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The boxes of the user, or an empty list if the user has no boxes.</returns>
    public Task<IReadOnlyList<BoxModel>> GetByUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<BoxModel> boxes = store.Boxes
            .Where(b => b.UserId == userId)
            .OrderBy(b => b.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return Task.FromResult(boxes);
    }

    /// <summary>
    /// Gets a box by its unique identifier, but only if it belongs to the given user.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The box, or <c>null</c> if no box with this identifier exists or it belongs to another user.</returns>
    public Task<BoxModel?> GetOwnedAsync(Guid boxId, string userId, CancellationToken cancellationToken = default)
    {
        BoxModel? box = store.Boxes.FirstOrDefault(b => b.Id == boxId && b.UserId == userId);
        return Task.FromResult(box);
    }
}
