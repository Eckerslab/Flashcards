namespace Flashcards.Web.ViewModels;

/// <summary>
///     Represents the data shown on the error page.
/// </summary>
public class ErrorViewModel
{
    /// <summary>
    ///     Gets the identifier of the failed request, used to find the error in the logs.
    /// </summary>
    public string? RequestId { get; init; }

    /// <summary>
    ///     Gets whether a request identifier is available and should be shown.
    /// </summary>
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
