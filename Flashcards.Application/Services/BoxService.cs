using Flashcards.Application.Abstractions;
using Flashcards.Application.Common;
using Flashcards.Domain.Model;

namespace Flashcards.Application.Services;

/// <summary>
///     Provides the use cases for managing the boxes of a user.
///     Every operation only works on boxes that belong to the given user; boxes of other users are treated as not found.
/// </summary>
/// <param name="boxRepository">The repository used to load and save boxes.</param>
public class BoxService(IBoxRepository boxRepository)
{
    /// <summary>
    /// Creates a new box for a user and saves it.
    /// </summary>
    /// <param name="name">The display name of the box.</param>
    /// <param name="userId">The identifier of the user who owns the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The created box.</returns>
    /// <exception cref="ArgumentException">Thrown when the name is empty or too long, or the user id is empty.</exception>
    public async Task<BoxModel> CreateAsync(string name, string userId, CancellationToken cancellationToken = default)
    {
        BoxModel box = new BoxModel(name, userId);
        await boxRepository.AddAsync(box, cancellationToken);
        return box;
    }

    /// <summary>
    /// Renames a box of a user and saves the change.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="name">The new display name of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or <see cref="ResultError.NotFound" /> if the box does not exist or belongs to another user.</returns>
    /// <exception cref="ArgumentException">Thrown when the name is empty or too long.</exception>
    public async Task<Result> RenameAsync(Guid boxId, string name, string userId,
        CancellationToken cancellationToken = default)
    {
        BoxModel? box = await boxRepository.GetOwnedAsync(boxId, userId, cancellationToken);
        if (box is null)
            return Result.NotFound();

        box.Rename(name);
        await boxRepository.UpdateAsync(box, cancellationToken);
        return Result.Success();
    }

    /// <summary>
    /// Deletes a box of a user. The cards of the box are deleted by the database through cascade delete.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A successful result, or <see cref="ResultError.NotFound" /> if the box does not exist or belongs to another user.</returns>
    public async Task<Result> DeleteAsync(Guid boxId, string userId, CancellationToken cancellationToken = default)
    {
        BoxModel? box = await boxRepository.GetOwnedAsync(boxId, userId, cancellationToken);
        if (box is null)
            return Result.NotFound();

        await boxRepository.DeleteAsync(box, cancellationToken);
        return Result.Success();
    }

    /// <summary>
    /// Gets all boxes of a user, sorted by name.
    /// </summary>
    /// <param name="userId">The identifier of the user who owns the boxes.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The boxes of the user, or an empty list if the user has no boxes.</returns>
    public Task<IReadOnlyList<BoxModel>> GetAllAsync(string userId, CancellationToken cancellationToken = default)
    {
        return boxRepository.GetByUserAsync(userId, cancellationToken);
    }

    /// <summary>
    /// Gets a single box of a user.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="userId">The identifier of the user who must own the box.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A result that holds the box, or <see cref="ResultError.NotFound" /> if the box does not exist or belongs to another user.</returns>
    public async Task<Result<BoxModel>> GetAsync(Guid boxId, string userId,
        CancellationToken cancellationToken = default)
    {
        BoxModel? box = await boxRepository.GetOwnedAsync(boxId, userId, cancellationToken);
        return box is null ? Result<BoxModel>.NotFound() : Result<BoxModel>.Success(box);
    }
}
