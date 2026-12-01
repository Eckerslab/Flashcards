namespace Flashcards.Api.CurrentUser;

/// <summary>
///     Provides the identifier of the user who sends the current request.
///     This is the only place in the API that knows where the user id comes from.
/// </summary>
public interface ICurrentUser
{
    /// <summary>
    ///     Gets the identifier of the user who sends the current request.
    /// </summary>
    string UserId { get; }
}
