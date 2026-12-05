using Flashcards.Contracts.ModelDtos;
using Flashcards.Domain.Model;

namespace Flashcards.Api.Extensions;

/// <summary>
///     Maps card entities to the data transfer objects that the API returns.
/// </summary>
public static class CardMapping
{
    /// <summary>
    ///     Creates the data transfer object for a card, including its learning state.
    /// </summary>
    /// <param name="card">The card to map.</param>
    /// <returns>The data transfer object that holds the content and the learning state of the card.</returns>
    public static CardDto ToDto(this Card card)
    {
        return new CardDto
        {
            Id = card.Id,
            BoxId = card.BoxId,
            Question = card.Question,
            Answer = card.Answer,
            Level = card.Level,
            DueDate = card.DueDate,
            LastAnsweredOn = card.LastAnsweredOn,
            LastAnswerWasCorrect = card.LastAnswerWasCorrect
        };
    }
}
