#!/usr/bin/env node
import { processEnvironment } from "../adapters/env.mts";
import { isMainModuleEntry } from "../adapters/main-module.mts";
import { repoRootFromModule } from "../adapters/paths.mts";
import {
    entryArgs,
    entryPath,
    setExitCode,
    writeStderr,
    writeStdout,
} from "../adapters/process.mts";
import { createCommandRunner } from "../adapters/subprocess.mts";
import { runMutationCli, type MutationEnvironment } from "../core/mutation.mts";
import { joinPath } from "../core/paths.mts";

function createEnvironment(metaUrl: string): MutationEnvironment {
    const root = repoRootFromModule(metaUrl);
    return {
        root,
        targets: [
            {
                name: "Core",
                testProjectDir: joinPath(
                    root,
                    "tests/EnergyCalculator.Core.Tests",
                ),
                configPath: joinPath(root, "tools/mutation/stryker-core.json"),
                outputDir: joinPath(root, ".mutation-testing/core"),
            },
            {
                name: "Adapters",
                testProjectDir: joinPath(
                    root,
                    "tests/EnergyCalculator.Adapters.Tests",
                ),
                configPath: joinPath(
                    root,
                    "tools/mutation/stryker-adapters.json",
                ),
                outputDir: joinPath(root, ".mutation-testing/adapters"),
            },
            {
                name: "Cli",
                testProjectDir: joinPath(
                    root,
                    "tests/EnergyCalculator.Cli.Tests",
                ),
                configPath: joinPath(root, "tools/mutation/stryker-cli.json"),
                outputDir: joinPath(root, ".mutation-testing/cli"),
            },
        ],
        env: processEnvironment(),
        runner: createCommandRunner(),
        stdout: { write: writeStdout },
        stderr: { write: writeStderr },
    };
}

if (isMainModuleEntry(entryPath(), import.meta.url)) {
    setExitCode(
        runMutationCli(createEnvironment(import.meta.url), entryArgs()),
    );
}
