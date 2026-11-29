namespace Flashcards.Application.Common;

/// <summary>
///     Describes why an application operation did not succeed. <c>None</c> means success, <c>NotFound</c> means the
///     entity does not exist or belongs to another user.
/// </summary>
public enum ResultError
{
    None,
    NotFound
}
