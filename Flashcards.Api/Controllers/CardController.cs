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
///     Provides the REST endpoints for the cards of the current user. Cards are listed and created through their box
///     (<c>api/boxes/{boxId}/cards</c>) and addressed individually by their own id (<c>api/cards/{id}</c>).
///     The controller only handles HTTP concerns; the use cases live in <see cref="CardService" />.
/// </summary>
/// <param name="cardService">The service that runs the card use cases.</param>
/// <param name="currentUser">The user who sends the current request.</param>
/// <param name="currentDate">The source of the current date, on which new cards are due.</param>
[ApiController]
[Route("api")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
public class CardController(CardService cardService, ICurrentUser currentUser, ICurrentDate currentDate)
    : ControllerBase
{
    /// <summary>
    ///     Gets all cards of a box of the current user.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The cards of the box.</returns>
    /// <response code="200">The cards of the box (an empty list if the box has no cards).</response>
    /// <response code="404">The box does not exist or belongs to another user.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpGet("boxes/{boxId:guid}/cards")]
    [ProducesResponseType<IReadOnlyList<CardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<IReadOnlyList<CardDto>>> GetCardsOfBox(Guid boxId,
        CancellationToken cancellationToken)
    {
        Result<IReadOnlyList<Card>> result =
            await cardService.GetByBoxAsync(boxId, currentUser.UserId, cancellationToken);
        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        List<CardDto> cardDtos = result.Value.Select(card => card.ToDto()).ToList();
        return Ok(cardDtos);
    }

    /// <summary>
    ///     Creates a new card in a box of the current user. The new card is due today.
    /// </summary>
    /// <param name="boxId">The unique identifier of the box the card is added to.</param>
    /// <param name="request">The question and the answer of the new card.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The created card.</returns>
    /// <response code="201">The created card, with a Location header that points to the card.</response>
    /// <response code="400">
    ///     The request body is missing or invalid, for example an empty or too long question or answer.
    /// </response>
    /// <response code="404">The box does not exist or belongs to another user.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpPost("boxes/{boxId:guid}/cards")]
    [ProducesResponseType<CardDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<CardDto>> CreateCard(Guid boxId, CardRequestDto request,
        CancellationToken cancellationToken)
    {
        Result<Card> result = await cardService.CreateAsync(boxId, request.Question, request.Answer,
            currentUser.UserId, currentDate.Today, cancellationToken);
        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        return CreatedAtAction(nameof(GetCard), new { id = result.Value.Id }, result.Value.ToDto());
    }

    /// <summary>
    ///     Gets a single card of the current user.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The card.</returns>
    /// <response code="200">The card.</response>
    /// <response code="404">The card does not exist or its box belongs to another user.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpGet("cards/{id:guid}")]
    [ProducesResponseType<CardDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<CardDto>> GetCard(Guid id, CancellationToken cancellationToken)
    {
        Result<Card> result = await cardService.GetAsync(id, currentUser.UserId, cancellationToken);
        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        return Ok(result.Value.ToDto());
    }

    /// <summary>
    ///     Changes the question and the answer of a card of the current user. The learning state is kept.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <param name="request">The new question and answer of the card.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>No content.</returns>
    /// <response code="204">The card was changed.</response>
    /// <response code="400">
    ///     The request body is missing or invalid, for example an empty or too long question or answer.
    /// </response>
    /// <response code="404">The card does not exist or its box belongs to another user.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpPut("cards/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> EditCard(Guid id, CardRequestDto request, CancellationToken cancellationToken)
    {
        Result result = await cardService.EditAsync(id, request.Question, request.Answer, currentUser.UserId,
            cancellationToken);
        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        return NoContent();
    }

    /// <summary>
    ///     Deletes a card of the current user.
    /// </summary>
    /// <param name="id">The unique identifier of the card.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>No content.</returns>
    /// <response code="204">The card was deleted.</response>
    /// <response code="404">The card does not exist or its box belongs to another user.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpDelete("cards/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> DeleteCard(Guid id, CancellationToken cancellationToken)
    {
        Result result = await cardService.DeleteAsync(id, currentUser.UserId, cancellationToken);
        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        return NoContent();
    }
}
