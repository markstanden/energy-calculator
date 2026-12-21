// tools/mutation/stryker-js.config.mjs — the script audit's Stryker config.
//
// Consumer-owned: binds this checkout's scope, test selection, pins and
// artefact paths for the shared mutation-harness engine. `tools/mutation/` is
// an isolated tool package: it is not product code, not gate config and not
// part of any repo package's dependency graph.
//
// The audit is on demand and audit-only: `.defined.json` carries no mutation
// entry, and no score enters the gate. Scope and test exclusions live in
// `scope.json`.

import { execFileSync } from "node:child_process";
import { readFileSync } from "node:fs";
import { resolve } from "node:path";

const DEFAULT_CONCURRENCY = 4;

const repoRoot = resolve(import.meta.dirname, "../..");
const scope = JSON.parse(
    readFileSync(resolve(import.meta.dirname, "scope.json"), "utf8"),
);
const gitFiles = execFileSync(
    "/usr/bin/git",
    ["ls-files", "-co", "--exclude-standard", "*.test.mts"],
    { cwd: repoRoot, encoding: "utf8" },
);
const excludedTests = new Set(Object.keys(scope.excludedTests));
// Codepoint order keeps adapter tests ahead of core tests: an adapter import
// crash is caught by its direct adapter test before downstream property tests
// fail at module load.
const testFiles = gitFiles
    .split("\n")
    .map((file) => file.trim())
    .filter((file) => file.length > 0 && !excludedTests.has(file))
    .sort((left, right) => (left < right ? -1 : left > right ? 1 : 0));

function parseConcurrency(raw) {
    if (raw === undefined || raw === "") {
        return DEFAULT_CONCURRENCY;
    }
    if (!/^[1-9]\d*$/u.test(raw)) {
        throw new Error(
            `MUTATION_CONCURRENCY must be a positive integer; got: ${raw}`,
        );
    }
    const concurrency = Number(raw);
    if (!Number.isSafeInteger(concurrency)) {
        throw new Error(
            `MUTATION_CONCURRENCY must be a positive integer; got: ${raw}`,
        );
    }
    return concurrency;
}

export default {
    testRunner: "tap",
    tap: { testFiles },
    mutate: scope.mutate,
    coverageAnalysis: "perTest",
    reporters: ["json", "clear-text"],
    concurrency: parseConcurrency(process.env.MUTATION_CONCURRENCY),
    timeoutMS: 10000,
    timeoutFactor: 0.1,
    dryRunTimeoutMinutes: 10,
    thresholds: { high: 100, low: 0, break: 0 },
    incremental: false,
    incrementalFile: ".mutation-testing/incremental.json",
    jsonReporter: { fileName: ".mutation-testing/report.json" },
    // Stryker deletes tempDirName wholesale on success, so the sandbox is a
    // subdirectory; putting it at `.mutation-testing/` would take the reports
    // with it.
    tempDirName: ".mutation-testing/sandbox",
    ignorePatterns: [
        ".mutation-testing/**",
        "coverage/**",
        ".git/**",
        "**/node_modules/**",
    ],
};
