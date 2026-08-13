# Hostile Validator Receipt

TimestampUtc: 2026-08-13T13:18:12Z
ValidatorIdentity: GrokSubagentHostile
Worktree: F:\GitHub\valhalla-dotnet\.worktrees\pooled-node-frontier
BranchObserved: codex/pooled-node-frontier
HeadSha: dc89ea844ebf8fc33e44b7d2a48264883b0ad1da
TargetCommit: dc89ea844ebf8fc33e44b7d2a48264883b0ad1da
PriorAudit: F:\GitHub\TruckMate\docs\AUDIT-pooled-design-principle-violations.md
ImplementerReceipt: docs/receipts-pooled-design-principle-fixes-20260813T081253Z.txt

## Stance

Defaulted every claim to FAIL/UNKNOWN until re-verified with git, file reads, grep, and an independent Release test run. Did not trust plan checkboxes, agent chat, or implementer receipt without re-check. No product code was modified.

## Claims reviewed

1. Commit dc89ea844ebf8fc33e44b7d2a48264883b0ad1da on branch codex/pooled-node-frontier contains the pooled design-principle heap fixes.
2. V1: StoredOsmPbfEntitySource no longer keeps extract-scoped string intern tables (internedStringIds/internedStrings removed); tags/roles use inline UTF-8 in intermediate payloads.
3. V2: CompactOsmSemanticStore/CompactOsmMetadataStore ReadTags recycles OsmPbfTransientTagDictionary (no new Dictionary per call on the recycled path); payload reads use ArrayPool and return.
4. V3: PooledNodeArena uses RetainingArrayPool (not NonRetainingArrayPool) that Returns into capped stacks.
5. V4: Way node-ref ToArray hot paths replaced with ArrayPool&lt;ulong&gt; in StoredOsmPbfEntitySource and CompactOsmSemanticStore.
6. V5: DurableFrontierEdgeSink ReadShape pools shape arrays with ReturnShape; BoundedRoadTileWriter returns shapes after use.
7. V6: PooledRoadRestrictionStage and BoundedTilesetRestamper use ArrayPool for scratch header/validation/hash/copy buffers (not permanent GC.AllocateUninitializedArray for those hot buffers).
8. Grep of src/ shows zero matches for internedString, NonRetainingArrayPool, stringIntern.
9. Generation.Tests full suite: 380 passed, 0 failed, Release configuration.
10. Receipt file exists at docs/receipts-pooled-design-principle-fixes-20260813T081253Z.txt and matches the claimed scope.

## Per-claim results

### Claim 1: Commit contains heap fixes
Verdict: PASS

Evidence:
- `git rev-parse HEAD` => dc89ea844ebf8fc33e44b7d2a48264883b0ad1da
- `git branch --show-current` => codex/pooled-node-frontier
- `git merge-base --is-ancestor dc89ea... HEAD` exit 0
- Commit subject: `fix(generation): recycle pools and drop extract string intern`
- `git show --stat` lists the 13 source/test files plus the implementer receipt (14 paths, +506/-212)
- Diff removes internedStringIds/internedStrings/InternString and adds RetainingArrayPool / ArrayPool / ReturnShape paths

### Claim 2: V1 string intern removed; inline UTF-8
Verdict: PASS

Evidence:
- StoredOsmPbfEntitySource.cs fields: no internedStringIds/internedStrings; only sequence/blob stores and counters (L19-26)
- Write path: WriteTags uses WriteUtf8String for key/value (L454-464); relation roles use WriteUtf8String (L420)
- git show removes InternString and intern tables; PayloadReader no longer indexes a retained string table
- Grep for InternString under src/ : zero matches

### Claim 3: V2 recycled ReadTags + ArrayPool payload
Verdict: PASS

Evidence:
- CompactOsmMetadataStore.ReadTags(reference, destination) clears destination, fills it, returns same instance (CompactOsmSemanticStore.cs L1152-1186)
- Parameterless ReadTags routes through defaultTagDestination field (L1025, L1149-1150)
- RentPayload uses ArrayPool&lt;byte&gt;.Shared.Rent and callers Return in finally (L1188-1193, L1286-1290, L1249-1262)
- No `new Dictionary` in CompactOsmSemanticStore.cs ReadTags path
- Caveat (does not break stated claim): ReadString still allocates managed strings for each tag key/value on rehydrate; implementer receipt already marks true id-only tags as remaining open work

### Claim 4: V3 RetainingArrayPool
Verdict: PASS

Evidence:
- PooledNodeArena defaults: `new RetainingArrayPool&lt;...&gt;()` for items/generations/states/freeSlots (L119-122)
- Nested class RetainingArrayPool&lt;T&gt; : ArrayPool&lt;T&gt; (L389)
- Return pushes into per-size Stack with cap `stack.Count &lt; 8` (L439-442)
- Rent prefers exact then larger retained buckets before GC.AllocateUninitializedArray cold miss (L395-414)
- No NonRetainingArrayPool type in current source

### Claim 5: V4 ArrayPool way node-refs
Verdict: PASS

Evidence:
- StoredOsmPbfEntitySource.cs L331-343: non-span visitor path rents ArrayPool&lt;ulong&gt;.Shared and Returns in finally; comment documents replacement of ToArray
- CompactOsmSemanticStore.cs L899-912: list fallback rents ArrayPool&lt;ulong&gt;, copies, Returns; comment `Avoid ToArray`
- Grep ToArray in those two files: only the comment in StoredOsmPbfEntitySource, no live node-ref ToArray call

### Claim 6: V5 shape pool + tile writer return
Verdict: PASS

Evidence:
- DurableFrontierEdgeSink.ReadShape rents byte ArrayPool + RentShapeArray; ReturnShape on failure; Returns bytes in finally (L250-278)
- ReturnShape/ReturnShapeArray retain exact-size arrays with stack cap 8 (L281-324 region)
- BoundedRoadTileWriter L321 ReadShape, L423 ReturnShape in finally with PointLL ArrayPool Return (L322-424)
- Grep shows no other production ReadShape consumer that omits ReturnShape (PooledRoadEdgeBuilder only forwards the API)

### Claim 7: V6 restriction/restamp ArrayPool scratch
Verdict: PASS

Evidence:
- PooledRoadRestrictionStage: header/validation Rent+Return (L576-577, L754-755); SHA256 buffer Rent+Return (L1138, L1161); copy buffer Rent+Return (L1173, L1286)
- BoundedTilesetRestamper: headerBytes and validatedTileHashes ArrayPool Rent (L42-43) and Return (L164-165)
- rg GC.Allocate on both files: zero matches (no permanent GC.AllocateUninitializedArray for those hot buffers)

### Claim 8: zero grep matches under src/
Verdict: PASS

Evidence:
- `rg -n internedString src/` exit 1 (0 matches)
- `rg -n NonRetainingArrayPool src/` exit 1 (0 matches)
- `rg -n stringIntern src/` exit 1 (0 matches)
- Same three patterns with `--glob '*.cs'` : zero matches
- Get-ChildItem *.cs | Select-String : 0 for each pattern
- Caveat: stale Debug DLL under `src/.../bin/Debug/...` still embeds old type/string metadata (NonRetaining=True, internedString=True on binary scan). Fresh Release DLL after this validation rebuild has NonRetaining=False, internedString=False, Retaining=True. Claim is about identifier presence as verified by rg over src/, which is zero; not a source regression.

### Claim 9: Generation.Tests 380/0 Release
Verdict: PASS

Evidence (independent re-run by this validator):
- Command: `dotnet test tests\SharpNinja.Valhalla.Generation.Tests\SharpNinja.Valhalla.Generation.Tests.csproj -c Release --nologo`
- Output: `Passed!  - Failed:     0, Passed:   380, Skipped:     0, Total:   380, Duration: 42 s`
- EXIT_CODE=0
- Log: docs/receipts/_hostile-test-run-20260813T081655Z.log

### Claim 10: implementer receipt exists and matches scope
Verdict: PASS

Evidence:
- Path exists: docs/receipts-pooled-design-principle-fixes-20260813T081253Z.txt (SHA256 40DF0DF6880875E3E2D2332FBAB6BA3514F191500D3838D25B20E2C5F4CD7849)
- Present in commit dc89ea8
- Content lists V1-V6 fixes matching claims 2-7, remaining V7/V8, 380-pass verification claim, and file list
- All 13 code/test files listed in the receipt are exactly the non-receipt paths in `git show --name-only dc89ea8`

## Explicit FAIL list

(none)

## Caveats (not claim failures)

- Tag string rehydrate still allocates managed strings per key/value (P4 true id-only path remains open; implementer did not claim that fixed).
- V7 catalog Dictionary/List and V8 IntermediateBlobStore.Read allocating overload remain open as stated.
- L48 full build success was not claimed and was not validated here.
- Stale Debug bin artifacts can still mention old type names until a Debug rebuild; Release artifacts after this run do not.

## OverallVerdict

AGREE

All 10 claims independently re-verified PASS with tool evidence.
