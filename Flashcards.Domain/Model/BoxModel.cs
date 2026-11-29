namespace Flashcards.Domain.Model;

/// <summary>
///     Represents a box that groups flashcards belonging to a user.
/// </summary>
public class BoxModel : BaseModel
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="BoxModel" /> class.
    /// </summary>
    /// <param name="name">The display name of the box.</param>
    /// <param name="userId">The identifier of the user who owns the box.</param>
    /// <exception cref="ArgumentException">Thrown when the name is empty or too long, or the user id is empty.</exception>
    public BoxModel(string name, string userId)
    {
        ValidateName(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        Name = name;
        UserId = userId;
    }

    /// <summary>
    ///     The maximum number of characters allowed for the name of a box.
    /// </summary>
    public const int MaxNameLength = 100;

    /// <summary>
    ///     Gets the display name of the box.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    ///     Gets the identifier of the user who owns the box.
    /// </summary>
    public string UserId { get; private set; }

    /// <summary>
    ///     Changes the display name of the box.
    /// </summary>
    /// <param name="name">The new display name of the box.</param>
    /// <exception cref="ArgumentException">Thrown when the name is empty or too long.</exception>
    public void Rename(string name)
    {
        ValidateName(name);
        Name = name;
    }

    /// <summary>
    ///     Ensures that a box name is not empty and does not exceed <see cref="MaxNameLength" />.
    /// </summary>
    /// <param name="name">The name to validate.</param>
    /// <exception cref="ArgumentException">Thrown when the name is empty or too long.</exception>
    private static void ValidateName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (name.Length > MaxNameLength)
            throw new ArgumentException($"The name must not exceed {MaxNameLength} characters.", nameof(name));
    }
}
