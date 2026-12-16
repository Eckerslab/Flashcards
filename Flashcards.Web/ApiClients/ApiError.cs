namespace Flashcards.Web.ApiClients;

/// <summary>
///     Describes why a call to the API did not succeed. <c>None</c> means success, <c>NotFound</c> means the resource
///     does not exist or belongs to another user, <c>Validation</c> means the API rejected the sent data and returned
///     field errors, <c>Conflict</c> means the request conflicts with the current state, for example a card that is
///     no longer due.
/// </summary>
public enum ApiError
{
    None,
    NotFound,
    Validation,
    Conflict
}
