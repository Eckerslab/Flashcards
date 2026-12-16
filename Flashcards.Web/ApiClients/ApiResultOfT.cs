using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Represents the outcome of an API call that returns a value on success.
/// </summary>
/// <typeparam name="T">The type of the value returned on success.</typeparam>
public sealed class ApiResult<T>
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ApiResult{T}" /> class.
    /// </summary>
    /// <param name="value">The value of a successful call, or <c>null</c> if it did not succeed.</param>
    /// <param name="error">The reason why the call did not succeed, or <see cref="ApiError.None" />.</param>
    /// <param name="validationErrors">The field errors returned by the API, keyed by field name.</param>
    private ApiResult(T? value, ApiError error, IReadOnlyDictionary<string, string[]> validationErrors)
    {
        Value = value;
        Error = error;
        ValidationErrors = validationErrors;
    }

    /// <summary>
    ///     Gets the value of a successful call, or <c>null</c> if it did not succeed.
    /// </summary>
    public T? Value { get; }

    /// <summary>
    ///     Gets the reason why the call did not succeed, or <see cref="ApiError.None" /> if it succeeded.
    /// </summary>
    public ApiError Error { get; }

    /// <summary>
    ///     Gets the field errors returned by the API, keyed by field name. The dictionary is empty unless
    ///     <see cref="Error" /> is <see cref="ApiError.Validation" />.
    /// </summary>
    public IReadOnlyDictionary<string, string[]> ValidationErrors { get; }

    /// <summary>
    ///     Gets whether the call succeeded. If it did, <see cref="Value" /> is not <c>null</c>.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Value))]
    public bool IsSuccess => Error == ApiError.None;

    /// <summary>
    ///     Creates a result for a call that succeeded with the given value.
    /// </summary>
    /// <param name="value">The value returned by the API.</param>
    /// <returns>A successful result that holds the value.</returns>
    public static ApiResult<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new ApiResult<T>(value, ApiError.None, ReadOnlyDictionary<string, string[]>.Empty);
    }

    /// <summary>
    ///     Creates a result for a call whose resource does not exist or belongs to another user.
    /// </summary>
    /// <returns>A result with <see cref="ApiError.NotFound" /> and no value.</returns>
    public static ApiResult<T> NotFound()
    {
        return new ApiResult<T>(default, ApiError.NotFound, ReadOnlyDictionary<string, string[]>.Empty);
    }

    /// <summary>
    ///     Creates a result for a call whose data the API rejected.
    /// </summary>
    /// <param name="validationErrors">The field errors returned by the API, keyed by field name.</param>
    /// <returns>A result with <see cref="ApiError.Validation" />, the field errors and no value.</returns>
    public static ApiResult<T> Validation(IReadOnlyDictionary<string, string[]> validationErrors)
    {
        ArgumentNullException.ThrowIfNull(validationErrors);
        return new ApiResult<T>(default, ApiError.Validation, validationErrors);
    }

    /// <summary>
    ///     Creates a result for a call that conflicts with the current state of the resource, for example an answer
    ///     to a card that is no longer due.
    /// </summary>
    /// <returns>A result with <see cref="ApiError.Conflict" /> and no value.</returns>
    public static ApiResult<T> Conflict()
    {
        return new ApiResult<T>(default, ApiError.Conflict, ReadOnlyDictionary<string, string[]>.Empty);
    }
}
