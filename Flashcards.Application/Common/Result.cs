namespace Flashcards.Application.Common;

/// <summary>
///     Represents the outcome of an application operation that returns no value.
/// </summary>
public sealed class Result
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Result" /> class.
    /// </summary>
    /// <param name="error">The reason why the operation did not succeed, or <see cref="ResultError.None" />.</param>
    private Result(ResultError error)
    {
        Error = error;
    }

    /// <summary>
    /// Gets the reason why the operation did not succeed, or <see cref="ResultError.None" /> if it succeeded.
    /// </summary>
    public ResultError Error { get; }

    /// <summary>
    /// Gets whether the operation succeeded.
    /// </summary>
    public bool IsSuccess => Error == ResultError.None;

    /// <summary>
    /// Creates a result for an operation that succeeded.
    /// </summary>
    /// <returns>A successful result.</returns>
    public static Result Success()
    {
        return new Result(ResultError.None);
    }

    /// <summary>
    /// Creates a result for an operation whose entity does not exist or belongs to another user.
    /// </summary>
    /// <returns>A result with <see cref="ResultError.NotFound" />.</returns>
    public static Result NotFound()
    {
        return new Result(ResultError.NotFound);
    }

    /// <summary>
    /// Creates a result for an operation on a card that is not due yet.
    /// </summary>
    /// <returns>A result with <see cref="ResultError.NotDue" />.</returns>
    public static Result NotDue()
    {
        return new Result(ResultError.NotDue);
    }
}
