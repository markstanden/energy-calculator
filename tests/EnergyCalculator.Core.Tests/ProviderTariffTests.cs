using EnergyCalculator.Core;

namespace EnergyCalculator.Core.Tests;

public sealed class ProviderTariffTests
{
    [Fact]
    public static void Constructor_ValidValues_StoresTheTariff()
    {
        // Act
        ProviderTariff tariff = new("Example Fixed", 53.25m, 24.5m);

        // Assert
        tariff.Name.ShouldBe("Example Fixed");
        tariff.StandingChargePencePerDay.ShouldBe(53.25m);
        tariff.UnitRatePencePerKwh.ShouldBe(24.5m);
        tariff.HalfHourlyPencePerKwhByDay.ShouldBeNull();
    }

    [Fact]
    public void Constructor_NullName_ThrowsArgumentNullException()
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
    public void Constructor_MissingName_ThrowsArgumentException(string name)
    {
        // Act
        Action act = () => _ = new ProviderTariff(name, 1m, 2m);

        // Assert
        act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("name");
    }

    [Fact]
    public static void Constructor_NegativeStandingCharge_ThrowsArgumentOutOfRangeException()
    {
        // Act
        Action act = () => _ = new ProviderTariff("Example", -0.01m, 2m);

        // Assert
        ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
        exception.ParamName.ShouldBe("standingChargePencePerDay");
        exception.ActualValue.ShouldBe(-0.01m);
        exception.Message.ShouldContain("must not be negative");
    }

    [Fact]
    public static void Constructor_NegativeUnitRate_ThrowsArgumentOutOfRangeException()
    {
        // Act
        Action act = () => _ = new ProviderTariff("Example", 1m, -0.01m);

        // Assert
        ArgumentOutOfRangeException exception = act.ShouldThrow<ArgumentOutOfRangeException>();
        exception.ParamName.ShouldBe("unitRatePencePerKwh");
        exception.ActualValue.ShouldBe(-0.01m);
        exception.Message.ShouldContain("must not be negative");
    }

    [Fact]
    public static void Constructor_ZeroCharges_AcceptsTheBoundary()
    {
        // Act
        ProviderTariff tariff = new("Free", 0m, 0m);

        // Assert
        tariff.StandingChargePencePerDay.ShouldBe(0m);
        tariff.UnitRatePencePerKwh.ShouldBe(0m);
    }

    [Fact]
    public static void Constructor_HalfHourlyRates_StoresTheRateSchedule()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> rates = ValidHalfHourlyRates(12.5m);

        // Act
        ProviderTariff tariff = new("Half-hourly", 62.9201m, rates);

        // Assert
        tariff.StandingChargePencePerDay.ShouldBe(62.9201m);
        tariff.UnitRatePencePerKwh.ShouldBeNull();
        tariff.HalfHourlyPencePerKwhByDay.ShouldNotBeNull();
        tariff.HalfHourlyPencePerKwhByDay[DayOfWeek.Monday].ShouldBe(
            Enumerable.Repeat(12.5m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public void Constructor_NullHalfHourlyRates_ThrowsArgumentNullException()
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
    public static void Constructor_HalfHourlyRatesMissingDay_ThrowsArgumentException()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> rates = ValidHalfHourlyRates(1m);
        rates.Remove(DayOfWeek.Monday);

        // Act
        Action act = () => _ = new ProviderTariff("Half-hourly", 50m, rates);

        // Assert
        ArgumentException exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyPencePerKwhByDay");
        exception.Message.ShouldContain("Monday");
    }

    [Fact]
    public void Constructor_NullDayRates_ThrowsArgumentNullException()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> rates = ValidHalfHourlyRates(1m);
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
    public static void Constructor_HalfHourlyRateCountOtherThan48_ThrowsArgumentException(int count)
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> rates = ValidHalfHourlyRates(1m);
        rates[DayOfWeek.Monday] = [.. Enumerable.Repeat(1m, count)];

        // Act
        Action act = () => _ = new ProviderTariff("Half-hourly", 50m, rates);

        // Assert
        ArgumentException exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyPencePerKwhByDay");
        exception.Message.ShouldContain("Monday");
        exception.Message.ShouldContain("48");
    }

    [Fact]
    public static void Constructor_NegativeHalfHourlyRate_ThrowsArgumentException()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> rates = ValidHalfHourlyRates(1m);
        decimal[] monday = [.. Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay)];
        monday[12] = -0.01m;
        rates[DayOfWeek.Monday] = monday;

        // Act
        Action act = () => _ = new ProviderTariff("Half-hourly", 50m, rates);

        // Assert
        ArgumentException exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyPencePerKwhByDay");
        exception.Message.ShouldContain("Monday");
        exception.Message.ShouldContain("negative");
    }

    [Fact]
    public static void Constructor_MutatingHalfHourlySourceArray_LeavesTariffUnchanged()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> rates = ValidHalfHourlyRates(1m);
        ProviderTariff tariff = new("Half-hourly", 50m, rates);

        // Act
        ((decimal[])rates[DayOfWeek.Monday])[0] = 99m;

        // Assert
        tariff.HalfHourlyPencePerKwhByDay![DayOfWeek.Monday].ShouldBe(
            Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public static void Constructor_ReplacingHalfHourlySourceDay_LeavesTariffUnchanged()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> rates = ValidHalfHourlyRates(1m);
        ProviderTariff tariff = new("Half-hourly", 50m, rates);

        // Act
        rates[DayOfWeek.Monday] = [.. Enumerable.Repeat(7m, UsageProfile.IntervalsPerDay)];

        // Assert
        tariff.HalfHourlyPencePerKwhByDay![DayOfWeek.Monday].ShouldBe(
            Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public static void HalfHourlyPencePerKwhByDay_ReturnedDayList_CannotBeMutated()
    {
        // Arrange
        ProviderTariff tariff = new("Half-hourly", 50m, ValidHalfHourlyRates(1m));
        IReadOnlyList<decimal> monday = tariff.HalfHourlyPencePerKwhByDay![DayOfWeek.Monday];

        // Act
        Action act = () => ((IList<decimal>)monday)[0] = 2m;

        // Assert
        act.ShouldThrow<NotSupportedException>();
    }

    [Fact]
    public static void HalfHourlyPencePerKwhByDay_ReturnedView_CannotBeMutated()
    {
        // Arrange
        ProviderTariff tariff = new("Half-hourly", 50m, ValidHalfHourlyRates(1m));
        IReadOnlyDictionary<DayOfWeek, IReadOnlyList<decimal>> view = tariff.HalfHourlyPencePerKwhByDay!;

        // Act
        Action act = () => ((IDictionary<DayOfWeek, IReadOnlyList<decimal>>)view)[DayOfWeek.Monday] =
            [.. Enumerable.Repeat(2m, UsageProfile.IntervalsPerDay)];

        // Assert
        act.ShouldThrow<NotSupportedException>();
    }

    private static Dictionary<DayOfWeek, IReadOnlyList<decimal>> ValidHalfHourlyRates(decimal rate)
    {
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> rates = [];
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            decimal[] values = [.. Enumerable.Repeat(rate, UsageProfile.IntervalsPerDay)];
            rates[day] = values;
        }

        return rates;
    }
}
