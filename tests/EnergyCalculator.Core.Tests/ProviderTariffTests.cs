using EnergyCalculator.Core;

namespace EnergyCalculator.Core.Tests;

public sealed class ProviderTariffTests
{
    [Fact]
    public void Constructor_WithValidValues_StoresTheTariff()
    {
        // Act
        var tariff = new ProviderTariff("Example Fixed", 53.25m, 24.5m);

        // Assert
        tariff.Name.ShouldBe("Example Fixed");
        tariff.StandingChargePencePerDay.ShouldBe(53.25m);
        tariff.UnitRatePencePerKwh.ShouldBe(24.5m);
    }

    [Fact]
    public void Constructor_WithNullName_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = new ProviderTariff(null!, 1m, 2m);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("name");
    }

    // Why not use property here: empty and whitespace-only names are the fixed whitespace boundaries.
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Constructor_WithMissingName_ThrowsArgumentException(string name)
    {
        // Act
        Action act = () => _ = new ProviderTariff(name, 1m, 2m);

        // Assert
        act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("name");
    }

    [Fact]
    public void Constructor_WithNegativeStandingCharge_ThrowsArgumentOutOfRangeException()
    {
        // Act
        Action act = () => _ = new ProviderTariff("Example", -0.01m, 2m);

        // Assert
        var exception = act.ShouldThrow<ArgumentOutOfRangeException>();
        exception.ParamName.ShouldBe("standingChargePencePerDay");
        exception.ActualValue.ShouldBe(-0.01m);
    }

    [Fact]
    public void Constructor_WithNegativeUnitRate_ThrowsArgumentOutOfRangeException()
    {
        // Act
        Action act = () => _ = new ProviderTariff("Example", 1m, -0.01m);

        // Assert
        var exception = act.ShouldThrow<ArgumentOutOfRangeException>();
        exception.ParamName.ShouldBe("unitRatePencePerKwh");
        exception.ActualValue.ShouldBe(-0.01m);
    }

    [Fact]
    public void Constructor_WithZeroCharges_AcceptsTheBoundary()
    {
        // Act
        var tariff = new ProviderTariff("Free", 0m, 0m);

        // Assert
        tariff.StandingChargePencePerDay.ShouldBe(0m);
        tariff.UnitRatePencePerKwh.ShouldBe(0m);
    }

    [Fact]
    public void Constructor_WithHalfHourlyRates_StoresTheRateSchedule()
    {
        // Arrange
        var rates = ValidHalfHourlyRates(12.5m);

        // Act
        var tariff = new ProviderTariff("Half-hourly", 62.9201m, rates);

        // Assert
        tariff.StandingChargePencePerDay.ShouldBe(62.9201m);
        tariff.UnitRatePencePerKwh.ShouldBeNull();
        tariff.HalfHourlyPencePerKwhByDay.ShouldNotBeNull();
        tariff.HalfHourlyPencePerKwhByDay[DayOfWeek.Monday].ShouldBe(
            Enumerable.Repeat(12.5m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public void Constructor_WithNullHalfHourlyRates_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = new ProviderTariff(
            "Half-hourly",
            50m,
            (IReadOnlyDictionary<DayOfWeek, IReadOnlyList<decimal>>)null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("halfHourlyPencePerKwhByDay");
    }

    [Fact]
    public void Constructor_WithHalfHourlyRatesMissingDay_ThrowsArgumentException()
    {
        // Arrange
        var rates = ValidHalfHourlyRates(1m);
        rates.Remove(DayOfWeek.Monday);

        // Act
        Action act = () => _ = new ProviderTariff("Half-hourly", 50m, rates);

        // Assert
        var exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyPencePerKwhByDay");
        exception.Message.ShouldContain("Monday");
    }

    [Fact]
    public void Constructor_WithNullDayRates_ThrowsArgumentNullException()
    {
        // Arrange
        var rates = ValidHalfHourlyRates(1m);
        rates[DayOfWeek.Monday] = null!;

        // Act
        Action act = () => _ = new ProviderTariff("Half-hourly", 50m, rates);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("halfHourlyPencePerKwhByDay");
    }

    // Why not use property here: 47 and 49 are the fixed boundaries either side of 48 rates.
    [Theory]
    [InlineData(47)]
    [InlineData(49)]
    public void Constructor_WithHalfHourlyRateCountOtherThan48_ThrowsArgumentException(int count)
    {
        // Arrange
        var rates = ValidHalfHourlyRates(1m);
        rates[DayOfWeek.Monday] = Enumerable.Repeat(1m, count).ToArray();

        // Act
        Action act = () => _ = new ProviderTariff("Half-hourly", 50m, rates);

        // Assert
        var exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyPencePerKwhByDay");
        exception.Message.ShouldContain("Monday");
        exception.Message.ShouldContain("48");
    }

    [Fact]
    public void Constructor_WithNegativeHalfHourlyRate_ThrowsArgumentException()
    {
        // Arrange
        var rates = ValidHalfHourlyRates(1m);
        var monday = Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay).ToArray();
        monday[12] = -0.01m;
        rates[DayOfWeek.Monday] = monday;

        // Act
        Action act = () => _ = new ProviderTariff("Half-hourly", 50m, rates);

        // Assert
        var exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyPencePerKwhByDay");
        exception.Message.ShouldContain("Monday");
        exception.Message.ShouldContain("negative");
    }

    private static Dictionary<DayOfWeek, IReadOnlyList<decimal>> ValidHalfHourlyRates(decimal rate)
    {
        var rates = new Dictionary<DayOfWeek, IReadOnlyList<decimal>>();
        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            rates[day] = Enumerable.Repeat(rate, UsageProfile.IntervalsPerDay).ToArray();
        }

        return rates;
    }
}
