namespace Flashcards.Contracts.ModelDtos;

/// <summary>
///     Represents a flash card and its learning progress as returned by the API.
/// </summary>
public class CardDto : BaseDto
{
    /// <summary>
    ///     Gets the identifier of the box the card belongs to.
    /// </summary>
    public Guid BoxId { get; init; }

    /// <summary>
    ///     Gets the question shown on the front of the card.
    /// </summary>
    public string Question { get; init; } = string.Empty;

    /// <summary>
    ///     Gets the answer shown on the back of the card.
    /// </summary>
    public string Answer { get; init; } = string.Empty;

    /// <summary>
    ///     Gets the learning level of the card, which determines how often it is repeated.
    /// </summary>
    public int Level { get; init; }

    /// <summary>
    ///     Gets the date on which the card is due for its next review.
    /// </summary>
    public DateOnly DueDate { get; init; }

    /// <summary>
    ///     Gets the date on which the card was last answered, or <c>null</c> if it has never been answered.
    /// </summary>
    public DateOnly? LastAnsweredOn { get; init; }

    /// <summary>
    ///     Gets whether the last answer was correct, or <c>null</c> if the card has never been answered.
    /// </summary>
    public bool? LastAnswerWasCorrect { get; init; }
}
