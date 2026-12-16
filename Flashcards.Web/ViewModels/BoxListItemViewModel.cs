namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents a single box in the box list.
/// </summary>
public class BoxListItemViewModel
{
    /// <summary>
    ///     Gets the unique identifier of the box, used for the links and forms of the row.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     Gets the display name of the box.
    /// </summary>
    public string Name { get; init; } = string.Empty;
}
