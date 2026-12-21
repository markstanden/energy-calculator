# Mutation audit baseline

Generated from the Stryker JSON reports, fresh lcov and run log under `.mutation-testing/`
by the mutation-harness engine. Raw reports remain gitignored; compare
later audits against these counts.

## .NET audit

| Target   | Created | Ignored | Tested | Killed | Survived | Timeout | No coverage | Errors | Score |
| -------- | ------: | ------: | -----: | -----: | -------: | ------: | ----------: | -----: | ----: |
| Core     |     144 |      36 |    108 |    102 |        2 |       0 |           0 |      4 | 98.08 |
| Adapters |     124 |      23 |    101 |     86 |        3 |       0 |           0 |     12 | 96.63 |
| Cli      |      98 |      19 |     79 |     69 |        2 |       1 |           0 |      7 | 97.22 |

Ignored mutants are skipped before the test run; errors are excluded from
the score.

## Script audit

- **Scope:** 18 source files, 1050 mutants.
- **Test selection:** 21 test files.
- **Result:** 1026 killed, 17 survived, 5 timeout, 0 no coverage, 2 errors.
- **Scores:** 98.38% total, 98.38% covered, 97.90% strict kills (timeouts excluded).
- **Dry-run net:** 363 ms (the timeout comparison input).
- **Timeout fan-out:** coveredBy median 2, p90 5, max 5 (n=5).

| Module              |  Mutants |   Killed | Survived | Timeout | No cov |      Score |    Covered | Survivor lines | Covered survivor lines |
| ------------------- | -------: | -------: | -------: | ------: | -----: | ---------: | ---------: | -------------: | ---------------------: |
| `scripts/adapters`  |       97 |       95 |        1 |       1 |      0 |     98.97% |     98.97% |              1 |                      1 |
| `env.mts`           |        2 |        2 |        0 |       0 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `fs.mts`            |       35 |       34 |        1 |       0 |      0 |     97.14% |     97.14% |              1 |                      1 |
| `main-module.mts`   |       17 |       17 |        0 |       0 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `paths.mts`         |        2 |        2 |        0 |       0 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `process.mts`       |       17 |       17 |        0 |       0 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `random.mts`        |        1 |        1 |        0 |       0 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `subprocess.mts`    |       23 |       22 |        0 |       1 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `scripts/core`      |      953 |      931 |       16 |       4 |      0 |     98.32% |     98.32% |             13 |                     13 |
| `clean.mts`         |      133 |      129 |        4 |       0 |      0 |     96.99% |     96.99% |              3 |                      3 |
| `command.mts`       |        2 |        2 |        0 |       0 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `dev-setup.mts`     |      510 |      505 |        5 |       0 |      0 |     99.02% |     99.02% |              5 |                      5 |
| `dotnet-format.mts` |       72 |       70 |        2 |       0 |      0 |     97.22% |     97.22% |              2 |                      2 |
| `env-file.mts`      |       70 |       68 |        2 |       0 |      0 |     97.14% |     97.14% |              1 |                      1 |
| `ordering.mts`      |       10 |       10 |        0 |       0 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `paths.mts`         |       15 |       11 |        2 |       2 |      0 |     86.67% |     86.67% |              1 |                      1 |
| `property-seed.mts` |       23 |       21 |        0 |       0 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `tool-bin.mts`      |       11 |       11 |        0 |       0 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `tree.mts`          |       28 |       26 |        0 |       2 |      0 |    100.00% |    100.00% |              0 |                      0 |
| `verify.mts`        |       79 |       78 |        1 |       0 |      0 |     98.73% |     98.73% |              1 |                      1 |
| **All**             | **1050** | **1026** |   **17** |   **5** |  **0** | **98.38%** | **98.38%** |          **—** |                  **—** |

Survivors are audit follow-up, not a gate failure; triage by survivor cluster
rather than relying on the aggregate score alone.
