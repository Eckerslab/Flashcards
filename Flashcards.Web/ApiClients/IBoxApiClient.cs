using Flashcards.Contracts.ModelDtos;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Calls the box endpoints of the API for the current user. Callers only see these use cases, never URLs or
///     status codes.
/// </summary>
public interface IBoxApiClient
{
    /// <summary>
    ///     Gets all boxes of the current user.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The boxes of the user (an empty list if the user has no boxes).</returns>
    Task<IReadOnlyList<BoxDto>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    ///     Gets a single box of the current user.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The box, or <see cref="ApiError.NotFound" /> if it does not exist or belongs to another user.</returns>
    Task<ApiResult<BoxDto>> GetAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>
    ///     Creates a new box for the current user.
    /// </summary>
    /// <param name="request">The data of the new box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The created box, or <see cref="ApiError.Validation" /> with the field errors.</returns>
    Task<ApiResult<BoxDto>> CreateAsync(BoxRequestDto request, CancellationToken cancellationToken);

    /// <summary>
    ///     Renames a box of the current user.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="request">The new data of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     Success, <see cref="ApiError.Validation" /> with the field errors, or <see cref="ApiError.NotFound" /> if
    ///     the box does not exist or belongs to another user.
    /// </returns>
    Task<ApiResult> RenameAsync(Guid id, BoxRequestDto request, CancellationToken cancellationToken);

    /// <summary>
    ///     Deletes a box of the current user together with its cards.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>Success, or <see cref="ApiError.NotFound" /> if the box does not exist or belongs to another user.</returns>
    Task<ApiResult> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
