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
public class BoxesController(BoxService boxService, ICurrentUser currentUser) : ControllerBase
{
    /// <summary>
    ///     Gets all boxes of the current user.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>200 with the boxes of the user.</returns>
    [HttpGet]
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
    /// <returns>200 with the box, or 404 if the box does not exist or belongs to another user.</returns>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BoxDto>> GetBox(Guid id, CancellationToken cancellationToken)
    {
        Result<Box> result = await boxService.GetAsync(id, currentUser.UserId, cancellationToken);
        if (!result.IsSuccess)
            return NotFound();

        return Ok(result.Value.ToDto());
    }

    /// <summary>
    ///     Creates a new box for the current user.
    /// </summary>
    /// <param name="request">The data of the new box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>201 with the created box and a Location header that points to <see cref="GetBox" />.</returns>
    [HttpPost]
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
    /// <returns>204 on success, or 404 if the box does not exist or belongs to another user.</returns>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> RenameBox(Guid id, BoxRequestDto request, CancellationToken cancellationToken)
    {
        Result result = await boxService.RenameAsync(id, request.Name, currentUser.UserId, cancellationToken);
        if (!result.IsSuccess)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    ///     Deletes a box of the current user together with its cards.
    /// </summary>
    /// <param name="id">The unique identifier of the box.</param>
    /// <param name="cancellationToken">A token to cancel the request.</param>
    /// <returns>204 on success, or 404 if the box does not exist or belongs to another user.</returns>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteBox(Guid id, CancellationToken cancellationToken)
    {
        Result result = await boxService.DeleteAsync(id, currentUser.UserId, cancellationToken);
        if (!result.IsSuccess)
            return NotFound();

        return NoContent();
    }
}
