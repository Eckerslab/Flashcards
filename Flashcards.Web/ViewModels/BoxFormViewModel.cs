using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the form for creating or renaming a box. The rules match the box entity, so most invalid input is
///     rejected before the API is called.
/// </summary>
public class BoxFormViewModel
{
    /// <summary>
    ///     The maximum number of characters allowed for the name of a box. It mirrors <c>Box.MaxNameLength</c> of the
    ///     domain, which the web application does not reference.
    /// </summary>
    public const int MaxNameLength = 100;

    /// <summary>
    ///     Gets or sets the unique identifier of the box when it is renamed, or <c>null</c> when it is created. It is
    ///     never bound from the form, because the identifier in the route is the one that counts.
    /// </summary>
    [BindNever]
    public Guid? Id { get; set; }

    /// <summary>
    ///     Gets or sets the display name of the box.
    /// </summary>
    [Display(Name = "Name")]
    [Required(ErrorMessage = "Bitte gib einen Namen ein.")]
    [MaxLength(MaxNameLength, ErrorMessage = "Der Name darf höchstens {1} Zeichen lang sein.")]
    public string Name { get; set; } = string.Empty;
}
