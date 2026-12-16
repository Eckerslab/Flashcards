using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;

namespace Flashcards.Web.Tests.Controllers;

/// <summary>
///     Plays the study endpoints of the API without HTTP. Each test sets the results it needs and checks afterwards
///     which calls the controller made.
/// </summary>
public class FakeStudyApiClient : IStudyApiClient
{
    /// <summary>
    ///     Gets or sets the result returned by <see cref="GetDueCardsAsync" />.
    /// </summary>
    public ApiResult<IReadOnlyList<CardDto>> DueCardsResult { get; set; } =
        ApiResult<IReadOnlyList<CardDto>>.Success([]);

    /// <summary>
    ///     Gets or sets the result returned by <see cref="AnswerAsync" />.
    /// </summary>
    public ApiResult<CardDto> AnswerResult { get; set; } = ApiResult<CardDto>.NotFound();

    /// <summary>
    ///     Gets the number of calls that read the due cards of a box.
    /// </summary>
    public int GetDueCardsCallCount { get; private set; }

    /// <summary>
    ///     Gets the number of calls that recorded an answer.
    /// </summary>
    public int AnswerCallCount { get; private set; }

    /// <summary>
    ///     Gets the card identifier passed with the last answer, or <c>null</c> if there was none.
    /// </summary>
    public Guid? LastCardId { get; private set; }

    /// <summary>
    ///     Gets whether the last answer was marked as correct, or <c>null</c> if there was none.
    /// </summary>
    public bool? LastIsCorrect { get; private set; }

    /// <inheritdoc />
    public Task<ApiResult<IReadOnlyList<CardDto>>> GetDueCardsAsync(Guid boxId, CancellationToken cancellationToken)
    {
        GetDueCardsCallCount++;
        return Task.FromResult(DueCardsResult);
    }

    /// <inheritdoc />
    public Task<ApiResult<CardDto>> AnswerAsync(Guid cardId, bool isCorrect, CancellationToken cancellationToken)
    {
        AnswerCallCount++;
        LastCardId = cardId;
        LastIsCorrect = isCorrect;
        return Task.FromResult(AnswerResult);
    }
}
