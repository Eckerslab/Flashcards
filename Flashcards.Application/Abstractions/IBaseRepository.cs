using Flashcards.Domain.Model;

namespace Flashcards.Application.Abstractions;

/// <summary>
///     Defines the basic persistence operations for a domain entity.
///     Read operations are defined by the derived repositories, so that every query can check the ownership of the entity.
/// </summary>
/// <typeparam name="TEntity">The type of the domain entity.</typeparam>
public interface IBaseRepository<TEntity> where TEntity : BaseModel
{
    /// <summary>
    /// Adds a new entity and saves the changes.
    /// </summary>
    /// <param name="value">The entity to add.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task AddAsync(TEntity value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes an entity and saves the changes.
    /// </summary>
    /// <param name="value">The entity to delete.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task DeleteAsync(TEntity value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Saves the changes made to an entity.
    /// </summary>
    /// <param name="value">The entity to update.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    public Task UpdateAsync(TEntity value, CancellationToken cancellationToken = default);
}
