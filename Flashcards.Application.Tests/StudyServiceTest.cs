using Flashcards.Application.Common;
using Flashcards.Application.Services;
using Flashcards.Application.Tests.Fakes;
using Flashcards.Domain.Model;

namespace Flashcards.Application.Tests;

/// <summary>
///     Contains unit tests for the <see cref="StudyService" /> class. Every test gets a new in-memory store.
/// </summary>
public class StudyServiceTest
{
    private readonly FakeStore store = new FakeStore();
    private readonly StudyService service;

    /// <summary>
    ///     Initializes a new instance of the <see cref="StudyServiceTest" /> class with a service that works on a new
    ///     in-memory store.
    /// </summary>
    public StudyServiceTest()
    {
        service = new StudyService(new FakeBoxRepository(store), new FakeCardRepository(store));
    }

    /// <summary>
    ///     Verifies that only cards due today or earlier are returned, the most overdue card first.
    /// </summary>
    [Fact]
    public async Task GetDueCardsAsync_OwnBox_ReturnsOnlyDueCardsSortedByDueDate()
    {
        Box box = store.AddBox(TestData.UserA);
        Card dueToday = store.AddCard(box, TestData.Today);
        store.AddCard(box, TestData.Today.AddDays(1));
        Card overdue = store.AddCard(box, TestData.Today.AddDays(-2));

        Result<IReadOnlyList<Card>> result = await service.GetDueCardsAsync(box.Id, TestData.UserA, TestData.Today);

        Assert.True(result.IsSuccess);
        Assert.Equal(new Card[] { overdue, dueToday }, result.Value);
    }

    /// <summary>
    ///     Verifies that a user gets no due cards from a box of another user.
    /// </summary>
    [Fact]
    public async Task GetDueCardsAsync_BoxOfOtherUser_ReturnsNotFound()
    {
        Box box = store.AddBox(TestData.UserB);
        store.AddCard(box, TestData.Today);

        Result<IReadOnlyList<Card>> result = await service.GetDueCardsAsync(box.Id, TestData.UserA, TestData.Today);

        Assert.Equal(ResultError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that a correct answer on a due card is passed to the domain and the changed card is returned.
    /// </summary>
    [Fact]
    public async Task AnswerAsync_CorrectAndDue_RaisesLevel()
    {
        Box box = store.AddBox(TestData.UserA);
        Card card = store.AddCard(box, TestData.Today);

        Result<Card> result = await service.AnswerAsync(card.Id, true, TestData.UserA, TestData.Today);

        Assert.True(result.IsSuccess);
        Assert.Same(card, result.Value);
        Assert.Equal(1, result.Value.Level);
        Assert.Equal(TestData.Today.AddDays(1), result.Value.DueDate);
    }

    /// <summary>
    ///     Verifies that a user cannot answer a card in a box of another user and its learning state is kept.
    /// </summary>
    [Fact]
    public async Task AnswerAsync_CardOfOtherUser_ReturnsNotFoundAndKeepsLearningState()
    {
        Box box = store.AddBox(TestData.UserB);
        Card card = store.AddCard(box, TestData.Today);

        Result<Card> result = await service.AnswerAsync(card.Id, true, TestData.UserA, TestData.Today);

        Assert.Equal(ResultError.NotFound, result.Error);
        Assert.Equal(0, card.Level);
        Assert.Equal(TestData.Today, card.DueDate);
        Assert.Null(card.LastAnsweredOn);
    }

    /// <summary>
    ///     Verifies that answering a card that does not exist returns not found.
    /// </summary>
    [Fact]
    public async Task AnswerAsync_UnknownCard_ReturnsNotFound()
    {
        Result<Card> result = await service.AnswerAsync(Guid.NewGuid(), true, TestData.UserA, TestData.Today);

        Assert.Equal(ResultError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that a card that is not due yet is rejected with not due instead of an exception
    ///     and its learning state is kept.
    /// </summary>
    [Fact]
    public async Task AnswerAsync_NotDue_ReturnsNotDueAndKeepsLearningState()
    {
        Box box = store.AddBox(TestData.UserA);
        DateOnly tomorrow = TestData.Today.AddDays(1);
        Card card = store.AddCard(box, tomorrow);

        Result<Card> result = await service.AnswerAsync(card.Id, true, TestData.UserA, TestData.Today);

        Assert.Equal(ResultError.NotDue, result.Error);
        Assert.Equal(0, card.Level);
        Assert.Equal(tomorrow, card.DueDate);
        Assert.Null(card.LastAnsweredOn);
    }
}
