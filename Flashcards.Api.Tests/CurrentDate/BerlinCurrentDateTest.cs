using System.Globalization;
using Flashcards.Api.CurrentDate;
using Microsoft.Extensions.Time.Testing;

namespace Flashcards.Api.Tests.CurrentDate;

/// <summary>
///     Contains unit tests for the <see cref="BerlinCurrentDate" /> class.
/// </summary>
public class BerlinCurrentDateTest
{
    /// <summary>
    ///     Verifies that the current date is the date in Europe/Berlin and not the UTC date,
    ///     including the days around midnight in winter and summer time and the days of the time change.
    /// </summary>
    /// <param name="utcNow">The current UTC time of the clock in ISO 8601 format.</param>
    /// <param name="expectedToday">The expected date in Europe/Berlin in ISO 8601 format.</param>
    [Theory]
    [InlineData("2026-11-26T23:30:00Z", "2026-11-27")]
    [InlineData("2026-07-26T22:30:00Z", "2026-07-27")]
    [InlineData("2026-11-26T22:30:00Z", "2026-11-26")]
    [InlineData("2026-03-29T22:30:00Z", "2026-03-30")]
    [InlineData("2026-10-25T22:30:00Z", "2026-10-25")]
    public void Today_ReturnsDateInBerlin(string utcNow, string expectedToday)
    {
        FakeTimeProvider timeProvider = new(DateTimeOffset.Parse(utcNow, CultureInfo.InvariantCulture));
        BerlinCurrentDate currentDate = new(timeProvider);

        DateOnly today = currentDate.Today;

        Assert.Equal(DateOnly.Parse(expectedToday, CultureInfo.InvariantCulture), today);
    }

    /// <summary>
    ///     Verifies that the current date follows the clock, so that the date changes at midnight in Berlin.
    /// </summary>
    [Fact]
    public void Today_AfterMidnightInBerlin_ReturnsNextDate()
    {
        FakeTimeProvider timeProvider = new(new DateTimeOffset(2026, 11, 26, 22, 59, 0, TimeSpan.Zero));
        BerlinCurrentDate currentDate = new(timeProvider);
        DateOnly before = currentDate.Today;

        timeProvider.Advance(TimeSpan.FromMinutes(2));

        Assert.Equal(new DateOnly(2026, 11, 26), before);
        Assert.Equal(new DateOnly(2026, 11, 27), currentDate.Today);
    }
}
