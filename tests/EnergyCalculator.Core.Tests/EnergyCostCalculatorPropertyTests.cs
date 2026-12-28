using System.Collections.Generic;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;

#pragma warning disable xUnit1044 // MutationCase carries delegates for fixed in-process canary rows.

namespace EnergyCalculator.Core.Tests;

/// <summary>
/// The monthly-cost reconciliation family. The named cases in
/// <see cref="EnergyCostCalculatorTests"/> pin readable boundaries; the law
/// covers any valid usage profile, tariff list and modelled year.
/// </summary>
public sealed class EnergyCostCalculatorPropertyTests
{
    /// <summary>
    /// For any usage profile of hundredth-kWh intervals, unique-named tariff
    /// list with hundredth-pence charges, and year 1..9999, the comparison has
    /// twelve months per provider, each monthly total equals its standing and
    /// usage costs, and the annual totals equal the monthly sums.
    /// </summary>
    [Property(Arbitrary = [typeof(EnergyArbitraries)])]
    public static void Compare_ForAnyValidInputs_ReconcilesMonthlyAndAnnualTotals(EnergyCostInput input)
    {
        // Act
        EnergyCostComparison comparison = EnergyCostCalculator.Compare(input.Usage, input.Providers, input.Year);

        // Assert
        IsReconciled(comparison).ShouldBeTrue(
            "the comparison must have twelve months per provider and reconcile monthly and annual totals");
    }

    /// <summary>
    /// The canary matrix for the reconciliation law: a control row and mutants
    /// that break each clause the law checks.
    /// </summary>
    public static TheoryData<MutationCase> ReconcileMutations() =>
    [
        new MutationCase(
            "control: the real comparison reconciles every monthly and annual total",
            Expected: true,
            () => IsReconciled(RealComparison())),
        new MutationCase(
            "a monthly total that differs from standing plus usage must fail the reconciliation clause",
            Expected: false,
            () => IsReconciled(WithFirstMonthTotal(RealComparison(), 999m))),
        new MutationCase(
            "an annual total that differs from the monthly sum must fail the reconciliation clause",
            Expected: false,
            () => IsReconciled(WithAnnualTotal(RealComparison(), 999m))),
        new MutationCase(
            "an annual standing total that differs from the monthly sum must fail the reconciliation clause",
            Expected: false,
            () => IsReconciled(WithAnnualStanding(RealComparison(), 999m))),
        new MutationCase(
            "an annual usage total that differs from the monthly sum must fail the reconciliation clause",
            Expected: false,
            () => IsReconciled(WithAnnualUsage(RealComparison(), 999m))),
        new MutationCase(
            "a provider missing a month must fail the twelve-month clause",
            Expected: false,
            () => IsReconciled(WithoutLastMonth(RealComparison()))),
    ];

    /// <summary>
    /// Proves the reconciliation law rejects mutants while accepting the real
    /// calculator.
    /// </summary>
    [Theory]
    [MemberData(nameof(ReconcileMutations))]
    public void Compare_WhenTheImplementationIsMutated_IsFalsified(MutationCase mutation)
    {
        // Act
        bool verdict = mutation.Judge();

        // Assert
        verdict.ShouldBe(mutation.Expected, mutation.Because);
    }

    private static bool IsReconciled(EnergyCostComparison comparison)
    {
        foreach (ProviderCostBreakdown provider in comparison.Providers)
        {
            if (provider.Months.Count != 12)
            {
                return false;
            }

            if (provider.Months.Any(month => month.TotalPounds != month.StandingChargePounds + month.UsageCostPounds))
            {
                return false;
            }

            if (provider.AnnualStandingChargePounds != provider.Months.Sum(month => month.StandingChargePounds)
                || provider.AnnualUsageCostPounds != provider.Months.Sum(month => month.UsageCostPounds)
                || provider.AnnualTotalPounds != provider.Months.Sum(month => month.TotalPounds))
            {
                return false;
            }
        }

        return true;
    }

    private static EnergyCostComparison RealComparison() =>
        EnergyCostCalculator.Compare(CreateUsage(), [new ProviderTariff("Provider 1", 50m, 10m)], 2026);

    private static EnergyCostComparison WithFirstMonthTotal(EnergyCostComparison comparison, decimal total)
    {
        ProviderCostBreakdown provider = comparison.Providers[0];
        MonthlyCost[] months = [.. provider.Months];
        months[0] = months[0] with { TotalPounds = total };
        return comparison with
        {
            Providers = [provider with { Months = months }],
        };
    }

    private static EnergyCostComparison WithAnnualTotal(EnergyCostComparison comparison, decimal total)
    {
        ProviderCostBreakdown provider = comparison.Providers[0];
        return comparison with
        {
            Providers = [provider with { AnnualTotalPounds = total }],
        };
    }

    private static EnergyCostComparison WithAnnualStanding(EnergyCostComparison comparison, decimal total)
    {
        ProviderCostBreakdown provider = comparison.Providers[0];
        return comparison with
        {
            Providers = [provider with { AnnualStandingChargePounds = total }],
        };
    }

    private static EnergyCostComparison WithAnnualUsage(EnergyCostComparison comparison, decimal total)
    {
        ProviderCostBreakdown provider = comparison.Providers[0];
        return comparison with
        {
            Providers = [provider with { AnnualUsageCostPounds = total }],
        };
    }

    private static EnergyCostComparison WithoutLastMonth(EnergyCostComparison comparison)
    {
        ProviderCostBreakdown provider = comparison.Providers[0];
        return comparison with
        {
            Providers = [provider with { Months = [.. provider.Months.Take(11)] }],
        };
    }

    private static UsageProfile CreateUsage() =>
        new(Enum.GetValues<DayOfWeek>().ToDictionary(
            day => day,
            _ => (IReadOnlyList<decimal>)[.. Enumerable.Repeat(1m, UsageProfile.IntervalsPerDay)]));
}

/// <summary>
/// One generated valid calculator input: the usage profile, unique-named
/// provider tariffs and a representable year.
/// </summary>
/// <param name="Usage">The generated half-hourly usage profile.</param>
/// <param name="Providers">The generated tariffs, named Provider 1, Provider 2 and so on.</param>
/// <param name="Year">The generated calendar year.</param>
public sealed record EnergyCostInput(
    UsageProfile Usage,
    IReadOnlyList<ProviderTariff> Providers,
    int Year);

/// <summary>Builds valid calculator inputs from the documented domain.</summary>
public static class EnergyArbitraries
{
    /// <summary>
    /// Builds valid inputs: non-negative hundredth-kWh intervals for all seven
    /// days, one to three unique-named non-negative hundredth-pence tariffs,
    /// and a year in 1..9999. Shrinks a failing case by zeroing its first
    /// positive half-hour interval.
    /// </summary>
    public static Arbitrary<EnergyCostInput> ValidInput()
    {
        Gen<decimal> interval = Gen.Choose(0, 100).Select(hundredths => hundredths / 100m);
        Gen<decimal[]> day = Gen.ArrayOf(interval, UsageProfile.IntervalsPerDay);
        Gen<UsageProfile> usage = from days in Gen.ArrayOf(day, 7)
                                  select CreateUsage(days);
        Gen<decimal> rateDayValue = Gen.Choose(0, 10000).Select(pence => pence / 100m);
        Gen<decimal[]> rateDay = Gen.ArrayOf(rateDayValue, UsageProfile.IntervalsPerDay);
        Gen<ProviderSpec> rate = from standing in Gen.Choose(0, 20000)
                                 from flat in Gen.Choose(0, 10000)
                                 from halfHourly in Gen.Choose(0, 1)
                                 from rateDays in Gen.ArrayOf(rateDay, 7)
                                 select new ProviderSpec(
                                     halfHourly == 1,
                                     standing / 100m,
                                     flat / 100m,
                                     rateDays);
        Gen<IReadOnlyList<ProviderTariff>> providers = from count in Gen.Choose(1, 3)
                                                       from entries in Gen.ArrayOf(rate, count)
                                                       select (IReadOnlyList<ProviderTariff>)[.. entries
                            .Select((entry, index) => entry.HalfHourly
                                ? new ProviderTariff(
                                    $"Provider {index + 1}",
                                    entry.StandingPence,
                                    CreateRates(entry.RateDays))
                                : new ProviderTariff(
                                    $"Provider {index + 1}",
                                    entry.StandingPence,
                                    entry.FlatPence))];
        Gen<EnergyCostInput> input = from year in Gen.Choose(1, 9999)
                                     from profile in usage
                                     from tariffs in providers
                                     select new EnergyCostInput(profile, tariffs, year);
        return Arb.From(input, ShrinkInput);
    }

    private static UsageProfile CreateUsage(decimal[][] days) =>
        new(Enum.GetValues<DayOfWeek>().ToDictionary(
            day => day,
            day => (IReadOnlyList<decimal>)days[(int)day]));

    private static Dictionary<DayOfWeek, IReadOnlyList<decimal>> CreateRates(decimal[][] days) =>
        Enum.GetValues<DayOfWeek>().ToDictionary(
            day => day,
            day => (IReadOnlyList<decimal>)days[(int)day]);

    private sealed record ProviderSpec(
        bool HalfHourly,
        decimal StandingPence,
        decimal FlatPence,
        decimal[][] RateDays);

    private static IEnumerable<EnergyCostInput> ShrinkInput(EnergyCostInput input)
    {
        decimal[][] values = [.. Enum.GetValues<DayOfWeek>().Select(day => input.Usage.ForDay(day).ToArray())];
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            for (int slot = 0; slot < UsageProfile.IntervalsPerDay; slot++)
            {
                if (values[(int)day][slot] == 0m)
                {
                    continue;
                }

                decimal[][] copy = [.. values.Select(dayValues => dayValues.ToArray())];
                copy[(int)day][slot] = 0m;
                yield return new EnergyCostInput(CreateUsage(copy), input.Providers, input.Year);
                yield break;
            }
        }
    }
}

/// <summary>
/// One row of the reconciliation canary: the judgement, the verdict it must
/// return, and the reason the verdict is expected.
/// </summary>
/// <param name="Because">The reason this row expects its verdict.</param>
/// <param name="Expected">The verdict that proves the law is falsifiable.</param>
/// <param name="Judge">The law evaluation under test.</param>
public sealed record MutationCase(string Because, bool Expected, Func<bool> Judge)
{
    /// <summary>Returns the reason so the runner names the failing case.</summary>
    public override string ToString() => Because;
}

#pragma warning restore xUnit1044
