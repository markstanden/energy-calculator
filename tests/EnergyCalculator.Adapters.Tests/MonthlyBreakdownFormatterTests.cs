using System.Text.Json;
using EnergyCalculator.Core;

namespace EnergyCalculator.Adapters.Tests;

public sealed class MonthlyBreakdownFormatterTests
{
    [Fact]
    public void FormatTable_SingleProvider_ReturnsExpectedLines()
    {
        // Arrange
        EnergyScenariosReport report = SampleReport();

        // Act
        string result = MonthlyBreakdownFormatter.FormatTable(report);

        // Assert
        result.ShouldBe(
            """
            Monthly breakdown for 2026 (GBP)
            Scenario: Average week
            Provider: Example Flat
            Month | Days | Total kWh | Standing charge | Usage cost | Total cost
            January | 31 | 100.50 | 15.50 | 20.00 | 35.50
            February | 28 | 90.25 | 14.00 | 18.05 | 32.05
            Annual | 59 | 190.75 | 29.50 | 38.05 | 67.55
            """);
    }

    [Fact]
    public void FormatTable_TwoScenarios_SeparatesSections()
    {
        // Arrange
        EnergyScenariosReport report = new(2026,
        [
            new ScenarioCostComparison("Low",
                new EnergyCostComparison(2026,
                [
                    new ProviderCostBreakdown("Flat A",
                        [new MonthlyCost(12, 31, 10m, 1.50m, 2.50m, 4.00m)],
                        1.50m,
                        2.50m,
                        4.00m),
                ])),
            new ScenarioCostComparison("High",
                new EnergyCostComparison(2026,
                [
                    new ProviderCostBreakdown("Flat B",
                        [new MonthlyCost(12, 31, 20m, 1.60m, 5.00m, 6.60m)],
                        1.60m,
                        5.00m,
                        6.60m),
                ])),
        ]);

        // Act
        string result = MonthlyBreakdownFormatter.FormatTable(report);

        // Assert
        result.ShouldBe(
            """
            Monthly breakdown for 2026 (GBP)
            Scenario: Low
            Provider: Flat A
            Month | Days | Total kWh | Standing charge | Usage cost | Total cost
            December | 31 | 10.00 | 1.50 | 2.50 | 4.00
            Annual | 31 | 10.00 | 1.50 | 2.50 | 4.00

            Scenario: High
            Provider: Flat B
            Month | Days | Total kWh | Standing charge | Usage cost | Total cost
            December | 31 | 20.00 | 1.60 | 5.00 | 6.60
            Annual | 31 | 20.00 | 1.60 | 5.00 | 6.60
            """);
    }

    [Fact]
    public void FormatTable_TwoProvidersInOneScenario_SeparatesProviderSections()
    {
        // Arrange
        EnergyScenariosReport report = new(2026,
        [
            new ScenarioCostComparison("Low",
                new EnergyCostComparison(2026,
                [
                    new ProviderCostBreakdown("Flat A",
                        [new MonthlyCost(1, 31, 10m, 1.50m, 2.50m, 4.00m)],
                        1.50m,
                        2.50m,
                        4.00m),
                    new ProviderCostBreakdown("Flat B",
                        [new MonthlyCost(1, 31, 10m, 1.60m, 3.00m, 4.60m)],
                        1.60m,
                        3.00m,
                        4.60m),
                ])),
        ]);

        // Act
        string result = MonthlyBreakdownFormatter.FormatTable(report);

        // Assert
        result.ShouldBe(
            """
            Monthly breakdown for 2026 (GBP)
            Scenario: Low
            Provider: Flat A
            Month | Days | Total kWh | Standing charge | Usage cost | Total cost
            January | 31 | 10.00 | 1.50 | 2.50 | 4.00
            Annual | 31 | 10.00 | 1.50 | 2.50 | 4.00

            Provider: Flat B
            Month | Days | Total kWh | Standing charge | Usage cost | Total cost
            January | 31 | 10.00 | 1.60 | 3.00 | 4.60
            Annual | 31 | 10.00 | 1.60 | 3.00 | 4.60
            """);
    }

    [Fact]
    public void FormatTable_NullReport_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = MonthlyBreakdownFormatter.FormatTable(null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("report");
    }

    [Fact]
    public void FormatJson_SampleReport_ReturnsCamelCaseBreakdown()
    {
        // Arrange
        EnergyScenariosReport report = SampleReport();

        // Act
        string result = MonthlyBreakdownFormatter.FormatJson(report);

        // Assert
        result.ShouldContain("\n");
        using JsonDocument document = JsonDocument.Parse(result);
        JsonElement root = document.RootElement;
        root.GetProperty("year").GetInt32().ShouldBe(2026);
        JsonElement scenario = root.GetProperty("scenarios")[0];
        scenario.GetProperty("scenarioName").GetString().ShouldBe("Average week");
        JsonElement comparison = scenario.GetProperty("comparison");
        comparison.GetProperty("year").GetInt32().ShouldBe(2026);
        JsonElement provider = comparison.GetProperty("providers")[0];
        provider.GetProperty("providerName").GetString().ShouldBe("Example Flat");
        JsonElement january = provider.GetProperty("months")[0];
        january.GetProperty("month").GetInt32().ShouldBe(1);
        january.GetProperty("totalPounds").GetDecimal().ShouldBe(35.50m);
        provider.GetProperty("annualTotalPounds").GetDecimal().ShouldBe(67.55m);
    }

    [Fact]
    public void FormatJson_NullReport_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = MonthlyBreakdownFormatter.FormatJson(null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("report");
    }

    private static EnergyScenariosReport SampleReport() =>
        new(2026,
        [
            new ScenarioCostComparison("Average week",
                new EnergyCostComparison(2026,
                [
                    new ProviderCostBreakdown("Example Flat",
                        [
                            new MonthlyCost(1, 31, 100.50m, 15.50m, 20.00m, 35.50m),
                            new MonthlyCost(2, 28, 90.25m, 14.00m, 18.05m, 32.05m),
                        ],
                        29.50m,
                        38.05m,
                        67.55m),
                ])),
        ]);
}
