namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the data shown on the page for an error status code without content, for example 404.
/// </summary>
public class StatusViewModel
{
    /// <summary>
    ///     Gets the HTTP status code of the failed request.
    /// </summary>
    public int StatusCode { get; init; }

    /// <summary>
    ///     Gets whether the requested page or resource was not found.
    /// </summary>
    public bool IsNotFound => StatusCode == StatusCodes.Status404NotFound;
}
