# Plan

- **v1 (done)** — CLI over Core/Adapters comparing flat and half-hourly
  electricity tariffs from array-of-scenarios `usage.json` and
  `providers.json`, with monthly/annual table and JSON output.
- **Next** — optional Octopus Energy API importer to shape real half-hourly
  consumption and tariff data into the local config files, and a Function App
  HTTP wrapper over the same Core calculation.
