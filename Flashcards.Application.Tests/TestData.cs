namespace Flashcards.Application.Tests;

/// <summary>
///     Provides fixed values that are shared by the service tests, so that every test run is reproducible.
/// </summary>
internal static class TestData
{
    /// <summary>
    ///     The identifier of the user who calls the services in the tests.
    /// </summary>
    public const string UserA = "user-a";

    /// <summary>
    ///     The identifier of another user whose data must not be visible to <see cref="UserA" />.
    /// </summary>
    public const string UserB = "user-b";

    /// <summary>
    ///     The fixed date used as "today" in the tests.
    /// </summary>
    public static readonly DateOnly Today = new(2026, 1, 1);
}
