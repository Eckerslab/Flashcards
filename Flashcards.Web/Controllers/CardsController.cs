using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;
using Flashcards.Web.Extensions;
using Flashcards.Web.Mapping;
using Flashcards.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Web.Controllers;

/// <summary>
///     Provides the pages to list, create, edit and delete the cards of a box. The routes mirror the card endpoints of
///     the API: pages that need the box contain it in the route, pages of a single card only contain the card. Every
///     successful POST redirects to the card list of the box (Post-Redirect-Get).
/// </summary>
/// <param name="boxApiClient">The client for the box endpoints of the API.</param>
/// <param name="cardApiClient">The client for the card endpoints of the API.</param>
public class CardsController(IBoxApiClient boxApiClient, ICardApiClient cardApiClient) : Controller
{
    /// <summary>
    ///     The <see cref="Controller.TempData" /> key of the confirmation shown on the list after a redirect.
    /// </summary>
    public const string StatusMessageKey = "StatusMessage";

    /// <summary>
    ///     Shows all cards of a box together with the name of the box and the confirmation of the previous action, if
    ///     any.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The card list view, or 404 if the box does not exist or belongs to another user.</returns>
    [HttpGet("Boxes/{boxId:guid}/Cards")]
    public async Task<IActionResult> Index(Guid boxId, CancellationToken cancellationToken)
    {
        ApiResult<BoxDto> boxResult = await boxApiClient.GetAsync(boxId, cancellationToken);
        if (!boxResult.IsSuccess)
            return NotFound();

        ApiResult<IReadOnlyList<CardDto>> cardsResult = await cardApiClient.GetByBoxAsync(boxId, cancellationToken);
        if (!cardsResult.IsSuccess)
            return NotFound();

        CardListViewModel cardList = new()
        {
            BoxId = boxId,
            BoxName = boxResult.Value.Name,
            Cards = cardsResult.Value.Select(card => card.ToListItem()).ToList(),
            StatusMessage = TempData[StatusMessageKey] as string
        };
        return View(cardList);
    }

    /// <summary>
    ///     Shows the empty form for a new card in a box.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The create view, or 404 if the box does not exist or belongs to another user.</returns>
    [HttpGet("Boxes/{boxId:guid}/Cards/Create")]
    public async Task<IActionResult> Create(Guid boxId, CancellationToken cancellationToken)
    {
        ApiResult<BoxDto> boxResult = await boxApiClient.GetAsync(boxId, cancellationToken);
        if (!boxResult.IsSuccess)
            return NotFound();

        return View(new CardFormViewModel { BoxId = boxId });
    }

    /// <summary>
    ///     Creates a new card in a box from the submitted form.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="form">The submitted form.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     A redirect to the card list on success, the form again with the errors at the matching field, or 404 if the
    ///     box does not exist or belongs to another user.
    /// </returns>
    [HttpPost("Boxes/{boxId:guid}/Cards/Create")]
    public async Task<IActionResult> Create(Guid boxId, CardFormViewModel form, CancellationToken cancellationToken)
    {
        form.BoxId = boxId;
        if (!ModelState.IsValid)
            return View(form);

        ApiResult<CardDto> result = await cardApiClient.CreateAsync(boxId, form.ToRequest(), cancellationToken);
        if (!result.IsSuccess)
            return Failure(result.Error, result.ValidationErrors, form);

        TempData[StatusMessageKey] = "Die Karte wurde angelegt.";
        return RedirectToCardList(boxId);
    }

    /// <summary>
    ///     Shows the form to edit a card, prefilled with its current question and answer.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The edit view, or 404 if the card does not exist or its box belongs to another user.</returns>
    [HttpGet("Cards/Edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        ApiResult<CardDto> result = await cardApiClient.GetAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return NotFound();

        return View(result.Value.ToForm());
    }

    /// <summary>
    ///     Changes the question and answer of a card with the values from the submitted form.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <param name="form">The submitted form. Its box is only used to navigate back to the card list.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     A redirect to the card list on success, the form again with the errors at the matching field, or 404 if the
    ///     card does not exist or its box belongs to another user.
    /// </returns>
    [HttpPost("Cards/Edit/{id:guid}")]
    public async Task<IActionResult> Edit(Guid id, CardFormViewModel form, CancellationToken cancellationToken)
    {
        form.Id = id;
        if (!ModelState.IsValid)
            return View(form);

        ApiResult result = await cardApiClient.EditAsync(id, form.ToRequest(), cancellationToken);
        if (!result.IsSuccess)
            return Failure(result.Error, result.ValidationErrors, form);

        TempData[StatusMessageKey] = "Die Karte wurde gespeichert.";
        return RedirectToCardList(form.BoxId);
    }

    /// <summary>
    ///     Shows the page that asks for confirmation before a card is deleted. It only reads, so opening it by a link
    ///     preview or a crawler deletes nothing.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The confirmation view, or 404 if the card does not exist or its box belongs to another user.</returns>
    [HttpGet("Cards/Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        ApiResult<CardDto> result = await cardApiClient.GetAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return NotFound();

        return View(result.Value.ToDeleteConfirmation());
    }

    /// <summary>
    ///     Deletes a card after the user confirmed it. Only reachable by POST, so it is protected by the antiforgery
    ///     filter and cannot be triggered by a link preview or a crawler.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <param name="boxId">
    ///     The unique identifier of the box the card belongs to. It is only used to navigate back to the card list and
    ///     is never sent to the API.
    /// </param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     A redirect to the card list on success, or 404 if the card does not exist or its box belongs to another
    ///     user.
    /// </returns>
    [HttpPost("Cards/Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, Guid boxId, CancellationToken cancellationToken)
    {
        ApiResult result = await cardApiClient.DeleteAsync(id, cancellationToken);
        if (!result.IsSuccess)
            return NotFound();

        TempData[StatusMessageKey] = "Die Karte wurde gelöscht.";
        return RedirectToCardList(boxId);
    }

    /// <summary>
    ///     Redirects to the card list of a box.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <returns>The redirect to the card list.</returns>
    private RedirectToActionResult RedirectToCardList(Guid boxId)
    {
        return RedirectToAction(nameof(Index), new { boxId });
    }

    /// <summary>
    ///     Turns a failed form submission into a response: 404 if the box or card was not found, otherwise the form
    ///     again with the field errors of the API.
    /// </summary>
    /// <param name="error">The reason why the API call did not succeed.</param>
    /// <param name="validationErrors">The field errors returned by the API.</param>
    /// <param name="form">The submitted form.</param>
    /// <returns>The response for the failed submission.</returns>
    private IActionResult Failure(ApiError error, IReadOnlyDictionary<string, string[]> validationErrors,
        CardFormViewModel form)
    {
        if (error == ApiError.NotFound)
            return NotFound();

        ModelState.AddApiValidationErrors(validationErrors, nameof(CardFormViewModel.Question),
            nameof(CardFormViewModel.Answer));
        return View(form);
    }
}
