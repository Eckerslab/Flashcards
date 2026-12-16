namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the card that is currently being studied.
/// </summary>
public class LearnCardViewModel
{
    /// <summary>
    ///     Gets the unique identifier of the card, sent with the answer.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    ///     Gets the question shown on the front of the card.
    /// </summary>
    public string Question { get; init; } = string.Empty;

    /// <summary>
    ///     Gets the answer, which stays hidden until the user reveals it.
    /// </summary>
    public string Answer { get; init; } = string.Empty;
}
