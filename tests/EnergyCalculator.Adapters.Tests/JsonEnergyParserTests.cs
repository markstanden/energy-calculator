using System.Globalization;
using EnergyCalculator.Core;

namespace EnergyCalculator.Adapters.Tests;

public sealed class JsonEnergyParserTests
{
    [Fact]
    public void ParseUsage_WithArrayOfScenarios_ReturnsNamedProfilesInOrder()
    {
        // Arrange
        var json = BuildUsageJson(("Low", 0.25m), ("High", 0.5m));

        // Act
        var scenarios = JsonEnergyParser.ParseUsage(json);

        // Assert
        scenarios.Select(scenario => scenario.Name).ShouldBe(["Low", "High"]);
        scenarios[0].Profile.ForDay(DayOfWeek.Monday).ShouldBe(
            Enumerable.Repeat(0.25m, UsageProfile.IntervalsPerDay));
        scenarios[1].Profile.ForDay(DayOfWeek.Sunday).ShouldBe(
            Enumerable.Repeat(0.5m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public void ParseUsage_WithNullJson_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("json");
    }

    [Fact]
    public void ParseUsage_WithMalformedJson_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage("{");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("Usage JSON");
    }

    [Fact]
    public void ParseUsage_WithNullRoot_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage("null");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("Usage JSON");
    }

    [Fact]
    public void ParseUsage_WithEmptyArray_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage("[]");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("at least one scenario");
    }

    [Fact]
    public void ParseUsage_WithNullScenarioEntry_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage("[null]");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("scenario");
    }

    [Fact]
    public void ParseUsage_WithMissingName_ThrowsFormatException()
    {
        // Arrange
        var json = $$"""[{"days":{{CreateDayMap(1m)}}}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("name");
    }

    [Fact]
    public void ParseUsage_WithMissingDays_ThrowsFormatException()
    {
        // Arrange
        const string json = """[{"name":"Broken"}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("missing days");
    }

    [Fact]
    public void ParseUsage_WithUnknownDay_ThrowsFormatException()
    {
        // Arrange
        const string json = """[{"name":"Broken","days":{"Funday":[]}}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("Funday");
    }

    [Fact]
    public void ParseUsage_WithDuplicateDayIgnoringCase_ThrowsFormatException()
    {
        // Arrange
        var monday = string.Join(",", Enumerable.Repeat("1", UsageProfile.IntervalsPerDay));
        var json = "[{\"name\":\"Broken\",\"days\":{\"Monday\":[" + monday + "],\"monday\":[" + monday + "]}}]";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("more than once");
    }

    [Fact]
    public void ParseUsage_WithNullDayArray_ThrowsFormatException()
    {
        // Arrange
        const string json = """[{"name":"Broken","days":{"Monday":null}}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        var exception = act.ShouldThrow<FormatException>();
        exception.Message.ShouldContain("Monday");
        exception.Message.ShouldContain("array");
    }

    [Fact]
    public void ParseUsage_WithMissingDay_ThrowsArgumentException()
    {
        // Arrange
        const string json = """[{"name":"Broken","days":{}}]""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseUsage(json);

        // Assert
        act.ShouldThrow<ArgumentException>().Message.ShouldContain("Sunday");
    }

    [Fact]
    public void ParseProviders_WithFlatAndHalfHourlyProviders_ReturnsTariffsInOrder()
    {
        // Arrange
        var json = $$"""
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
        var providers = JsonEnergyParser.ParseProviders(json);

        // Assert
        providers.Select(provider => provider.Name).ShouldBe(["Flat", "Half-hourly"]);
        providers[0].UnitRatePencePerKwh.ShouldBe(24.5m);
        providers[1].UnitRatePencePerKwh.ShouldBeNull();
        providers[1].HalfHourlyPencePerKwhByDay.ShouldNotBeNull();
        providers[1].HalfHourlyPencePerKwhByDay![DayOfWeek.Monday].ShouldBe(
            Enumerable.Repeat(12.5m, UsageProfile.IntervalsPerDay));
    }

    [Fact]
    public void ParseProviders_WithNullJson_ThrowsArgumentNullException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(null!);

        // Assert
        act.ShouldThrow<ArgumentNullException>().ParamName.ShouldBe("json");
    }

    [Fact]
    public void ParseProviders_WithMalformedJson_ThrowsFormatException()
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
    public void ParseProviders_WithMissingProvidersArray_ThrowsFormatException(string json)
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("providers");
    }

    [Fact]
    public void ParseProviders_WithNullProviderEntry_ThrowsFormatException()
    {
        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders("""{"providers":[null]}""");

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("provider");
    }

    [Fact]
    public void ParseProviders_WithMissingName_ThrowsFormatException()
    {
        // Arrange
        const string json = """{"providers":[{"standingChargePencePerDay":1,"unitRatePencePerKwh":2}]}""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("name");
    }

    [Fact]
    public void ParseProviders_WithMissingStandingCharge_ThrowsFormatException()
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
    public void ParseProviders_WithWrongRateShape_ThrowsFormatException(string providerJson)
    {
        // Arrange
        var json = $$"""{"providers":[{{providerJson}}]}""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("exactly one");
    }

    [Fact]
    public void ParseProviders_WithUnknownHalfHourlyDay_ThrowsFormatException()
    {
        // Arrange
        const string json = """{"providers":[{"name":"Broken","standingChargePencePerDay":1,"halfHourlyPencePerKwh":{"Funday":[]}}]}""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<FormatException>().Message.ShouldContain("Funday");
    }

    [Fact]
    public void ParseProviders_WithNegativeUnitRate_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        const string json = """{"providers":[{"name":"Broken","standingChargePencePerDay":1,"unitRatePencePerKwh":-0.01}]}""";

        // Act
        Action act = () => _ = JsonEnergyParser.ParseProviders(json);

        // Assert
        act.ShouldThrow<ArgumentOutOfRangeException>().ParamName.ShouldBe("unitRatePencePerKwh");
    }

    [Fact]
    public void ParseProviders_WithNoProviders_ReturnsEmptyList()
    {
        // Act
        var providers = JsonEnergyParser.ParseProviders("""{"providers":[]}""");

        // Assert
        providers.ShouldBeEmpty();
    }

    private static string BuildUsageJson(params (string Name, decimal Value)[] scenarios)
    {
        var entries = scenarios.Select(scenario =>
            $$"""{"name":"{{scenario.Name}}","days":{{CreateDayMap(scenario.Value)}}}""");
        return $"[{string.Join(",", entries)}]";
    }

    private static string CreateDayMap(decimal value)
    {
        var intervals = string.Join(
            ",",
            Enumerable.Repeat(value.ToString(CultureInfo.InvariantCulture), UsageProfile.IntervalsPerDay));
        var days = Enum.GetNames<DayOfWeek>().Select(day => $"\"{day}\":[{intervals}]");
        return $"{{{string.Join(",", days)}}}";
    }
}
