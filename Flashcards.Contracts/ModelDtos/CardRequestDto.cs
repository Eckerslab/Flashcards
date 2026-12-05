using System.ComponentModel.DataAnnotations;

namespace Flashcards.Contracts.ModelDtos;

/// <summary>
///     Represents the data required to create or edit a card. The box comes from the route, not from this request,
///     and the learning state can never be written through this request.
/// </summary>
public class CardRequestDto
{
    /// <summary>
    ///     Gets the question shown on the front of the card. It must not be empty and must not exceed 500 characters,
    ///     which matches the rule of the card entity.
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Question { get; init; } = string.Empty;

    /// <summary>
    ///     Gets the answer shown on the back of the card. It must not be empty and must not exceed 500 characters,
    ///     which matches the rule of the card entity.
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Answer { get; init; } = string.Empty;
}
