namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the page that asks for confirmation before a card is deleted.
/// </summary>
public class CardDeleteViewModel
{
    /// <summary>
    ///     Gets the unique identifier of the card to delete.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     Gets the unique identifier of the box the card belongs to, used to navigate back to its card list.
    /// </summary>
    public Guid BoxId { get; init; }

    /// <summary>
    ///     Gets the question of the card, so the user can see which card is about to be deleted.
    /// </summary>
    public string Question { get; init; } = string.Empty;

    /// <summary>
    ///     Gets the answer of the card.
    /// </summary>
    public string Answer { get; init; } = string.Empty;
}
