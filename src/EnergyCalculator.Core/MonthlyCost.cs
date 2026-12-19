namespace EnergyCalculator.Core;

/// <summary>
/// One provider's cost for a calendar month.
/// </summary>
/// <param name="Month">The calendar month number from 1 to 12.</param>
/// <param name="Days">The number of days in the modelled month.</param>
/// <param name="TotalKwh">The total modelled consumption in kWh.</param>
/// <param name="StandingChargePounds">The rounded standing charge in pounds.</param>
/// <param name="UsageCostPounds">The rounded usage cost in pounds.</param>
/// <param name="TotalPounds">The standing charge plus usage cost in pounds.</param>
public sealed record MonthlyCost(
    int Month,
    int Days,
    decimal TotalKwh,
    decimal StandingChargePounds,
    decimal UsageCostPounds,
    decimal TotalPounds);
