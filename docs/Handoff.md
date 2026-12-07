# Reverse-engineering handoff

## Current audit continuation

The reverse-engineering audit remains incomplete. Use the generated session
tracker `files\audit-section-coverage.md` and its JSON companion for current
coverage; regenerate them after documentation changes with
`files\update-audit-coverage.py`. Do not repeat tracker snapshots here. The
tracker is a routing inventory, not claim verification, and deliberately marks
no section complete. Reconcile partial units before unchecked ones; use
`files\evidence-audit-ledger.md` and `files\audit-corpus-inventory.md` for
evidence, corrections, limitations, and the worklist. Review retired notes
before reattaching them to changed sections; if these artifacts are unavailable,
reconstruct coverage rather than assuming completion.

Preserve the evidence exports referenced by the ledger, especially
`files\firefall-evidence-bundle-audit-latest.json` and
`files\firefall-evidence-bundle.json`; use the ledger for their current scope
and citation relationships. Neither export nor tracker status establishes
independent verification of every claim.

Continue technical review from the topic documents, not this handoff:
`ClientMainLoop.md` (frame pacing), `StartupConfig.md` (configuration and
low-mip reader), `LoginMode.md`, `LoginNetwork.md`, and `ClientApiWinHttp.md`
(Login and callback paths), `AssetDB.md` (search roots and shader-module
routes), `Startup.md` and `StartupUiManager.md` (startup teardown/callback
walks), and `MatrixCollectionAndSync.md` (generated-provider paths). Those
documents retain the technical findings, Evidence IDs, and unresolved
boundaries.

## Latest audit passes: scripting-object teardown and fingerprints

For current unit status and priority, use the generated tracker described
above; do not rely on old partial/unchecked snapshots here. Technical findings
and limitations are in `Startup.md` (teardown and fingerprints),
`StartupUiManager.md` (callback traversal), and `MatrixCollectionAndSync.md`
(mode-zero serialization and generated providers). Use the active sample SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`;
IDA addresses are flat file offsets, while PE VAs require the mapping in
`BinaryLayout.md`. Do not substitute `.original`, execute the sample, or modify
the executable/IDB. Keep conclusions static: shared cleanup effects,
ownership, runtime termination, host fingerprint inputs, and generated-code
execution/transform remain unresolved. Workflow caveat: the selector `0x68`
model trial was not comparable because neither reviewer had REA/Ghidra access
(MAI also used repository context); the `0x69` pair used the same Ghidra
excerpt and reached comparable conclusions. Treat model comparisons as
informative only when evidence and tool access are matched; no-tool reports
are not independent binary verification.

## Live continuation: AssetDB root and path routes

Continue this area from `AssetDB.md`; it retains the AssetPath/base-root route,
Evidence IDs, and bounded caller inventory. Use `StartupConfig.md` for
configuration, low-mip stream, and decoder details, and
`StartupCapacityFinalCallee.md` for the capacity projection cross-check. The
topic documents retain the static evidence and its limitations.

The generic AssetDB file format/open route, `FilePaths`-to-ordinary-list
mapping, exhaustive caller discovery, runtime list contents, and filesystem
outcomes remain unresolved. The low-mip texture-pack and shader-module paths
are separate routes and do not establish generic AssetDB behavior. Use the
generated tracker above to select current work; do not infer runtime behavior
or audit completion from these static cross-checks.

## Evidence audit continuation

The audit remains incomplete. Use the generated tracker and evidence ledger
referenced above for current status and bounded work; reconcile current partial
units before unchecked ones. Do not carry historical coverage counts into this
handoff. Preserve the independent historical archives, but treat them as leads,
not corroboration: verify unique claims against primary evidence and retain
their documented retractions and limitations. If the session artifacts are
unavailable, reconstruct coverage from the committed documents and checks.

Keep conclusions within the static evidence boundary described in the topic
documents. Synthetic fixtures can supply inconsistent values for captures
that may alias; do not infer native alias consistency, runtime execution,
indirect-call effects, successful returns, ownership, packet delivery, or I/O
results unless separately established.

Continue unresolved technical work in its topic files: SDB numeric conversion
and FP-state limits in `..\src\Serialization\README.md`; the pre-constructor
parser gate's relationship to the synthetic `PostConstructorValidated` input
in `StartupCapacityFinalCallee.md`; the `FilePaths` mapping in `AssetDB.md` and
`StartupConfig.md`; ignored network-initialization failure reachability to
Matrix socket association in `MatrixConnectionTransport.md`; the active-scene
global relationship and engine slot-0 caller in `MatrixWorldLifecycle.md`;
and ReplayReader registration/conditional recipient dispatch in
`MatrixServerDispatch.md`. Those files retain the technical evidence and
specific unknowns; use the current tracker to choose the next bounded unit.

## Live continuation: selector 0x74

The `AbilityActivated` receiver cross-check, raw/VA mapping, Ghidra Evidence
IDs, and static limitations are recorded in `MatrixSecondaryGameProtocol.md`.
The key meaning, stored-word semantics, and runtime effects remain unknown;
consult that topic document if a tracker-selected unit requires follow-up. For
current work, use the tracker and ledger above, reconciling partial units before
unchecked ones. Do not treat this selector cross-check as corpus completion.

## Live continuation: selector 0x75

The `AbilityFailed` receiver and parser/consumer layout discrepancy, source
Evidence IDs, and verification limits are recorded in
`MatrixSecondaryGameProtocol.md`. Runtime reachability and outcome, field
meanings, alternate producers, and callback-route pointer preservation remain
unestablished. Use the tracker and ledger above to select the next bounded
unit; reconcile partial units before unchecked ones.

## Live continuation: Character selector 0x76

The `AbilityCooldowns` producer/receiver layout discrepancy, four Ghidra
Evidence IDs, and constructor-mapping and callback-route limits are recorded
in `MatrixSecondaryGameProtocol.md`. Blob semantics, allocation-failure
consequences, runtime reachability and outcome remain unresolved. Use the
tracker and ledger above to select the next bounded unit; reconcile partial
units before unchecked ones.

## Live continuation: BinaryLayout switch mapping

The SDB type-switch mappings and conversion details, including all four Ghidra
Evidence IDs and PE/raw-address cautions, are in `BinaryLayout.md` and
`..\src\Serialization\README.md`. The exact historical IDA decompiler
failure mode remains unreproduced; if this unit is revisited, capture a focused
read-only failure check. Otherwise use the tracker and ledger above to select
work, reconciling partial units before unchecked ones.

## Live continuation: ClientApi round 20

The host-suffix lookup, coordinate correction, Ghidra Evidence IDs, and static
verification limits are in `ClientApiWinHttp.md`. The URL discriminator's
producer/protocol mapping and the learned clock-correction policy, lifetime,
and invalidation remain unresolved there; indirect-call/API outcomes are not
established. Use the tracker and ledger above to select bounded follow-up,
reconciling partial units before unchecked ones.

## Live continuation: AssetDB round 9 and ClientApi round 21

AssetDB round-9 coordinates, directive strings, Evidence IDs, and hotfix-gate
limits are recorded in `AssetDB.md`; the cvar's meaning beyond its observed
zero/nonzero branch and the `0x413960` record source remain unknown. ClientApi
round-21 call flow, mapped format strings, Evidence IDs, and agent-evidence
limits are in `ClientApiWinHttp.md`; native field encoding and semantic roles
remain unresolved. Use the tracker and ledger above to select bounded work,
reconciling partial units before unchecked ones.

## Live continuation: ClientApi round 22

The HMAC construction, helper/import and table coordinates, all eight Evidence
IDs, and the synthetic-test/alternate-binary caveats are in
`ClientApiWinHttp.md`. Key sources and runtime values, reachability of the
null/short-key path, reporter return behavior, and native query encoding remain
unresolved there. Use the tracker and ledger above to select bounded follow-up,
reconciling partial units before unchecked ones.

## Agent audit relay: Startup UI manager and shader pool reset

Source-level findings and evidence are retained in:
- `docs/StartupUiManager.md` — initializer, pointer adjustment, old-pair nested traversal, payload gates, append/growth chain, and unresolved field/dynamic-type ownership.
- `docs/StartupShaderPools.md` — destructor/helper evidence, conflicting static return indicators, and allocator/callback/ownership caveats.

Continue coordinator verification of the remaining partial UI payload claims, then use the current coverage tracker and evidence ledger to select the next incomplete audit unit. Keep callback mutation/lifetime/runtime behavior and shader allocator/reporter behavior, callback effects, memory validity, ownership, thread safety, and loop termination unresolved unless further evidence settles them. The coordinator owns tracker regeneration; do not infer runtime outcomes from static evidence.

## ClientApi round 25: signature header key

The MAI Code 2 Flash report checked `docs/ClientApiWinHttp.md:134–147`
against the pinned 40,197,848-byte sample
(`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`).
The agent had no REA/Ghidra/IDA access and did not run tests, so its local
byte observations remain supporting evidence. Coordinator Ghidra then
verified VA `0xFC2590` as the active-sample function corresponding to raw
`0xBC1990`: pseudocode and assembly show the HMAC builder result, key VA
`0x1BB5328`, and lookup/insert through the map head at `this+0x20`, followed
by replacing the returned value slot. Evidence:
`ev_9209cc2e507772fe2f38e5c16bc209f4b63be89ca8f8178a32f460fb2e1abf2d`
and `ev_372434fcd356e70b2347ca8acd045ef197b5cf6f3cecb1575d7006ce970c7a8c`.
Ghidra's source mapping resolves key VA `0x1BB5328` to raw file offset
`0x017B3F28` (`ev_c7ca3bed052a06c88b23d76d672e9fc0af3acb77afe13d18f6033397ed4315e4`),
and the decompiled literal is `"X-Red5-Signature"`. Helper pseudocode
`ev_235273ce9f1ec65afe5632d37560a4859f96ee609440c08be46e15122e506c68`
supports the tree lookup/insert interpretation.

For `ClientApi_PumpRequestWorker`, coordinator Ghidra confirms the two
indirect calls through slot `0x1AC4CF4` at VA `0xFC3C69` and `0xFC3D7E`
(`ev_ad69c04b9939bd921e7b35a9a97d30ba707573a0be403fb30bdc8b0404e9bce3`,
`ev_942fc070a17de6c6dcc80284beeb04a6c547db8ddba294cad9987c9270c0c904`).
The pinned PE import-table inspection identifies that slot as
`WINHTTP.dll!WinHttpAddRequestHeaders`
(`ev_5596d63a659db70a807f266771a8e272acc32c7843833646079b75aa9e23abfd`),
and Ghidra's string inventory identifies VA `0x1C736C8` as `"%s: %s\r\n"`
(`ev_3ed3f8b5d41a5f9356f8c4cd7ed6644831719443b10e96ca3ae8ec2f3cc7dd8d`).
The agent's bounded local observations and repository guards independently
describe these callsites and formatting; those guards target
`FirefallClient.exe.original`, not the pinned active file. Worker-tree
identity with the `request+0x20` map, complete request-object layout, and
runtime header/network outcomes remain unresolved.

## ClientApi round 28: callback close transitions

Coordinator Ghidra directly analyzed the pinned active sample at SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
Callback VA `0xFC32E0` corresponds to raw `0xBC26E0` under the repository's
`.text` mapping. Pseudocode
`ev_e5db79123e4ad4b8c62482336646f0fec00bfe8a1a3838c8020accfd8526e0c8`
and assembly
`ev_57756160ba4e4e14a8727d02196480c0ba7c1724a58ef64e3dc34f780bf788d7`
confirm handle comparison, diagnostic continuation on mismatch, status
`0x800` response-kind `3` guard/store at VA `0xFC331D`, handle clear at
`0xFC3328`, optional callback through context `+0x18`, pointer clear, and
cleanup-helper call at `0xFC3346`. Ghidra marks that helper no-return; this
is a provider classification, not proof of runtime non-return. For other
statuses the callback gates on context `+0x14`, calls dispatcher VA
`0xFC29A0` / raw `0xBC1DA0`, then on nonzero result conditionally stores
response-kind `4` and calls the close-handle IAT at `0x1AC4CF8`. The pinned
PE import Evidence
`ev_5596d63a659db70a807f266771a8e272acc32c7843833646079b75aa9e23abfd`
identifies it as `WINHTTP.dll!WinHttpCloseHandle`.

Dispatcher pseudocode
`ev_e00beb871a698b55afb5b002f2e0bdf8c30f500a7bcd73f84e7e563001dca2a6`
and assembly
`ev_ef7ae58f548660c6a2f4807e359cb3f73313b37102abefcd96229885f69f4aa1`
now establish the key empty-body distinction: zero-length `READ_COMPLETE`
(`0x80000`) sets response kind 1 and explicitly returns 1, while zero-count
`DATA_AVAILABLE` (`0x40000`) still reaches `WinHttpReadData`; a successful
read path returns zero. The callback assembly
`ev_57756160ba4e4e14a8727d02196480c0ba7c1724a58ef64e3dc34f780bf788d7`
confirms that the nonzero result is stored in context `+0x14`, response kind 4
is written only when unset, and the handle is closed. Failure-helper Evidence
`ev_7e5980dbd29e0c0ef8f43357fbe07df9364062d178e46c8382a2b4b547bde6f0`
shows positive WinHTTP errors mapped to `0x80070000 | (error & 0xFFFF)`,
negative inputs preserved, and nonnegative results replaced by
`0x80004005`. The earlier Round 45 `DATA_AVAILABLE` claim was incorrect and
has been corrected in `ClientApiWinHttp.md`, `LoginNetwork.md`, and the
CompanionTools model/test. `CompanionTools.Checks --samples
D:\SteamLibrary\steamapps\common\Firefall\system\bin` reported 2,780 passed
and 0 failed; its binary assertions read the distinct `.original` file, not
the pinned active sample. Runtime notification order and API outcomes remain
unobserved; prior `.original` checks are supporting only.

## Current dispatcher/parser suffix review

New reviewed coverage now includes:

- **Dispatcher**: fallback diagnostic preparation (`BBDE1A..BBDE2A`), direct-call
  return bound at `BBDE2B`, and call-target arithmetic prefix
  (`BBDE2B..BBDE3D`, stop before `BBDE3E` JZ), plus both immediate
  branch projections:
  - nonzero path `BBDE40..BBDE49` (stop before `BBDE4B` JNZ),
  - zero path `BBDE3E` taken to `BBDE83` (stop before `BBDE86` indirect CALL),
  - nonzero-path opaque call boundaries at `BBDE5D` and `BBDE6C` with explicit
    normal-return stops at `BBDE63` / `BBDE6F`,
  - zero-path post-call window `BBDE8C..BBDE96` (stop before `BBDE97` JZ).
- **Parser first-branch**: FS restore (`BD34E2..BD34EC`), register POP chain
  (`BD34ED..BD34F0`), and frame/RET8 suffix (`BD34F1..BD34F6`).
- **Binary anchors**: independent first-branch chain anchors added to
  `StartupBinaryEvidence` for the three windows above plus one contiguous
  `BD34E2..BD34F6` assertion.

The latest full checks-project build (run 4748) succeeded with zero errors and
nine nullable warnings. This is compile evidence only, not focused runtime
acceptance.

The current focused dispatcher run now rebuilds and executes from the matching
focused output path and reports `Failures: 0` for the call-target prefix,
nonzero branch (including JB), zero branch, and dispatcher binary anchors.
Earlier stale-binary reports remain historical only and should not be used as
evidence for newer source revisions.

The current dispatcher source extends through the nonzero JB at `BBDE81` and
the zero-path `BBDE97` fallthrough window, with focused runtime acceptance now
recorded by the fresh focused run above.

The normal second-call parser suffix checks are registered in the main
`Program.cs` suite list:

- `SecondVirtualCallReturn`
- `SecondCallFsRestore`
- `SecondCallRegisterPops`
- `SecondCallFrameReset`
- `SecondCallReturn`
- `SecondVirtualCallPreparation`

An earlier note that these checks were awaiting acceptance/staging is stale;
that registration status does not add runtime evidence beyond the focused
results described above.

Second-branch focused runtime now completes conclusive fresh focused runs with
`Failures: 0` for FS restore, register pops, and frame return. Second-call
focused runtime also now completes conclusive fresh runs with `Failures: 0`
across virtual-call return, FS restore, register pops, frame reset, and return.

Previously assigned GPT-6 Luna work covered the `BBDE3E` branch boundary:

- **nonzero JZ-not-taken path** from `BBDE40` (agent `93b4088b`);
- **zero JZ-taken path** from `BBDE83` (agent `26355611`).

ClientApi/WinHTTP details are in [ClientApiWinHttp.md](ClientApiWinHttp.md).

## Latest continuation navigation (November 4)

The [verified import and receiver mappings](Handoff-Archive-05.md#november-4-continuation-verified-import-and-receiver-mappings)
and subsequent sections supersede earlier dynamic-import assumptions,
PrivateDialog receiver identification, AES "block-size" interpretation,
and tracker `+0x20` uncertainty. Active-sample identity and raw/VA mapping
are recorded there; do not merge evidence from `.original` without comparison.

Application shutdown's service-cell dispatch now reaches the concrete console
file-close path. Current continuation is the UI shader-source `slBlob`
lifecycle: read gates/tails, capacity reuse, preservation copy, pooled/nonpool
allocation and release, and wrapper copy/destruction have captured code and
immutable PE anchors. See the latest appended sections for corrections and
active assignments. Singleton teardown and source-initialization copy are
complete; current active scopes are tagged-pool replenishment and adjacent
drain identity. Callback publication and composite container semantic identity remain
parked. UI lifecycle, arithmetic/import regressions, and immutable backing-slot
projection code/checks are committed. Tagged-pool replenishment now also has a composed projection
through its initial loop gate and at most one entered iteration's repeat
decision; it reuses the bounded stage projections and does not model a whole
loop. Its focused checks run with
`dotnet run --project src\Startup\Checks\Startup.Checks.csproj -- --shader-pool-replenishment`;
the epilogue bytes at raw `0x12CE1F5` are additionally pinned in
`StartupBinaryEvidence`. No runtime behavior, allocator/push effects, later
iterations, or termination are established. The active handoff remains static
and IDA-backed, not REA Evidence: the REA IDA provider is still
unavailable/unconfigured, and no configuration was changed.
On November 14, the reconfigured REA MCP reported Ghidra 12.2 available and
opened the SHA-matched PE, but its first function query timed out after 330
seconds. A retry with a 1,200-second runtime startup limit reported Java heap
space exhaustion. A separate REA CLI attempt with a process-local 6G requested
heap and 1,200-second startup limit also timed out; its effective heap maximum
was not reported. Neither attempt produced function Evidence. The CLI did not
reuse the MCP session; no persistent configuration or binary was changed.
The separate helper at raw `0x12CC2B0` now has a distinct projection and full
`0x31`-byte sample anchor; its owner/vtable identity remains unresolved, and
the prior bounded scans found no direct pointer/caller binding. Do not broaden
that search without new evidence. A temporary REA 6.9.0 native-provider probe
reached the active IDA MCP but failed result normalization (`asm.lines` shape
and missing `ok` field); its partial Evidence is not complete. Direct IDA
disassembly and byte reads corroborate the helper. The resident REA MCP still
reports the IDA provider as unconfigured; no persistent REA registration was
changed.
The traceback fallback's state-0 unwind map is decoded and has no restore action.
VM-frame insertion/removal is a bounded unresolved stop, not an ongoing scan.
Normal native CRT return selects `exit(status)`.
Exit registration and its logger cleanup predicate are resolved.
Generic wrapper field `+8` is a duplicated diagnostic label:
MSVCR120.dll!_strdup/free; the earlier constructor candidate is another destructor.
Logger unwind binding is now composed
from the recorded guard initialization and exact EH action. Assertion interception is a bounded
unresolved stop. Mode-16 fixed scatter and normal
buffer release are resolved.
Shutdown-request callers
and texture writer dispatch/serialization are bounded unresolved stops,
not ongoing broad scans.
Descriptor `+0x24/+0x28` are structure pointers, both nonnull on normal
startup, not boolean configuration fields.
Replay timing callback `0x65C1F0` is bound through the object's vtable `+8`.
App `+0xB78` is a one-iteration timing override, not a stop flag.
The worker's queue-work guard and normal null write-prefix override are resolved.
The normal application startup descriptor explicitly enables shutdown autosave;
constructor allocation/readiness and conditional shutdown-export trigger are resolved.
Local bind port and remote-peer
endpoint are distinguished; SavedLanguage qualifies for settings.con export,
but automatic persistence remains conditional on the documented shutdown path.
Endpoint matching and language selector default/setter/availability are resolved. Reader nonnull `+4`
attachment and localization row ordering are unresolved bounded stops,
not ongoing broad scans. Reset sample
identity is confirmed and the exact triples clear before holder destruction.
Publication owner identity/consumers remain unresolved; the constructor's reciprocal link
is distinct. Arming
`0xBDFD80` forwards no request bytes to its concrete diagnostic-only target;
the loader's success/reset callback order is resolved.
Case-0 destination replacement, borrowed metadata ownership,
outer discriminator framing, type-1 byte copying, metadata-binding hashes,
and localization missing-ID/language fallback are resolved. ManagedUDP packet byte snapshots and provider identity
`tfGlobalizationManager` are resolved. Inspected closing-state maintenance
has no independent timeout; sentinel producers, localization accessor,
field assignment, and service allocation are resolved in bounded scope.
IOCP stop observation,
keyed-close ownership, and extension format-operand mapping are now
resolved in the later sections. Completed traces distinguish GUI logout event 83
from application HTTP drain, readiness from manager admission, and returned
VM-stack cleanup from the earlier partial-parse callable-selection effect.
All remain static evidence, not observed runtime behavior.

## ClientApi timer active-target cross-check

Rounds 26-27 now distinguish the pinned active `FirefallClient.exe`
(SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`)
from `FirefallClient.exe.original`
(SHA-256 `e0e8448393ac1ce05be73e06f62dd70e3eff3404cc2e7aaf3f04c79dec0de235`).
Coordinator REA/Ghidra assembly confirms the active sample's reset timer,
request-link/submit tick sequence, worker branch merge and pre-callback tick
stores. Round 27's tick reads are indirect calls through the worker's
stack-local pointer loaded from the `timeGetTime` IAT; the open-request call is
a separate direct import call. The active PE import table resolves timer and
WinHTTP imports. CompanionTools assertions reviewed here load `.original`;
they check reset bytes and lifecycle stores, not worker call/branch bytes.
Tests were not run, and field semantics/runtime timing remain unresolved.

The two Round 27 agent reports were comparable local-static analyses; MAI Code
2 Flash provided at least equal evidence detail to GPT-6 Luna. Round 26 was not
a comparable pair because Luna could not access the binary outside its
workspace. Use MAI Code 2 Flash for future subagents when the assigned work is
comparable; retain Luna only where the comparison condition is not met or the
task needs a different capability.

## Live continuation: hotfix HTTP fetcher

Coordinator REA/Ghidra and IDA verified the Round 7 hotfix route against the
pinned active sample (SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`).
Correct `.text` mapping is raw + `0x400C00`: raw `0x388330` maps to VA
`0x788F30`, and raw `0x388BD0` maps to VA `0x7897D0`. The earlier proposed VA
`0x7887D0` was an address-arithmetic error.

At raw `0x388330`, IDA disassembly confirms the `http://` comparison and calls
to `0x388BD0` / `0x388800`; Ghidra pseudocode independently shows the
7-byte `strncmp`. The HTTP routine spans raw `0x388BD0` through the
`RET 0x10` at `0x389003` (Ghidra VA `0x7897D0` through `0x789C03`).
Ghidra listing/pseudocode plus IDA disassembly confirm the readiness check,
request creation, callback attachment, 100 ms-to-5000 ms wait-interval ramp
(then repeated at 5000 ms), status-200
and nonempty-body gates, optional 16-byte digest comparison, `wb` output in
0x2000-byte chunks, close, and `_wunlink` on short writes. The direct calls
include raw `0x3843F0` (request constructor), `0xBC39B0` (readiness helper),
`0xBC43C0` / `0xBC4550` (request submission/pump helpers), `0x12F14A0`
(digest helper), `0x12BA030` (UTF-8-to-wide `_wfopen` wrapper), and
`0x12B76A0` (`_wunlink` wrapper). The digest chain seeds the standard MD5 state and performs block
buffering/padding. The compression transform at VA `0x170D150` (raw
`0x130C550`) consumes 16 DWORDs, performs 64 rotate/mix steps across four
rounds, and feeds the result back into the four state DWORDs. Ghidra
pseudocode/view and assembly Evidence:
`ev_66213bd0cd111621b015043bb76fb33425243d7cb3c1ca2c727bfc7b00c6eb7d` /
`ev_3aa22086ef2674e1350ffd5d568cda642414fbb8e116ec264af15ff1049b90ce` /
`ev_f2d95103292ee5cfb8361dc8ff87d30c456ea3f743eed28b885af05aee73dcf6`.
No runtime digest was observed.

Evidence: route selector Ghidra parent/view
`ev_7631120d5a731d3b789f94787f5d3c604e4d8ec7c6e50a075d0bee5d8e864b4c` /
`ev_431bc16951057fcf5b8a0bfc365bce98da1d0b128eadb00e80920245f363f011`;
HTTP route pseudocode/assembly
`ev_0f9d689d9c6758e60ec348bb2e88c261be64cacff416a5bcd7b2037ba6edbe14` /
`ev_16a4b5d80662a39a0259c38344150602071d2306ed565a1b5594e8bbd2d57d8e` /
`ev_cb625070e07979bd9a9f72c38fb468f03794f589eb81d24dc6f70022edd4348d`.
Helper pseudocode IDs are recorded in `docs/StartupConfig.md` Round 7. These
are static observations; HTTP outcomes, callback behavior and runtime file
effects were not observed.

Separate startup-config cross-check: Ghidra's complete pseudocode for raw
`0x304BB0` / VA `0x7057B0` corroborates the `firefall://` HKCU registration,
`registered_build` check, URL protocol values, expandable shell command, and
URI error path. Evidence parent/view:
`ev_ff5714f3733e6404ff8b9f5ade9f5ebcc4c14754872a18826515c9293233af7a` /
`ev_afc3803fdee9949b305d95c75a7091e115aa4f5f31c15248c879812fac7eaaf6`.
No registry writes or URI launch were observed.

Hotfix config follow-up (Round 12) verified the default
`[Hotfix] Download-Path` as `http://dl.firefall.com/hotfix` in the setup
routine at VA `0x787500` (raw `0x386900`), and the separate
`[Hotfix] Base-Path` lookup in VA `0x812E00` (raw `0x412200`). The latter helper also
recognizes `Hotfix-<n>` sections and the keys `Id`, `Level`, `File-*`,
`Asset-*`, `Description`, and `Description-*`, plus `[Hotfix] Level`. The
downloader at VA `0x787990` (raw `0x386D90`) writes `.include "%u\%s"`
entries for successfully fetched levels. Further Ghidra analysis shows that
after loading the fetched master INI, `0x787990` reads
`[Hotfix] Download-Path` at VA `0x787FEE` (raw `0x3873EE`), uses an empty
string fallback when absent, and copies the resulting shared-text reference
into manager field `+0x34` at VA `0x788053` (raw `0x387453`). The later
per-file loop calls wrapper VA `0x788E30` (raw `0x388230`), which calls route
VA `0x788F30` (raw `0x388330`) and may retry with alternate arguments. The
route formats a `%u` level component, composes path candidates from manager
fields including `+0x30` and `+0x34` plus a nested path value, and chooses
slash style based on whether that nested string starts with `http://`. It then
dispatches to separate HTTP and local-copy paths. Evidence IDs and limitations
are recorded in `docs/StartupConfig.md`. Static evidence establishes that the
parsed `Download-Path` is stored before per-file requests, but not which
candidate root is selected for each request or the final URL/destination.

IDA raw-offset pseudocode resolves the wrapper's selector sequence: it passes
`0` on the primary attempt and first fallback, then `1` on the final fallback.
With selector `0`, the route composes candidates from outer manager `+0x30`
and `+0x34` with the level and separate arguments; `+0x34` is where the
downloader copied `[Hotfix] Download-Path`. Selector `1` instead uses the
nested object's `+0x24` path value as the second candidate's base. The
`http://` check on the nested path chooses the HTTP vs. local-copy dispatcher.
Ghidra `analyze_function` Evidence for the route is
`ev_e9d99130250f750e60bc10dbf6e4ef7dd8fe6bb6270b17aa4f267798c6c6aff0`.

The `[Hotfix] Base-Path` helper VA `0x812E00` (raw `0x412200`) runs on the
downloader's nested object at outer `+0x24` and assigns its constructed text
through nested member `+0x14`. No direct dataflow from that member to outer
`+0x30` or the nested `+0x24` route value is established. Which attempt
succeeds, the exact relationship between `Base-Path` and the final local
destination, and the resulting effective URL remain unresolved. `Base-Path`
and `Download-Path` remain distinct. No target execution or network behavior
was observed.

The per-file path is now traced one step further. The nested Base-Path object
stores 120-byte section records in its `+0x2C..+0x30` vector; the downloader
selects each record and calls the consumer at VA `0x812250` (raw `0x411650`).
That consumer walks the record-relative `+0x14` child list, checks the
child-relative `+0x3C` UTF-8 path with `_wstat64i32`, and emits 32-byte entries
for stat failures or directory results. Each output entry carries child
`+0x10` shared text, `+0x18` byte, `+0x20` flag, and an optional 16-byte payload
at `+0x28`. The downloader walks these entries in `0x20` strides and calls the
route wrapper at VA `0x788E30` with the entry text, byte, optional payload
pointer, and level predicate. Thus per-file child entries reach route argument
construction, but the 120-byte parent records are not passed directly to the
route. The Base-Path object's `+0x14` string and the record-relative `+0x14`
child-list member are different fields. Ghidra Evidence for the consumer,
append helper, and downloader is `ev_599ef59500c3181bd0a1e2b9e38141e6e7b609f830f74ba167db1a26fde75a50`,
`ev_55580408ecaecc94796ef3355a2da223f4939f1ef7c7ae7144ce9890f7179592`, and
`ev_d5c5fe4892754acba82d85d0165e10acba0f4203f38aa013ba9efeee2665e0e3`;
IDA raw-offset pseudocode corroborates the call and stride chain. This does
not establish that the Base-Path string supplies any route root or which
candidate succeeds.

The configured Base-Path is composed into nested member `+0x14`, then with
nested `+0x0C` into `+0x1C` (IDA raw `0x41229E–0x4123E4`). That value is passed
to the section-record initializer at raw `0x4109C0` from `0x412593` and stored
at record `+0x0C`. However, the earlier claim that the per-child helper at raw
`0x410F60` composes record `+0x0C` and a byte into child `+0x28/+0x2C` is
withdrawn. Ghidra pseudocode for the same VA `0x811B60` shows `%u` formatting
of the input byte at `+0x08` into input-structure `+0x28`, another shared-text
value copied to `+0x2C`, and `+0x30` cleared. It does not show the claimed
record-field composition.

Callbacks VA `0x8117F0` and `0x811A10` copy four dwords from their incoming
optional values at `+0x08` into local fields `+0x18..+0x24` and set a presence
flag at `+0x10`, then call `0x811B60`. Insertion helper `0x811D50` constructs
and inserts a copy. Assembly resolves the object-base adjustment: `0x818E00`
copies the record to a wrapper at `+0x08`; `0x818E80` passes that wrapper to
`0x81C7C0`, which stores the shared-text pointer at new-node `+0x08` and calls
`0x8199B0` with source `wrapper+0x08` and destination `node+0x10`.
`0x8199B0` preserves source dwords `[6..9]`, so the callback's four dwords
at record `+0x18..+0x24` land at linked child-node `+0x28..+0x34`. The
consumer at VA `0x812250` walks that node list and conditionally reads the
same four dwords (`piVar5[10..13]`) when its flag at `+0x20` is set. The
optional value's byte-for-byte path into the consumer is established; its
semantic meaning and any derivation from Base-Path remain unknown. Assembly
and field-offset evidence is recorded in `docs/StartupConfig.md`.

The route argument mapping is now clearer: wrapper VA `0x788E30` passes its
third explicit argument (the optional pointer from the downloader) as route
VA `0x788F30`'s fourth explicit argument; the route passes that value as the
HTTP handler VA `0x7897D0`'s third explicit argument. The route's sixth
explicit argument is the retry selector, set by the wrapper as `0`, `0`, then
`1`; it is not the optional payload. The HTTP handler compares an optional
16-byte value and reports `Bad md5sum: expected %s for %s`; this supports
MD5-related handling at the HTTP layer, not that the callback value is a
computed MD5 or derived from the Base-Path string. The handler's exact
response-derived value relationship remains unknown. Evidence for the
callbacks, builder, insertion/copy, consumer, wrapper, route, HTTP handler,
and formatter is recorded in `docs/StartupConfig.md`.

Route-choice follow-up: the hotfix initialization routine calls the
configuration lookup with `"Hotfix"`, `"Download-Path"`, and the default
`"http://dl.firefall.com/hotfix"`; it then passes the returned shared-text value
to the Download-Path setter. That setter stores a shared-text pointer at
receiver `+0x24` and logs `Hotfix Download-Path = %s`. The route at VA `0x788F30`
reads its receiver's `+0x24` string and compares the first seven bytes with
`"http://"`: a match selects HTTP handler `0x7897D0`; otherwise it selects
`0x789400`, whose observed body copies between file streams. This establishes
the configured default and the static branch condition, not that runtime
configuration is unchanged, which branch succeeds, a full effective URL, or
the final output path. The HTTP handler accepts status 200 with a nonempty
response, optionally compares a 16-byte digest, and writes the response body
to a file handle; this remains static evidence. Ghidra Evidence:
`ev_300e13096e2483c74c55671aa0556b48ebd595c14647dabb52f433da62d6cfec`
(configuration lookup), `ev_041ebfb9ce073841cd90bc1a44461ba7fe03c24095e65e12f1e9ccfc7c65c6b6`
(Download-Path setter), `ev_1fc73ed3fe1957d9a9b9bda75a806beb21ccf5acfb6f98a5307b211dc9f755a3`
(route), `ev_fd5b5ba3339a203f016b6ee926e09b85d1f8f8dc0ff5af498e18d6ba2aad1285`
(default literal reference), `ev_dcf44f69f1a6084ae855e5d714aa9ed6711549f4a211cc5a401329bbebf3dd3c`
(route scheme-literal reference), `ev_f74dac7d310dae1ed588a6d2bb91f9878f12438caa25bc3ed28294428eca4ead`
(HTTP handler), and `ev_04c750af8f969630a503af9f50694d3258b53d4d42753d63c4d9486ef3096248`
(file-stream path).

Startup callback follow-up: the hash-verified PE has no TLS directory
(`tls: null`, zero callbacks examined). The CRT entry nevertheless compares
`[0x1F1B478]` with zero, passes that address to a helper, then conditionally
calls through it at VA `0x176BA9F`. Ghidra lists the location as an
`undefined4` with no bytes; its exact-reference list contains the guard, the
address push, and the indirect call, with no direct write reference resolved.
Fresh Ghidra analysis identifies the guard helper at VA `0x176BFA0` as the
Visual Studio `__IsNonwritableInCurrentImage` library routine: it locates the
containing PE section and returns true only when the section's write bit is
clear. A read-only parse of the pinned sample (size 40,197,848; SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`) places
VA `0x1F1B478` at RVA `0x1B1B478`, the final four bytes of `.data` virtual
range `[0x19C5000, 0x1B1B47C)`. It is beyond `.data` raw backing
(`0x71800` bytes), and `.data` has characteristics `0xC0000040` (write bit
set). Therefore the helper predicate is false for this address under the
sample's section map, so the combined indirect-call condition is not
satisfied in the normal image mapping. No raw file value is present for the
slot; zero-initialized virtual storage is consistent with the header but does
not identify a source-level declaration or prove a runtime value. The old
“dynamic TLS callback” label remains unsupported; the indirect target/source
and any writer remain unknown. Evidence:
`ev_b9827d78efd2db7ef934a9e23689c91ffae12a7a7d623fee2b7dada7b86ce3cf`
(PE TLS/load-config), `ev_b8fedc790077c44314cb6b8fc79ce8d6200d788e7617cfd84b65c3e2d5611dca`
(guard), `ev_dd1b640e97a788f91e17457ad6b5a88c8a3ad2b0535851fedb5549a160c2ee93`
(indirect call), `ev_687b69ef34ca7649491924337447dcdda92c767727560edd1bcc5b03a20fdaea`
(data slot), and `ev_87b8967b5146536d35e7a51be76f6407ce8cd388787144b7477ba862658d5902`
(resolved references). New Ghidra evidence: entry function/pseudocode dossier
`ev_dff3aee7e1760515a7753812cb11059e306670dea99c712a016dea19c725435e` /
page `ev_71ee4d9e2b438c060d41f8a85685c3a629960c071a4f0402d27b754acb88ff98`,
helper dossier `ev_5b669c3fed16244bed941bc86f9c6a461e5e81bf53da6c90dcf68889d9bc4a4b` /
page `ev_8556339d1291c79acf4a222936253dd5bc7247bb79d3a775e41829a2114a1aab`.
This is static analysis; no runtime initialization or call was observed.

The two delegated reverse-engineering agents (GPT-6 Luna and MAI Code 2 Flash)
did not have REA/IDA access despite connection details in their prompts. Their
reports were limited to prior documentation and were not treated as new binary
evidence. The coordinator verified the startup helper and PE section mapping
through the connected Ghidra session and a hash-verified local header parse.

On the next comparison attempt, Luna and MAI were run sequentially, with MAI
explicitly instructed to use REA and not substitute documentation. Both again
reported that REA tools were unavailable; this rules out simultaneous requests
as the sole observed cause but does not identify why child sessions lack REA.
The coordinator continued the INI trace directly through the connected REA
session. See Round 4 in `docs/StartupConfig.md` for the path setter, parser,
the `dir`/`platform`/`preview-ini` option branches, and the still-unresolved
parser path. Caller assembly shows `firefall.ini` is passed to the routine in
EDX while `App+0xA6C` is passed in ECX; the string is consumed while the
`config` option list is prepared, but a direct read of that exact path is not
yet established.
The previous Luna-versus-MAI reports were similar but neither independently
verified the binary, so they do not justify switching the subagent preference
to MAI Code 2 Flash.

Startup queue insertion follow-up: Ghidra assembly at VA `0x70EC3F..0x70EC45`
shows the insertion helper passing `app+0xB84` as the queue receiver. Its
sub-helper at VA `0x715C60` uses the queue's block-pointer array, capacity,
cursor, and count at `+4`, `+8`, `+0xC`, and `+0x10`; it stores two 8-byte
`{modeId, payload}` entries per allocated 16-byte block and increments the
count. The wrapper at VA `0x724C80` forwards the requested mode and a zero
payload. However, the helper at VA `0x70EAB0` bypasses normal insertion when
`app+0x0C` is nonzero and the requested mode is 1. The value of that flag and
the behavior of that special path at startup are not established, so
`docs/Startup.md` now describes the initial Login request conditionally rather
than claiming unconditional entry into Login. Its static call path invokes the
timing accumulator at VA `0x724A00` and then the mode dispatcher at VA
`0x70E450`; the accumulator is not the queue-drain routine. Evidence:
`ev_1d02d28a2dc62055c2ad01d067290e086f80ed65403eeb818ae686fa671e4e76`
(enqueue helper assembly), `ev_b8dc56404f87e2384e1fb97e55ddad610cf6f6a4954a8023738b007f33ca79c9`
(enqueue helper pseudocode), `ev_c686b0e1b86d28238333adb15cf082aac3655369f8895b81cc4b97064351d678`
(ring insertion helper), `ev_6681f1703129de6796bbabccf3f3c4e450245ba95a437e8c0d680d188596fa02`
(mode/zero-payload wrapper), `ev_f098419f70f1b01d39049a98b2113436bf22798c22e0a6d6f7257f34ecde05c1`
(timing accumulator), and `ev_a032783c43cd089127eb4a1dde47786e1087cdc8b2d1b66e16879427087edbf5`
(startup initialization pseudocode). This is static analysis; it does not
establish the runtime flag value or special-path outcome.

Second mode-request path cross-check: raw `0x30D790` (VA `0x70E390`) first
calls helper `0x70E2E0` with its two incoming flags, then resolves a selected
object through `0x8957F0`. It calls `0x890D50` only when that object exists,
its `+0x820` field is non-null, and its signed `+0x0C` value exceeds 3;
otherwise it submits `{1,0}` to the same mode-request helper. The selected
object's identity and the meaning of the helper's two state flags remain
unresolved. Evidence: `ev_2155993d0130807619cc1f65002243343adeebfeaabd82f52df541d982885f42`
(request-path pseudocode) and
`ev_e77126cbc70207b5a79e2c190e7e1e287a13d86ee50b2c7cca5ba660ee4483df`
(state-update helper pseudocode). This is static control-flow evidence, not
proof that either branch executes at runtime.

Next pass: resume the broader coverage tracker from its remaining unchecked
and partial units. The optional callback payload's meaning and effective
hotfix URL/local destination remain unknown. The startup pointer's source and
target remain unknown, though the writable-section guard is statically false
for this sample. The tracker counts are documentation-inventory status, not
proof that the audit is complete.

## Archived research notes

Detailed historical investigation notes are split by original section order:

- [Handoff archive 01](Handoff-Archive-01.md) (60 KB)
- [Handoff archive 02](Handoff-Archive-02.md) (44 KB)
- [Handoff archive 03](Handoff-Archive-03.md) (60 KB)
- [Handoff archive 04](Handoff-Archive-04.md) (61 KB)
- [Handoff archive 05](Handoff-Archive-05.md) (61 KB)
- [Handoff archive 06](Handoff-Archive-06.md) (60 KB)
- [Handoff archive 07](Handoff-Archive-07.md) (62 KB)
- [Handoff archive 08](Handoff-Archive-08.md) (62 KB)
- [Handoff archive 09](Handoff-Archive-09.md) (62 KB)
- [Handoff archive 10](Handoff-Archive-10.md) (61 KB)
- [Handoff archive 11](Handoff-Archive-11.md) (38 KB)
- [Handoff archive 12](Handoff-Archive-12.md) (62 KB)
- [Handoff archive 13](Handoff-Archive-13.md) (46 KB)
- [Handoff archive 14](Handoff-Archive-14.md) (45 KB)
- [Handoff archive 15](Handoff-Archive-15.md) (55 KB)

## Earlier audit checkpoint: CrashHandler and UI manager

At that checkpoint, the REA export `files\firefall-evidence-bundle-audit-latest.json`
contained 309 records and no tracked unknowns. All 15 Evidence IDs cited in
`docs/CrashHandler.md` were found in that export. The
`SetUnhandledExceptionFilter` IAT cross-check now has matching 14-reference
results from Ghidra and IDA MCP: querying IDA at VA `0x1AC417C` returns the
same sites as Ghidra after applying the documented `.text` mapping. IDA labels
the edges `data`; they are static references, not proof of execution. A query
at the computed raw IAT file offset `0x16C2D7C` returned no references, so use
the VA query for this IDA xref check rather than interpreting that empty result
as absence. `docs/CrashHandler.md` distinguishes temporary DLL-load guards
from the two installer paths and retains the runtime-state limitations.

A read-only PE load-config inspection independently confirmed that the pinned
PE32 has no TLS directory (`tls: null`, zero callbacks examined) while the
load-config directory is present. This supports only the absent
`IMAGE_DIRECTORY_ENTRY_TLS`; it does not rule out callbacks implemented by
other mechanisms. Evidence is recorded in the ledger.

A PE32 header cross-check also verified `AddressOfEntryPoint=0x136B9B0` at raw
`0x198`, `ImageBase=0x00400000` at `0x1A4`, and `SectionAlignment=0x1000` at
`0x1A8`; Ghidra maps VA `0x176B9B0` to raw `0x136ADB0`. This corrected the
OptionalHeader offset cited for ImageBase in `docs/StartupCapacityFinalCallee.md`.
IDA also disassembled the entry thunk as `CALL 0x136B4A4` then `JMP 0x136ADBA`;
this confirms only the static instruction sequence.

A bounded repository/check audit of `StartupUiManager.md` and
`StartupShaderPools.md` found broad projection-level checks for shader reset,
but no clear dedicated checks for UI-manager initialization, angle correction,
or concrete append/growth/recursive-range behavior. This was a source/check
coverage review only, not binary evidence. At that checkpoint, the tracker
reported 999 unchecked and 271 partial units. The current counts are at the
top of this handoff. Continue the evidence audit before resuming the earlier
reverse-engineering backlog.

A separate static UI-manager anchor was found through Ghidra: the
`.?AVuiManager@@` TypeDescriptor at VA `0x1E2CC90` has class-hierarchy
metadata whose two-entry base array names `uiManager` and `uiInterface`, a
layout consistent with `uiManager` deriving from `uiInterface`. The same
metadata includes `slSingleton<uiManager>` RTTI. This is a static RTTI
interpretation only; no constructor, initialization path, vftable behavior,
or UI append/growth/recursive-range behavior was traced. Details and Evidence
IDs are in the session ledger. A focused IDA raw-byte cross-check, using
Ghidra's per-address source mappings, matched the RTTI pointer fields at raw
offsets `0x18CD31C`/`0x18CD38C` and the singleton RTTI fields at
`0x189762C`/`0x1897838`; no code-level references were established. The
UI-manager implementation remains an unresolved audit item.

## Latest focused metadata-tail cross-check

The metadata text tail was cross-checked against the same pinned image.
Ghidra evidence `ev_760bcd050f7305e243a0eb7fe1e4a4b7b8ba8d5893ad7332e7c695f3e9e0b1e0`,
`ev_ce90f3ea7fd8774d4c2a223856bcaee01839cf982e10d03c9f3d36227cc892e4`,
`ev_2590333f4cb79b5756003a538bd9e1aac4fa371badf401eb784614c22ddc79c3`,
and `ev_3747946e8e0c5cdc0db52b2de2e58a51f0c88b7e4b2539d8889a99a3afefbe9c`
cover Ghidra VAs `0x1674130`, `0x1684320`, `0x1659870`, and `0x1659A90`.
IDA independently confirms raw offsets `0x1273530`, `0x1283720`,
`0x1258C70`, and `0x1258E90`. The converter attempts folder aliasing, falls
back to the original input on no match, applies locale `towlower`, shortens
only strings over 64 UTF-16 code units to first31 + `...` + last30, then
encodes strict UTF-8. Valid surrogate pairs combine; malformed pairs take the
native exception path, with a mismatched pair first diagnosing its following
code unit. The scalar encoder rejects surrogate values and values above
`0x10FFFF`; embedded NUL is encoded, with no BOM or trailing terminator.
These checks corroborate the representation algorithm only: locale-dependent
mapping, opaque source-field meaning, exception effects, and runtime behavior
remain unresolved.

## Latest focused module-path provider cross-check

The adjacent module-path provider was cross-checked against the pinned image.
Ghidra evidence `ev_fded775dbc5d841201e36b8f41d3e6093ab5d2d9b1aef30c3a1b51f05a04b0a2`
and `ev_ce052d35e0915bd3e1407215a778add3559460b376e1604434e1563d01d9d578`
cover VAs `0x166D7D0` and `0x166E5E0`; full pseudocode views are
`ev_d19030cbbaf70cc590ff97db0b2b4e5b45c9889a154763f18f3a00b5e19ce82d`
and `ev_e1a628d27be7437d6a380882b2930a475cfeed8f8f94ad43187fe90437fece29`.
IDA independently confirms raw offsets `0x126CBD0` and `0x126D9E0`.
The 16 bytes at raw `0x126CEE0` are four little-endian DWORDs containing
PE VAs `0x166DA53`, `0x166D9EF`, `0x166DA01`, and `0x166DA27`; these map to
the four IDA-flat switch targets listed in `docs\MatrixCollectionAndSync.md`.
`GetModuleFileNameW(NULL, ...)` begins with 260 UTF-16 units and retries
whenever the subsequent `GetLastError()` is 122, regardless of the return
count; the next capacity is `260 + 4 * previous`. The terminal non-122 path
requires a nonzero return and a successful `_wsplitpath_s` call. Its output
buffers have capacities 3 for drive and 256 each for directory, filename, and
extension. Selectors 0–3 yield full path, filename, filename plus extension,
and drive plus directory; unsupported selectors are rejected only after the
query and split gates. The C# projection consumes captured API/split results
only and does not query host state.

The existing checks cover retry capacities, return/error ordering, selector
outputs, split failures and unresolved captures. Static analysis does not
establish actual module-path results, API behavior on a running client, or
downstream folder enumeration.
The previously started full Startup.Checks run against the pinned executable
completed with exit code 0: 6,532 checks passed and none failed. The build
emitted nullable warning CS8629 at
`NetworkDispatcherFencedPublicationProjection.cs:385`; no test failure was
reported.

## Latest focused AssetDB list-writer cross-check

The active IDA MCP instance was `FirefallClient.exe`; the corresponding REA
session remained bound to the pinned SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
Fresh IDA decompilation at raw `0x1318080` shows the add routine calling the
normalizer at `0x1317AD0`, then inserting through `this[4]` and incrementing
`this[5]` (the manager offsets `+16` and `+20`). Wrapper `0x38D2B0` passes
`dword_1DFFF5C` as the manager and calls the add routine. Loader `0x38B310`
has four direct wrapper call sites at `0x38B4DD`, `0x38B7A4`, `0x38B9C0`,
and `0x38BA3A`; it also clears the `+8` and `+16` lists under the `+24` lock.
These raw function offsets independently match the existing Ghidra evidence
for the `AssetPath`-to-AssetDB-list route:
`ev_30125cf0ce9a76f42195c66ffab181ede4433d1418587f473bfe2f6a03fa0c02`,
`ev_32c89bd8c0f70deaa46e3b7fd2126177464848cdbe98c5db0c38680dbd86d535`,
and `ev_6c80380a8a43895ce0a87b4681aba2ccfd16ee8d38c70423203b347b100085cd`.

The global operand `0x1DFFF5C` is a PE VA, not an IDA-flat function address;
continue to use `docs\BinaryLayout.md` for absolute data-reference mapping.
Runtime path values, additional writers, the `FilePaths`-to-ordinary-list
relationship, the on-disk format, and the full name-to-file open path remain
unresolved. A delegated agent lacked IDA/REA access and contributed no new
binary evidence; the cross-check above was performed in the coordinator's
active IDA session.

## Latest synchronization registered-key bucket cross-check

The pinned `FirefallClient.exe` SHA-256 remained
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`;
IDA MCP was attached to its flat-file database. Raw `0x1248050` hashes four
little-endian DWORD-key bytes using the plain FNV-1a seed and multiplier, then
selects the bucket from mask `+0x14` and active count `+0x18`, subtracting
`1 + (mask >> 1)` with wrapping when count is not greater than the masked
hash. The complete 100-byte body has no engine final-mixing stage.
Raw `0x124C9B0` performs the bucket/node lookup, and `0x124C010` calls a
found node's `+0x0C` callback through slot zero and normalizes its byte
result. The parent copies the low word into the DWORD lookup key. These
observations match the existing offline hash and bucket projection.

The focused checks were inspected but not run in this pass. Table validity,
callback ownership and effects, actual delivery and runtime behavior remain
unknown. See the session evidence ledger for exact instruction offsets and
limitations.

## Latest inclusive random wrapper cross-check

A delegated read-only Capstone pass verified the pinned file's size and
SHA-256 before and after decoding raw `0x127FD70..0x127FDED`. The virtual
slot-zero sample is drawn before the unsigned bounds comparison. Reversed
bounds build an exception object with code `0x1C271921`; accepted bounds
compute `lower + sample % uint32(upper - lower + 1)` with no rejection
sampling. A singleton consumes a sample and the full unsigned range reaches
division with a zero divisor. The offline model reports that case rather
than emulating the native fault. The model and focused checks were inspected;
the checks were not run during this pass. Runtime exception/fault handling and
the MT generator itself are outside this bounded audit. The agent did not
have IDA or REA access and used local bytes instead.

## Latest MT19937 seed/twist and byte-comparator checks

Two delegated read-only Capstone audits checked the pinned sample's SHA-256
before and after. Scalar seeding at raw `0x127FFD0` and twisting at
`0x127FF20` match the saved MT19937 recurrence and completed state. Native
seed updates the index during its loop, and native twist resets the index
before the final state-word write; the C# model updates it after each whole
operation. The completed single-threaded results match, not necessarily
intermediate observations under concurrent access. Output tempering, array
seeding and concurrency remain outside this pass.

The comparator at raw `0x127C8F0` skips equal four-byte groups, orders by the
first unequal unsigned byte and returns false at equal common-prefix
exhaustion without a length tiebreak. This matches the bounded managed
comparator; native pointer validity and an equal-length invariant remain
unestablished. Adjacent heap algorithms were not audited in this pass.
The agents inspected existing checks but did not run them. Detailed raw
instruction evidence and limitations are in the session ledger.

On the 2026-12-07 resumption, REA started a fresh 7.0.0 session with no
retained evidence or active target. Its Ghidra provider reported the
installed version unsupported (requires 12.x at least 12.2); its IDA
provider reported no `REA_IDA_MCP_CONFIG`. Standalone IDA MCP remained
reachable and attached to `FirefallClient.exe`, so this did not prevent
read-only direct IDA work. Do not treat this session's empty REA ledger as
the earlier investigation's evidence; preserve the saved REA bundles.

## Latest MT19937 output and byte-heap checks

A delegated Capstone read of the pinned image corroborated output raw
`0x127FEA0`: the index is checked for equality with 624, the selected word
is loaded and the index incremented, then the documented tempering runs.
At vtable VA `0x1C7EBAC`, byte offset `+4` maps to raw `0x127FE40`, which
restores a base table pointer and conditionally calls a cleanup backend.
An initial agent report confused byte offset `+4` with indexed slot 4
(`+0x10`); a follow-up corrected that interpretation. The matrix notes now
name the byte offsets explicitly and describe the wrapper as destructor-like.
The cleanup backend and invalid index/runtime behavior remain unresolved.

Coordinator IDA disassembly of heap adjust `0x127FA80` and push `0x127FBD0`,
reviewed by an agent that lacked live binary access, confirms right-child
selection on comparator equivalence, the lone-left-child path and bounded
upward moves for valid nonnegative indices. It agrees with the managed model;
native invalid-index behavior and copy-helper internals remain out of scope.
Existing focused checks were inspected but not run in this pass.

Coordinator IDA analysis of array seeder `0x1280010` supports the documented
two mixing passes and state-index wrapping. A delegated review of the
supplied instructions agrees with the managed model for nonempty keys; native
count zero still enters the first loop and reads `key[0]`, while the managed
API explicitly rejects an empty span. Pointer validity and runtime outcome
are unknown. The agent did not independently access the binary; the focused
checks were inspected, not run.

## Latest byte-buffer introsort and pivot checks

Two delegated Capstone passes independently checked the pinned image.
The sorter wrapper at raw `0x127E4F0` derives its initial budget from the
12-byte-record count. At `0x127E8A0`, the <=32 insertion/no-op branch is
selected before the budget test; larger ranges use heap fallback for a
nonpositive budget or partition and budget decay for a positive one. The
smaller outside range is recursed, with ties recursing right. Heap callee
internals and the forwarded opaque argument remain outside this check.

Pivot helper `0x127F3D0` uses median-of-three through 41 records and a
count/8-step ninther starting at 42; order-three `0x127F8F0` follows the
documented three-comparison/copy pattern. These facts match the managed
model for valid ordered ranges. The indirect copy slot's identity, full
partition/insertion behavior, runtime values and invalid pointers remain
unresolved. Focused checks were inspected, not run. See the session ledger
for addresses and evidence boundaries.

Insertion helper raw `0x127F6F0` was independently checked against the pinned
image using Capstone. It saves each record, either shifts the entire prefix
when the saved value compares less than the first record, or shifts backward
only while it compares less than the predecessor. With the previously
documented prefix comparator, this statically predicts `[02, empty, 01]`
becomes `[01, 02, empty]`, matching the managed model. The focused check was
inspected, not run; malformed ranges and copy backend effects remain unknown.

The heap fallback callees `0x127F550` and `0x127F610` were reviewed against
coordinator-supplied IDA disassembly, not independently re-read by the agent.
For valid 12-byte-record ranges, make-heap visits parents from `count/2-1`
down to zero; sort-heap repeatedly moves the root to the last slot and
adjusts the shortened prefix, leaving one record. The managed loop boundaries
agree. Invalid ranges, cleanup backend effects and general ordering for
unequal-length prefix-equivalent buffers remain unresolved.

Partition helper `0x127EB60` was reviewed against both pages of a
coordinator-supplied IDA listing. Its equivalent-entry expansion, scan
branches, terminal rotations and two returned pointer boundaries agree with
the managed content-level model. This was not an independent binary reread
or runtime test, and it does not establish copy-helper ownership semantics or
general ordering for unequal-length common-prefix inputs.

An independent pinned-image Capstone pass checked byte-buffer construction
`0x3C60C0`, allocation helper `0x3C6180`, and assignment `0x3C7AF0`. It
resolved their copy slot VA `0x1AC489C` to `MSVCR120.dll!memmove` in the PE
import table. Empty assignment retains destination capacity; larger values
reuse capacity or free and allocate as needed. Distinct overlapping headers
are not established safe, and the managed sort/heap models project content,
not native allocation or lifetime behavior. No tests were run.

A separate pinned-image Capstone pass confirmed the successful generated
provider prefix at raw `0x1285060`/`0x1286F00`: one 60..100 count draw
precedes 264 low-byte table draws, matching the managed prefix's 265 calls.
Header and initial field writes agree. Native allocation, null-pointer and
interrupted-execution behavior are not modeled; later generation was not
re-audited and prefix checks were inspected, not run.

A pinned-image Capstone pass also checked mode-zero opening builder
`0x1285290`: numeric selector and descriptor sequence, header-byte-derived
choices and offsets agree with the managed boundary plan. Closing builder,
emitted bytes, input runtime values and mode-one behavior were outside this
pass; focused checks were inspected, not run.

Further pinned-image Capstone passes checked the mode-zero closing builder
`0x1285970` and numeric classifier `0x128A840`. The closing descriptors
match the managed plan; POP/28 labels rely on earlier operation mapping,
not literal 28 stores at the call sites. Classifier bands, fields and
diagnostic code match the bounded projection. Diagnostic callee effects,
native execution and emitted bytes remain unknown; checks were inspected,
not run.

Startup window analysis remains partial. The callback block is initialized at
`this+0xB8`, then copied from an incoming argument; six fields are checked on
the nonzero `this+0xC0` path. An app-local descriptor reaches a virtual slot-0
call and contains callback VA `0x703AF0` at `+0x50`; reaching the engine copy
depends on the service-cell alias, whose runtime state was not observed. The registered window
procedure is PE VA `0x01253940`, raw `0xE52D40`, not raw `0x1253940`.
Coordinator IDA jump-table bytes show `WM_DESTROY` returns zero and
`WM_CLOSE` calls `[EDI+0x50]` before returning one on normal continuation.
The helper sets window user data to the block pointer, so when that value is
retrieved, the call aliases guarded `this+0x108`. Store success, the indirect
target selection, and runtime delivery remain unknown. See `StartupConfig.md` for the
bounded evidence.

Pinned-image Capstone passes checked immediate operand factory `0x1284EF0`
and candidate advance helper `0x1286780`. Their sparse writes and
modulo-five call count agree with the managed projections on valid inputs.
The helper's indirect target and runtime flag are not established by this
pass; invalid storage and candidate pointers remain unknown. Checks were
inspected, not run.

Pinned-image Capstone passes checked the conditional-branch gates and
emitters and the seven numeric generated-operation pairs. Gate quirks,
emitter bytes, pair values and modulo-seven selection agree with the managed
models. That branch pass did not establish runtime candidate-array order
(subsequently resolved below);
operation names and indirect RNG behavior rely on other evidence. Checks
were inspected, not run.

A pinned-image pass established writer inline storage `+0x1C..+0x2B`:
initialization returns with cursor `+0x1E`, and subsequent descriptor
writes can consume more capacity. A second pass found distinct branch
variant registrations and selection from an already-ordered span; native
combined short/near order was then unproven; a later collector trace resolved
it, as noted below.

An additional direct binary search did not recover the variant enumerator;
a later trace resolved branch order below. Table-source arithmetic was
reviewed against coordinator-supplied IDA: scale/index/window and wrapped
base addition match the model, while runtime pointer validity remains unknown.

Pinned-image passes checked byte-loop wrapper construction/concatenation and
the mode-zero rotation decision. The wrapper's 24 selector draws per call
require valid nonempty candidates and the fresh nonzero discard flag; body
generation consumes additional draws. Rotation's preparatory parity choice
is separate from its header-derived operand. Indirect targets and native
candidate order remain unresolved; checks were inspected, not run.

A pinned-image pass confirmed the loop append helper copies 12-byte-record
spans via imported `memcpy`; empty lists are skipped, but zero-length
individual spans still reach `memcpy`. Arena growth requests executable
read/write pages, without proving allocation success or runtime page state.
The earlier contradictory prefix wording is corrected. A scratch-template
pass verified dispatch and decoded managed bytes, but did not independently
prove native lowering or candidate order.

An OR lowering pass found native emitters for opcodes `09` and `0B` and
ModRM arithmetic consistent with `D2`; its initial EDX gate assessment was
incorrect and was corrected as described below.

The candidate-list collector was located at raw `0x128D720`: it indexes an
operation table, calls each registered predicate and appends accepted
emitter results before selection. Follow-up traces checked branch and OR
entries against that table. On an empty list the helper preserves
diagnostic `0x3E000271` into the throw path; an initial contrary reading
mistook the jump target and was corrected against original bytes. No native
execution is implied.

The collector trace establishes that passing JNZ and JZ variants are
appended short before near. Rechecking OR gates against original bytes
confirmed that the default mode-zero EDX/EDX record accepts `09 D2` then
`0B D2`. This supersedes the earlier uncertainty and erroneous rejection
claim; actual runtime selection remains unobserved.

The mode-zero EAX/BL store descriptor was traced through all eight MOV
collector entries: only gate `0x1290CF0` passes and its emitter produces
`88 18`, matching the managed singleton. This depends on the specified
header and initialized registrations; runtime behavior remains unobserved.

For the default mode-zero loop descriptors, a review of coordinator-supplied
IDA disassembly found INC EAX candidates `40`, `FF C0`, and DEC EDX
candidates `4A`, `FF CA`, each in that order. This depends on the
documented header, initialized absent-operand fields and registration
order; the agent did not independently read the executable and no runtime
selection was observed.

An independent pinned-image check traced the first opening operations:
PUSH EBP admits `55`, and MOV EBP,ESP admits `89 E5` then `8B EC`.
The agent corrected its initial gate-rejection claim after rechecking the
alternate kind-4 code range; the result assumes the initialized mode-zero
provider and registry, not observed runtime selection.

The same pinned-image pass traced all mode-zero closing operations: six
explicit POP records each admit one candidate, followed by singleton LEAVE
and immediate RET candidates, yielding `5F 5E 5B 5A 59 58 C9 C2 08 00`.
The alternate mode and runtime state remain unobserved.

The remaining mode-zero opening PUSH and stack-load MOV candidates were
also traced through their collector gates and emitters; together with the
earlier prologue check they match the complete catalog opening sequence.
This covers only the specified initialized descriptors, not general
addressing or runtime output.

An independent arithmetic pass checked the mode-zero BL/EBX immediate
and CL/DL or ECX/EDX register forms against the collector. Candidate
bytes and order match the managed templates. Two initial gate-rejection
claims were corrected after inspecting alternate kind-4 paths; runtime
selection and unrelated addressing forms remain unobserved.

The same arithmetic pass traced EDI table operands with scales 1, 2, 4
and 8. The address and candidate bytes match the managed forms for mode
zero. An initial missing-index claim was corrected: the scaled path writes
the ESI descriptor before constructing the memory operand.

For mode-zero BL rotations with a direct immediate count, a separate
pinned-image gate pass confirms the `C0` candidate and the trailing `D0`
candidate only for count one. A follow-up confirms the CL-count path's
singleton `D2` candidate; preparatory MOV selection and runtime results
remain unobserved.

A pinned-image scratch-unary pass confirms the mode-zero BL `FE` and
EBX compact-then-`FF` INC/DEC candidates and ordering. The result is
conditional on the initialized descriptors, not observed runtime selection.

Independent static passes also checked mode-one scratch unary and RBX
immediate/register arithmetic candidates, including REX.W and native
ordering. These apply only when the mode-one builder path is supplied;
a native constructor selecting that mode is not established.

The explicit mode-one arithmetic table path was also traced for RDI and
RSI scales 1, 2, 4 and 8. Its candidate bytes match the managed forms for
the specified initialized descriptors; runtime selection remains unknown.

For mode-zero rotate-count preparation, a pinned-image pass confirms
the two ordered immediate MOV candidates for CL and ECX. It does not
establish which candidate is selected at runtime.

A second MOV pass confirms mode-zero table-preparation candidates for
ESI and EDI, with ESI prepared only for scaled addressing. The EDI
descriptor's high DWORD is sign-extended but its width-32 emission uses
only the low DWORD.

Mode-one preparation checks distinguish RCX and RSI's width-32 immediate
descriptors from RDI's sign-extended width-64 descriptor. The former have
one `REX.W C7` candidate; RDI has compact then `C7` candidates.

For the explicit mode-one rotate-count path, a separate pass confirms
the CL imm8 compact-then-ModRM alternatives and the singleton RCX imm32
preparation. Actual mode selection and candidate selection remain unknown.

For explicitly supplied mode one, BL immediate and CL-count rotation
gates and bytes also match the managed forms. The modeled dispatcher
zero-extends the count byte; arbitrary direct callers are not bounded.

For an explicitly supplied mode-one wrapper and default header, a
pinned-image gate pass confirms the singleton `88 18` store to `[RAX]`
from BL, with no prefix. Runtime mode and selection remain unobserved.

The same pass confirms singleton `48 FF C0` and `48 FF CA` candidates
for the mode-one wrapper's RAX increment and RDX decrement; compact unary
gates reject mode one.

A separate mode-one wrapper pass traces OR RDX,RDX through all nine
collector entries: slots 1 and 3 admit `48 09 D2`, then `48 0B D2`.
This is conditional on the supplied mode and header, not runtime evidence.

Mode-one wrapper tracing confirms 21 selector samples under nonempty
candidate sets, with construction and append orders distinguished; body
generation consumes additional draws. A separate gate pass confirms the
six mode-one opening PUSH candidates.

The mode-one closing pass confirms six singleton POPs followed by the
no-operand `C3` RET; the immediate-RET gate rejects that record.

Mode-one stack-load and branch passes confirm the two `E4`-SIB opening
loads and the saved JZ/JNZ displacement rules, including the native
128/129 exclusions. These remain static, conditional findings.

Constructor write sets were reviewed against coordinator-supplied IDA
listings. The classifier's invalid path calls a stub statically imported as
`MSVCR120.dll!_CxxThrowException`, supporting the model's omission of
post-call writes on normal exception dispatch; runtime binding and catches
remain unknown. A separate pinned-image pass checked immediate-width
dispatch `0x1299D00` and its original PE switch table; counts 1/2/4/8 and
little-endian output match the model. The exact inline capacity also depends
on separately established initialization. These checks were inspected,
not run.
