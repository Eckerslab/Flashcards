namespace Flashcards.Contracts.ModelDtos;

/// <summary>
///     Provides the unique identifier shared by data transfer objects that the API returns.
/// </summary>
public class BaseDto
{
    /// <summary>
    ///     Gets the unique identifier.
    /// </summary>
    public Guid Id { get; init; }
}
