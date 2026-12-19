namespace EnergyCalculator.Core;

/// <summary>
/// The monthly and annual cost comparison for all providers under one usage
/// profile.
/// </summary>
/// <param name="Year">The modelled calendar year.</param>
/// <param name="Providers">The provider breakdowns in input order.</param>
public sealed record EnergyCostComparison(
    int Year,
    IReadOnlyList<ProviderCostBreakdown> Providers);
