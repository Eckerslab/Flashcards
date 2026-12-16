using System.ComponentModel.DataAnnotations;

namespace Flashcards.Web.ApiClients;

/// <summary>
///     Holds the settings the web application needs to call the Flashcards API. The values come from the
///     configuration section <see cref="SectionName" /> and are validated when the application starts.
/// </summary>
public class FlashcardsApiOptions : IValidatableObject
{
    /// <summary>
    ///     The name of the configuration section that contains the settings.
    /// </summary>
    public const string SectionName = "FlashcardsApi";

    /// <summary>
    ///     Gets or sets the absolute base address of the API. It must end with a slash, because the clients use
    ///     relative paths and <see cref="Uri" /> would otherwise replace the last segment of the address.
    /// </summary>
    [Required]
    public Uri? BaseAddress { get; set; }

    /// <summary>
    ///     Gets or sets the number of seconds a request to the API may take before it is cancelled.
    /// </summary>
    [Range(1, 300)]
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    ///     Checks the rules that data annotations cannot express: the base address must be absolute and end with a
    ///     slash.
    /// </summary>
    /// <param name="validationContext">The context of the validation.</param>
    /// <returns>The validation errors, or an empty sequence if the options are valid.</returns>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (BaseAddress is null)
            yield break;

        if (!BaseAddress.IsAbsoluteUri)
            yield return new ValidationResult("The base address of the API must be an absolute URI.",
                [nameof(BaseAddress)]);
        else if (!BaseAddress.AbsolutePath.EndsWith('/'))
            yield return new ValidationResult("The base address of the API must end with a slash.",
                [nameof(BaseAddress)]);
    }
}
