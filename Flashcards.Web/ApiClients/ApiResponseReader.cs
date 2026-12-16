using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Turns the responses of the API into results. This is the only place that decides which status codes become
///     defined results and which ones become exceptions, so every API client handles errors the same way.
/// </summary>
internal static class ApiResponseReader
{
    /// <summary>
    ///     The JSON settings for all requests and responses: camelCase names and case-insensitive reading, like the
    ///     defaults of ASP.NET Core. Created once, because building the settings per call is expensive.
    /// </summary>
    internal static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    ///     Reads a response that carries a value on success.
    /// </summary>
    /// <typeparam name="T">The type of the value in the response body.</typeparam>
    /// <param name="response">The response of the API.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    ///     The value on success, <see cref="ApiError.NotFound" /> for 404, <see cref="ApiError.Validation" /> with
    ///     the field errors for 400 and <see cref="ApiError.Conflict" /> for 409.
    /// </returns>
    /// <exception cref="HttpRequestException">Thrown for every other unsuccessful status code.</exception>
    /// <exception cref="JsonException">Thrown when a successful response has no value.</exception>
    public static async Task<ApiResult<T>> ReadAsync<T>(HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.NotFound)
            return ApiResult<T>.NotFound();

        if (response.StatusCode == HttpStatusCode.BadRequest)
            return ApiResult<T>.Validation(await ReadValidationErrorsAsync(response, cancellationToken));

        if (response.StatusCode == HttpStatusCode.Conflict)
            return ApiResult<T>.Conflict();

        T value = await ReadValueAsync<T>(response, cancellationToken);
        return ApiResult<T>.Success(value);
    }

    /// <summary>
    ///     Reads a response that carries no value on success.
    /// </summary>
    /// <param name="response">The response of the API.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>
    ///     Success, <see cref="ApiError.NotFound" /> for 404, <see cref="ApiError.Validation" /> with the field
    ///     errors for 400 and <see cref="ApiError.Conflict" /> for 409.
    /// </returns>
    /// <exception cref="HttpRequestException">Thrown for every other unsuccessful status code.</exception>
    public static async Task<ApiResult> ReadAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.StatusCode == HttpStatusCode.NotFound)
            return ApiResult.NotFound();

        if (response.StatusCode == HttpStatusCode.BadRequest)
            return ApiResult.Validation(await ReadValidationErrorsAsync(response, cancellationToken));

        if (response.StatusCode == HttpStatusCode.Conflict)
            return ApiResult.Conflict();

        response.EnsureSuccessStatusCode();
        return ApiResult.Success();
    }

    /// <summary>
    ///     Reads the value of a response for which the API defines no expected error.
    /// </summary>
    /// <typeparam name="T">The type of the value in the response body.</typeparam>
    /// <param name="response">The response of the API.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The value in the response body.</returns>
    /// <exception cref="HttpRequestException">Thrown for every unsuccessful status code.</exception>
    /// <exception cref="JsonException">Thrown when the response body is empty or <c>null</c>.</exception>
    public static async Task<T> ReadValueAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        response.EnsureSuccessStatusCode();
        T? value = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
        return value ?? throw new JsonException($"The API returned no {typeof(T).Name} although the call succeeded.");
    }

    /// <summary>
    ///     Reads the field errors from a 400 response with <see cref="ValidationProblemDetails" />.
    /// </summary>
    /// <param name="response">The 400 response of the API.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The field errors keyed by field name, or an empty dictionary if the response contains none.</returns>
    private static async Task<IReadOnlyDictionary<string, string[]>> ReadValidationErrorsAsync(
        HttpResponseMessage response, CancellationToken cancellationToken)
    {
        ValidationProblemDetails? problem =
            await response.Content.ReadFromJsonAsync<ValidationProblemDetails>(JsonOptions, cancellationToken);
        return new Dictionary<string, string[]>(problem?.Errors ?? new Dictionary<string, string[]>());
    }
}
