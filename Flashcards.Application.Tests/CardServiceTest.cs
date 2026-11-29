using Flashcards.Application.Common;
using Flashcards.Application.Services;
using Flashcards.Application.Tests.Fakes;
using Flashcards.Domain.Model;

namespace Flashcards.Application.Tests;

/// <summary>
///     Contains unit tests for the <see cref="CardService" /> class. Every test gets a new in-memory store.
/// </summary>
public class CardServiceTest
{
    private readonly FakeStore store = new FakeStore();
    private readonly CardService service;

    /// <summary>
    ///     Initializes a new instance of the <see cref="CardServiceTest" /> class with a service that works on a new
    ///     in-memory store.
    /// </summary>
    public CardServiceTest()
    {
        service = new CardService(new FakeBoxRepository(store), new FakeCardRepository(store));
    }

    /// <summary>
    ///     Verifies that the owner gets the cards of a box sorted by question, without the cards of other boxes.
    /// </summary>
    [Fact]
    public async Task GetByBoxAsync_OwnBox_ReturnsCardsOfBoxSortedByQuestion()
    {
        BoxModel box = store.AddBox(TestData.UserA);
        BoxModel otherBox = store.AddBox(TestData.UserA, "Databases");
        CardModel second = store.AddCard(box, TestData.Today, "What is UDP?");
        store.AddCard(otherBox, TestData.Today, "What is SQL?");
        CardModel first = store.AddCard(box, TestData.Today, "What is TCP?");

        Result<IReadOnlyList<CardModel>> result = await service.GetByBoxAsync(box.Id, TestData.UserA);

        Assert.True(result.IsSuccess);
        Assert.Equal(new CardModel[] { first, second }, result.Value);
    }

    /// <summary>
    ///     Verifies that a user cannot list the cards of a box of another user.
    /// </summary>
    [Fact]
    public async Task GetByBoxAsync_BoxOfOtherUser_ReturnsNotFound()
    {
        BoxModel box = store.AddBox(TestData.UserB);
        store.AddCard(box, TestData.Today);

        Result<IReadOnlyList<CardModel>> result = await service.GetByBoxAsync(box.Id, TestData.UserA);

        Assert.Equal(ResultError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that a new card is added to the box of the owner, starts at level 0 and is due on the passed date.
    /// </summary>
    [Fact]
    public async Task CreateAsync_OwnBox_AddsCardDueToday()
    {
        BoxModel box = store.AddBox(TestData.UserA);

        Result<CardModel> result =
            await service.CreateAsync(box.Id, "Question", "Answer", TestData.UserA, TestData.Today);

        Assert.True(result.IsSuccess);
        CardModel card = Assert.Single(store.Cards);
        Assert.Same(card, result.Value);
        Assert.Equal(box.Id, card.BoxId);
        Assert.Equal(0, card.Level);
        Assert.Equal(TestData.Today, card.DueDate);
    }

    /// <summary>
    ///     Verifies that a user cannot add a card to a box of another user.
    /// </summary>
    [Fact]
    public async Task CreateAsync_BoxOfOtherUser_ReturnsNotFoundAndAddsNoCard()
    {
        BoxModel box = store.AddBox(TestData.UserB);

        Result<CardModel> result =
            await service.CreateAsync(box.Id, "Question", "Answer", TestData.UserA, TestData.Today);

        Assert.Equal(ResultError.NotFound, result.Error);
        Assert.Empty(store.Cards);
    }

    /// <summary>
    ///     Verifies that adding a card to a box that does not exist returns not found.
    /// </summary>
    [Fact]
    public async Task CreateAsync_UnknownBox_ReturnsNotFoundAndAddsNoCard()
    {
        Result<CardModel> result =
            await service.CreateAsync(Guid.NewGuid(), "Question", "Answer", TestData.UserA, TestData.Today);

        Assert.Equal(ResultError.NotFound, result.Error);
        Assert.Empty(store.Cards);
    }

    /// <summary>
    ///     Verifies that an empty or too long question or answer is rejected by the domain and no card is added.
    /// </summary>
    /// <param name="questionLength">The length of the question, where 0 means an empty question.</param>
    /// <param name="answerLength">The length of the answer, where 0 means an empty answer.</param>
    [Theory]
    [InlineData(0, 10)]
    [InlineData(10, 0)]
    [InlineData(CardModel.MaxTextLength + 1, 10)]
    [InlineData(10, CardModel.MaxTextLength + 1)]
    public async Task CreateAsync_InvalidText_ThrowsArgumentException(int questionLength, int answerLength)
    {
        BoxModel box = store.AddBox(TestData.UserA);
        string question = new string('q', questionLength);
        string answer = new string('a', answerLength);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(box.Id, question, answer, TestData.UserA, TestData.Today));

        Assert.Empty(store.Cards);
    }

    /// <summary>
    ///     Verifies that the owner can change the question and the answer and the learning state is kept.
    /// </summary>
    [Fact]
    public async Task EditAsync_OwnCard_ChangesTextAndKeepsLearningState()
    {
        BoxModel box = store.AddBox(TestData.UserA);
        CardModel card = store.AddCard(box, TestData.Today);
        card.RecordAnswer(true, TestData.Today);
        int level = card.Level;
        DateOnly dueDate = card.DueDate;

        Result result = await service.EditAsync(card.Id, "New question", "New answer", TestData.UserA);

        Assert.True(result.IsSuccess);
        Assert.Equal("New question", card.Question);
        Assert.Equal("New answer", card.Answer);
        Assert.Equal(level, card.Level);
        Assert.Equal(dueDate, card.DueDate);
    }

    /// <summary>
    ///     Verifies that a user cannot edit a card in a box of another user and the card keeps its text.
    /// </summary>
    [Fact]
    public async Task EditAsync_CardOfOtherUser_ReturnsNotFoundAndKeepsText()
    {
        BoxModel box = store.AddBox(TestData.UserB);
        CardModel card = store.AddCard(box, TestData.Today, "Old question");

        Result result = await service.EditAsync(card.Id, "New question", "New answer", TestData.UserA);

        Assert.Equal(ResultError.NotFound, result.Error);
        Assert.Equal("Old question", card.Question);
    }

    /// <summary>
    ///     Verifies that an empty question is rejected by the domain and the card keeps its text.
    /// </summary>
    [Fact]
    public async Task EditAsync_EmptyQuestion_ThrowsArgumentExceptionAndKeepsText()
    {
        BoxModel box = store.AddBox(TestData.UserA);
        CardModel card = store.AddCard(box, TestData.Today, "Old question");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.EditAsync(card.Id, "", "New answer", TestData.UserA));

        Assert.Equal("Old question", card.Question);
    }

    /// <summary>
    ///     Verifies that the owner can delete a card.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_OwnCard_RemovesCard()
    {
        BoxModel box = store.AddBox(TestData.UserA);
        CardModel card = store.AddCard(box, TestData.Today);

        Result result = await service.DeleteAsync(card.Id, TestData.UserA);

        Assert.True(result.IsSuccess);
        Assert.DoesNotContain(card, store.Cards);
    }

    /// <summary>
    ///     Verifies that a user cannot delete a card in a box of another user and the card still exists.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_CardOfOtherUser_ReturnsNotFoundAndKeepsCard()
    {
        BoxModel box = store.AddBox(TestData.UserB);
        CardModel card = store.AddCard(box, TestData.Today);

        Result result = await service.DeleteAsync(card.Id, TestData.UserA);

        Assert.Equal(ResultError.NotFound, result.Error);
        Assert.Contains(card, store.Cards);
    }
}
