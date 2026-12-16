using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.Learning;

namespace Flashcards.Web.Tests.Learning;

/// <summary>
///     Contains unit tests for <see cref="NextCardSelector" />: the due cards are walked through in turns, starting
///     after the card answered last.
/// </summary>
public class NextCardSelectorTest
{
    /// <summary>
    ///     The first due card in the order of the API.
    /// </summary>
    private static readonly CardDto First = new() { Id = Guid.NewGuid(), Question = "first" };

    /// <summary>
    ///     The second due card in the order of the API.
    /// </summary>
    private static readonly CardDto Second = new() { Id = Guid.NewGuid(), Question = "second" };

    /// <summary>
    ///     The third due card in the order of the API.
    /// </summary>
    private static readonly CardDto Third = new() { Id = Guid.NewGuid(), Question = "third" };

    /// <summary>
    ///     Verifies that no card is selected if no card is due.
    /// </summary>
    [Fact]
    public void Select_WithoutDueCards_ReturnsNull()
    {
        CardDto? card = NextCardSelector.Select([], Guid.NewGuid());

        Assert.Null(card);
    }

    /// <summary>
    ///     Verifies that a session starts with the first due card.
    /// </summary>
    [Fact]
    public void Select_WithoutPreviousCard_ReturnsFirstCard()
    {
        CardDto? card = NextCardSelector.Select([First, Second, Third], null);

        Assert.Same(First, card);
    }

    /// <summary>
    ///     Verifies that the card after the previous card is selected, so a wrongly answered card does not come back
    ///     immediately while other cards are due.
    /// </summary>
    [Fact]
    public void Select_WithPreviousCardInTheMiddle_ReturnsFollowingCard()
    {
        CardDto? card = NextCardSelector.Select([First, Second, Third], Second.Id);

        Assert.Same(Third, card);
    }

    /// <summary>
    ///     Verifies that the selection starts again with the first card after the last card.
    /// </summary>
    [Fact]
    public void Select_WithLastCardAsPreviousCard_ReturnsFirstCard()
    {
        CardDto? card = NextCardSelector.Select([First, Second, Third], Third.Id);

        Assert.Same(First, card);
    }

    /// <summary>
    ///     Verifies that the first card is selected if the previous card is no longer due, for example after a
    ///     correct answer.
    /// </summary>
    [Fact]
    public void Select_WithPreviousCardNoLongerDue_ReturnsFirstCard()
    {
        CardDto? card = NextCardSelector.Select([First, Second], Guid.NewGuid());

        Assert.Same(First, card);
    }

    /// <summary>
    ///     Verifies that a wrongly answered card that is the only due card comes back.
    /// </summary>
    [Fact]
    public void Select_WithOnlyThePreviousCardDue_ReturnsSameCard()
    {
        CardDto? card = NextCardSelector.Select([First], First.Id);

        Assert.Same(First, card);
    }
}
