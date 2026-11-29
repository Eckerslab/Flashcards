using Flashcards.Domain.Model;

namespace Flashcards.Application.Tests.Fakes;

/// <summary>
///     Represents an in-memory data store that is shared by the fake repositories, so that the card repository can
///     check the ownership of a card through its box, like the real repository does with a subquery.
/// </summary>
internal sealed class FakeStore
{
    /// <summary>
    ///     Gets the boxes held in memory.
    /// </summary>
    public List<BoxModel> Boxes { get; } = [];

    /// <summary>
    ///     Gets the cards held in memory.
    /// </summary>
    public List<CardModel> Cards { get; } = [];

    /// <summary>
    ///     Creates a box for a user and adds it directly to the store, without going through a service.
    /// </summary>
    /// <param name="userId">The identifier of the user who owns the box.</param>
    /// <param name="name">The display name of the box.</param>
    /// <returns>The added box.</returns>
    public BoxModel AddBox(string userId, string name = "Networking")
    {
        BoxModel box = new BoxModel(name, userId);
        Boxes.Add(box);
        return box;
    }

    /// <summary>
    ///     Creates a card in a box and adds it directly to the store, without going through a service.
    /// </summary>
    /// <param name="box">The box the card belongs to.</param>
    /// <param name="dueDate">The date on which the card is due.</param>
    /// <param name="question">The question shown on the front of the card.</param>
    /// <returns>The added card.</returns>
    public CardModel AddCard(BoxModel box, DateOnly dueDate, string question = "What is TCP?")
    {
        CardModel card = new CardModel(box.Id, question, "Transmission Control Protocol", dueDate);
        Cards.Add(card);
        return card;
    }
}
