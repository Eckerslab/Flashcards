using System.ComponentModel.DataAnnotations;

namespace Flashcards.Contracts.ModelDtos;

/// <summary>
///     Represents the data required to create or rename a box.
/// </summary>
public class BoxRequestDto
{
    /// <summary>
    ///     Gets the display name of the box. It must not be empty and must not exceed 100 characters,
    ///     which matches the rule of the box entity.
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; init; } = string.Empty;
}
