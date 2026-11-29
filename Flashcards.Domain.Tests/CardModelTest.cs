using Flashcards.Domain.Model;

namespace Flashcards.Domain.Tests;

/// <summary>
///     Contains unit tests for the <see cref="CardModel" /> class.
/// </summary>
public class CardModelTest
{
    private static readonly DateOnly Today = new(2026, 11, 24);

    /// <summary>
    ///     Creates a new card with default test values that is due today.
    /// </summary>
    /// <returns>A new <see cref="CardModel" /> instance.</returns>
    private static CardModel CreateCard()
    {
        return new CardModel(Guid.NewGuid(), "What is TCP?", "Transmission Control Protocol", Today);
    }

    /// <summary>
    ///     Creates a new card and raises it to the given level by answering it correctly on each due date.
    /// </summary>
    /// <param name="level">The level the card should reach.</param>
    /// <returns>A <see cref="CardModel" /> instance at the given level.</returns>
    private static CardModel CreateCardAtLevel(int level)
    {
        CardModel card = CreateCard();
        for (int i = 0; i < level; i++)
        {
            card.RecordAnswer(true, card.DueDate);
        }

        return card;
    }

    /// <summary>
    ///     Verifies that the constructor assigns all passed values to the corresponding properties.
    /// </summary>
    [Fact]
    public void Constructor_AssignsPassedValues()
    {
        Guid boxId = Guid.NewGuid();

        CardModel card = new CardModel(boxId, "Question", "Answer", Today);

        Assert.Equal(boxId, card.BoxId);
        Assert.Equal("Question", card.Question);
        Assert.Equal("Answer", card.Answer);
        Assert.Equal(Today, card.DueDate);
    }

    /// <summary>
    ///     Verifies that a new card starts at level 0 and has never been answered.
    /// </summary>
    [Fact]
    public void Constructor_InitializesLearningState()
    {
        CardModel card = CreateCard();

        Assert.Equal(0, card.Level);
        Assert.Null(card.LastAnsweredOn);
        Assert.Null(card.LastAnswerWasCorrect);
    }

    /// <summary>
    ///     Verifies that every new card receives its own non-empty identifier.
    /// </summary>
    [Fact]
    public void Constructor_GeneratesUniqueId()
    {
        CardModel first = CreateCard();
        CardModel second = CreateCard();

        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(first.Id, second.Id);
    }

    /// <summary>
    ///     Verifies that recording an answer stores the answer date and result.
    /// </summary>
    /// <param name="isCorrect">Indicates whether the answer was correct.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RecordAnswer_StoresLastAnswer(bool isCorrect)
    {
        CardModel card = CreateCard();

        card.RecordAnswer(isCorrect, Today);

        Assert.Equal(Today, card.LastAnsweredOn);
        Assert.Equal(isCorrect, card.LastAnswerWasCorrect);
    }

    /// <summary>
    ///     Verifies that a correct answer on a due card raises the level by one.
    /// </summary>
    [Fact]
    public void RecordAnswer_CorrectAndDue_IncreasesLevel()
    {
        CardModel card = CreateCard();

        card.RecordAnswer(true, Today);

        Assert.Equal(1, card.Level);
    }

    /// <summary>
    ///     Verifies that a correct answer on a due card moves the due date by the interval
    ///     of the reached level (1, 3, 5, 7, 14, 21 days).
    /// </summary>
    /// <param name="startLevel">The level of the card before the answer.</param>
    /// <param name="expectedDays">The expected number of days until the next review.</param>
    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 3)]
    [InlineData(2, 5)]
    [InlineData(3, 7)]
    [InlineData(4, 14)]
    [InlineData(5, 21)]
    public void RecordAnswer_CorrectAndDue_SetsDueDateByInterval(int startLevel, int expectedDays)
    {
        CardModel card = CreateCardAtLevel(startLevel);
        DateOnly answeredOn = card.DueDate;

        card.RecordAnswer(true, answeredOn);

        Assert.Equal(startLevel + 1, card.Level);
        Assert.Equal(answeredOn.AddDays(expectedDays), card.DueDate);
    }

    /// <summary>
    ///     Verifies that a correct answer on a card at the highest level keeps the level
    ///     and schedules the next review with the longest interval.
    /// </summary>
    [Fact]
    public void RecordAnswer_CorrectAtMaxLevel_KeepsMaxLevel()
    {
        CardModel card = CreateCardAtLevel(6);
        DateOnly answeredOn = card.DueDate;

        card.RecordAnswer(true, answeredOn);

        Assert.Equal(6, card.Level);
        Assert.Equal(answeredOn.AddDays(21), card.DueDate);
    }

    /// <summary>
    ///     Verifies that a wrong answer on a due card resets the level to 0
    ///     and keeps the card due on the answer date, so it is repeated in the same session.
    /// </summary>
    /// <param name="startLevel">The level of the card before the answer.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(6)]
    public void RecordAnswer_WrongAndDue_ResetsLevelAndKeepsDueDate(int startLevel)
    {
        CardModel card = CreateCardAtLevel(startLevel);
        DateOnly answeredOn = card.DueDate;

        card.RecordAnswer(false, answeredOn);

        Assert.Equal(0, card.Level);
        Assert.Equal(answeredOn, card.DueDate);
    }

    /// <summary>
    ///     Verifies that an overdue card counts as due, so an answer is scheduled from the answer date
    ///     and not from the original due date.
    /// </summary>
    /// <param name="isCorrect">Indicates whether the answer was correct.</param>
    /// <param name="expectedLevel">The expected level after the answer.</param>
    /// <param name="expectedDays">The expected number of days from the answer date until the next review.</param>
    [Theory]
    [InlineData(true, 3, 5)]
    [InlineData(false, 0, 0)]
    public void RecordAnswer_Overdue_IsTreatedAsDue(bool isCorrect, int expectedLevel, int expectedDays)
    {
        CardModel card = CreateCardAtLevel(2);
        DateOnly answeredOn = card.DueDate.AddDays(2);

        card.RecordAnswer(isCorrect, answeredOn);

        Assert.Equal(expectedLevel, card.Level);
        Assert.Equal(answeredOn.AddDays(expectedDays), card.DueDate);
        Assert.Equal(answeredOn, card.LastAnsweredOn);
        Assert.Equal(isCorrect, card.LastAnswerWasCorrect);
    }

    /// <summary>
    ///     Verifies that answering a card that is not due yet throws an <see cref="InvalidOperationException" />
    ///     and leaves the learning state unchanged.
    /// </summary>
    /// <param name="isCorrect">Indicates whether the answer was correct.</param>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void RecordAnswer_NotDue_ThrowsAndKeepsLearningState(bool isCorrect)
    {
        CardModel card = new CardModel(Guid.NewGuid(), "What is TCP?", "Transmission Control Protocol", Today.AddDays(3));

        Assert.Throws<InvalidOperationException>(() => card.RecordAnswer(isCorrect, Today));

        Assert.Equal(0, card.Level);
        Assert.Equal(Today.AddDays(3), card.DueDate);
        Assert.Null(card.LastAnsweredOn);
        Assert.Null(card.LastAnswerWasCorrect);
    }

    /// <summary>
    ///     Verifies that a card answered correctly on each due date climbs through all levels.
    /// </summary>
    [Fact]
    public void RecordAnswer_CorrectOnEveryDueDate_ReachesMaxLevel()
    {
        CardModel card = CreateCard();

        for (int i = 0; i < 6; i++)
        {
            card.RecordAnswer(true, card.DueDate);
        }

        Assert.Equal(6, card.Level);
        Assert.Equal(Today.AddDays(1 + 3 + 5 + 7 + 14 + 21), card.DueDate);
    }
}
