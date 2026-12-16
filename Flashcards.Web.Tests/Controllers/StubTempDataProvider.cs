using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace Flashcards.Web.Tests.Controllers;

/// <summary>
///     Provides temp data that starts with preset values and is never saved, so controller tests can use
///     <c>TempData</c> without cookies.
/// </summary>
/// <param name="presetValues">The values the temp data starts with.</param>
public class StubTempDataProvider(IDictionary<string, object> presetValues) : ITempDataProvider
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="StubTempDataProvider" /> class with empty temp data.
    /// </summary>
    public StubTempDataProvider() : this(new Dictionary<string, object>())
    {
    }

    /// <inheritdoc />
    public IDictionary<string, object> LoadTempData(HttpContext context)
    {
        return presetValues;
    }

    /// <inheritdoc />
    public void SaveTempData(HttpContext context, IDictionary<string, object> values)
    {
    }
}
