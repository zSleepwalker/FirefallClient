# Reverse-engineering handoff

## Current continuation

The audit remains incomplete. The previous session's `files\audit-section-coverage.md`, JSON companion, `files\update-audit-coverage.py`, `files\evidence-audit-ledger.md`, and `files\audit-corpus-inventory.md` are not present in the current Linux session or repository. Recover them from the Windows session if possible; otherwise reconstruct coverage before choosing the next audit unit. The tracker is a routing inventory, not claim verification. Reconcile partial units before unchecked ones; do not copy tracker snapshots here.

Preserve the evidence exports referenced by the ledger, especially `files\firefall-evidence-bundle-audit-latest.json` and `files\firefall-evidence-bundle.json`; use the ledger for their scope and citation relationships. Neither the exports nor tracker status independently verifies every claim.

The user paused that audit on 2026-12-25 and requested continued analysis of
the supplied files. Continue analysis separately, preserving each sample's
identity; do not infer that the audit has resumed. The latest bounded
`r5dumper.exe` read-loop and tokenizer findings are in
`CompanionBinaryConnections.md`; `HWStats.md` and
`HWStatsRamAndProcessors.md` cover report framing and processor-count format.
The byte tokenizer and processor-count text have bounded C# projections.
`Launcher.md` records static install-directory selection and launch-button
flow for the supplied managed launcher; its REA session export is
`files/launcher-metadata.json`. Settings-directory helper evidence from the
supplied `DeploymentCommon.dll` is `files/deployment-buildinformation.json`;
process-check helper evidence is `files/deployment-utils.json`.
Launcher window resource evidence is `files/launcher-baml-evidence.json`.
`HWStatsDll.md` covers the separate DLL's exports and analyzed hardware-report
sections; preserve its explicitly unverified branches when continuing.
`ClientOriginalInventoryTokenizer.md` records bounded tokenizer evidence for
the supplied client without treating it as the pinned audit image. Continue
its inventory reader and `accept_types` catalog provenance there; the
schema-root callback is conditional on its vptr, while runtime delivery and
full malformed-input behavior remain unverified.
`Launcher369.md` covers the separate supplied launcher DLL's record exports,
shared-data lifecycle and server getters; consumer binding, effective mapping
name and live data remain unverified.
`RedHanded64.md` covers the distinct 64-bit companion's crash-dumper handoff
and selected metadata producers; remaining field provenance and runtime
behavior remain open.
`DbgHelpRed5.md` compares the two supplied export tables and corrects the
earlier `SymLoadModuleExW` claim; neither DLL was compared to pristine bytes.
The corresponding REA exports in this session are `files/r5-read-line.json`,
`files/r5-extract-line.json`, `files/r5-user-info.json`, and
`files/r5-tokenizer.json`, plus `files/hwstats-line-format.json`,
`files/hwstats-section-format.json`, `files/hwstats-section-close.json`,
and `files/hwstats-variadic-writer.json`.

## Target identity and constraints

Paused audit sample: `D:\SteamLibrary\steamapps\common\Firefall\system\bin\FirefallClient.exe`, 40,197,848 bytes, SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`. Use `BinaryLayout.md` for PE/raw address translation: IDA addresses are flat file offsets; `.text` raw-to-VA adds `0x400C00` (for example raw `0x388330` -> VA `0x788F30`). Do not substitute `.original`. Keep work read-only: do not execute the sample or modify the executable or IDB. Static observations do not establish runtime execution or outcomes.

Linux environment (2026-12-25): the supplied
`/run/media/deck/PNY 1TB SATA SSD/steamapps/common/Firefall/system/bin/FirefallClient.exe`
is 40,197,848 bytes, but SHA-256
`e0e8448393ac1ce05be73e06f62dd70e3eff3404cc2e7aaf3f04c79dec0de235`.
It matches the previously recorded `.original` identity, not the pinned
analysis image, despite its filename. The pinned image was not found among
client-named files in the supplied directory and its immediate subdirectories.
Recover the pinned image before continuing the pinned-client audit; do not
assume previous addresses or findings apply to this file without a bounded,
independently verified comparison. The Windows evidence exports above were not
available in the current session.

Ghidra 12.2 and Temurin JDK 25 are installed under
`/home/deck/.local/opt/rea-tools/` and configured in
`/home/deck/.config/rea/rea.json`. The .NET 8 SDK is installed at
`/home/deck/.local/opt/dotnet/dotnet`. REA 7.2.0 CLI's Ghidra provider passed a
read-only function analysis at VA `0x401D50` on the hash-matched `r5dumper.exe`
(`63f5e802548809c1327a4569cd66953bc3edbfefb6177d753a403022c3194729`),
parent Evidence ID `ev_1dd4f6c4335887c5c9761e486a862500cc3c5f8dda602fa125fb64c0807c027e`.
The export is `files/r5dumper-ghidra-smoke.json` in this Linux session, not a
repository file. The already-running MCP server did not pick up the new
provider configuration, even after refreshing candidates; restart/reconnect
it before Ghidra MCP analysis. CLI analysis remains available. Prior Ghidra
analysis of the large pinned client needed a 20-GB heap and a long startup
timeout; runtime settings do not survive REA restarts, and ephemeral imports
do not preserve metadata. This Linux session's `files/` is
`/home/deck/.copilot/session-state/fb389146-ef11-42b3-a6ad-266be11b0d78/files/`.
The supplied client's completed owned Program is in its
`ghidra-client-checkpoints` subdirectory; a subsequent CLI query restored it
without rerunning auto-analysis. Set `REA_GHIDRA_CHECKPOINT_DIR` to that
directory, `REA_GHIDRA_STARTUP_TIMEOUT_MS=3600000` and
`GHIDRA_HEADLESS_MAXMEM=20G`, and use the same target and provider profile.
Do not run concurrent processes against the same checkpoint. Do not treat
static analysis as runtime observation.

## Where to continue and unresolved gaps

Use the topic documents for technical evidence and the tracker to choose the next bounded unit:

- Startup/configuration: `Startup.md`, `StartupConfig.md`, `StartupCapacityFinalCallee.md`, `StartupUiManager.md`, and `StartupShaderPools.md`. `StartupConfig.md` traces a conditional startup callback candidate from the descriptor to a PE VA; live instance identity, intervening writes and invocation remain unknown. Window callback store success, indirect target, and runtime delivery are also unknown. `AssetDB.md` records include-cycle checks and their limits. The hotfix threshold can change before its snapshot; its live value, effective URL, destination, and runtime digest remain unresolved.
- Asset paths: `AssetDB.md` and `StartupConfig.md` retain unresolved ordinary-list configuration paths and downstream lookup behavior. `AssetDBReaderCandidate.md` documents the candidate at raw `0x1188860`, its two direct call sites, and the `.scZone` helper's generated `%08d\%08d.scZone` path: for a successfully constructed path and nonnegative input through `99,999,999`, the pattern satisfies the `0x13210B0` selector. Round 14 traces the input helper to parsed-object fields at `+0x3C` or constant `322763`; the selected branch/value, actual path, archive identity, and header format remain unknown. The globals holding those object pointers occupy the `.data` virtual-only tail; IDA shows only reads in the helper, not direct writers.
- Network and protocol: `ClientApiWinHttp.md` retains unresolved request/worker mapping, response-kind-2 producer coverage, timer consumers and runtime outcomes. See `MatrixConnectionHandshake.md`, `MatrixConnectionTransport.md`, `MatrixServerMessages.md`, and `LoginNetwork.md` for protocol evidence and limitations. **Correction:** keyed and zero-key secondary factories with the same selector produce different classes; earlier parser/receiver mismatch claims and matching archive notes do not establish a reachable mismatch. `MatrixSecondaryGameProtocol.md` lists the distinct `0x74–0x7A` routes. Audit other secondary-protocol evidence for this distinction before relying on its callback comparisons.
- Secondary callback continuation: `MatrixSecondaryCore.md` records conditional receiver effects for zero-key selectors `0x20–0x7A`, excluding the separately blocked `0x31` investigation. `MatrixSecondaryGameProtocol.md` records keyed Character selectors through `0xC2` (the separately documented `0x95` is in `MatrixSecondaryActions.md`); continue with remaining keyed routes and documented gaps, including bag tokenizer edge cases and fabrication variant semantics. Match constructor vtables to file-backed RTTI explicitly: adjacent type descriptors and controller table indices can otherwise be confused. `MatrixChat.md` identifies ranges of its `.original` structured-chat trace that match the pinned executable; referenced helpers and data outside those ranges still need target-specific verification. Runtime callback binding, recipient behavior and live transport delivery remain unestablished.
- Replay: `MatrixServerDispatch.md` records the indirect ReplayReader parser invocation and queue-to-consumer pointer path, including route-2 selector `0x53`'s initial count. The registered callback's `0x7FDC60` path and candidate key-`0x18` handler pass the pointer by value with no direct pointer-slot/refcount write; indirect callees may retain aliases or change the count. The null-context path skips the decrement; the non-null consumer has a conditional final-release path, while generic ownership and runtime delivery remain unresolved.
- Other bounded gaps: SDB numeric conversion and FP-state limits (`..\src\Serialization\README.md`); scene-provider runtime identity, execution and vptr contents (`MatrixWorldLifecycle.md`); traceback chain runtime ownership, remaining reset candidates and indirect effects (`CrashHandler.md`); texture worker execution and queue identity, callback aliases and encoder output bounds (`TexturePayloadDecoder.md`); localization input ordering (`LoginNetwork.md`, `LocalizationRowOrdering.md`); generated-provider semantics and runtime execution (`MatrixCollectionAndSync.md`).

Additional topic evidence and limitations are in `ClientMainLoop.md`, `LoginMode.md`, `LoginNetwork.md`, and the other referenced docs; resume only where the current tracker points. Retired notes and archives are leads, not corroboration. Keep source identity, retractions, bounded search scope, and unresolved limitations explicit.

## Historical archives

Detailed historical notes, in original section order:

- [Handoff archive 01](Handoff-Archive-01.md)
- [Handoff archive 02](Handoff-Archive-02.md)
- [Handoff archive 03](Handoff-Archive-03.md)
- [Handoff archive 04](Handoff-Archive-04.md)
- [Handoff archive 05](Handoff-Archive-05.md)
- [Handoff archive 06](Handoff-Archive-06.md)
- [Handoff archive 07](Handoff-Archive-07.md)
- [Handoff archive 08](Handoff-Archive-08.md)
- [Handoff archive 09](Handoff-Archive-09.md)
- [Handoff archive 10](Handoff-Archive-10.md)
- [Handoff archive 11](Handoff-Archive-11.md)
- [Handoff archive 12](Handoff-Archive-12.md)
- [Handoff archive 13](Handoff-Archive-13.md)
- [Handoff archive 14](Handoff-Archive-14.md)
- [Handoff archive 15](Handoff-Archive-15.md)