import assert from "node:assert/strict";
import { test } from "node:test";

import { parseConcurrency, selectTestFiles } from "./stryker-config.mjs";

test("parseConcurrency unset or empty returns default four", () => {
    // Act
    const values = [parseConcurrency(undefined), parseConcurrency("")];

    // Assert
    assert.deepEqual(values, [4, 4]);
});

test("parseConcurrency positive integer returns worker count", () => {
    // Act & Assert
    assert.equal(parseConcurrency("16"), 16);
});

// Why not use property here: fixed invalid concurrency inputs, not a law
const INVALID_CONCURRENCY = ["0", "-1", "abc", "1.5", "9007199254740992"];

for (const raw of INVALID_CONCURRENCY) {
    test(`parseConcurrency invalid value ${raw} throws diagnostic`, () => {
        // Act & Assert
        assert.throws(() => parseConcurrency(raw), {
            name: "TypeError",
            message: `MUTATION_CONCURRENCY must be a positive integer; got: ${raw}`,
        });
    });
}

test("selectTestFiles filters excluded tests and sorts codepoint order", () => {
    // Arrange
    const gitFiles = [
        "scripts/core/b.test.mts",
        "scripts/adapters/a.test.mts",
        "scripts/core/excluded.test.mts",
        "",
    ].join("\n");

    // Act
    const files = selectTestFiles({
        gitFiles,
        excludedTests: new Set(["scripts/core/excluded.test.mts"]),
    });

    // Assert
    assert.deepEqual(files, [
        "scripts/adapters/a.test.mts",
        "scripts/core/b.test.mts",
    ]);
});
