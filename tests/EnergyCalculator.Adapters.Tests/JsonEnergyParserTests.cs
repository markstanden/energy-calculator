using System.Globalization;
using EnergyCalculator.Core;

namespace EnergyCalculator.Adapters.Tests;

public sealed class JsonEnergyParserTests
{
    [Fact]
    public void ParseUsage_ArrayOfScenarios_ReturnsNamedProfilesInOrder()
    {
        // Arrange
        string json = BuildUsageJson(("Low", 0.25m), ("High", 0.5m));

        // Act
        IReadOnlyList<UsageScenario> scenarios = JsonEnergyParser.ParseUsage(json);

        // Assert
        scenarios.Select(scenario => scenario.Name).ShouldBe(["Low", "High"]);
        scenarios[0].Profile.ForDay(DayOfWeek.Monday).ShouldBe(
            Enumerable.Repeat(0.25m, UsageProfile.IntervalsPerDay));
        scenarios[1].Profile.ForDay(DayOfWeek.Sunday).ShouldBe(
            Enumerable.Repeat(0.5m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public void ParseUsage_NullJson_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("json");
    }

    [Fact]
    public void ParseUsage_MalformedJson_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage("{");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("Usage JSON");
    }

    [Fact]
    public void ParseUsage_NullRoot_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage("null");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("Usage JSON");
    }

    [Fact]
    public void ParseUsage_EmptyArray_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage("[]");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("at least one scenario");
    }

    [Fact]
    public void ParseUsage_NullScenarioEntry_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage("[null]");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("scenario");
    }

    [Fact]
    public void ParseUsage_MissingName_ThrowsFormatException()
    {
        // Arrange
        string json = $$"""[{"days":{{CreateDayMap(1m)}}}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("name");
    }

    [Fact]
    public void ParseUsage_MissingDays_ThrowsFormatException()
    {
        // Arrange
        const string json = """[{"name":"Broken"}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("missing days");
    }

    [Fact]
    public void ParseUsage_UnknownDay_ThrowsFormatException()
    {
        // Arrange
        const string json = """[{"name":"Broken","days":{"Funday":[]}}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        FormatException exception = act.ShouldThrow<FormatException>();
        exception.Message.ShouldContain("Usage scenario 'Broken'");
        exception.Message.ShouldContain("Funday");
    }

    [Fact]
    public void ParseUsage_DuplicateDayIgnoringCase_ThrowsFormatException()
    {
        // Arrange
        string monday = string.Join(",", Enumerable.Repeat("1", UsageProfile.IntervalsPerDay));
        string json = "[{\"name\":\"Broken\",\"days\":{\"Monday\":[" + monday + "],\"monday\":[" + monday + "]}}]";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("more than once");
    }

    [Fact]
    public void ParseUsage_DuplicateExactDay_ThrowsFormatException()
    {
        // Arrange
        string extraMonday = string.Join(",", Enumerable.Repeat("2", UsageProfile.IntervalsPerDay));
        string dayMap = CreateDayMap(1m);
        string days = dayMap.Insert(
            dayMap.Length - 1,
            $",\"Monday\":[{extraMonday}]");
        string json = $$"""[{"name":"Broken","days":{{days}}}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("Usage JSON");
    }

    [Fact]
    public void ParseUsage_NullDayArray_ThrowsFormatException()
    {
        // Arrange
        const string json = """[{"name":"Broken","days":{"Monday":null}}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        FormatException exception = act.ShouldThrow<FormatException>();
        exception.Message.ShouldContain("Monday");
        exception.Message.ShouldContain("array");
    }

    [Fact]
    public void ParseUsage_MissingDay_ThrowsArgumentException()
    {
        // Arrange
        const string json = """[{"name":"Broken","days":{}}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        act.ShouldThrow<ArgumentException>().Message.ShouldContain("Sunday");
    }

    [Fact]
    public void ParseProviders_MixedRateShapes_ReturnsTariffsInOrder()
    {
        // Arrange
        string json = $$"""
            {
              "providers": [
                {
                  "name": "Flat",
                  "standingChargePencePerDay": 62.9201,
                  "unitRatePencePerKwh": 24.5
                },
                {
                  "name": "Half-hourly",
                  "standingChargePencePerDay": 62.9201,
                  "halfHourlyPencePerKwh": {{CreateDayMap(12.5m)}}
                }
              ]
            }
            """;

        // Act
        IReadOnlyList<ProviderTariff> providers = JsonEnergyParser.ParseProviders(json);

        // Assert
        providers.Select(provider => provider.Name).ShouldBe(["Flat", "Half-hourly"]);
        providers[0].UnitRatePencePerKwh.ShouldBe(24.5m);
        providers[1].UnitRatePencePerKwh.ShouldBeNull();
        providers[1].HalfHourlyPencePerKwhByDay.ShouldNotBeNull();
        providers[1].HalfHourlyPencePerKwhByDay![DayOfWeek.Monday].ShouldBe(
            Enumerable.Repeat(12.5m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public void ParseProviders_NullJson_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("json");
    }

    [Fact]
    public void ParseProviders_MalformedJson_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders("{");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("Providers JSON");
    }

    // Why not use property here: null root and missing array are the two fixed structural rejects.
    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    public void ParseProviders_MissingProvidersArray_ThrowsFormatException(string json)
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("providers");
    }

    [Fact]
    public void ParseProviders_NullProviderEntry_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders("""{"providers":[null]}""");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("provider");
    }

    [Fact]
    public void ParseProviders_MissingName_ThrowsFormatException()
    {
        // Arrange
        const string json = """{"providers":[{"standingChargePencePerDay":1,"unitRatePencePerKwh":2}]}""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("name");
    }

    [Fact]
    public void ParseProviders_MissingStandingCharge_ThrowsFormatException()
    {
        // Arrange
        const string json = """{"providers":[{"name":"Broken","unitRatePencePerKwh":2}]}""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("standingChargePencePerDay");
    }

    // Why not use property here: both rate shapes present and both absent are the two fixed shape rejects.
    [Theory]
    [InlineData("""{"name":"Broken","standingChargePencePerDay":1}""")]
    [InlineData("""{"name":"Broken","standingChargePencePerDay":1,"unitRatePencePerKwh":2,"halfHourlyPencePerKwh":{}}""")]
    public void ParseProviders_WrongRateShape_ThrowsFormatException(string providerJson)
    {
        // Arrange
        string json = $$"""{"providers":[{{providerJson}}]}""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("exactly one");
    }

    [Fact]
    public void ParseProviders_DuplicateExactHalfHourlyDay_ThrowsFormatException()
    {
        // Arrange
        string extraMonday = string.Join(",", Enumerable.Repeat("2", UsageProfile.IntervalsPerDay));
        string dayMap = CreateDayMap(1m);
        string days = dayMap.Insert(
            dayMap.Length - 1,
            $",\"Monday\":[{extraMonday}]");
        string json = $$"""{"providers":[{"name":"Broken","standingChargePencePerDay":1,"halfHourlyPencePerKwh":{{days}}}]}""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("Providers JSON");
    }

    [Fact]
    public void ParseProviders_UnknownHalfHourlyDay_ThrowsFormatException()
    {
        // Arrange
        const string json = """{"providers":[{"name":"Broken","standingChargePencePerDay":1,"halfHourlyPencePerKwh":{"Funday":[]}}]}""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        FormatException exception = act.ShouldThrow<FormatException>();
        exception.Message.ShouldContain("Provider 'Broken' rates");
        exception.Message.ShouldContain("Funday");
    }

    [Fact]
    public void ParseProviders_NegativeUnitRate_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        const string json = """{"providers":[{"name":"Broken","standingChargePencePerDay":1,"unitRatePencePerKwh":-0.01}]}""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<ArgumentOutOfRangeException>().ParamName.ShouldBe("unitRatePencePerKwh");
    }

    [Fact]
    public void ParseProviders_NoProviders_ReturnsEmptyList()
    {
        // Act
        IReadOnlyList<ProviderTariff> providers = JsonEnergyParser.ParseProviders("""{"providers":[]}""");

        // Assert
        providers.ShouldBeEmpty();
    }

    private static string BuildUsageJson(params (string Name, decimal Value)[] scenarios)
    {
        IEnumerable<string> entries = scenarios.Select(scenario =>
            $$"""{"name":"{{scenario.Name}}","days":{{CreateDayMap(scenario.Value)}}}""");
        return $"[{string.Join(",", entries)}]";
    }

    private static string CreateDayMap(decimal value)
    {
        string intervals = string.Join(
            ",",
            Enumerable.Repeat(value.ToString(CultureInfo.InvariantCulture), UsageProfile.IntervalsPerDay));
        IEnumerable<string> days = Enum.GetNames<DayOfWeek>().Select(day => $"\"{day}\":[{intervals}]");
        return $"{{{string.Join(",", days)}}}";
    }
}
