using EnergyCalculator.Core;

namespace EnergyCalculator.Core.Tests;

public sealed class UsageScenarioTests
{
    [Fact]
    public static void Constructor_ValidValues_StoresTheScenario()
    {
        // Arrange
        UsageProfile profile = new(ValidDays());

        // Act
        UsageScenario scenario = new("Average week", profile);

        // Assert
        scenario.Name.ShouldBe("Average week");
        scenario.Profile.ShouldBeSameAs(profile);
    }

    [Fact]
    public void Constructor_NullName_ThrowsArgumentNullException()
    {
        // Arrange
        UsageProfile profile = new(ValidDays());

        // Act
        Action act = () => _ = new UsageScenario(null!, profile);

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
        // Arrange
        UsageProfile profile = new(ValidDays());

        // Act
        Action act = () => _ = new UsageScenario(name, profile);

        // Assert
        act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("name");
    }

    [Fact]
    public void Constructor_NullProfile_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = new UsageScenario("Average week", null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("profile");
    }

    private static Dictionary<DayOfWeek, IReadOnlyList<decimal>> ValidDays()
    {
        Dictionary<DayOfWeek, IReadOnlyList<decimal>> days = [];
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            days[day] = [.. Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay)];
        }

        return days;
    }
}
