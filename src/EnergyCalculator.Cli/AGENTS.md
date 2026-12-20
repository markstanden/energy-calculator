# AGENTS.md — Cli

_Project-local rules; repo-wide rules live in the root `AGENTS.md`._

- Keep this project a thin composition root: parse arguments, read files
  through injected delegates, call Core and Adapters, and write to injected
  writers. Decisions and calculations stay in `../EnergyCalculator.Core/`.
- Effects are supplied only by `Program.Main` (`File.ReadAllText`, console
  writers, `TimeProvider.System`). Never reach for ambient clock, random,
  environment or network in library types.
- Types are `internal` because `CA1515` applies to executables; tests access
  them through `InternalsVisibleTo`. Keep XML docs on members for contract
  clarity.
- Tests use in-memory `StringWriter`/delegate fakes and a fixed `TimeProvider`;
  no real files, console output or sleeps. Read
  `~/.config/opencode/TESTING.md` before writing a test.
- Coverage floors are 100% line and branch per file (`.defined.json`); add the
  deterministic case for a branch and never lower the floor.
- Keep `RULES.md`, the root README and this CLI README in sync when the
  argument, error or output contract changes.
- Run `./scripts/verify.sh` and `defined comply` before committing.
