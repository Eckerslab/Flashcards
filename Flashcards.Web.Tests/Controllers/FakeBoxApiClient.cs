using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;

namespace Flashcards.Web.Tests.Controllers;

/// <summary>
///     Plays the box endpoints of the API without HTTP. Each test sets the results it needs and checks afterwards
///     which calls the controller made.
/// </summary>
public class FakeBoxApiClient : IBoxApiClient
{
    /// <summary>
    ///     Gets or sets the boxes returned by <see cref="GetAllAsync" />.
    /// </summary>
    public List<BoxDto> Boxes { get; set; } = [];

    /// <summary>
    ///     Gets or sets the exception thrown by <see cref="GetAllAsync" /> instead of returning <see cref="Boxes" />, or
    ///     <c>null</c> to return the boxes.
    /// </summary>
    public Exception? GetAllException { get; set; }

    /// <summary>
    ///     Gets or sets the result returned by <see cref="GetAsync" />.
    /// </summary>
    public ApiResult<BoxDto> GetResult { get; set; } = ApiResult<BoxDto>.NotFound();

    /// <summary>
    ///     Gets or sets the result returned by <see cref="CreateAsync" />.
    /// </summary>
    public ApiResult<BoxDto> CreateResult { get; set; } = ApiResult<BoxDto>.NotFound();

    /// <summary>
    ///     Gets or sets the result returned by <see cref="RenameAsync" />.
    /// </summary>
    public ApiResult RenameResult { get; set; } = ApiResult.NotFound();

    /// <summary>
    ///     Gets or sets the result returned by <see cref="DeleteAsync" />.
    /// </summary>
    public ApiResult DeleteResult { get; set; } = ApiResult.NotFound();

    /// <summary>
    ///     Gets the number of calls that change data (create, rename and delete).
    /// </summary>
    public int ChangeCallCount { get; private set; }

    /// <summary>
    ///     Gets the box identifier passed with the last call, or <c>null</c> if no call had one.
    /// </summary>
    public Guid? LastId { get; private set; }

    /// <summary>
    ///     Gets the request passed with the last create or rename call, or <c>null</c> if there was none.
    /// </summary>
    public BoxRequestDto? LastRequest { get; private set; }

    /// <inheritdoc />
    public Task<IReadOnlyList<BoxDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        if (GetAllException is not null)
            return Task.FromException<IReadOnlyList<BoxDto>>(GetAllException);

        return Task.FromResult<IReadOnlyList<BoxDto>>(Boxes);
    }

    /// <inheritdoc />
    public Task<ApiResult<BoxDto>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        LastId = id;
        return Task.FromResult(GetResult);
    }

    /// <inheritdoc />
    public Task<ApiResult<BoxDto>> CreateAsync(BoxRequestDto request, CancellationToken cancellationToken)
    {
        ChangeCallCount++;
        LastRequest = request;
        return Task.FromResult(CreateResult);
    }

    /// <inheritdoc />
    public Task<ApiResult> RenameAsync(Guid id, BoxRequestDto request, CancellationToken cancellationToken)
    {
        ChangeCallCount++;
        LastId = id;
        LastRequest = request;
        return Task.FromResult(RenameResult);
    }

    /// <inheritdoc />
    public Task<ApiResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        ChangeCallCount++;
        LastId = id;
        return Task.FromResult(DeleteResult);
    }
}
