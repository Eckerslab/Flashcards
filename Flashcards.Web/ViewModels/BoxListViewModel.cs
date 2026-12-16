namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the data shown on the box list page.
/// </summary>
public class BoxListViewModel
{
    /// <summary>
    ///     Gets the boxes of the current user (an empty list if the user has no boxes).
    /// </summary>
    public IReadOnlyList<BoxListItemViewModel> Boxes { get; init; } = [];

    /// <summary>
    ///     Gets the confirmation of the previous action, for example "box created", or <c>null</c> if there is none.
    /// </summary>
    public string? StatusMessage { get; init; }
}
