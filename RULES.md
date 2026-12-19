# Rules

The energy calculator compares flat-rate and half-hourly electricity tariffs
over a calendar year using editable JSON inputs.

## Inputs

- `usage.json` is a JSON array of named usage scenarios; at least one scenario.
  Each scenario has a non-whitespace `name` and a `days` object containing all
  seven weekdays (`Monday` through `Sunday`) mapped to 48 non-negative average
  kWh values per half-hour interval.
- `providers.json` is a JSON object with a `providers` array. Each provider has
  a non-whitespace `name`, a non-negative `standingChargePencePerDay`, and
  exactly one rate shape:
    - `unitRatePencePerKwh`: one non-negative flat pence-per-kWh rate; or
    - `halfHourlyPencePerKwh`: all seven weekdays mapped to 48 non-negative
      pence-per-kWh rates per half-hour interval.
- JSON day keys are case-insensitive; unknown, missing, or duplicate weekdays
  are rejected. Missing or malformed arrays, entries, names, charges, or rate
  shapes produce an error.

## Calculation

- `EnergyCostCalculator.Compare` costs one usage profile across the twelve
  calendar months of a requested year in `1..9999`.
- Monthly kWh is the sum of the profile's 48 intervals for every matching
  weekday occurrence in that month, using actual calendar month lengths
  (including leap years).
- Provider tariffs must be non-null, non-empty, and uniquely named ignoring
  case. Scenario names must also be unique ignoring case.
- Monthly standing charge is `standingChargePencePerDay * days / 100` pounds.
- Monthly usage cost is `unitRatePencePerKwh * monthlyKwh / 100` pounds for a
  flat tariff, or the sum of `usage[slot] * rate[slot] / 100` pounds across
  each day and half-hour slot for a half-hourly tariff.
- Each monthly standing and usage component is rounded to two decimal places
  away from zero. Monthly total is standing plus usage; annual totals are the
  sums of the rounded monthly values.
- Outputs list scenarios and providers in input order.

## Interface

`EnergyCalculator.Cli` exposes:

- `--usage <path>` and `--providers <path>` (required)
- `--year <yyyy>` (optional; defaults to the injected UTC clock's year)
- `--format <table|json>` (optional; defaults to `table`)
- `--help` / `-h`

Exit code `0` is success or help; `1` is an argument, read, parse, or
calculation error with a message on standard error.

## Script tooling

- `scripts/core` holds pure decisions; `scripts/adapters` owns every ambient
  effect; `scripts/lib` is the thin entry wiring behind `scripts/*.sh`.
- The behaviour and contracts are documented in the per-folder `README.md` and
  `AGENTS.md` files, and the gate enforces them through the purity frontier,
  coverage floors and extra architecture tests.
