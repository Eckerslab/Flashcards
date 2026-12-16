using Flashcards.Contracts.ModelDtos;
using Flashcards.Web.ApiClients;
using Flashcards.Web.Learning;
using Flashcards.Web.Mapping;
using Flashcards.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Web.Controllers;

/// <summary>
///     Provides the study page of a box: the due cards are shown one after another, the answer can be revealed and
///     the card is marked as known or not known. The page keeps no session state. After every answer it redirects to
///     itself (Post-Redirect-Get) and loads the due cards again, so a wrongly answered card, which is due again today,
///     comes back automatically.
/// </summary>
/// <param name="boxApiClient">The client for the box endpoints of the API.</param>
/// <param name="studyApiClient">The client for the study endpoints of the API.</param>
public class LearnController(IBoxApiClient boxApiClient, IStudyApiClient studyApiClient) : Controller
{
    /// <summary>
    ///     The <see cref="Controller.TempData" /> key of the feedback on the previous answer shown after a redirect.
    /// </summary>
    public const string StatusMessageKey = "StatusMessage";

    /// <summary>
    ///     The feedback shown when a card was answered that is no longer due, for example after a double click or in
    ///     a second tab.
    /// </summary>
    public const string NotDueMessage = "Diese Karte war schon beantwortet und ist heute nicht mehr fällig.";

    /// <summary>
    ///     The feedback shown after a wrong answer.
    /// </summary>
    public const string WrongAnswerMessage = "Nicht gewusst. Die Karte kommt heute noch einmal.";

    /// <summary>
    ///     Shows the next due card of a box, or a completion view if no card is due today.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="after">
    ///     The unique identifier of the card answered last, or <c>null</c> at the start. The card after it is shown
    ///     next. A manipulated value only changes the order, never which cards can be answered.
    /// </param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The study view, or 404 if the box does not exist or belongs to another user.</returns>
    [HttpGet("Learn/{boxId:guid}")]
    public async Task<IActionResult> Index(Guid boxId, Guid? after, CancellationToken cancellationToken)
    {
        ApiResult<BoxDto> boxResult = await boxApiClient.GetAsync(boxId, cancellationToken);
        if (!boxResult.IsSuccess)
            return NotFound();

        ApiResult<IReadOnlyList<CardDto>> dueCardsResult =
            await studyApiClient.GetDueCardsAsync(boxId, cancellationToken);
        if (!dueCardsResult.IsSuccess)
            return NotFound();

        CardDto? nextCard = NextCardSelector.Select(dueCardsResult.Value, after);
        LearnViewModel learn = new()
        {
            BoxId = boxId,
            BoxName = boxResult.Value.Name,
            Card = nextCard?.ToLearnCard(),
            DueCount = dueCardsResult.Value.Count,
            StatusMessage = TempData[StatusMessageKey] as string
        };
        return View(learn);
    }

    /// <summary>
    ///     Records the answer to a card and redirects back to the study page, which then shows the next due card.
    /// </summary>
    /// <param name="boxId">
    ///     The unique identifier of the box. It is only used to navigate back to the study page and is never sent to
    ///     the API.
    /// </param>
    /// <param name="form">The submitted answer.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>
    ///     A redirect to the study page, also if the card was no longer due; 400 if the form is incomplete; 404 if
    ///     the card does not exist or its box belongs to another user.
    /// </returns>
    [HttpPost("Learn/{boxId:guid}/Answer")]
    public async Task<IActionResult> Answer(Guid boxId, AnswerFormViewModel form,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid || form.CardId is null || form.IsCorrect is null)
            return BadRequest();

        Guid cardId = form.CardId.Value;
        ApiResult<CardDto> result = await studyApiClient.AnswerAsync(cardId, form.IsCorrect.Value, cancellationToken);

        switch (result.Error)
        {
            case ApiError.None:
                TempData[StatusMessageKey] = form.IsCorrect.Value
                    ? $"Gewusst. Nächste Wiederholung am {result.Value!.DueDate:dd.MM.yyyy}."
                    : WrongAnswerMessage;
                break;
            case ApiError.Conflict:
                TempData[StatusMessageKey] = NotDueMessage;
                break;
            case ApiError.NotFound:
                return NotFound();
            default:
                return BadRequest();
        }

        return RedirectToAction(nameof(Index), new { boxId, after = cardId });
    }
}
