namespace EnergyCalculator.Core;

/// <summary>
/// The monthly and annual cost comparisons for every named usage scenario.
/// </summary>
/// <param name="Year">The modelled calendar year.</param>
/// <param name="Scenarios">The scenario comparisons in input order.</param>
public sealed record EnergyScenariosReport(
    int Year,
    IReadOnlyList<ScenarioCostComparison> Scenarios);
