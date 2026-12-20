using System.Globalization;
using System.Text.Json;
using EnergyCalculator.Core;

namespace EnergyCalculator.Adapters;

/// <summary>
/// Formats scenario cost comparisons as a text table or camelCase JSON.
/// </summary>
public static class MonthlyBreakdownFormatter
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
    };

    /// <summary>
    /// Renders the report as one table per provider under each scenario, with
    /// invariant month names and two-decimal values in pounds.
    /// </summary>
    /// <param name="report">The scenario comparison report to render.</param>
    /// <returns>The formatted table text separated by newline characters.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="report"/> is null.
    /// </exception>
    public static string FormatTable(EnergyScenariosReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        List<string> lines = [$"Monthly breakdown for {report.Year} (GBP)"];
        for (int scenarioIndex = 0; scenarioIndex < report.Scenarios.Count; scenarioIndex++)
        {
            if (scenarioIndex > 0)
            {
                lines.Add(string.Empty);
            }

            ScenarioCostComparison scenario = report.Scenarios[scenarioIndex];
            lines.Add($"Scenario: {scenario.ScenarioName}");
            for (int providerIndex = 0;
                providerIndex < scenario.Comparison.Providers.Count;
                providerIndex++)
            {
                if (providerIndex > 0)
                {
                    lines.Add(string.Empty);
                }

                AddProvider(lines, scenario.Comparison.Providers[providerIndex]);
            }
        }

        return string.Join('\n', lines);
    }

    /// <summary>
    /// Serializes the report as indented camelCase JSON.
    /// </summary>
    /// <param name="report">The scenario comparison report to serialize.</param>
    /// <returns>The JSON text.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="report"/> is null.
    /// </exception>
    public static string FormatJson(EnergyScenariosReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return JsonSerializer.Serialize(report, _jsonOptions);
    }

    private static void AddProvider(List<string> lines, ProviderCostBreakdown provider)
    {
        lines.Add($"Provider: {provider.ProviderName}");
        lines.Add("Month | Days | Total kWh | Standing charge | Usage cost | Total cost");
        foreach (MonthlyCost month in provider.Months)
        {
            lines.Add(string.Join(
                " | ",
                CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(month.Month),
                month.Days.ToString(CultureInfo.InvariantCulture),
                FormatPounds(month.TotalKwh),
                FormatPounds(month.StandingChargePounds),
                FormatPounds(month.UsageCostPounds),
                FormatPounds(month.TotalPounds)));
        }

        lines.Add(string.Join(
            " | ",
            "Annual",
            provider.Months.Sum(month => month.Days).ToString(CultureInfo.InvariantCulture),
            FormatPounds(provider.Months.Sum(month => month.TotalKwh)),
            FormatPounds(provider.AnnualStandingChargePounds),
            FormatPounds(provider.AnnualUsageCostPounds),
            FormatPounds(provider.AnnualTotalPounds)));
    }

    private static string FormatPounds(decimal value) =>
        value.ToString("F2", CultureInfo.InvariantCulture);
}
