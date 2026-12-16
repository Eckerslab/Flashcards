using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ViewModels;

namespace Flashcards.Web.Mapping;

/// <summary>
///     Provides extension methods to convert the card DTOs of the API into the view models of the study page.
/// </summary>
public static class LearnViewModelMapping
{
    /// <summary>
    ///     Converts a card of the API into the card shown on the study page.
    /// </summary>
    /// <param name="card">The card returned by the API.</param>
    /// <returns>The card to study.</returns>
    public static LearnCardViewModel ToLearnCard(this CardDto card)
    {
        return new LearnCardViewModel
        {
            Id = card.Id,
            Question = card.Question,
            Answer = card.Answer
        };
    }
}
