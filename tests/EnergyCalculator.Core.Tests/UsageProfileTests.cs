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
    public void ForDay_ValidProfile_ReturnsTheDayIntervals(DayOfWeek day)
    {
        // Arrange
        var expected = Enumerable.Repeat(0.5m, UsageProfile.IntervalsPerDay).ToArray();
        var profile = new UsageProfile(CreateDays(0.5m));

        // Act
        var result = profile.ForDay(day);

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
    public void Constructor_MissingDay_ThrowsArgumentException()
    {
        // Arrange
        var days = CreateDays(1m);
        days.Remove(DayOfWeek.Monday);

        // Act
        Action act = () => _ = new UsageProfile(days);

        // Assert
        var exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyKwhByDay");
        exception.Message.ShouldContain("Monday");
    }

    [Fact]
    public void Constructor_NullDayIntervals_ThrowsArgumentNullException()
    {
        // Arrange
        var days = CreateDays(1m);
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
    public void Constructor_IntervalCountOtherThan48_ThrowsArgumentException(int count)
    {
        // Arrange
        var days = CreateDays(1m);
        days[DayOfWeek.Monday] = Enumerable.Repeat(1m, count).ToArray();

        // Act
        Action act = () => _ = new UsageProfile(days);

        // Assert
        var exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyKwhByDay");
        exception.Message.ShouldContain("Monday");
        exception.Message.ShouldContain("48");
    }

    [Fact]
    public void Constructor_NegativeInterval_ThrowsArgumentException()
    {
        // Arrange
        var days = CreateDays(1m);
        var monday = Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay).ToArray();
        monday[17] = -0.01m;
        days[DayOfWeek.Monday] = monday;

        // Act
        Action act = () => _ = new UsageProfile(days);

        // Assert
        var exception = act.ShouldThrow<ArgumentException>();
        exception.ParamName.ShouldBe("halfHourlyKwhByDay");
        exception.Message.ShouldContain("Monday");
        exception.Message.ShouldContain("negative");
    }

    [Fact]
    public void Constructor_ZeroIntervals_AcceptsTheBoundary()
    {
        // Act
        var profile = new UsageProfile(CreateDays(0m));

        // Assert
        profile.ForDay(DayOfWeek.Monday).ShouldBe(
            Enumerable.Repeat(0m, UsageProfile.IntervalsPerDay).ToArray());
    }

    [Fact]
    public void Constructor_MutatingSourceArray_LeavesProfileUnchanged()
    {
        // Arrange
        var days = CreateDays(1m);
        var profile = new UsageProfile(days);

        // Act
        ((decimal[])days[DayOfWeek.Monday])[0] = 99m;

        // Assert
        profile.ForDay(DayOfWeek.Monday).ShouldBe(
            Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public void Constructor_ReplacingSourceDay_LeavesProfileUnchanged()
    {
        // Arrange
        var days = CreateDays(1m);
        var profile = new UsageProfile(days);

        // Act
        days[DayOfWeek.Monday] = Enumerable.Repeat(7m, UsageProfile.IntervalsPerDay).ToArray();

        // Assert
        profile.ForDay(DayOfWeek.Monday).ShouldBe(
            Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public void ForDay_ReturnedDay_CannotBeMutated()
    {
        // Arrange
        var profile = new UsageProfile(CreateDays(1m));
        var monday = profile.ForDay(DayOfWeek.Monday);

        // Act
        Action act = () => ((IList<decimal>)monday)[0] = 2m;

        // Assert
        act.ShouldThrow<NotSupportedException>();
    }

    private static Dictionary<DayOfWeek, IReadOnlyList<decimal>> CreateDays(decimal intervalKwh)
    {
        var days = new Dictionary<DayOfWeek, IReadOnlyList<decimal>>();
        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            days[day] = Enumerable.Repeat(intervalKwh, UsageProfile.IntervalsPerDay).ToArray();
        }

        return days;
    }
}
