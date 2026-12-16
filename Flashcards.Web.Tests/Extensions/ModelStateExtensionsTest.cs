using Flashcards.Web.Extensions;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Flashcards.Web.Tests.Extensions;

/// <summary>
///     Contains unit tests for <see cref="ModelStateExtensions" />.
/// </summary>
public class ModelStateExtensionsTest
{
    /// <summary>
    ///     The name of the form field used in the tests.
    /// </summary>
    private const string FieldName = "Name";

    /// <summary>
    ///     Verifies that an error key matches the form field regardless of case and of a leading <c>$.</c>.
    /// </summary>
    /// <param name="apiKey">The error key as returned by the API.</param>
    [Theory]
    [InlineData("Name")]
    [InlineData("name")]
    [InlineData("$.name")]
    public void AddApiValidationErrors_WithKeyOfField_AddsErrorAtField(string apiKey)
    {
        ModelStateDictionary modelState = new();

        modelState.AddApiValidationErrors(new Dictionary<string, string[]> { [apiKey] = ["Too long."] }, FieldName);

        Assert.Equal("Too long.", Assert.Single(modelState[FieldName]!.Errors).ErrorMessage);
    }

    /// <summary>
    ///     Verifies that an error whose key matches no form field is added without a field, so the validation summary
    ///     shows it.
    /// </summary>
    [Fact]
    public void AddApiValidationErrors_WithUnknownKey_AddsErrorWithoutField()
    {
        ModelStateDictionary modelState = new();

        modelState.AddApiValidationErrors(new Dictionary<string, string[]> { ["$"] = ["Invalid body."] }, FieldName);

        Assert.Equal("Invalid body.", Assert.Single(modelState[string.Empty]!.Errors).ErrorMessage);
        Assert.Null(modelState[FieldName]);
    }

    /// <summary>
    ///     Verifies that every message of a key is added.
    /// </summary>
    [Fact]
    public void AddApiValidationErrors_WithSeveralMessages_AddsAllMessages()
    {
        ModelStateDictionary modelState = new();

        modelState.AddApiValidationErrors(new Dictionary<string, string[]> { ["Name"] = ["First.", "Second."] },
            FieldName);

        Assert.Equal(["First.", "Second."], modelState[FieldName]!.Errors.Select(error => error.ErrorMessage));
    }
}
