namespace Flashcards.Contracts.ModelDtos;

/// <summary>
///     Represents a box as returned by the API.
/// </summary>
public class BoxDto : BaseDto
{
    /// <summary>
    ///     Gets the display name of the box.
    /// </summary>
    public string Name { get; init; } = string.Empty;
}
