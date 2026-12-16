using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the form for creating or editing a card. The rules match the card entity, so most invalid input is
///     rejected before the API is called.
/// </summary>
public class CardFormViewModel
{
    /// <summary>
    ///     The maximum number of characters allowed for the question and the answer of a card. It mirrors
    ///     <c>Card.MaxTextLength</c> of the domain, which the web application does not reference.
    /// </summary>
    public const int MaxTextLength = 500;

    /// <summary>
    ///     Gets or sets the unique identifier of the card when it is edited, or <c>null</c> when it is created. It is
    ///     never bound from the form, because the identifier in the route is the one that counts.
    /// </summary>
    [BindNever]
    public Guid? Id { get; set; }

    /// <summary>
    ///     Gets or sets the unique identifier of the box the card belongs to. It is only used to navigate back to the
    ///     card list of the box and is never sent to the API, so a manipulated value can at most lead to a 404 page.
    /// </summary>
    public Guid BoxId { get; set; }

    /// <summary>
    ///     Gets or sets the question shown on the front of the card.
    /// </summary>
    [Display(Name = "Frage")]
    [Required(ErrorMessage = "Bitte gib eine Frage ein.")]
    [MaxLength(MaxTextLength, ErrorMessage = "Die Frage darf höchstens {1} Zeichen lang sein.")]
    public string Question { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the answer shown on the back of the card.
    /// </summary>
    [Display(Name = "Antwort")]
    [Required(ErrorMessage = "Bitte gib eine Antwort ein.")]
    [MaxLength(MaxTextLength, ErrorMessage = "Die Antwort darf höchstens {1} Zeichen lang sein.")]
    public string Answer { get; set; } = string.Empty;
}
