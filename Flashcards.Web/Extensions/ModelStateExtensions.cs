using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Flashcards.Web.Extensions;

/// <summary>
///     Provides extension methods to show errors returned by the API in the forms of the web application.
/// </summary>
public static class ModelStateExtensions
{
    /// <summary>
    ///     The prefix the API puts in front of a field name when the JSON body itself could not be read.
    /// </summary>
    private const string JsonPathPrefix = "$.";

    /// <summary>
    ///     Adds the field errors of a 400 response of the API to the model state, so they appear next to the matching
    ///     form field. A key matches a field regardless of case and of a leading <c>$.</c>. Errors whose key matches no
    ///     field are added without a field, so they appear in the validation summary instead of being lost.
    /// </summary>
    /// <param name="modelState">The model state of the current request.</param>
    /// <param name="validationErrors">The field errors returned by the API, keyed by field name.</param>
    /// <param name="fieldNames">The names of the form fields, as used by <c>asp-for</c>.</param>
    public static void AddApiValidationErrors(this ModelStateDictionary modelState,
        IReadOnlyDictionary<string, string[]> validationErrors, params string[] fieldNames)
    {
        foreach (KeyValuePair<string, string[]> validationError in validationErrors)
        {
            string key = FindFieldName(validationError.Key, fieldNames);
            foreach (string message in validationError.Value)
                modelState.AddModelError(key, message);
        }
    }

    /// <summary>
    ///     Finds the form field that an error key of the API belongs to.
    /// </summary>
    /// <param name="apiKey">The key of the error as returned by the API.</param>
    /// <param name="fieldNames">The names of the form fields.</param>
    /// <returns>The name of the matching form field, or an empty string if no field matches.</returns>
    private static string FindFieldName(string apiKey, string[] fieldNames)
    {
        string normalizedKey = apiKey.StartsWith(JsonPathPrefix, StringComparison.Ordinal)
            ? apiKey[JsonPathPrefix.Length..]
            : apiKey;

        return fieldNames.FirstOrDefault(fieldName =>
            string.Equals(fieldName, normalizedKey, StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
    }
}
