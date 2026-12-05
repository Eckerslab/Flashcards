namespace Flashcards.Contracts.ModelDtos;

/// <summary>
///     Represents the data required to record an answer to a due card.
/// </summary>
public class AnswerCardRequestDto
{
    /// <summary>
    ///     Gets whether the card was answered correctly.
    /// </summary>
    public bool IsCorrect { get; init; }
}
