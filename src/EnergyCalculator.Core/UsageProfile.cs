namespace EnergyCalculator.Core;

/// <summary>
/// Average electricity consumption for each day of the week in 48 half-hour
/// intervals, measured in kWh per interval.
/// </summary>
public sealed class UsageProfile
{
    /// <summary>Number of half-hour intervals in one day.</summary>
    public const int IntervalsPerDay = 48;

    private readonly Dictionary<DayOfWeek, IReadOnlyList<decimal>> _halfHourlyKwhByDay;

    /// <summary>
    /// Creates a validated usage profile that snapshots every day's intervals.
    /// </summary>
    /// <param name="halfHourlyKwhByDay">
    /// All seven weekdays mapped to 48 non-negative average kWh values per
    /// half-hour interval.
    /// </param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the dictionary or a day's interval list is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when a weekday is missing, the interval count is not 48, or an
    /// interval is negative.
    /// </exception>
    public UsageProfile(IReadOnlyDictionary<DayOfWeek, IReadOnlyList<decimal>> halfHourlyKwhByDay)
    {
        ArgumentNullException.ThrowIfNull(halfHourlyKwhByDay);
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> copy = [];
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            if (!halfHourlyKwhByDay.TryGetValue(day, out IReadOnlyList<decimal>? intervals))
            {
                throw new ArgumentException(
                    $"Usage profile is missing {day}.",
                    nameof(halfHourlyKwhByDay));
            }

            if (intervals is null)
            {
                throw new ArgumentNullException(nameof(halfHourlyKwhByDay));
            }

            if (intervals.Count != IntervalsPerDay)
            {
                throw new ArgumentException(
                    $"{day} must contain exactly {IntervalsPerDay} half-hour intervals.",
                    nameof(halfHourlyKwhByDay));
            }

            if (intervals.Any(value => value < 0))
            {
                throw new ArgumentException(
                    $"{day} half-hour intervals must not be negative.",
                    nameof(halfHourlyKwhByDay));
            }

            copy[day] = Array.AsReadOnly(intervals.ToArray());
        }

        _halfHourlyKwhByDay = copy;
    }

    /// <summary>
    /// Returns the 48 half-hour average kWh values for <paramref name="day"/>.
    /// </summary>
    /// <param name="day">The weekday whose snapshot is returned.</param>
    /// <returns>A read-only view of the day's 48 half-hour kWh values.</returns>
    public IReadOnlyList<decimal> ForDay(DayOfWeek day) => _halfHourlyKwhByDay[day];
}
