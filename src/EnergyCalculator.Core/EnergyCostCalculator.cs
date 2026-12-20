namespace EnergyCalculator.Core;

/// <summary>
/// Computes flat-rate or half-hourly electricity costs from usage profiles and
/// provider tariffs.
/// </summary>
public static class EnergyCostCalculator
{
    /// <summary>
    /// Compares every provider tariff for one usage profile across the twelve
    /// calendar months of <paramref name="year"/>.
    /// </summary>
    /// <param name="usage">The half-hourly usage profile to cost.</param>
    /// <param name="providers">One or more uniquely named provider tariffs.</param>
    /// <param name="year">The modelled calendar year from 1 to 9999.</param>
    /// <returns>
    /// Monthly and annual costs per provider, in input order. Each monthly
    /// standing and usage component is rounded to pence away from zero before
    /// being summed into the monthly and annual totals.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="usage"/> or <paramref name="providers"/> is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="providers"/> is empty, contains null or
    /// duplicate names ignoring case.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="year"/> is outside 1..9999.
    /// </exception>
    public static EnergyCostComparison Compare(
        UsageProfile usage,
        IReadOnlyList<ProviderTariff> providers,
        int year)
    {
        ArgumentNullException.ThrowIfNull(usage);
        ArgumentNullException.ThrowIfNull(providers);
        if (providers.Count == 0)
        {
            throw new ArgumentException(
                "At least one provider tariff is required.",
                nameof(providers));
        }

        if (year is < 1 or > 9999)
        {
            throw new ArgumentOutOfRangeException(
                nameof(year),
                year,
                "Year must be between 1 and 9999.");
        }

        HashSet<string> seenNames = Enumerable.Empty<string>().ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (ProviderTariff provider in providers)
        {
            if (provider is null)
            {
                throw new ArgumentNullException(nameof(providers));
            }

            if (!seenNames.Add(provider.Name))
            {
                throw new ArgumentException(
                    $"Duplicate provider name '{provider.Name}'.",
                    nameof(providers));
            }
        }

        (int Month, int Days, decimal TotalKwh)[] months = new (int Month, int Days, decimal TotalKwh)[12];
        decimal[] monthlyKwh = CalculateMonthlyKwh(usage, year, months);
        ProviderCostBreakdown[] breakdowns = new ProviderCostBreakdown[providers.Count];
        for (int index = 0; index < providers.Count; index++)
        {
            breakdowns[index] = CostProvider(
                providers[index],
                usage,
                year,
                months,
                monthlyKwh);
        }

        return new EnergyCostComparison(year, breakdowns);
    }

    /// <summary>
    /// Compares every provider tariff for each named usage scenario across the
    /// twelve calendar months of <paramref name="year"/>.
    /// </summary>
    /// <param name="scenarios">One or more uniquely named usage scenarios.</param>
    /// <param name="providers">One or more uniquely named provider tariffs.</param>
    /// <param name="year">The modelled calendar year from 1 to 9999.</param>
    /// <returns>The scenario comparisons in input order.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="scenarios"/> or <paramref name="providers"/> is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Thrown when <paramref name="scenarios"/> is empty or contains null or
    /// duplicate names ignoring case, or when the provider list is invalid.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="year"/> is outside 1..9999.
    /// </exception>
    public static EnergyScenariosReport CompareScenarios(
        IReadOnlyList<UsageScenario> scenarios,
        IReadOnlyList<ProviderTariff> providers,
        int year)
    {
        ArgumentNullException.ThrowIfNull(scenarios);
        ArgumentNullException.ThrowIfNull(providers);
        if (scenarios.Count == 0)
        {
            throw new ArgumentException(
                "At least one usage scenario is required.",
                nameof(scenarios));
        }

        HashSet<string> seenNames = Enumerable.Empty<string>().ToHashSet(StringComparer.OrdinalIgnoreCase);
        List<ScenarioCostComparison> comparisons = [];
        foreach (UsageScenario scenario in scenarios)
        {
            if (scenario is null)
            {
                throw new ArgumentNullException(nameof(scenarios));
            }

            if (!seenNames.Add(scenario.Name))
            {
                throw new ArgumentException(
                    $"Duplicate scenario name '{scenario.Name}'.",
                    nameof(scenarios));
            }

            comparisons.Add(new ScenarioCostComparison(
                scenario.Name,
                Compare(scenario.Profile, providers, year)));
        }

        return new EnergyScenariosReport(year, comparisons);
    }

    private static decimal[] CalculateMonthlyKwh(
        UsageProfile usage,
        int year,
        (int Month, int Days, decimal TotalKwh)[] months)
    {
        decimal[] dailyKwh = new decimal[7];
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            dailyKwh[(int)day] = usage.ForDay(day).Sum();
        }

        decimal[] monthlyKwh = new decimal[12];
        for (int month = 1; month <= 12; month++)
        {
            int days = DateTime.DaysInMonth(year, month);
            decimal totalKwh = 0m;
            for (int dayNumber = 1; dayNumber <= days; dayNumber++)
            {
                DayOfWeek day = new DateOnly(year, month, dayNumber).DayOfWeek;
                totalKwh += dailyKwh[(int)day];
            }

            monthlyKwh[month - 1] = totalKwh;
            months[month - 1] = (month, days, totalKwh);
        }

        return monthlyKwh;
    }

    private static ProviderCostBreakdown CostProvider(
        ProviderTariff provider,
        UsageProfile usage,
        int year,
        (int Month, int Days, decimal TotalKwh)[] months,
        decimal[] monthlyKwh)
    {
        List<MonthlyCost> monthlyCosts = [];
        decimal annualStandingCharge = 0m;
        decimal annualUsageCost = 0m;
        for (int index = 0; index < months.Length; index++)
        {
            (int month, int days, decimal totalKwh) = months[index];
            decimal standingCharge = RoundPounds(
                provider.StandingChargePencePerDay * days / 100m);
            decimal usagePence = provider.UnitRatePencePerKwh is { } unitRate
                ? unitRate * monthlyKwh[index]
                : HalfHourlyUsagePence(provider, usage, year, month, days);
            decimal usageCost = RoundPounds(usagePence / 100m);
            decimal total = standingCharge + usageCost;
            monthlyCosts.Add(new MonthlyCost(
                month,
                days,
                totalKwh,
                standingCharge,
                usageCost,
                total));
            annualStandingCharge += standingCharge;
            annualUsageCost += usageCost;
        }

        return new ProviderCostBreakdown(
            provider.Name,
            monthlyCosts,
            annualStandingCharge,
            annualUsageCost,
            annualStandingCharge + annualUsageCost);
    }

    private static decimal HalfHourlyUsagePence(
        ProviderTariff provider,
        UsageProfile usage,
        int year,
        int month,
        int days)
    {
        IReadOnlyDictionary<DayOfWeek, IReadOnlyList<decimal>> ratesByDay = provider.HalfHourlyPencePerKwhByDay!;
        decimal totalPence = 0m;
        for (int dayNumber = 1; dayNumber <= days; dayNumber++)
        {
            DayOfWeek day = new DateOnly(year, month, dayNumber).DayOfWeek;
            IReadOnlyList<decimal> dayUsage = usage.ForDay(day);
            IReadOnlyList<decimal> dayRates = ratesByDay[day];
            for (int slot = 0; slot < UsageProfile.IntervalsPerDay; slot++)
            {
                totalPence += dayUsage[slot] * dayRates[slot];
            }
        }

        return totalPence;
    }

    private static decimal RoundPounds(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
