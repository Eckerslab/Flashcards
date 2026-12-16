namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the data shown on the card list page of a box.
/// </summary>
public class CardListViewModel
{
    /// <summary>
    ///     Gets the unique identifier of the box, used for the links and forms of the page.
    /// </summary>
    public Guid BoxId { get; init; }

    /// <summary>
    ///     Gets the display name of the box.
    /// </summary>
    public string BoxName { get; init; } = string.Empty;

    /// <summary>
    ///     Gets the cards of the box (an empty list if the box has no cards).
    /// </summary>
    public IReadOnlyList<CardListItemViewModel> Cards { get; init; } = [];

    /// <summary>
    ///     Gets the confirmation of the previous action, for example "card created", or <c>null</c> if there is none.
    /// </summary>
    public string? StatusMessage { get; init; }
}
