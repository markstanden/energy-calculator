using System.Text.Json;
using EnergyCalculator.Core;

namespace EnergyCalculator.Adapters;

/// <summary>
/// Parses JSON configuration files into validated Core usage scenarios and
/// provider tariffs.
/// </summary>
public static class JsonEnergyParser
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        AllowDuplicateProperties = false,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private static readonly Dictionary<string, DayOfWeek> DayNames =
        Enum.GetValues<DayOfWeek>().ToDictionary(
            day => day.ToString(),
            day => day,
            StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Parses a JSON array of named usage scenarios, each with 48 half-hour
    /// average kWh intervals for every weekday.
    /// </summary>
    /// <param name="json">The usage JSON text.</param>
    /// <returns>The scenarios in input order.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="json"/> is null.
    /// </exception>
    /// <exception cref="FormatException">
    /// Thrown when the JSON is malformed, the array is null or empty, a
    /// scenario is null or missing its name or days, or a weekday key or day
    /// array is invalid or duplicated.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when a scenario name is empty or whitespace, or a day's interval
    /// list fails the usage-profile contract.
    /// </exception>
    public static IReadOnlyList<UsageScenario> ParseUsage(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        List<UsageDto?>? entries;
        try
        {
            entries = JsonSerializer.Deserialize<List<UsageDto?>>(json, SerializerOptions);
        }
        catch (JsonException exception)
        {
            throw new FormatException("Usage JSON is not valid JSON.", exception);
        }

        if (entries is null)
        {
            throw new FormatException("Usage JSON must contain an array of scenarios.");
        }

        if (entries.Count == 0)
        {
            throw new FormatException("Usage JSON must contain at least one scenario.");
        }

        var scenarios = new List<UsageScenario>(entries.Count);
        for (var index = 0; index < entries.Count; index++)
        {
            var entry = entries[index];
            if (entry is null)
            {
                throw new FormatException($"Usage scenario at index {index} must not be null.");
            }

            if (entry.Name is null)
            {
                throw new FormatException($"Usage scenario at index {index} is missing name.");
            }

            if (entry.Days is null)
            {
                throw new FormatException($"Usage scenario '{entry.Name}' is missing days.");
            }

            var profile = new UsageProfile(
                ParseDayMap(entry.Days, $"Usage scenario '{entry.Name}'"));
            scenarios.Add(new UsageScenario(entry.Name, profile));
        }

        return scenarios;
    }

    /// <summary>
    /// Parses the providers JSON object into validated tariffs. Each provider
    /// must carry a standing charge and exactly one of a flat unit rate or a
    /// weekday half-hourly rate map.
    /// </summary>
    /// <param name="json">The providers JSON text.</param>
    /// <returns>The tariffs in input order.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="json"/> is null.
    /// </exception>
    /// <exception cref="FormatException">
    /// Thrown when the JSON is malformed, the providers array is missing, an
    /// entry is null or lacks a required field, or a rate map is invalid.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when a provider name is empty or whitespace, or a half-hourly
    /// rate map fails the tariff contract.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when a standing charge or unit rate is negative.
    /// </exception>
    public static IReadOnlyList<ProviderTariff> ParseProviders(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        ProvidersDto? root;
        try
        {
            root = JsonSerializer.Deserialize<ProvidersDto>(json, SerializerOptions);
        }
        catch (JsonException exception)
        {
            throw new FormatException("Providers JSON is not valid JSON.", exception);
        }

        if (root?.Providers is null)
        {
            throw new FormatException("Providers JSON must contain a providers array.");
        }

        var providers = new List<ProviderTariff>(root.Providers.Count);
        for (var index = 0; index < root.Providers.Count; index++)
        {
            var entry = root.Providers[index];
            if (entry is null)
            {
                throw new FormatException($"Provider at index {index} must not be null.");
            }

            if (entry.Name is null)
            {
                throw new FormatException($"Provider at index {index} is missing name.");
            }

            if (entry.StandingChargePencePerDay is null)
            {
                throw new FormatException(
                    $"Provider '{entry.Name}' is missing standingChargePencePerDay.");
            }

            var hasFlatRate = entry.UnitRatePencePerKwh is not null;
            var hasHalfHourlyRates = entry.HalfHourlyPencePerKwh is not null;
            if (hasFlatRate == hasHalfHourlyRates)
            {
                throw new FormatException(
                    $"Provider '{entry.Name}' must specify exactly one of unitRatePencePerKwh or halfHourlyPencePerKwh.");
            }

            if (entry.UnitRatePencePerKwh is { } unitRate)
            {
                providers.Add(new ProviderTariff(
                    entry.Name,
                    entry.StandingChargePencePerDay.Value,
                    unitRate));
                continue;
            }

            var rates = ParseDayMap(
                entry.HalfHourlyPencePerKwh!,
                $"Provider '{entry.Name}' rates");
            providers.Add(new ProviderTariff(
                entry.Name,
                entry.StandingChargePencePerDay.Value,
                rates));
        }

        return providers;
    }

    private static Dictionary<DayOfWeek, IReadOnlyList<decimal>> ParseDayMap(
        Dictionary<string, decimal[]?> days,
        string context)
    {
        var parsed = new Dictionary<DayOfWeek, IReadOnlyList<decimal>>();
        foreach (var (name, values) in days)
        {
            if (!DayNames.TryGetValue(name, out var day))
            {
                throw new FormatException($"{context} has unknown day '{name}'.");
            }

            if (values is null)
            {
                throw new FormatException(
                    $"{context} day '{name}' must be an array of numbers.");
            }

            if (!parsed.TryAdd(day, values))
            {
                throw new FormatException($"{context} specifies day '{day}' more than once.");
            }
        }

        return parsed;
    }

    private sealed class UsageDto
    {
        public string? Name { get; set; }

        public Dictionary<string, decimal[]?>? Days { get; set; }
    }

    private sealed class ProvidersDto
    {
        public List<ProviderDto?>? Providers { get; set; }
    }

    private sealed class ProviderDto
    {
        public string? Name { get; set; }

        public decimal? StandingChargePencePerDay { get; set; }

        public decimal? UnitRatePencePerKwh { get; set; }

        public Dictionary<string, decimal[]?>? HalfHourlyPencePerKwh { get; set; }
    }
}
