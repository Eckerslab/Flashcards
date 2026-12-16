namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents a single card in the card list of a box.
/// </summary>
public class CardListItemViewModel
{
    /// <summary>
    ///     Gets the unique identifier of the card, used for the links and forms of the row.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     Gets the question shown on the front of the card.
    /// </summary>
    public string Question { get; init; } = string.Empty;

    /// <summary>
    ///     Gets the answer shown on the back of the card.
    /// </summary>
    public string Answer { get; init; } = string.Empty;

    /// <summary>
    ///     Gets the date on which the card is due for its next review.
    /// </summary>
    public DateOnly DueDate { get; init; }
}
