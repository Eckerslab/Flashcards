using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ViewModels;

namespace Flashcards.Web.Mapping;

/// <summary>
///     Provides extension methods to convert between the card DTOs of the API and the view models of the pages. If
///     the API changes, only this class has to be adapted, not the views.
/// </summary>
public static class CardViewModelMapping
{
    /// <summary>
    ///     Converts a card of the API into a row of the card list.
    /// </summary>
    /// <param name="card">The card returned by the API.</param>
    /// <returns>The row of the card list.</returns>
    public static CardListItemViewModel ToListItem(this CardDto card)
    {
        return new CardListItemViewModel
        {
            Id = card.Id,
            Question = card.Question,
            Answer = card.Answer,
            DueDate = card.DueDate
        };
    }

    /// <summary>
    ///     Converts a card of the API into a form that is prefilled with its current question and answer.
    /// </summary>
    /// <param name="card">The card returned by the API.</param>
    /// <returns>The prefilled form.</returns>
    public static CardFormViewModel ToForm(this CardDto card)
    {
        return new CardFormViewModel
        {
            Id = card.Id,
            BoxId = card.BoxId,
            Question = card.Question,
            Answer = card.Answer
        };
    }

    /// <summary>
    ///     Converts a card of the API into the page that asks for confirmation before it is deleted.
    /// </summary>
    /// <param name="card">The card returned by the API.</param>
    /// <returns>The view model of the confirmation page.</returns>
    public static CardDeleteViewModel ToDeleteConfirmation(this CardDto card)
    {
        return new CardDeleteViewModel
        {
            Id = card.Id,
            BoxId = card.BoxId,
            Question = card.Question,
            Answer = card.Answer
        };
    }

    /// <summary>
    ///     Converts the submitted form into the request for the API.
    /// </summary>
    /// <param name="form">The submitted form.</param>
    /// <returns>The request for creating or editing the card.</returns>
    public static CardRequestDto ToRequest(this CardFormViewModel form)
    {
        return new CardRequestDto
        {
            Question = form.Question,
            Answer = form.Answer
        };
    }
}
