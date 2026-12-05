using Flashcards.Contracts.ModelDtos;
using Flashcards.Domain.Model;

namespace Flashcards.Api.Extensions;

/// <summary>
///     Maps box entities to the data transfer objects that the API returns.
/// </summary>
public static class BoxMapping
{
    /// <summary>
    ///     Creates the data transfer object for a box.
    /// </summary>
    /// <param name="box">The box to map.</param>
    /// <returns>The data transfer object that holds the id and the name of the box.</returns>
    public static BoxDto ToDto(this Box box)
    {
        return new BoxDto
        {
            Id = box.Id,
            Name = box.Name
        };
    }
}
