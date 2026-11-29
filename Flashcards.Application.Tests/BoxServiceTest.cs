using Flashcards.Application.Common;
using Flashcards.Application.Services;
using Flashcards.Application.Tests.Fakes;
using Flashcards.Domain.Model;

namespace Flashcards.Application.Tests;

/// <summary>
///     Contains unit tests for the <see cref="BoxService" /> class. Every test gets a new in-memory store.
/// </summary>
public class BoxServiceTest
{
    private readonly FakeStore store = new FakeStore();
    private readonly BoxService service;

    /// <summary>
    ///     Initializes a new instance of the <see cref="BoxServiceTest" /> class with a service that works on a new
    ///     in-memory store.
    /// </summary>
    public BoxServiceTest()
    {
        service = new BoxService(new FakeBoxRepository(store));
    }

    /// <summary>
    ///     Verifies that creating a box saves it for the calling user.
    /// </summary>
    [Fact]
    public async Task CreateAsync_ValidName_AddsBoxForUser()
    {
        BoxModel box = await service.CreateAsync("Networking", TestData.UserA);

        BoxModel saved = Assert.Single(store.Boxes);
        Assert.Same(box, saved);
        Assert.Equal("Networking", saved.Name);
        Assert.Equal(TestData.UserA, saved.UserId);
    }

    /// <summary>
    ///     Verifies that an empty or too long name is rejected by the domain and no box is saved.
    /// </summary>
    /// <param name="nameLength">The length of the name, where 0 means an empty name.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(BoxModel.MaxNameLength + 1)]
    public async Task CreateAsync_InvalidName_ThrowsArgumentException(int nameLength)
    {
        string name = new string('a', nameLength);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(name, TestData.UserA));

        Assert.Empty(store.Boxes);
    }

    /// <summary>
    ///     Verifies that the owner can rename a box.
    /// </summary>
    [Fact]
    public async Task RenameAsync_OwnBox_ChangesName()
    {
        BoxModel box = store.AddBox(TestData.UserA, "Old");

        Result result = await service.RenameAsync(box.Id, "New", TestData.UserA);

        Assert.True(result.IsSuccess);
        Assert.Equal("New", box.Name);
    }

    /// <summary>
    ///     Verifies that a user cannot rename a box of another user and the box keeps its name.
    /// </summary>
    [Fact]
    public async Task RenameAsync_BoxOfOtherUser_ReturnsNotFoundAndKeepsName()
    {
        BoxModel box = store.AddBox(TestData.UserB, "Old");

        Result result = await service.RenameAsync(box.Id, "New", TestData.UserA);

        Assert.Equal(ResultError.NotFound, result.Error);
        Assert.Equal("Old", box.Name);
    }

    /// <summary>
    ///     Verifies that renaming a box that does not exist returns not found.
    /// </summary>
    [Fact]
    public async Task RenameAsync_UnknownBox_ReturnsNotFound()
    {
        Result result = await service.RenameAsync(Guid.NewGuid(), "New", TestData.UserA);

        Assert.Equal(ResultError.NotFound, result.Error);
    }

    /// <summary>
    ///     Verifies that an empty or too long name is rejected by the domain and the box keeps its name.
    /// </summary>
    /// <param name="nameLength">The length of the name, where 0 means an empty name.</param>
    [Theory]
    [InlineData(0)]
    [InlineData(BoxModel.MaxNameLength + 1)]
    public async Task RenameAsync_InvalidName_ThrowsArgumentExceptionAndKeepsName(int nameLength)
    {
        BoxModel box = store.AddBox(TestData.UserA, "Old");
        string name = new string('a', nameLength);

        await Assert.ThrowsAsync<ArgumentException>(() => service.RenameAsync(box.Id, name, TestData.UserA));

        Assert.Equal("Old", box.Name);
    }

    /// <summary>
    ///     Verifies that the owner can delete a box and its cards are deleted with it.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_OwnBox_RemovesBoxAndItsCards()
    {
        BoxModel box = store.AddBox(TestData.UserA);
        store.AddCard(box, TestData.Today);

        Result result = await service.DeleteAsync(box.Id, TestData.UserA);

        Assert.True(result.IsSuccess);
        Assert.Empty(store.Boxes);
        Assert.Empty(store.Cards);
    }

    /// <summary>
    ///     Verifies that a user cannot delete a box of another user and the box and its cards still exist.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_BoxOfOtherUser_ReturnsNotFoundAndKeepsBox()
    {
        BoxModel box = store.AddBox(TestData.UserB);
        CardModel card = store.AddCard(box, TestData.Today);

        Result result = await service.DeleteAsync(box.Id, TestData.UserA);

        Assert.Equal(ResultError.NotFound, result.Error);
        Assert.Contains(box, store.Boxes);
        Assert.Contains(card, store.Cards);
    }

    /// <summary>
    ///     Verifies that the box list only contains the boxes of the calling user, sorted by name.
    /// </summary>
    [Fact]
    public async Task GetAllAsync_BoxesOfTwoUsers_ReturnsOnlyOwnBoxesSortedByName()
    {
        BoxModel second = store.AddBox(TestData.UserA, "Networking");
        store.AddBox(TestData.UserB, "Biology");
        BoxModel first = store.AddBox(TestData.UserA, "Databases");

        IReadOnlyList<BoxModel> boxes = await service.GetAllAsync(TestData.UserA);

        Assert.Equal(new BoxModel[] { first, second }, boxes);
    }

    /// <summary>
    ///     Verifies that the owner can get a single box.
    /// </summary>
    [Fact]
    public async Task GetAsync_OwnBox_ReturnsBox()
    {
        BoxModel box = store.AddBox(TestData.UserA);

        Result<BoxModel> result = await service.GetAsync(box.Id, TestData.UserA);

        Assert.True(result.IsSuccess);
        Assert.Same(box, result.Value);
    }

    /// <summary>
    ///     Verifies that a user cannot get a box of another user.
    /// </summary>
    [Fact]
    public async Task GetAsync_BoxOfOtherUser_ReturnsNotFound()
    {
        BoxModel box = store.AddBox(TestData.UserB);

        Result<BoxModel> result = await service.GetAsync(box.Id, TestData.UserA);

        Assert.Equal(ResultError.NotFound, result.Error);
        Assert.Null(result.Value);
    }
}
