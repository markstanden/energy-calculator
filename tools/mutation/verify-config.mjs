import { readFileSync } from "node:fs";

import config from "./stryker-js.config.mjs";

const harness = JSON.parse(
    readFileSync(
        new URL("./mutation-harness.config.json", import.meta.url),
        "utf8",
    ),
);

const requiredMutate = [
    "scripts/core/**/*.mts",
    "scripts/adapters/**/*.mts",
    "!**/*.test.mts",
];
const missing = requiredMutate.filter(
    (pattern) => !config.mutate.includes(pattern),
);
const targetNames = (harness.dotnet ?? []).map((target) => target.name);
const digestPin = /^[^@\s]+@sha256:[0-9a-f]{64}$/u;
const problems = [];
if (config.testRunner !== "tap") {
    problems.push(`testRunner=${config.testRunner}`);
}
if (missing.length > 0) {
    problems.push(`missing=${missing.join(", ")}`);
}
if (harness.schemaVersion !== 1) {
    problems.push(`schemaVersion=${harness.schemaVersion}`);
}
if (typeof harness.image !== "string" || !digestPin.test(harness.image)) {
    problems.push(`image=${harness.image}`);
}
if (targetNames.join(",") !== "Core,Adapters,Cli") {
    problems.push(`dotnet=${targetNames.join(",")}`);
}
if (harness.stryker?.report !== config.jsonReporter?.fileName) {
    problems.push(
        `report=${harness.stryker?.report} config=${config.jsonReporter?.fileName}`,
    );
}
if (problems.length > 0) {
    console.error(`mutation harness config invalid: ${problems.join("; ")}`);
    process.exit(1);
}
console.log("mutation harness config ok");
