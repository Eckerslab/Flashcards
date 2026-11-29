using Flashcards.Domain.Model;

namespace Flashcards.Application.Abstractions;

/// <summary>
///     Defines the persistence operations for <see cref="BoxModel" /> entities.
/// </summary>
public interface IBoxRepository : IBaseRepository<BoxModel>
{
    /// <summary>
    /// Gets all boxes of a user, sorted by name. The boxes are not tracked for changes.
    /// </summary>
    /// <param name="userId">The identifier of the user who owns the boxes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The boxes of the user, or an empty list if the user has no boxes.</returns>
    public Task<IReadOnlyList<BoxModel>> GetByUserAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a box by its unique identifier, but only if it belongs to the given user. The box is tracked for changes.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The box, or <c>null</c> if no box with this identifier exists or it belongs to another user.</returns>
    public Task<BoxModel?> GetOwnedAsync(Guid boxId, string userId, CancellationToken cancellationToken = default);
}
