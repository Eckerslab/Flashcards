namespace Flashcards.Domain.Model;

/// <summary>
///     Represents a flashcard entity within the domain.
/// </summary>
public class CardModel : BaseModel
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="CardModel" /> class with level 0.
    /// </summary>
    /// <param name="boxId">The identifier of the box the card belongs to.</param>
    /// <param name="question">The question shown on the front of the card.</param>
    /// <param name="answer">The answer shown on the back of the card.</param>
    /// <param name="dueDate">The date on which the card is due for its first review.</param>
    /// <exception cref="ArgumentException">Thrown when the question or answer is empty or too long.</exception>
    public CardModel(Guid boxId, string question, string answer, DateOnly dueDate)
    {
        ValidateText(question, nameof(question));
        ValidateText(answer, nameof(answer));
        BoxId = boxId;
        Question = question;
        Answer = answer;
        Level = 0;
        DueDate = dueDate;
    }

    /// <summary>
    ///     The maximum number of characters allowed for the question and the answer.
    /// </summary>
    public const int MaxTextLength = 500;

    /// <summary>
    ///     Gets the identifier of the box the card belongs to.
    /// </summary>
    public Guid BoxId { get; private set; }

    /// <summary>
    ///     Gets the question shown on the front of the card.
    /// </summary>
    public string Question { get; private set; }

    /// <summary>
    ///     Gets the answer shown on the back of the card.
    /// </summary>
    public string Answer { get; private set; }

    /// <summary>
    ///     Gets the learning level of the card, which determines how often it is repeated.
    /// </summary>
    public int Level { get; private set; }

    /// <summary>
    ///     Gets the date on which the card is due for its next review.
    /// </summary>
    public DateOnly DueDate { get; private set; }

    /// <summary>
    ///     Gets the date on which the card was last answered, or <c>null</c> if it has never been answered.
    /// </summary>
    public DateOnly? LastAnsweredOn { get; private set; }

    /// <summary>
    ///     Gets whether the last answer was correct, or <c>null</c> if the card has never been answered.
    /// </summary>
    public bool? LastAnswerWasCorrect { get; private set; }

    /// <summary>
    ///     Changes the question and the answer of the card. The learning state is kept.
    /// </summary>
    /// <param name="question">The new question shown on the front of the card.</param>
    /// <param name="answer">The new answer shown on the back of the card.</param>
    /// <exception cref="ArgumentException">Thrown when the question or answer is empty or too long.</exception>
    public void Edit(string question, string answer)
    {
        ValidateText(question, nameof(question));
        ValidateText(answer, nameof(answer));
        Question = question;
        Answer = answer;
    }

    /// <summary>
    ///     Records an answer to a due card and recalculates its learning level and due date.
    ///     A correct answer raises the level by one (up to the highest level) and sets the due date to today plus
    ///     the interval of the new level. A wrong answer resets the level to 0 and makes the card due again today.
    /// </summary>
    /// <param name="isCorrect">Indicates whether the answer was correct.</param>
    /// <param name="today">The date on which the answer was given.</param>
    /// <exception cref="InvalidOperationException">Thrown when the card is not due on <paramref name="today" />.</exception>
    public void RecordAnswer(bool isCorrect, DateOnly today)
    {
        if (!IsDue(today))
            throw new InvalidOperationException("The card is not due yet.");

        LastAnsweredOn = today;
        LastAnswerWasCorrect = isCorrect;

        if (isCorrect)
        {
            Level = Math.Min(Level + 1, LevelIntervals.Length - 1);
            DueDate = today.AddDays(LevelIntervals[Level]);
        }
        else
        {
            Level = 0;
            DueDate = today;
        }
    }

    /// <summary>
    ///     Ensures that a card text is not empty and does not exceed <see cref="MaxTextLength" />.
    /// </summary>
    /// <param name="text">The text to validate.</param>
    /// <param name="paramName">The name of the parameter that holds the text, used in the exception.</param>
    /// <exception cref="ArgumentException">Thrown when the text is empty or too long.</exception>
    private static void ValidateText(string text, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text, paramName);
        if (text.Length > MaxTextLength)
            throw new ArgumentException($"The text must not exceed {MaxTextLength} characters.", paramName);
    }

    /// <summary>
    ///     Determines whether the card is due on the given date, including cards that are overdue.
    ///     Only due cards can be answered with <see cref="RecordAnswer" />.
    /// </summary>
    /// <param name="today">The date to check against.</param>
    /// <returns><c>true</c> if the due date is today or earlier; otherwise, <c>false</c>.</returns>
    public bool IsDue(DateOnly today)
    {
        return DueDate <= today;
    }

    /// <summary>
    ///     Intervals, in days, for each learning level. The index is the level; level 0 has no interval
    ///     because a new or wrongly answered card is due immediately.
    /// </summary>
    private static readonly int[] LevelIntervals = [0, 1, 3, 5, 7, 14, 21];
}
