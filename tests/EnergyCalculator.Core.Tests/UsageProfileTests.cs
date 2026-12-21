using EnergyCalculator.Core;

namespace EnergyCalculator.Core.Tests;

public sealed class UsageProfileTests
{
    // Why not use property here: the seven DayOfWeek enum values are the fixed domain boundaries.
    [Theory]
    [InlineData(DayOfWeek.Sunday)]
    [InlineData(DayOfWeek.Monday)]
    [InlineData(DayOfWeek.Tuesday)]
    [InlineData(DayOfWeek.Wednesday)]
    [InlineData(DayOfWeek.Thursday)]
    [InlineData(DayOfWeek.Friday)]
    [InlineData(DayOfWeek.Saturday)]
    public static void ForDay_ValidProfile_ReturnsTheDayIntervals(DayOfWeek day)
    {
        // Arrange
        decimal[] expected = [.. Enumerable.Repeat(0.5m, UsageProfile.IntervalsPerDay)];
        UsageProfile profile = new(CreateDays(0.5m));

        // Act
        IReadOnlyList<decimal> result = profile.ForDay(day);

        // Assert
        result.ShouldBe(expected);
    }

    [Fact]
    public void Constructor_NullDictionary_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = new UsageProfile(null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("halfHourlyKwhByDay");
    }

    [Fact]
    public static void Constructor_MissingDay_ThrowsArgumentException()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> days = CreateDays(1m);
        days.Remove(DayOfWeek.Monday);

        // Act
        Action act = () => _ = new UsageProfile(days);

        // Assert
        ArgumentException exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyKwhByDay");
        exception.Message.ShouldContain("Monday");
    }

    [Fact]
    public void Constructor_NullDayIntervals_ThrowsArgumentNullException()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> days = CreateDays(1m);
        days[DayOfWeek.Monday] = null!;

        // Act
        Action act = () => _ = new UsageProfile(days);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("halfHourlyKwhByDay");
    }

    // Why not use property here: 47 and 49 are the fixed boundaries either side of 48 intervals.
    [Theory]
    [InlineData(47)]
    [InlineData(49)]
    public static void Constructor_IntervalCountOtherThan48_ThrowsArgumentException(int count)
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> days = CreateDays(1m);
        days[DayOfWeek.Monday] = [.. Enumerable.Repeat(1m, count)];

        // Act
        Action act = () => _ = new UsageProfile(days);

        // Assert
        ArgumentException exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyKwhByDay");
        exception.Message.ShouldContain("Monday");
        exception.Message.ShouldContain("48");
    }

    [Fact]
    public static void Constructor_NegativeInterval_ThrowsArgumentException()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> days = CreateDays(1m);
        decimal[] monday = [.. Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay)];
        monday[17] = -0.01m;
        days[DayOfWeek.Monday] = monday;

        // Act
        Action act = () => _ = new UsageProfile(days);

        // Assert
        ArgumentException exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyKwhByDay");
        exception.Message.ShouldContain("Monday");
        exception.Message.ShouldContain("negative");
    }

    [Fact]
    public static void Constructor_ZeroIntervals_AcceptsTheBoundary()
    {
        // Act
        UsageProfile profile = new(CreateDays(0m));

        // Assert
        profile.ForDay(DayOfWeek.Monday).ShouldBe(
            [.. Enumerable.Repeat(0m, UsageProfile.IntervalsPerDay)]);
    }

    [Fact]
    public static void Constructor_MutatingSourceArray_LeavesProfileUnchanged()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> days = CreateDays(1m);
        UsageProfile profile = new(days);

        // Act
        ((decimal[])days[DayOfWeek.Monday])[0] = 99m;

        // Assert
        profile.ForDay(DayOfWeek.Monday).ShouldBe(
            Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public static void Constructor_ReplacingSourceDay_LeavesProfileUnchanged()
    {
        // Arrange
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> days = CreateDays(1m);
        UsageProfile profile = new(days);

        // Act
        days[DayOfWeek.Monday] = [.. Enumerable.Repeat(7m, UsageProfile.IntervalsPerDay)];

        // Assert
        profile.ForDay(DayOfWeek.Monday).ShouldBe(
            Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public static void ForDay_ReturnedDay_CannotBeMutated()
    {
        // Arrange
        UsageProfile profile = new(CreateDays(1m));
        IReadOnlyList<decimal> monday = profile.ForDay(DayOfWeek.Monday);

        // Act
        Action act = () => ((IList<decimal>)monday)[0] = 2m;

        // Assert
        act.ShouldThrow<NotSupportedException>();
    }

    private static Dictionary<DayOfWeek, IReadOnlyList<decimal>> CreateDays(decimal intervalKwh)
    {
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> days = [];
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            decimal[] values = [.. Enumerable.Repeat(intervalKwh, UsageProfile.IntervalsPerDay)];
            days[day] = values;
        }

        return days;
    }
}
