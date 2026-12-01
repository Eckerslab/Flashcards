namespace Flashcards.Api.CurrentDate;

/// <summary>
///     Provides the current date in the time zone Europe/Berlin, based on the server clock.
///     Summer and winter time are handled by <see cref="TimeZoneInfo" />.
/// </summary>
/// <param name="timeProvider">The clock that supplies the current UTC time.</param>
public class BerlinCurrentDate(TimeProvider timeProvider) : ICurrentDate
{
    /// <summary>
    ///     The time zone Europe/Berlin, loaded once and reused for every call.
    /// </summary>
    private static readonly TimeZoneInfo BerlinTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

    /// <summary>
    ///     Gets the current date in the time zone Europe/Berlin.
    /// </summary>
    public DateOnly Today
    {
        get
        {
            DateTimeOffset utcNow = timeProvider.GetUtcNow();
            DateTimeOffset berlinNow = TimeZoneInfo.ConvertTime(utcNow, BerlinTimeZone);
            return DateOnly.FromDateTime(berlinNow.DateTime);
        }
    }
}
