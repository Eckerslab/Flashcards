using System.Net.Mime;
using Flashcards.Api.CurrentDate;
using Flashcards.Api.CurrentUser;
using Flashcards.Api.Extensions;
using Flashcards.Application.Common;
using Flashcards.Application.Services;
using Flashcards.Contracts.ModelDtos;
using Flashcards.Domain.Model;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Api.Controllers;

/// <summary>
///     Provides the REST endpoints for studying the cards of the current user: the due cards of a box are listed
///     (<c>api/boxes/{boxId}/due-cards</c>) and answers to a card are recorded (<c>api/cards/{cardId}/answers</c>).
///     The current date always comes from <see cref="ICurrentDate" />, never from the request.
///     The controller only handles HTTP concerns; the use cases live in <see cref="StudyService" />.
/// </summary>
/// <param name="studyService">The service that runs the study use cases.</param>
/// <param name="currentUser">The user who sends the current request.</param>
/// <param name="currentDate">The source of the current date, against which due dates are compared.</param>
[ApiController]
[Route("api")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
public class StudyController(StudyService studyService, ICurrentUser currentUser, ICurrentDate currentDate)
    : ControllerBase
{
    /// <summary>
    ///     Gets all cards of a box of the current user that are due today, including overdue cards, sorted by due date.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The due cards of the box.</returns>
    /// <response code="200">The due cards of the box (an empty list if no card is due).</response>
    /// <response code="404">The box does not exist or belongs to another user.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpGet("boxes/{boxId:guid}/due-cards")]
    [ProducesResponseType<IReadOnlyList<CardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<IReadOnlyList<CardDto>>> GetDueCards(Guid boxId,
        CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<Card>> result = await studyService.GetDueCardsAsync(boxId, currentUser.UserId,
            currentDate.Today, cancellationToken);
        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        List<CardDto> cardDtos = result.Value.Select(card => card.ToDto()).ToList();
        return Ok(cardDtos);
    }

    /// <summary>
    ///     Records an answer to a due card of the current user. Each call records a new answer, so the request is not
    ///     idempotent.
    /// </summary>
    /// <param name="cardId">The unique identifier of the card.</param>
    /// <param name="request">Whether the card was answered correctly.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The card with its new learning level and due date.</returns>
    /// <response code="200">The card with its new learning level and due date.</response>
    /// <response code="400">The request body is missing or invalid, for example without <c>isCorrect</c>.</response>
    /// <response code="404">The card does not exist or its box belongs to another user.</response>
    /// <response code="409">The card is not due today.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpPost("cards/{cardId:guid}/answers")]
    [ProducesResponseType<CardDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<CardDto>> AnswerCard(Guid cardId, AnswerCardRequestDto request,
        CancellationToken cancellationToken)
    {
        Result<Card> result = await studyService.AnswerAsync(cardId, request.IsCorrect, currentUser.UserId,
            currentDate.Today, cancellationToken);

        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        return Ok(result.Value.ToDto());
    }
}
