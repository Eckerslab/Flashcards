using System.ComponentModel.DataAnnotations;

namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the answer form of the study page. Both values are nullable and required, so that a missing value
///     is rejected instead of being bound as an empty identifier or as a wrong answer.
/// </summary>
public class AnswerFormViewModel
{
    /// <summary>
    ///     Gets or sets the unique identifier of the answered card.
    /// </summary>
    [Required]
    public Guid? CardId { get; set; }

    /// <summary>
    ///     Gets or sets whether the card was answered correctly.
    /// </summary>
    [Required]
    public bool? IsCorrect { get; set; }
}
