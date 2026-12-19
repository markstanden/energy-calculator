namespace EnergyCalculator.Core;

/// <summary>
/// The provider cost comparison for one named usage scenario.
/// </summary>
/// <param name="ScenarioName">The scenario name shown in output.</param>
/// <param name="Comparison">The provider comparison for the scenario's profile.</param>
public sealed record ScenarioCostComparison(
    string ScenarioName,
    EnergyCostComparison Comparison);
