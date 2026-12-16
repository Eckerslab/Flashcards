namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the data shown on the study page of a box.
/// </summary>
public class LearnViewModel
{
    /// <summary>
    ///     Gets the unique identifier of the box, used for the links and the answer form of the page.
    /// </summary>
    public Guid BoxId { get; init; }

    /// <summary>
    ///     Gets the display name of the box.
    /// </summary>
    public string BoxName { get; init; } = string.Empty;

    /// <summary>
    ///     Gets the card to study next, or <c>null</c> if no card of the box is due today.
    /// </summary>
    public LearnCardViewModel? Card { get; init; }

    /// <summary>
    ///     Gets the number of cards of the box that are due today, including the current card.
    /// </summary>
    public int DueCount { get; init; }

    /// <summary>
    ///     Gets the feedback on the previous answer, for example the next due date, or <c>null</c> if there is none.
    /// </summary>
    public string? StatusMessage { get; init; }
}
