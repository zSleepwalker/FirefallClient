# Reverse-engineering handoff

## Current continuation

The audit remains incomplete. Use `files\audit-section-coverage.md` and its JSON companion for current coverage; regenerate after documentation changes with `files\update-audit-coverage.py`. The tracker is a routing inventory, not claim verification. Reconcile partial units before unchecked ones; do not copy tracker snapshots here. Use `files\evidence-audit-ledger.md` and `files\audit-corpus-inventory.md` for evidence, corrections, limitations, and the worklist. If these artifacts are unavailable, reconstruct coverage rather than assuming completion.

Preserve the evidence exports referenced by the ledger, especially `files\firefall-evidence-bundle-audit-latest.json` and `files\firefall-evidence-bundle.json`; use the ledger for their scope and citation relationships. Neither the exports nor tracker status independently verifies every claim.

## Target identity and constraints

Active sample: `D:\SteamLibrary\steamapps\common\Firefall\system\bin\FirefallClient.exe`, 40,197,848 bytes, SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`. Use `BinaryLayout.md` for PE/raw address translation: IDA addresses are flat file offsets; `.text` raw-to-VA adds `0x400C00` (for example raw `0x388330` -> VA `0x788F30`). Do not substitute `.original`. Keep work read-only: do not execute the sample or modify the executable or IDB. Static observations do not establish runtime execution or outcomes.

Current environment (2026-12-09): REA `binary_session` reports Ghidra 12.2 open and bound to the pinned target, but current MCP analysis activity is unobserved. A recent MCP `binary_overview` and focused function query failed with Java heap OOM. The separate headless CLI retry succeeded with a 20-GB heap and 3,600,000 ms startup timeout for VA `0xFC29A0`; its complete Evidence bundle is `files\ghidra-secure-failure-function-20g.json`, parent Evidence ID `ev_69e39c288c7540f63f3752ff3a54a7539c67a553e5aa8c84beab46aca78bafc6`. It confirms the secure-failure callback branch already documented in `ClientApiWinHttp.md`; treat pseudocode as Ghidra-derived, and note the analyzer omitted fallthrough after terminal calls at VAs `0xFC2E05` and `0xFC2F5A`. The MCP import is ephemeral and checkpoint mode is disabled; the MCP session retained no Evidence records after the restart. Runtime Ghidra startup settings reset when REA restarts. After the user's MCP restart, direct IDA function queries are responding and have been used for the current CrashHandler trace; REA's separate IDA provider remains unverified. These are connection/provider facts, not independent proof that any stored analysis annotations match the sample; corroborate consequential claims against pinned bytes. A prior CLI Ghidra cold import took approximately 20 minutes at 8 GB.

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