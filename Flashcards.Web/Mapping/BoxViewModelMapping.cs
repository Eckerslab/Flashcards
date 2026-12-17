using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ViewModels;

namespace Flashcards.Web.Mapping;

/// <summary>
///     Provides extension methods to convert between the box DTOs of the API and the view models of the pages. If the
///     API changes, only this class has to be adapted, not the views.
/// </summary>
public static class BoxViewModelMapping
{
    /// <summary>
    ///     Converts a box of the API into a row of the box list.
    /// </summary>
    /// <param name="box">The box returned by the API.</param>
    /// <returns>The row of the box list.</returns>
    public static BoxListItemViewModel ToListItem(this BoxDto box)
    {
        return new BoxListItemViewModel
        {
            Id = box.Id,
            Name = box.Name
        };
    }

    /// <summary>
    ///     Converts a box of the API into a form that is prefilled with its current name.
    /// </summary>
    /// <param name="box">The box returned by the API.</param>
    /// <returns>The prefilled form.</returns>
    public static BoxFormViewModel ToForm(this BoxDto box)
    {
        return new BoxFormViewModel
        {
            Id = box.Id,
            Name = box.Name
        };
    }

    /// <summary>
    ///     Converts a box of the API into the page that asks for confirmation before it is deleted.
    /// </summary>
    /// <param name="box">The box returned by the API.</param>
    /// <returns>The view model of the confirmation page.</returns>
    public static BoxDeleteViewModel ToDeleteConfirmation(this BoxDto box)
    {
        return new BoxDeleteViewModel
        {
            Id = box.Id,
            Name = box.Name
        };
    }

    /// <summary>
    ///     Converts the submitted form into the request for the API.
    /// </summary>
    /// <param name="form">The submitted form.</param>
    /// <returns>The request for creating or renaming the box.</returns>
    public static BoxRequestDto ToRequest(this BoxFormViewModel form)
    {
        return new BoxRequestDto
        {
            Name = form.Name
        };
    }
}
