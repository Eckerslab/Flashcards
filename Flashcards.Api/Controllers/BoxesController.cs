using System.Net.Mime;
using Flashcards.Api.CurrentUser;
using Flashcards.Api.Extensions;
using Flashcards.Application.Common;
using Flashcards.Application.Services;
using Flashcards.Contracts.ModelDtos;
using Flashcards.Domain.Model;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Api.Controllers;

/// <summary>
///     Provides the REST endpoints for the boxes of the current user.
///     The controller only handles HTTP concerns; the use cases live in <see cref="BoxService" />.
/// </summary>
/// <param name="boxService">The service that runs the box use cases.</param>
/// <param name="currentUser">The user who sends the current request.</param>
[ApiController]
[Route("api/boxes")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError, MediaTypeNames.Application.ProblemJson)]
public class BoxesController(BoxService boxService, ICurrentUser currentUser) : ControllerBase
{
    /// <summary>
    ///     Gets all boxes of the current user.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The boxes of the user.</returns>
    /// <response code="200">The boxes of the user (an empty list if the user has no boxes).</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<BoxDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BoxDto>>> GetAllBoxes(CancellationToken cancellationToken)
    {
        IReadOnlyList<Box> boxes = await boxService.GetAllAsync(currentUser.UserId, cancellationToken);
        List<BoxDto> boxDtos = boxes.Select(box => box.ToDto()).ToList();
        return Ok(boxDtos);
    }

    /// <summary>
    ///     Gets a single box of the current user.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The box.</returns>
    /// <response code="200">The box.</response>
    /// <response code="404">The box does not exist or belongs to another user.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<BoxDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<BoxDto>> GetBox(Guid id, CancellationToken cancellationToken)
    {
        Result<Box> result = await boxService.GetAsync(id, currentUser.UserId, cancellationToken);
        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        return Ok(result.Value.ToDto());
    }

    /// <summary>
    ///     Creates a new box for the current user.
    /// </summary>
    /// <param name="request">The data of the new box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>The created box.</returns>
    /// <response code="201">The created box, with a Location header that points to the box.</response>
    /// <response code="400">The request body is missing or invalid, for example an empty or too long name.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpPost]
    [ProducesResponseType<BoxDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<BoxDto>> CreateBox(BoxRequestDto request, CancellationToken cancellationToken)
    {
        Box box = await boxService.CreateAsync(request.Name, currentUser.UserId, cancellationToken);
        return CreatedAtAction(nameof(GetBox), new { id = box.Id }, box.ToDto());
    }

    /// <summary>
    ///     Renames a box of the current user.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="request">The new data of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>No content.</returns>
    /// <response code="204">The box was renamed.</response>
    /// <response code="400">The request body is missing or invalid, for example an empty or too long name.</response>
    /// <response code="404">The box does not exist or belongs to another user.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest,
        MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> RenameBox(Guid id, BoxRequestDto request, CancellationToken cancellationToken)
    {
        Result result = await boxService.RenameAsync(id, request.Name, currentUser.UserId, cancellationToken);
        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        return NoContent();
    }

    /// <summary>
    ///     Deletes a box of the current user together with its cards.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>No content.</returns>
    /// <response code="204">The box and its cards were deleted.</response>
    /// <response code="404">The box does not exist or belongs to another user.</response>
    /// <response code="500">An unexpected error occurred.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<IActionResult> DeleteBox(Guid id, CancellationToken cancellationToken)
    {
        Result result = await boxService.DeleteAsync(id, currentUser.UserId, cancellationToken);
        if (!result.IsSuccess)
            return this.ToProblem(result.Error);

        return NoContent();
    }
}
