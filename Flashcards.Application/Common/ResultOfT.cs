using System.Diagnostics.CodeAnalysis;

namespace Flashcards.Application.Common;

/// <summary>
///     Represents the outcome of an application operation that returns a value on success.
/// </summary>
/// <typeparam name="T">The type of the value returned on success.</typeparam>
public sealed class Result<T>
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="Result{T}" /> class.
    /// </summary>
    /// <param name="value">The value of a successful operation, or <c>null</c> if it did not succeed.</param>
    /// <param name="error">The reason why the operation did not succeed, or <see cref="ResultError.None" />.</param>
    private Result(T? value, ResultError error)
    {
        Value = value;
        Error = error;
    }

    /// <summary>
    /// Gets the value of a successful operation, or <c>null</c> if it did not succeed.
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// Gets the reason why the operation did not succeed, or <see cref="ResultError.None" /> if it succeeded.
    /// </summary>
    public ResultError Error { get; }

    /// <summary>
    /// Gets whether the operation succeeded. If it did, <see cref="Value" /> is not <c>null</c>.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Value))]
    public bool IsSuccess => Error == ResultError.None;

    /// <summary>
    /// Creates a result for an operation that succeeded with the given value.
    /// </summary>
    /// <param name="value">The value of the operation.</param>
    /// <returns>A successful result that holds the value.</returns>
    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Result<T>(value, ResultError.None);
    }

    /// <summary>
    /// Creates a result for an operation whose entity does not exist or belongs to another user.
    /// </summary>
    /// <returns>A result with <see cref="ResultError.NotFound" /> and no value.</returns>
    public static Result<T> NotFound()
    {
        return new Result<T>(default, ResultError.NotFound);
    }

    /// <summary>
    /// Creates a result for an operation on a card that is not due yet.
    /// </summary>
    /// <returns>A result with <see cref="ResultError.NotDue" /> and no value.</returns>
    public static Result<T> NotDue()
    {
        return new Result<T>(default, ResultError.NotDue);
    }
}
