using EnergyCalculator.Core;

namespace EnergyCalculator.Core.Tests;

public sealed class EnergyCostCalculatorTests
{
    private static readonly ProviderTariff StandardTariff = new("Example Fixed", 50m, 10m);

    [Fact]
    public void Compare_For2026_ReturnsTwelveCalendarMonths()
    {
        // Act
        var result = EnergyCostCalculator.Compare(CreateUsage(1m), [StandardTariff], 2026);

        // Assert
        result.Year.ShouldBe(2026);
        var provider = result.Providers.ShouldHaveSingleItem();
        provider.ProviderName.ShouldBe("Example Fixed");
        provider.Months.Select(month => month.Month).ShouldBe(Enumerable.Range(1, 12));
        provider.Months.Select(month => month.Days).ShouldBe(
            [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]);
    }

    [Fact]
    public void Compare_ForJanuary_ReturnsExpectedMonthlyCost()
    {
        // Act
        var result = EnergyCostCalculator.Compare(CreateUsage(1m), [StandardTariff], 2026);

        // Assert
        var january = result.Providers.ShouldHaveSingleItem().Months[0];
        january.ShouldBe(new MonthlyCost(1, 31, 1488m, 15.50m, 148.80m, 164.30m));
    }

    [Fact]
    public void Compare_ForLeapYearFebruary_UsesTwentyNineDays()
    {
        // Act
        var result = EnergyCostCalculator.Compare(CreateUsage(1m), [StandardTariff], 2024);

        // Assert
        var february = result.Providers.ShouldHaveSingleItem().Months[1];
        february.ShouldBe(new MonthlyCost(2, 29, 1392m, 14.50m, 139.20m, 153.70m));
    }

    [Fact]
    public void Compare_ForFullYear_SumsMonthlyCostsIntoAnnualTotals()
    {
        // Act
        var result = EnergyCostCalculator.Compare(CreateUsage(1m), [StandardTariff], 2026);

        // Assert
        var provider = result.Providers.ShouldHaveSingleItem();
        provider.AnnualStandingChargePounds.ShouldBe(182.50m);
        provider.AnnualUsageCostPounds.ShouldBe(1752.00m);
        provider.AnnualTotalPounds.ShouldBe(1934.50m);
    }

    [Fact]
    public void Compare_MultipleProviders_ReturnsEachProviderInInputOrder()
    {
        // Arrange
        var providers = new ProviderTariff[]
        {
            new("First", 50m, 10m),
            new("Second", 60m, 8m),
        };

        // Act
        var result = EnergyCostCalculator.Compare(CreateUsage(1m), providers, 2026);

        // Assert
        result.Providers.Select(provider => provider.ProviderName).ShouldBe(["First", "Second"]);
        result.Providers[0].AnnualTotalPounds.ShouldBe(1934.50m);
        result.Providers[1].AnnualTotalPounds.ShouldBe(1620.60m);
    }

    [Fact]
    public void Compare_HalfHourlyRates_ChargesEachSlotRate()
    {
        // Arrange
        var usageDays = CreateUsageDays(0m);
        usageDays[DayOfWeek.Monday] = [1m, 2m, .. Enumerable.Repeat(0m, UsageProfile.IntervalsPerDay - 2)];
        var tariff = new ProviderTariff("Half-hourly", 0m, CreateHalfHourlyRates(10m, 20m));

        // Act
        var result = EnergyCostCalculator.Compare(new UsageProfile(usageDays), [tariff], 2026);

        // Assert
        result.Providers.ShouldHaveSingleItem().Months[0]
            .ShouldBe(new MonthlyCost(1, 31, 12m, 0m, 2.00m, 2.00m));
    }

    [Fact]
    public void Compare_HalfHourlyRates_SumsAnnualUsageCost()
    {
        // Arrange
        var usageDays = CreateUsageDays(0m);
        usageDays[DayOfWeek.Monday] = [1m, 2m, .. Enumerable.Repeat(0m, UsageProfile.IntervalsPerDay - 2)];
        var tariff = new ProviderTariff("Half-hourly", 0m, CreateHalfHourlyRates(10m, 20m));

        // Act
        var result = EnergyCostCalculator.Compare(new UsageProfile(usageDays), [tariff], 2026);

        // Assert
        result.Providers.ShouldHaveSingleItem().AnnualUsageCostPounds.ShouldBe(26.00m);
    }

    [Fact]
    public void Compare_FractionalUsagePence_RoundsHalfAwayFromZero()
    {
        // Arrange
        var usage = CreateUsageDays(0m);
        usage[DayOfWeek.Monday] = [1m, .. Enumerable.Repeat(0m, UsageProfile.IntervalsPerDay - 1)];
        var tariff = new ProviderTariff("Rounding", 0m, 0.125m);

        // Act
        var result = EnergyCostCalculator.Compare(new UsageProfile(usage), [tariff], 2026);

        // Assert
        result.Providers.ShouldHaveSingleItem().Months[0].UsageCostPounds.ShouldBe(0.01m);
    }

    [Fact]
    public void Compare_FractionalStandingPence_RoundsHalfAwayFromZero()
    {
        // Arrange
        var tariff = new ProviderTariff("Rounding", 0.15m, 0m);

        // Act
        var result = EnergyCostCalculator.Compare(CreateUsage(0m), [tariff], 2026);

        // Assert
        result.Providers.ShouldHaveSingleItem().Months[3].StandingChargePounds.ShouldBe(0.05m);
    }

    [Fact]
    public void Compare_DistinctWeekdayProfiles_MapsEachWeekdayOccurrence()
    {
        // Arrange
        var usageDays = new Dictionary<DayOfWeek, IReadOnlyList<decimal>>();
        var rateDays = new Dictionary<DayOfWeek, IReadOnlyList<decimal>>();
        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            var value = (decimal)((int)day + 1);
            usageDays[day] = Enumerable.Repeat(value, UsageProfile.IntervalsPerDay).ToArray();
            rateDays[day] = Enumerable.Repeat(value, UsageProfile.IntervalsPerDay).ToArray();
        }

        var tariff = new ProviderTariff("Half-hourly", 0m, rateDays);

        // Act
        var result = EnergyCostCalculator.Compare(new UsageProfile(usageDays), [tariff], 2026);

        // Assert
        result.Providers.ShouldHaveSingleItem().Months[2]
            .ShouldBe(new MonthlyCost(3, 31, 5664m, 0m, 275.52m, 275.52m));
    }

    [Fact]
    public void Compare_FractionalComponents_RoundsBeforeSumming()
    {
        // Arrange
        var usageDays = CreateUsageDays(0m);
        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            usageDays[day] = [1m, .. Enumerable.Repeat(0m, UsageProfile.IntervalsPerDay - 1)];
        }

        var tariff = new ProviderTariff("Rounding", 0.15m, 0.15m);

        // Act
        var result = EnergyCostCalculator.Compare(new UsageProfile(usageDays), [tariff], 2026);

        // Assert
        var provider = result.Providers.ShouldHaveSingleItem();
        provider.Months[3].ShouldBe(new MonthlyCost(4, 30, 30m, 0.05m, 0.05m, 0.10m));
        provider.AnnualStandingChargePounds.ShouldBe(0.59m);
        provider.AnnualUsageCostPounds.ShouldBe(0.59m);
        provider.AnnualTotalPounds.ShouldBe(1.18m);
    }

    [Fact]
    public void Compare_NullUsage_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = EnergyCostCalculator.Compare(null!, [StandardTariff], 2026);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("usage");
    }

    [Fact]
    public void Compare_NullProviders_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = EnergyCostCalculator.Compare(CreateUsage(1m), null!, 2026);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("providers");
    }

    [Fact]
    public void Compare_NoProviders_ThrowsArgumentException()
    {
        // Act
        Action act = () => _ = EnergyCostCalculator.Compare(CreateUsage(1m), [], 2026);

        // Assert
        var exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("providers");
        exception.Message.ShouldContain("At least one");
    }

    [Fact]
    public void Compare_NullProviderEntry_ThrowsArgumentNullException()
    {
        // Arrange
        ProviderTariff[] providers = [null!];

        // Act
        Action act = () => _ = EnergyCostCalculator.Compare(CreateUsage(1m), providers, 2026);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("providers");
    }

    [Fact]
    public void Compare_DuplicateProviderNamesIgnoringCase_ThrowsArgumentException()
    {
        // Arrange
        ProviderTariff[] providers =
        [
            new("Example", 50m, 10m),
            new("example", 60m, 8m),
        ];

        // Act
        Action act = () => _ = EnergyCostCalculator.Compare(CreateUsage(1m), providers, 2026);

        // Assert
        var exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("providers");
        exception.Message.ShouldContain("Duplicate provider name");
    }

    // Why not use property here: 0 and 10000 are the fixed boundaries either side of 1..9999.
    [Theory]
    [InlineData(0)]
    [InlineData(10000)]
    public void Compare_YearOutOfRange_ThrowsArgumentOutOfRangeException(int year)
    {
        // Act
        Action act = () => _ = EnergyCostCalculator.Compare(CreateUsage(1m), [StandardTariff], year);

        // Assert
        var exception = act.ShouldThrow<ArgumentOutOfRangeException>();
        exception.ParamName.ShouldBe("year");
        exception.ActualValue.ShouldBe(year);
    }

    // Why not use property here: both ends of the supported DateOnly year range are fixed boundaries.
    [Theory]
    [InlineData(1)]
    [InlineData(9999)]
    public void Compare_BoundaryYear_ReturnsTwelveMonths(int year)
    {
        // Act
        var result = EnergyCostCalculator.Compare(CreateUsage(1m), [StandardTariff], year);

        // Assert
        result.Providers.ShouldHaveSingleItem().Months.Count.ShouldBe(12);
    }

    [Fact]
    public void CompareScenarios_MultipleScenarios_ReturnsComparisonsInInputOrder()
    {
        // Arrange
        UsageScenario[] scenarios =
        [
            new("Low", CreateUsage(1m)),
            new("High", CreateUsage(2m)),
        ];

        // Act
        var result = EnergyCostCalculator.CompareScenarios(scenarios, [StandardTariff], 2026);

        // Assert
        result.Year.ShouldBe(2026);
        result.Scenarios.Select(scenario => scenario.ScenarioName).ShouldBe(["Low", "High"]);
        result.Scenarios[0].Comparison.Providers.ShouldHaveSingleItem()
            .AnnualTotalPounds.ShouldBe(1934.50m);
        result.Scenarios[1].Comparison.Providers.ShouldHaveSingleItem()
            .AnnualTotalPounds.ShouldBe(3686.50m);
    }

    [Fact]
    public void CompareScenarios_NullScenarios_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = EnergyCostCalculator.CompareScenarios(null!, [StandardTariff], 2026);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("scenarios");
    }

    [Fact]
    public void CompareScenarios_NullProviders_ThrowsArgumentNullException()
    {
        // Arrange
        UsageScenario[] scenarios = [new("Low", CreateUsage(1m))];

        // Act
        Action act = () => _ = EnergyCostCalculator.CompareScenarios(scenarios, null!, 2026);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("providers");
    }

    [Fact]
    public void CompareScenarios_NoScenarios_ThrowsArgumentException()
    {
        // Act
        Action act = () => _ = EnergyCostCalculator.CompareScenarios([], [StandardTariff], 2026);

        // Assert
        var exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("scenarios");
        exception.Message.ShouldContain("At least one usage scenario");
    }

    [Fact]
    public void CompareScenarios_NullScenarioEntry_ThrowsArgumentNullException()
    {
        // Arrange
        UsageScenario[] scenarios = [null!];

        // Act
        Action act = () => _ = EnergyCostCalculator.CompareScenarios(scenarios, [StandardTariff], 2026);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("scenarios");
    }

    [Fact]
    public void CompareScenarios_DuplicateScenarioNamesIgnoringCase_ThrowsArgumentException()
    {
        // Arrange
        UsageScenario[] scenarios =
        [
            new("Weekday", CreateUsage(1m)),
            new("weekday", CreateUsage(2m)),
        ];

        // Act
        Action act = () => _ = EnergyCostCalculator.CompareScenarios(scenarios, [StandardTariff], 2026);

        // Assert
        var exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("scenarios");
        exception.Message.ShouldContain("Duplicate scenario name");
    }

    private static UsageProfile CreateUsage(decimal intervalKwh) =>
        new(CreateUsageDays(intervalKwh));

    private static Dictionary<DayOfWeek, IReadOnlyList<decimal>> CreateUsageDays(decimal intervalKwh)
    {
        var days = new Dictionary<DayOfWeek, IReadOnlyList<decimal>>();
        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            days[day] = Enumerable.Repeat(intervalKwh, UsageProfile.IntervalsPerDay).ToArray();
        }

        return days;
    }

    private static Dictionary<DayOfWeek, IReadOnlyList<decimal>> CreateHalfHourlyRates(
        decimal firstSlot,
        decimal secondSlot)
    {
        var rates = new Dictionary<DayOfWeek, IReadOnlyList<decimal>>();
        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            var dayRates = Enumerable.Repeat(0m, UsageProfile.IntervalsPerDay).ToArray();
            dayRates[0] = firstSlot;
            dayRates[1] = secondSlot;
            rates[day] = dayRates;
        }

        return rates;
    }
}
