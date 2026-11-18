# Handoff: Pooled Value-Type Node Frontier and Lower-48 Qualification

**SUPERSEDED for L48 outcome (2026-08-17).** This 2026-08-14 dest-exists story is no longer current. Lab L48 `success=true` is in `docs/receipts/l48-peak-memory-report-20260816T182233Z.json` and TruckMate `F:\GitHub\TruckMate\docs\HANDOFF-20260817-l48-bizplan.md`. Formal 32/64/1TiB is still not claimed.

Updated: 2026-08-14 13:55 America/Chicago (banner added 2026-08-17)
Status: Lab L48 peak succeeded 20260816T182233Z. Formal qualification still open. Do not claim official-generator replacement.

## Authoritative locations

- Workspace root: `F:\GitHub\valhalla-dotnet`
- Authoritative marker: `F:\GitHub\valhalla-dotnet\AGENTS-README-FIRST.yaml`
- Active linked worktree: `F:\GitHub\valhalla-dotnet\.worktrees\pooled-node-frontier`
- Active branch: `codex/pooled-node-frontier`
- Current HEAD: `2fa2e96cf8ac801222befbfe1eed7b00a65c3fae`
- Upstream: `origin/codex/pooled-node-frontier` at `d5bb6e7`; local branch is nine commits ahead.
- The old OneDrive directory `C:\Users\kingd\OneDrive\Documents\SharpNinja\valhalla-pooled-frontier` is a stale copy and is not a Git worktree. Do not use, modify, or delete it without explicit authorization.
- The linked worktree does not contain its own marker. This is not a degraded-workspace condition. Always bootstrap MCP with the marker and workspace identity from `F:\GitHub\valhalla-dotnet`, then operate on files in the linked worktree.

Use PowerShell.Mcp only. Do not use Python or bare Bash. Preserve all unrelated dirty files.

## Session bootstrap

Set all workspace variables to the workspace root, not the linked worktree:

```powershell
$pluginRoot = 'C:\Users\kingd\.codex\plugins\cache\mcpserver-codex-plugin\mcpserver\1.86.0'
$workspace = 'F:\GitHub\valhalla-dotnet'
$worktree = 'F:\GitHub\valhalla-dotnet\.worktrees\pooled-node-frontier'

$env:CODEX_PLUGIN_ROOT = $pluginRoot
$env:MCP_PLUGIN_ROOT = $pluginRoot
$env:MCP_WORKSPACE_PATH = $workspace
$env:MCPSERVER_WORKSPACE_PATH = $workspace
$env:MCP_WORKSPACE_START_DIR = $workspace
$env:MCP_CACHE_DIR_OVERRIDE = Join-Path $workspace '.mcpServer\codex'
[Environment]::SetEnvironmentVariable('PLUGIN_ROOT_OVERRIDE', $null, 'Process')

Set-Location -LiteralPath $worktree
```

On 2026-08-14 the root-marker bootstrap returned `status: available`, `hasSession: true`, and opened turns successfully. Two older failsafe entries remained pending; preserve them for reconciliation.

## Objective and non-negotiable boundary

Complete the production C# Valhalla generator using the pooled value-type node frontier, prove semantic compatibility and bounded resources, and measure actual Lower-48 memory and runtime for GCP sizing.

Official Valhalla remains the deployed tile generator until every Nashville, Lower-48, stability, canary, rollback, zero-warning, zero-failure, and zero-skip gate passes. Do not publish packages, flip the CLI default, deploy the managed generator, or mark qualification AC satisfied prematurely.

## MCP state

- `PLAN-MJOLNIR-001`: high priority, incomplete.
- No active Byrd TODO was returned on 2026-08-14.
- `FR-VALHALLA-020`: pending; every production-qualification AC remains unsatisfied.
- `FR-VALHALLA-021`: in progress; AC-POOL-001 through AC-POOL-006 have test evidence.
- Operator accepted Option 2 for FR-021: retain honest Git history and accept the hostile review's `DISAGREE` on original Byrd ordering. The implementation commit preceded the AC-test commit. The later remediating RED/GREEN cycle is valid evidence, but it does not rewrite or erase the original ordering failure.
- Do not claim FR-020, formal Lower-48 qualification, seven-day staging stability, or canonical promotion complete.
- Existing FR-VALHALLA-016 acceptance criteria are still recorded unsatisfied in MCP. Do not change them without their exact named tests and zero-failure/zero-skip evidence.

Relevant hostile receipt:

- `docs/receipts/hostile-validator-20260813T142430Z.md`
- Overall verdict: `DISAGREE` solely for historical Byrd ordering; the remediating cycle and current AC coverage passed.

## Committed implementation state

The branch contains the pooled semantic-store, incidence-index, arena/frontier, durable edge/shape, bounded tile-writing, restriction-plan/application, resource-accounting, checksum/build-ID, conditional restriction, timezone, CLI, and production-composition work.

Most recent important commits:

- `2fa2e96` — give Lower-48 restriction indexes graph-stage scratch.
- `dc89ea8` — remove extract-scoped string interning, recycle transient tags, retain stage-owned node slabs, pool way references/shapes, and remove the audited heap violations.
- `26270e7` — add FR-021 pooled-design AC tests.
- `8c380dc` — tighten AC-POOL-004 and record the complete remediating RED/GREEN receipts.
- `e367792` — record the operator decision to accept the historical-order `DISAGREE` without rewriting history.

The current branch is not synchronized: nine commits must still be pushed after the current coherent dirty slice is validated and committed.

## Current dirty worktree

Tracked modifications:

- `build/L48PeakMemoryProgram.cs`
  - Removes `Directory.CreateDirectory(tiles)`.
  - This is the direct fix for the latest probe failure: the restriction stage requires a destination that does not already exist.
- `tests/SharpNinja.Valhalla.Generation.Tests/Tooling/L48PeakProbeContractTests.cs` is new.
  - Proves the probe creates the work directory but does not pre-create the tile destination.
- `tests/SharpNinja.Valhalla.Generation.Tests/Roads/PooledRoadRestrictionStageTests.cs`
  - Adds a fail-before-manifest test for an existing destination.
- `artifacts/qualification/lower48/l48-peak-memory-report-latest.json`
- `docs/receipts/l48-peak-memory-report-latest.json`

Untracked evidence includes the timestamped 2026-08-14 Lower-48 report and several Byrd/hostile raw logs. Review provenance before committing; do not blindly stage every raw receipt.

The workspace root `F:\GitHub\valhalla-dotnet` also has unrelated pre-existing dirty entries on `main`, including `.gitignore`, `azure-pipelines.yml`, the benchmark harness/test, and `docs/receipts`. Do not alter or combine those with this worktree.

## Latest Lower-48 lab probe

Authoritative receipt:

- `docs/receipts/l48-peak-memory-report-20260814T000143Z.json`
- Latest projection: `docs/receipts/l48-peak-memory-report-latest.json`

Input and configuration:

- Host: PAYTON-LEGION2, 16 vCPU, 23.37 GiB RAM.
- PBF: `E:\valhalla-qual\pbf\us-lower48.osm.pbf`
- PBF SHA-256: `A195FD9408BDD1599DD0BE81ED6DD521F5029557B409DFE6D22FBA983A73B2C3`
- PBF size: 12,077,262,565 bytes.
- PooledFrontier, MemoryMapped intermediates, DOP 4.
- Generator memory budget: 16 GiB.
- Scratch budget: 10,000 GiB.
- Hierarchy and shortcuts disabled for this lab peak probe.

Observed result:

- Duration: 44,937.15 seconds, about 12 hours 29 minutes.
- Peak working set: 15,220,834,304 bytes, 14.176 GiB.
- Peak private bytes: 5,815,255,040.
- Peak GC heap: 5,344,244,224.
- Wrote 15,371 unrestricted `.gph` tiles totaling 20.82 GiB.
- Restriction-index scratch exhaustion was not the failure.
- Failure: the probe pre-created the restriction-stage destination, and `PooledRoadRestrictionStage` correctly rejected it.
- The wrapper was killed at its 36,000-second outer timeout while the child process continued; the final report was reconstructed from the child run JSON.
- No output-tree hash, complete resource receipt, or successful generation exists.
- Verdict remains `lab-capacity-measurement-failed`; `formalBarMet=false`.

This run is useful evidence that the pooled path reached bounded tile output under a 16-GiB configured budget. It is not a successful Lower-48 generation and must not be used as the final GCP cost or cadence claim.

## Validation performed on 2026-08-14

Focused current-diff tests:

- `L48PeakProbeContractTests`
- `PooledRoadRestrictionStageTests.ApplyAsync_ExistingDestinationDirectoryFailsBeforeManifest`

Results:

- Debug: 2 passed, 0 failed, 0 skipped.
- Release: 2 passed, 0 failed, 0 skipped.
- Build output contained no warnings.

Conditional parsing and bounded restriction-sequence tests:

- `ValhallaTimeDomainParserTests`
- `ComplexRestrictionSequenceSetTests`

Results:

- Debug: 32 passed, 0 failed, 0 skipped.
- Release: 32 passed, 0 failed, 0 skipped.
- Build output contained no warnings.

Complete-suite result from PowerShell.Mcp console `#7196 Rugby`:

- Runtime Debug: 1,485 passed, 0 failed, 0 skipped.
- Generation Debug: 390 passed, 0 failed, 0 skipped.
- Runtime Release: 1,484 passed, 1 failed, 0 skipped.
- Failing test: `NashvilleLaneFrictionIntegrationTests.CentennialParkToBna_FailsClosedWhenRealGraphLaneConnectivityIsIncomplete`.
- Failure location: `tests/SharpNinja.Valhalla.Tests/Nashville/NashvilleLaneFrictionIntegrationTests.cs:186`.
- Failure: durable graph signature mismatch. Expected prefix `sha256:5615062B...`; observed failing-run prefix `sha256:08A95FF1...`.
- Generation Release was not run because the validation stopped immediately on the Release runtime failure.
- No skipped tests or build-warning diagnostics were observed before the failure.

This is a real blocking failure. Do not update the durable signature fixture merely to make the test green. Reproduce the failing test in isolation and under the complete Release sequence, determine why the generated artifact is nondeterministic or order-dependent, fix the cause, and then rerun all four suites.

## Known remaining blockers and gaps

1. The current Lower-48 harness fix has only focused-test evidence. Run complete Debug and Release suites with zero failures, zero skips, and zero warnings before committing.
2. Rerun the lab Lower-48 probe after the destination-directory fix. Do not impose a 10-hour outer timeout; the previous attempt needed about 12.5 hours to reach the failure.
3. A successful lab probe must capture the final tree hash, stage receipts, selected DOP, scratch high-water, process memory, output size, and semantic validation.
4. Formal qualification still requires the declared 32-vCPU, 64-GiB, 1-TiB-scratch worker, three managed runs, an official baseline, nationwide semantic/route matrices, recovery injection, and the 24-hour gate.
5. `RoadTimeZoneResolver` still reads and deserializes a complete Gaia geometry for every road-node lookup. That allocation is outside the tile worker's strict budget and can become a severe Lower-48 performance regression. Add RED tests for resolver memory/cancellation/receipt accounting, then replace or strictly bound the per-node geometry path before Full/Truck qualification.
6. Positive production evidence for serialized cross-tile forward restrictions remains incomplete unless hierarchy transitions are emitted. Reverify the current transition-bearing fixture or implement the missing hierarchy/transition generation before claiming that matrix.
7. Production qualification, Nashville performance thresholds, seven consecutive staging builds, canary, rollback window, and official-container removal remain open.
8. Official Valhalla remains the deployed generator.

## Exact next actions

1. Re-read `F:\GitHub\valhalla-dotnet\AGENTS-README-FIRST.yaml` and bootstrap MCP against `F:\GitHub\valhalla-dotnet`.
2. Work only in `F:\GitHub\valhalla-dotnet\.worktrees\pooled-node-frontier`.
3. Retrieve and record the in-progress full-suite result. No pre-existing-failure exception is allowed.
4. Run the exact focused destination tests in Debug and Release again if the worktree changes.
5. Run the complete runtime and generation suites in Debug and Release with zero warnings, failures, and skips.
6. Commit the coherent harness fix, its two tests, and only the authoritative Lower-48 receipt files. Keep raw/intermediate hostile logs separate unless their provenance is intentional.
7. Push `codex/pooled-node-frontier` and prove local, upstream, and remote heads match.
8. Rerun using the supported surface:

```powershell
& .\build\Run-Lower48PeakMemoryProbe.ps1 `
  -RepoRoot 'F:\GitHub\valhalla-dotnet\.worktrees\pooled-node-frontier' `
  -PbfPath 'E:\valhalla-qual\pbf\us-lower48.osm.pbf' `
  -WorkRoot 'E:\valhalla-qual\lower48-peak' `
  -MaxDop 4 `
  -MemoryBudgetGiB 16 `
  -ScratchBudgetGiB 10000 `
  -RunCount 1 `
  -HeartbeatSeconds 30
```

9. Let the supported probe continue past the previous 10-hour outer timeout. Preserve every attempt and heartbeat.
10. If the lab probe succeeds, hostile-review the receipt and implementation, then plan the formal 32-vCPU/64-GiB reference run. If it fails, fix the exact first failure under RED/GREEN discipline and rerun.
11. Do not mark FR-VALHALLA-020 complete, change the managed CLI default, replace the deployed official generator, or publish artifacts before every controlled-replacement gate passes.

## Stop conditions

Stop and preserve evidence if:

- the root marker trust/health check fails;
- any warning, failure, or skipped test appears;
- the source PBF identity changes;
- output publication becomes partial or ambiguous;
- a resource budget is bypassed;
- a dirty path from the main workspace is touched;
- the official generator would be removed before qualification;
- an acceptance criterion would be marked satisfied without its exact passing test evidence.
