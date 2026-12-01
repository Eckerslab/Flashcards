namespace Flashcards.Api.CurrentDate;

/// <summary>
///     Provides the current date that decides which cards are due and on which day an answer was given.
///     This is the only place in the API that knows how "today" is determined.
/// </summary>
public interface ICurrentDate
{
    /// <summary>
    ///     Gets the current date in the time zone the learning rules are based on.
    /// </summary>
    DateOnly Today { get; }
}
