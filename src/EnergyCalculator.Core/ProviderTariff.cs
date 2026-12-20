using System.Collections.ObjectModel;

namespace EnergyCalculator.Core;

/// <summary>
/// One provider's electricity tariff: a standing charge and either a flat unit
/// rate or a half-hourly rate schedule across the week.
/// </summary>
public sealed class ProviderTariff
{
    private readonly Dictionary<DayOfWeek, IReadOnlyList<decimal>>?
        _halfHourlyPencePerKwhByDay;

    /// <summary>
    /// Creates a tariff with one flat unit rate for every half-hour interval.
    /// </summary>
    /// <param name="name">The non-whitespace provider name shown in output.</param>
    /// <param name="standingChargePencePerDay">The non-negative daily standing charge in pence.</param>
    /// <param name="unitRatePencePerKwh">The non-negative flat unit rate in pence per kWh.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="name"/> is null, empty, or whitespace only.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when either charge is negative.
    /// </exception>
    public ProviderTariff(
        string name,
        decimal standingChargePencePerDay,
        decimal unitRatePencePerKwh)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        StandingChargePencePerDay = ValidateCharge(
            standingChargePencePerDay,
            nameof(standingChargePencePerDay));
        UnitRatePencePerKwh = ValidateCharge(unitRatePencePerKwh, nameof(unitRatePencePerKwh));
    }

    /// <summary>
    /// Creates a tariff with a standing charge and a half-hourly pence-per-kWh
    /// rate for every day of the week.
    /// </summary>
    /// <param name="name">The non-whitespace provider name shown in output.</param>
    /// <param name="standingChargePencePerDay">The non-negative daily standing charge in pence.</param>
    /// <param name="halfHourlyPencePerKwhByDay">
    /// All seven weekdays mapped to 48 non-negative pence-per-kWh rates.
    /// </param>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="name"/> is null, empty, or whitespace only,
    /// a weekday is missing, the rate count is not 48, or a rate is negative.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="standingChargePencePerDay"/> is negative.
    /// </exception>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the rate dictionary or a day's rate list is null.
    /// </exception>
    public ProviderTariff(
        string name,
        decimal standingChargePencePerDay,
        IReadOnlyDictionary<DayOfWeek, IReadOnlyList<decimal>> halfHourlyPencePerKwhByDay)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
        StandingChargePencePerDay = ValidateCharge(
            standingChargePencePerDay,
            nameof(standingChargePencePerDay));
        ArgumentNullException.ThrowIfNull(
            halfHourlyPencePerKwhByDay,
            nameof(halfHourlyPencePerKwhByDay));

        Dictionary<DayOfWeek, IReadOnlyList<decimal>> copy = [];
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            if (!halfHourlyPencePerKwhByDay.TryGetValue(day, out IReadOnlyList<decimal>? rates))
            {
                throw new ArgumentException(
                    $"Half-hourly rates are missing {day}.",
                    nameof(halfHourlyPencePerKwhByDay));
            }

            ArgumentNullException.ThrowIfNull(rates, nameof(halfHourlyPencePerKwhByDay));
            if (rates.Count != UsageProfile.IntervalsPerDay)
            {
                throw new ArgumentException(
                    $"{day} must contain exactly {UsageProfile.IntervalsPerDay} half-hour rates.",
                    nameof(halfHourlyPencePerKwhByDay));
            }

            if (rates.Any(value => value < 0))
            {
                throw new ArgumentException(
                    $"{day} half-hour rates must not be negative.",
                    nameof(halfHourlyPencePerKwhByDay));
            }

            copy[day] = Array.AsReadOnly(rates.ToArray());
        }

        _halfHourlyPencePerKwhByDay = copy;
    }

    /// <summary>The provider or tariff name shown in output.</summary>
    public string Name { get; }

    /// <summary>The daily standing charge in pence per day.</summary>
    public decimal StandingChargePencePerDay { get; }

    /// <summary>The flat pence-per-kWh unit rate, or null for a half-hourly tariff.</summary>
    public decimal? UnitRatePencePerKwh { get; }

    /// <summary>
    /// The half-hourly pence-per-kWh rates by weekday as a read-only view, or
    /// null for a flat tariff.
    /// </summary>
    public IReadOnlyDictionary<DayOfWeek, IReadOnlyList<decimal>>?
        HalfHourlyPencePerKwhByDay => _halfHourlyPencePerKwhByDay is null
            ? null
            : new ReadOnlyDictionary<DayOfWeek, IReadOnlyList<decimal>>(
                _halfHourlyPencePerKwhByDay);

    private static decimal ValidateCharge(decimal value, string parameterName)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                value,
                "Charge must not be negative.");
        }

        return value;
    }
}
