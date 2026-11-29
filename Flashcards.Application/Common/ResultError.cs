namespace Flashcards.Application.Common;

/// <summary>
///     Describes why an application operation did not succeed. <c>None</c> means success, <c>NotFound</c> means the
///     entity does not exist or belongs to another user, <c>NotDue</c> means the card cannot be answered because it is
///     not due yet.
/// </summary>
public enum ResultError
{
    None,
    NotFound,
    NotDue
}
