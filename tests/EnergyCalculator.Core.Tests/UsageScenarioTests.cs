using EnergyCalculator.Core;

namespace EnergyCalculator.Core.Tests;

public sealed class UsageScenarioTests
{
    [Fact]
    public void Constructor_WithValidValues_StoresTheScenario()
    {
        // Arrange
        var profile = new UsageProfile(ValidDays());

        // Act
        var scenario = new UsageScenario("Average week", profile);

        // Assert
        scenario.Name.ShouldBe("Average week");
        scenario.Profile.ShouldBeSameAs(profile);
    }

    [Fact]
    public void Constructor_WithNullName_ThrowsArgumentNullException()
    {
        // Arrange
        var profile = new UsageProfile(ValidDays());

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
    public void Constructor_WithMissingName_ThrowsArgumentException(string name)
    {
        // Arrange
        var profile = new UsageProfile(ValidDays());

        // Act
        Action act = () => _ = new UsageScenario(name, profile);

        // Assert
        act.ShouldThrow<ArgumentException>().ParamName.ShouldBe("name");
    }

    [Fact]
    public void Constructor_WithNullProfile_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = new UsageScenario("Average week", null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("profile");
    }

    private static Dictionary<DayOfWeek, IReadOnlyList<decimal>> ValidDays()
    {
        var days = new Dictionary<DayOfWeek, IReadOnlyList<decimal>>();
        foreach (var day in Enum.GetValues<DayOfWeek>())
        {
            days[day] = Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay).ToArray();
        }

        return days;
    }
}
