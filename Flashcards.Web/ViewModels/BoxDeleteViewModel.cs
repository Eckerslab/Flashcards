namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the page that asks for confirmation before a box and all of its cards are deleted.
/// </summary>
public class BoxDeleteViewModel
{
    /// <summary>
    ///     Gets the unique identifier of the box to delete.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     Gets the display name of the box, so the user can see which box is about to be deleted.
    /// </summary>
    public string Name { get; init; } = string.Empty;
}
