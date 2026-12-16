using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;

namespace Flashcards.Web.Tests.Controllers;

/// <summary>
///     Plays the card endpoints of the API without HTTP. Each test sets the results it needs and checks afterwards
///     which calls the controller made.
/// </summary>
public class FakeCardApiClient : ICardApiClient
{
    /// <summary>
    ///     Gets or sets the result returned by <see cref="GetByBoxAsync" />.
    /// </summary>
    public ApiResult<IReadOnlyList<CardDto>> GetByBoxResult { get; set; } =
        ApiResult<IReadOnlyList<CardDto>>.NotFound();

    /// <summary>
    ///     Gets or sets the result returned by <see cref="GetAsync" />.
    /// </summary>
    public ApiResult<CardDto> GetResult { get; set; } = ApiResult<CardDto>.NotFound();

    /// <summary>
    ///     Gets or sets the result returned by <see cref="CreateAsync" />.
    /// </summary>
    public ApiResult<CardDto> CreateResult { get; set; } = ApiResult<CardDto>.NotFound();

    /// <summary>
    ///     Gets or sets the result returned by <see cref="EditAsync" />.
    /// </summary>
    public ApiResult EditResult { get; set; } = ApiResult.NotFound();

    /// <summary>
    ///     Gets or sets the result returned by <see cref="DeleteAsync" />.
    /// </summary>
    public ApiResult DeleteResult { get; set; } = ApiResult.NotFound();

    /// <summary>
    ///     Gets the number of calls that read the cards of a box.
    /// </summary>
    public int GetByBoxCallCount { get; private set; }

    /// <summary>
    ///     Gets the number of calls that change data (create, edit and delete).
    /// </summary>
    public int ChangeCallCount { get; private set; }

    /// <summary>
    ///     Gets the box or card identifier passed with the last call, or <c>null</c> if no call had one.
    /// </summary>
    public Guid? LastId { get; private set; }

    /// <summary>
    ///     Gets the request passed with the last create or edit call, or <c>null</c> if there was none.
    /// </summary>
    public CardRequestDto? LastRequest { get; private set; }

    /// <inheritdoc />
    public Task<ApiResult<IReadOnlyList<CardDto>>> GetByBoxAsync(Guid boxId, CancellationToken cancellationToken)
    {
        GetByBoxCallCount++;
        LastId = boxId;
        return Task.FromResult(GetByBoxResult);
    }

    /// <inheritdoc />
    public Task<ApiResult<CardDto>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        LastId = id;
        return Task.FromResult(GetResult);
    }

    /// <inheritdoc />
    public Task<ApiResult<CardDto>> CreateAsync(Guid boxId, CardRequestDto request,
        CancellationToken cancellationToken)
    {
        ChangeCallCount++;
        LastId = boxId;
        LastRequest = request;
        return Task.FromResult(CreateResult);
    }

    /// <inheritdoc />
    public Task<ApiResult> EditAsync(Guid id, CardRequestDto request, CancellationToken cancellationToken)
    {
        ChangeCallCount++;
        LastId = id;
        LastRequest = request;
        return Task.FromResult(EditResult);
    }

    /// <inheritdoc />
    public Task<ApiResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        ChangeCallCount++;
        LastId = id;
        return Task.FromResult(DeleteResult);
    }
}
