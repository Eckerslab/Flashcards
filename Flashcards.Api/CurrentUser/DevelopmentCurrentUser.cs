namespace Flashcards.Api.CurrentUser;

/// <summary>
///     Provides a fixed user id from the configuration. Only used in the Development environment
///     until authentication replaces it with the user id from the token.
/// </summary>
/// <param name="userId">The already validated identifier of the development user.</param>
public class DevelopmentCurrentUser(string userId) : ICurrentUser
{
    /// <summary>
    ///     Gets the identifier of the development user.
    /// </summary>
    public string UserId { get; } = userId;
}
