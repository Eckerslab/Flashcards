namespace Flashcards.Contracts.ModelDtos;

/// <summary>
///     Represents the data required to record an answer to a due card.
/// </summary>
public class AnswerCardRequestDto
{
    /// <summary>
    ///     Gets whether the card was answered correctly. The value is required, so that a missing value is rejected
    ///     with 400 instead of being treated as a wrong answer.
    /// </summary>
    public required bool IsCorrect { get; init; }
}
