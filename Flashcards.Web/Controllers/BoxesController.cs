using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;
using Flashcards.Web.Extensions;
using Flashcards.Web.Mapping;
using Flashcards.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Web.Controllers;

/// <summary>
///     Provides the pages to list, create, rename and delete the boxes of the current user. Every successful POST
///     redirects to the list (Post-Redirect-Get), so reloading the page never sends a form twice.
/// </summary>
/// <param name="boxApiClient">The client for the box endpoints of the API.</param>
public class BoxesController(IBoxApiClient boxApiClient) : Controller
{
    /// <summary>
    ///     The <see cref="Controller.TempData" /> key of the confirmation shown on the list after a redirect.
    /// </summary>
    public const string StatusMessageKey = "StatusMessage";

    /// <summary>
    ///     Shows all boxes of the current user together with the confirmation of the previous action, if any.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The box list view.</returns>
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        IReadOnlyList<BoxDto> boxes = await boxApiClient.GetAllAsync(cancellationToken);
        BoxListViewModel boxList = new()
        {
            Boxes = boxes.Select(box => box.ToListItem()).ToList(),
            StatusMessage = TempData[StatusMessageKey] as string
        };
        return View(boxList);
    }

    /// <summary>
    ///     Shows the empty form for a new box.
    /// </summary>
    /// <returns>The create view.</returns>
    [HttpGet]
    public IActionResult Create()
    {
        return View(new BoxFormViewModel());
    }

    /// <summary>
    ///     Creates a new box from the submitted form.
    /// </summary>
    /// <param name="form">The submitted form.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     A redirect to the list on success, otherwise the form again with the errors at the matching field.
    /// </returns>
    [HttpPost]
    public async Task<IActionResult> Create(BoxFormViewModel form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(form);

        ApiResult<BoxDto> result = await boxApiClient.CreateAsync(form.ToRequest(), cancellationToken);
        if (!result.IsSuccess)
            return Failure(result.Error, result.ValidationErrors, form);

        TempData[StatusMessageKey] = $"Die Box „{result.Value.Name}“ wurde angelegt.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    ///     Shows the form to rename a box, prefilled with its current name.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The rename view, or 404 if the box does not exist or belongs to another user.</returns>
    [HttpGet]
    public async Task<IActionResult> Rename(Guid id, CancellationToken cancellationToken)
    {
        ApiResult<BoxDto> result = await boxApiClient.GetAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return NotFound();

        return View(result.Value.ToForm());
    }

    /// <summary>
    ///     Renames a box with the name from the submitted form.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="form">The submitted form.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     A redirect to the list on success, the form again with the errors at the matching field, or 404 if the box
    ///     does not exist or belongs to another user.
    /// </returns>
    [HttpPost]
    public async Task<IActionResult> Rename(Guid id, BoxFormViewModel form, CancellationToken cancellationToken)
    {
        form.Id = id;
        if (!ModelState.IsValid)
            return View(form);

        ApiResult result = await boxApiClient.RenameAsync(id, form.ToRequest(), cancellationToken);
        if (!result.IsSuccess)
            return Failure(result.Error, result.ValidationErrors, form);

        TempData[StatusMessageKey] = $"Die Box heißt jetzt „{form.Name}“.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    ///     Shows the page that asks for confirmation before a box and all of its cards are deleted. It only reads, so
    ///     opening it by a link preview or a crawler deletes nothing.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The confirmation view, or 404 if the box does not exist or belongs to another user.</returns>
    [HttpGet]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        ApiResult<BoxDto> result = await boxApiClient.GetAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return NotFound();

        return View(result.Value.ToDeleteConfirmation());
    }

    /// <summary>
    ///     Deletes a box together with its cards after the user confirmed it. Only reachable by POST, so it is
    ///     protected by the antiforgery filter and cannot be triggered by a link preview or a crawler. It shares the
    ///     URL of the confirmation page, but needs its own name because both actions take the same parameters.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>A redirect to the list on success, or 404 if the box does not exist or belongs to another user.</returns>
    [HttpPost]
    [ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(Guid id, CancellationToken cancellationToken)
    {
        ApiResult result = await boxApiClient.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return NotFound();

        TempData[StatusMessageKey] = "Die Box wurde gelöscht.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    ///     Turns a failed form submission into a response: 404 if the box was not found, otherwise the form again
    ///     with the field errors of the API.
    /// </summary>
    /// <param name="error">The reason why the API call did not succeed.</param>
    /// <param name="validationErrors">The field errors returned by the API.</param>
    /// <param name="form">The submitted form.</param>
    /// <returns>The response for the failed submission.</returns>
    private IActionResult Failure(ApiError error, IReadOnlyDictionary<string, string[]> validationErrors,
        BoxFormViewModel form)
    {
        if (error == ApiError.NotFound)
            return NotFound();

        ModelState.AddApiValidationErrors(validationErrors, nameof(BoxFormViewModel.Name));
        return View(form);
    }
}
