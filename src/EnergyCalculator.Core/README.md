# Core

The pure decision layer of `EnergyCalculator`. It owns the domain models and
cost calculations and never performs an effect itself.

## Contract

- **No I/O, no vendor SDKs.** The architecture tests reject dependencies on
  `System.IO`, `System.Net.Http`, `System.Data`, `System.Net.Sockets` and the
  Adapters namespace.
- **No ambient clock or randomness.** `BannedSymbols.txt` bans
  `DateTime.Now`/`UtcNow`, `DateTimeOffset.Now`/`UtcNow` and `System.Random`
  at compile time. Take a value (such as the modelled year) or an injected
  `TimeProvider` from the shell instead.
- **Direction is one-way.** Adapters and the CLI depend on Core; Core never
  references Adapters or the CLI.
- **Public API is documented.** `CS1591` is a build error with warnings as
  errors: every public type and member carries useful XML docs.

## Layout

- `UsageProfile.cs` — validated 7-day × 48 half-hour kWh profile.
- `UsageScenario.cs` — named scenario wrapping a usage profile.
- `ProviderTariff.cs` — validated flat or half-hourly tariff with standing
  charge.
- `EnergyCostCalculator.cs` — monthly and annual comparison plus scenario
  report orchestration.
- `MonthlyCost.cs`, `ProviderCostBreakdown.cs`, `EnergyCostComparison.cs`,
  `ScenarioCostComparison.cs`, `EnergyScenariosReport.cs` — immutable result
  records.
- `../../tests/EnergyCalculator.Core.Tests/` — named examples and the
  reconciliation FsCheck property/canary.
- `../../tests/EnergyCalculator.Architecture.Tests/` — dependency and purity
  rules named above.

## Checks

```bash
./scripts/verify.sh            # script tests, format, build, tests
defined comply                 # full gate, 100% line/branch coverage
mutation-harness audit --foreground  # audit-only mutation run (all targets)
```
