using System.Collections.ObjectModel;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Represents the outcome of an API call that returns no value.
/// </summary>
public sealed class ApiResult
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="ApiResult" /> class.
    /// </summary>
    /// <param name="error">The reason why the call did not succeed, or <see cref="ApiError.None" />.</param>
    /// <param name="validationErrors">The field errors returned by the API, keyed by field name.</param>
    private ApiResult(ApiError error, IReadOnlyDictionary<string, string[]> validationErrors)
    {
        Error = error;
        ValidationErrors = validationErrors;
    }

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
    ///     Gets whether the call succeeded.
    /// </summary>
    public bool IsSuccess => Error == ApiError.None;

    /// <summary>
    ///     Creates a result for a call that succeeded.
    /// </summary>
    /// <returns>A successful result.</returns>
    public static ApiResult Success()
    {
        return new ApiResult(ApiError.None, ReadOnlyDictionary<string, string[]>.Empty);
    }

    /// <summary>
    ///     Creates a result for a call whose resource does not exist or belongs to another user.
    /// </summary>
    /// <returns>A result with <see cref="ApiError.NotFound" />.</returns>
    public static ApiResult NotFound()
    {
        return new ApiResult(ApiError.NotFound, ReadOnlyDictionary<string, string[]>.Empty);
    }

    /// <summary>
    ///     Creates a result for a call whose data the API rejected.
    /// </summary>
    /// <param name="validationErrors">The field errors returned by the API, keyed by field name.</param>
    /// <returns>A result with <see cref="ApiError.Validation" /> and the field errors.</returns>
    public static ApiResult Validation(IReadOnlyDictionary<string, string[]> validationErrors)
    {
        ArgumentNullException.ThrowIfNull(validationErrors);
        return new ApiResult(ApiError.Validation, validationErrors);
    }

    /// <summary>
    ///     Creates a result for a call that conflicts with the current state of the resource, for example an answer
    ///     to a card that is no longer due.
    /// </summary>
    /// <returns>A result with <see cref="ApiError.Conflict" />.</returns>
    public static ApiResult Conflict()
    {
        return new ApiResult(ApiError.Conflict, ReadOnlyDictionary<string, string[]>.Empty);
    }
}
