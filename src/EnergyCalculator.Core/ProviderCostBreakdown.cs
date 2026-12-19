namespace EnergyCalculator.Core;

/// <summary>
/// One provider's monthly and annual costs across a modelled year.
/// </summary>
/// <param name="ProviderName">The provider or tariff name.</param>
/// <param name="Months">The twelve calendar-month costs in month order.</param>
/// <param name="AnnualStandingChargePounds">The sum of monthly standing charges in pounds.</param>
/// <param name="AnnualUsageCostPounds">The sum of monthly usage costs in pounds.</param>
/// <param name="AnnualTotalPounds">The sum of monthly totals in pounds.</param>
public sealed record ProviderCostBreakdown(
    string ProviderName,
    IReadOnlyList<MonthlyCost> Months,
    decimal AnnualStandingChargePounds,
    decimal AnnualUsageCostPounds,
    decimal AnnualTotalPounds);
