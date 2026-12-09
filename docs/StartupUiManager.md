# Startup: UI manager lifecycle

Evidence baseline: pinned active `FirefallClient.exe` (40,197,848 bytes,
SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`);
these are static observations, not runtime execution.

## Static UI-manager RTTI identity anchor

Ghidra locates the decorated name `.?AVuiManager@@` at VA `0x1E2CC98`; its
TypeDescriptor begins at `0x1E2CC90`. The class-hierarchy descriptor at
`0x1CCE75C` has signature and attributes zero, base count two, and base-array
pointer `0x1CCE700`. That array points to descriptors at `0x1CCE71C`
(`uiManager`) and `0x1CCE7C0` (`uiInterface`), supporting the static RTTI
interpretation that `uiManager` directly derives from `uiInterface`. The same
metadata includes `slSingleton<uiManager>`; its TypeDescriptor begins at
`0x1E06728`, and the decorated template name is at `0x1E06730`.

The Ghidra search also found the diagnostic string `Trying to get
tfEncounterUiManager from outside of a game mode?` at VA `0x1B98CE7`.
Procedure-name search for `UIManager` returned zero matches with unknown
discovery coverage; the diagnostic string had no actionable Ghidra xrefs.
Neither negative result proves absence. This is a static RTTI interpretation,
not evidence of a constructor, initialization path, vftable behavior, or UI
append/growth/recursive-range behavior.

Standalone IDA's raw-byte checks used Ghidra's per-address source mappings,
not a global VA delta. They map the `uiManager` TypeDescriptor to raw
`0x1A2B090`, the singleton TypeDescriptor to `0x1A04B28`, and the
class-hierarchy/base-array locations to `0x18CD35C`/`0x18CD300`. The
`uiManager` descriptor pointer fields map to raw `0x18CD31C`/`0x18CD38C`;
the `uiInterface` base descriptor maps to `0x18CD340`; singleton pointer
locations map to `0x189762C`/`0x1897838`. `get_bytes` at raw `0x18CD31C`
confirmed `90 CC E2 01`; hierarchy bytes at `0x18CD35C` encode base count
two and the array pointer, and bytes at `0x18CD300` point to the two
descriptors. `find_bytes` found `90 CC E2 01` only at `0x18CD31C` and
`0x18CD38C`, and `28 67 E0 01` at `0x189762C` and `0x1897838`. These raw
bytes corroborate RTTI data layout only; no code-level references were
established, and empty IDA xref results do not prove their absence.

Evidence:

- Ghidra decorated-name/string search: `ev_ef762168e0a20c20b2bc653a46e8de3d20f5e1e0bf15b769a41099699d372df9`.
- `uiManager` TypeDescriptor pointer-byte search: `ev_e568ee733f2d76deaf063e6fa29d20166dd12cf6d498e9fadae25d8e668e8330`.
- Singleton TypeDescriptor pointer-byte search: `ev_1392753dae154650645cce563303a4b552debac45293dbc61c1431fd3ad54a26`.
- Ghidra procedure search and diagnostic-string xrefs: `ev_257025e6851279f90cd7e7f46a9e310ebf1a6621f3fbb78930f1caad35e8e35b`, `ev_ab59db39dc11f210c345b601530fbc7f7834537f578a2c80e3ca3c22816c94e6`.
- Class-hierarchy descriptor layout and base-name evidence: `ev_5c72745b94ff03205b2834e9529b094f7500090e548727d30be33ebbc1e9a932`, `ev_b97898853dd206d97156e5d0c74c31fdbd9d258ce16103e9b03ece8329d50e37`, `ev_db5646f20489e8e57bc2a6b67ec66af3862ab925131fde2e82f8b390ac22813e`, `ev_91facbbe50f4675414adea3746766dd6b3679b5e495e70b8ff2fc4559d129fa0`.
- Ghidra-to-raw source mappings for descriptors and hierarchy: `ev_f50dfab1d13f6290f125897ced60ac35a4f22454150e96a5f16982df080fc468`, `ev_361261800336abcefcd8232ddb19d0905b3e1407e9f7003d6aaa381ee15e6406`, `ev_22d22faba370c1ff869f6ba88cf521b6928137590316c7e0fbce1ba3ec8c8c89`, `ev_df3850ca1829981aaadeca3f8a46233ee2b847f5faacb3ad7f45ff5dded78275`.
- Ghidra-to-raw mappings for descriptor pointer fields: `ev_8e6f3dc4f6226e73f69660f4c8693142ce0fb7750f01faf9ba38fe43adc66d98`, `ev_e0245009786b51a918bd78022e2f057943ffb4f83c5264bc655bc738f6b6903f`, `ev_3cff55b6f854b20b1acb6c7540fc055711824e35d34f18e4a60966b9f4b8706e`.
- Ghidra-to-raw mappings for singleton pointer fields: `ev_af1d4431b29c245436d3a2a319c523c4caff45cd1a5927ce3ce2abeb38297787`, `ev_786d9bb6bfc330d288b828a04a0cbd3d2ba90ecd48c4fb9c7b7baed53b17e463`.

## UI manager initialization and payload teardown

The UI manager constructor at raw file offset `0xBF7A80` sets the word at `+0x670` to `1`, with the adjacent initialization bytes at `+0x671` and `+0x672` initially zero. Its initializer at `0xBFB310` first calls vtable slot `+4`, whose target `0xBFA0C0` returns the byte at `+0x671`. A nonzero result rejects the already-initialized object; zero allows initialization to proceed. This is an already-initialized guard, not an initialization failure or parent destruction. The continuing path reaches `0xBFB350`, which sets `+0x671` to `1`; a later failure leaves that partial-initialization byte set. Success reaches `0xBFB8DC` and sets `+0x672` to `1`. The managed snapshot records only the observed post-guard outcomes, not a general initializer simulation.

On the successful UI-manager initialization path, raw `0xBFB310` receives a descriptor pointer as its eighth explicit stack argument (`[EBP+0x24]`). The call at `0xBFB8C6` invokes virtual slot `+0x30` on the object pointer at UI-manager `+0x974`, with argument `1`; its return value is ignored. The initializer then stores the original descriptor pointer verbatim at UI-manager offset `+0xA08` (`0xBFB8CE`) before setting the ready byte at `+0x672` (`0xBFB8DC`). In a separate caller sequence, the indirect getter call at raw `0x30B1B4` is followed by `ADD EAX, 0x48` at raw `0x30B1D8`; the adjusted pointer is then passed to another virtual call. This is pointer arithmetic, not a dereferenced field, and the concrete source object remains unresolved.

Earlier, `0xBFB4F8–0xBFB51A` stores the value of stack argument
`[EBP+0x10]` at manager `+0x974`. If the gate at `0xBFB537` passes but
child initializer `0xCA66F0` returns zero, `0xBFB549` branches directly
to the zero-return epilogue at `0xBFB668`. That caller edge performs no
explicit rollback of the earlier store and bypasses the later `+0xA08`
and ready-byte stores. Called or indirect code may still affect these fields;
this is not a guarantee of their final runtime values.

Coordinator Ghidra cross-checks for the initializer are mapped by
`ev_200ded2b1b64d62db6f044a0d7fcdf68a63dc62d011411d74eb687a2cb3d9676` and
pseudocode `ev_da8ec2556711b1fae71cc8b3b30b19999824a2d2c00c924ead94ece57778cd28`.
The earlier agent report lacked REA/IDA access and is supporting only; these
are coordinator cross-checks. The separate pointer-arithmetic observation at
raw `0x30B1B4` (Ghidra VA `0x70BB50`) is supported by Ghidra
containing-function mapping
`ev_8edcfd6ca0adb5d525fbf5642ffa4326bfa43afd8905035b3bd48d08cdb14b4f` and
instruction evidence
`ev_7ae0dd4c90e2894e7f568c5b87ac312de2966acd83aa91b66f85618b223e88a6`.

### UI state-sync projection

Raw `0xBFFA90` first calls the UI-manager vtable slot `+4`, which returns byte `+0x671`. It returns `0` unless that getter result and ready byte `+0x672` are both nonzero; once both gates pass, it reaches a return of `1`. The reached path calls slot `+0x1C` on the object at UI-manager `+0x974`; that component callback's return is ignored. This is a callee-side gate, not evidence that every caller reaches it only after readiness.

The caller at raw `0xBFF930` writes fields `+0x58C`, `+0x590`, and `+0x594`, then calls UI-manager slot `+0xB0` at `0xBFFA3F`. In the callee, the selected value starts at `+0x58C`; it is retained only when byte `+0x590` and that value are both nonzero. Otherwise it falls back to `+0x588`, and a zero result falls back to `+0x584`. The callee calls the imported `USER32.dll!GetCursorInfo` through IAT VA `0x1AC4C24` (raw file offset `0x16C3824`). Its local `CURSORINFO` record is 20 bytes: `cbSize` at `+0` is initialized to 20, and the remaining 16 bytes are zeroed before the call; `flags` is at `+4`, `hCursor` at `+8`, and the point coordinates at `+12` and `+16`. The API's `BOOL` return is ignored. The component call uses arguments `(1, selected)` when byte `+0x670` is zero, or when byte `+0x598` is nonzero and captured `CursorFlags` equals exactly `0` or captured `CursorHandle` differs from `selected`. It uses `(0, 0)` when `+0x670` is nonzero, `+0x598` is zero, and captured `CursorFlags` equals exactly `1`; all other cases make no component call. These are exact comparisons, not bit tests.

`UiManagerNativeLayout.ProjectStateSync` is a pure projection of captured bytes, fields, cursor flags, and a 32-bit cursor handle. It consumes snapshots only and does not call Win32. Because the API return is ignored, a false return does not imply that the output record remains zero; the captured output fields are still the projection inputs. Other UI-manager fields retain neutral offset-based names where their meanings are not established.

The cursor-cache caller at raw `0xBFF930` loads the current version from `+0x990` at `0xBFF958` and compares it with cached `+0x594` at `0xBFF95E`. Equality returns that loaded version at `0xBFFA45`, not the cached payload, and preserves `+0x58C`, `+0x590`, and `+0x594` without lookup or synchronization. On mismatch it performs one key lookup in tree `+0x6C8`; the payload is node `+0x14` or zero for a missing key. It stores that payload at `+0x58C` even on a miss, stores its second explicit argument byte at `+0x590`, records the current version at `+0x594`, then calls state sync through slot `+0xB0` and passes through its result. Separately, virtual slot `+0x40` reaches `0xC02730`, which increments the 32-bit value at `+0x990` at `0xC02816`.

The manager routine at raw `0xC02730` is the target of vtable slot `+0x40` (raw table entry `0x1872AFC`, bytes `30 33 00 01`, VA `0x1003330`). It first increments a separate global counter at `0xC02765`; that global is not part of this projection. The ready-byte check reads object byte `+0x672` at `0xC0276B..0xC02772`. A zero byte branches to epilogue `0xC041EC`, bypassing the object's version increment and argument stores. For every nonzero byte, the routine calls `0xC06670` before those writes; this helper reads the old adjacent QWORD at `+0x988/+0x98C`. The one-time global-initialization branch reconverges on the same normal path. That path increments the object's DWORD `+0x990` once at `0xC02816` (modulo 2^32), then stores explicit argument one to DWORD `+0x988` at `0xC0281C` and explicit argument two to DWORD `+0x98C` at `0xC02825`. These full-width words are not the cursor lookup key or cached argument byte. Calls at `0xC02831` and `0xC0284E` use slots `+0x40` and `+0x44` of component pointer `+0x974`; the arguments there are temporary-buffer pointers, not the two stored words.

`UiCursorCacheProjectionRules` compares only captured 32-bit versions and projects cache-hit versus lookup-required state; its hit payload describes available cached state, not the native EAX return. `RefreshAfterLookup` projects a completed lookup, mapping no payload to zero and storing the supplied byte and version. `ProjectInvalidation` is a separate pure projection of captured `(+0x990, +0x988, +0x98C)`, the ready byte, and the two full-width arguments: ready zero returns a typed skipped decision and preserves all captured fields; any nonzero byte projects one wrapping version increment and argument-one/argument-two stores in order. It does not execute `0xC06670`, the component calls, or the one-time global initialization, nor model the independent global counter. Its updated decision describes the normal enabled write path if preceding callbacks return; it does not assert that a callback completes or that the native routine returns normally. The cache-hit/refresh methods do not perform key lookup or state sync, infer key-based invalidation or frame cadence, or model a version increment; the separate invalidation projection models only the captured write path. On a cache hit the new argument byte remains irrelevant and the remembered byte is unchanged; native EAX is still the loaded version. Version comparison is uint equality, so wrapped zero differs from prior `uint.MaxValue`.

### UI old-pair callback gate

The enabled invalidation path calls raw `0xC06670` from `0xC02778` after the ready-byte `+0x672` check and before storing the new arguments at `0xC0281C` and `0xC02825`. The helper combines the pre-store DWORDs at `+0x988` (low) and `+0x98C` (high) into an unsigned QWORD, divides by `1000` through local helper `0x159DD10` (call at `0xC06686`, bytes `E8 85 76 99 00`), then uses the quotient's low DWORD. It subtracts captured field `+0x20` with uint wraparound and proceeds when the unsigned elapsed value is at least `5000`; otherwise field `+0x20` remains unchanged. On the proceeding path it stores the quotient low DWORD to `+0x20` at raw `0xC0669C` before callback dispatch. It then attempts to walk the trees at `+0x6B0` and `+0x6D8` in order, followed by tree `+0x5E4` through raw helper `0xC376A0`. The header comparisons and branches at `0xC066A8/0xC066AA`, `0xC06708/0xC0670A`, and `0xC06768/0xC0676A` skip the respective walk when it is empty; passing the gate alone does not ensure any callback occurs.

The first two in-order tree walks dispatch indirectly at inclusive raw byte ranges `0xC066B0..0xC066B7` and `0xC06710..0xC06717`: each uses the receiver at node `+0x14`, virtual slot byte offset `+0x14`, and zero explicit callback arguments. These ranges are dispatch-site addresses, not fixed callback targets. After each callback returns, the walk checks the node byte at offset `+0x0D`. If it is nonzero, successor calculation is skipped and the loop compares the current node with the head before potentially dispatching that same node again; whether the callback changes the byte is unresolved. If it is zero, the code reads successor links at offsets `+0x8`, `+0x0`, and `+0x4` and continues the successor walk. It rereads the head and compares it afterward. The inspected sequence does not capture the successor before calling back.

For the `+0x6B0` tree, the publication path at `0xBFE2C2` calls
`0xC3C9B0`, which constructs a payload and invokes insertion helper
`0xC06A60`. Node initialization retains the key at `+0x10`, but copies the
payload pointer to node `+0x14` without an observed payload incref. If the
initial search finds an existing key, insertion returns false and the caller
performs payload cleanup. A separate lower-level rejection path at
`0xC16688–0xC166A0` releases the candidate key and node without an observed
payload release; `0xC06A60` ignores that result and returns true. Whether
this path can occur after the earlier search, and its payload ownership
consequences, are unresolved. The search helper `0xC09060` calls lower-bound
search `0xC0EE50` and changes a nonmatching bound to the header; under a valid,
stable ordered tree and unchanged key bytes, an existing equal key therefore
returns before the lower insertion helper is called. Absent keys below or
between existing keys also pass the first gate, so reaching the lower
rejection cannot be ruled out solely by that gate. Both stages use unsigned
NUL-terminated byte comparisons, with null pointers replaced by an empty
string. Mutation, invalid pointers, ordering violations and the complete
lower insertion boundary behavior remain unverified. Teardown similarly does not establish a
destruction contract for node `+0x14`.

The third dispatch site, inclusive raw bytes `0xC06770..0xC06777`, loads the outer tree entry's `+0x14` value into ECX and directly calls raw helper `0xC376A0` for tree `+0x5E4`; the call-site range and method target are distinct addresses. After the helper returns, the outer walk checks the entry byte at `+0x0D`; a nonzero value skips successor calculation and can re-dispatch the current entry, while zero proceeds through links `+0x8`, `+0x0`, and `+0x4`. The helper's nested dispatch order is trees `+0xE8` and `+0x118` (receiver at each node `+0x14`, virtual slot `+0x14`), then container `+0x120` (entry at `+0x8`, virtual slot `+0x14`). Coordinator Ghidra and IDA independently show the two nested tree walks use the same post-callback `+0x0D` branch and successor links `+0x8`, `+0x0`, and `+0x4`; a nonzero byte skips successor calculation and can re-dispatch the current node. The final container walk calls each entry and advances through the link at entry `+0x0` until it reaches the head; no `+0x0D` test appears in that loop. The raw target `0xC376A0` maps to Ghidra VA `0x10382A0` under the established `.text` mapping, not VA `0x10082A0`. Ghidra function evidence is `ev_83d61828c5144523b9cb4161b9344172b20004940eb4e240b178c4bd3bec3add`, with pseudocode pages `ev_eadda90f87040a23a66af024776aa2a6c60caac7d0a22c2e017981854f7f3f29` and `ev_11fe10589bc5e95502d5ec4301f8f6bf76d99d9e9ced97db0a74598154504f0c`; direct IDA disassembly independently corroborates the helper. These instruction observations do not identify the byte's meaning or establish callback effects, mutation safety, or runtime termination.

The caller/target cross-check is supported by Ghidra helper mapping
`ev_4c75203e3bf01eaaae96d3cec82022ea2650dd98aeb7390e9a5150a7ce909783`, incoming
references `ev_d7209420c54310c48a1135c420d9c4fcc3396e93cabdcceb4dbfc1a16ab7c2b7`,
and caller assembly
`ev_1dc3f03855a9e962bd6839372ce1804f8a53930fbc06139b8aa4e1fa4d5dc2be`.
Helper assembly and pseudocode are
`ev_059cc9a17370301c7f9fb4454cc529773a1021aab25398d8c24e08e7bcb5e59a` and
`ev_409c3aacd49964b53f61c26a3c10d37fe049c5145755fc373e427c9911426f7d`.
The outer callsite is raw `0xC06773` / Ghidra VA `0x1007373`; VA `0x10082A0`
was an arithmetic error and maps to raw `0xC076A0`, not helper raw `0xC376A0`
(which maps to VA `0x10382A0`).

`UiOldPairCallbackGateProjectionRules.Project` models only the captured arithmetic, threshold decision, and conditional `+0x20` value. Its `ulong` division gives the exact unsigned quotient; it neither executes callbacks nor infers clock units or cadence. The traversal evidence is a read-only static record sequence and does not simulate callback execution or tree mutation; callback effects and runtime behavior remain unobserved. These observations do not establish a snapshot, reference-counting discipline, or thread-safety guarantee. The ready-byte check is a caller-side precondition and is not added as an input or a second gate in this projection.

### UI angle-correction projection

Derived-state helper raw `0xCCA190` calls through raw stub `0x159DD00` (`FF 25 20 48 AC 01`) to `MSVCR120.dll!_CIfmod`, IAT VA `0x1AC4820` / raw `0x16C3420`. The native code forms the original sum from input float `+0x8` and parent float `+0x14`, then obtains a captured remainder through that helper. This projection accepts the original sum and remainder as inputs; it deliberately does not emulate `_CIfmod` or replace its x87 behavior with `%` or another remainder shortcut.

The correction is selected only when the original sum is ordered-negative and the captured remainder is not exactly zero. In that case the code adds the captured single-precision `2π`; the constant is VA `0x1C5E1C4` / raw `0x185CDC4`, bytes `DB 0F C9 40`, float bits `0x40C90FDB`. Zero is VA `0x1C817A4` / raw `0x18803A4`, and one is VA `0x1C81BE8` / raw `0x18807E8`. Returning either signed zero unchanged preserves its sign, including a negative exact-multiple remainder. A NaN original sum does not select correction; a NaN remainder under a negative sum passes the nonzero test and remains NaN after addition, without any promise about payload bits.

The float result is stored at `+0x14`. A separate output byte at `+0x24` is true exactly when input byte `+1` and parent byte `+0x24` are both nonzero. `UiManagerAngleCorrectionProjectionRules.Project` models only these captured-remainder correction and boolean predicates; it does not claim to model the native remainder call.

### UI payload producer gate projection

The derived-state method at raw file offset `0xCCA190` provides a captured output region with nine float slots beginning at object offset `+0x2DC` (ending at `+0x2FF`), followed by byte `+0x300`. Producer raw file offset `0xC95400` (code VA `0x1096000`) calls the derived-state method at raw `0xC95443`, then calls vtable slot `+0x34` at raw `0xC9544D` before evaluating its early gates. It tests byte `+0x300` at raw `0xC95456` and branches to the zero-return path at `0xC95458` when the byte is zero. Otherwise, the `COMISS` sequence at raw `0xC9545E..0xC9546D` compares the float constant at VA `0x1C818E8` (raw file offset `0x18804E8`, bytes `0A D7 23 3C`, `0.01f`) with the captured float at `+0x2EC`; the following `JA` returns only when the ordered comparison says the threshold is greater than the field. If that comparison completes unordered, `JA` is not taken; this projection does not emulate floating-point exceptions.

Coordinator Ghidra evidence: producer mapping
`ev_e31fdbc0c70517928a59208f081f62c2468ffda7e2706292f19cd1ad9dcf7a59`,
helper VA `0x10CAD90` / raw `0xCCA190` mapping
`ev_89656b6c0cff8ac405273aed33658540632bd5dd2d344eb0d9dd17fa4c4c289a`,
producer pseudocode/assembly
`ev_6948016f3dfdc41cecbfc0ae3ab3c3de061912e194075740486a60b5d6eeb1bd` /
`ev_b051b02a9c79ac210bb68ca4908a0657b59a82f98861ae66108c2320570533c6`, and
helper pseudocode/assembly
`ev_4cc798be7a1b11803013d8c56cd083c0e0808b92eb1afc19d4fb26b7002476b0` /
`ev_23bd9b287179d9802e250c2ebfcdf358812ae3ec473783ec9d0d4f7ecb058468`.
Threshold mapping and bytes are `ev_f7aa96c69f39b2ce40c9cf3af9e530bfcbed1e233e35457abdd43bfa9ff4c7ab` and
`ev_5df81f424c715a81edde3ce2eee3285560de8ec50f8b830359ce4721e2e949fd`.
These are coordinator cross-checks; earlier agent observations without REA/IDA
access are supporting evidence only.

Either early rejection skips the later virtual calls at slots `+0x20` and `+0x28`, the conditional virtual call at `+0x74`, and descriptor append. Passing those gates is not itself append eligibility: the later path still requires the input object's byte `+0x72C` to be nonzero and the UI-manager descriptor pointer at `+0xA08` to be nonnull. The UI-manager global at VA `0x1E002B8` is dereferenced without a null guard. `UiPayloadProducerGateProjectionRules.Project` accepts captured values only, reports early-gate and append-gate decisions separately, and does not execute the derived-state helper, virtual calls, or append. It neither models an overall native return value nor treats a zero result as successful fallback; append-gate passage does not assert that a record was actually appended. Tests cover every byte value for the two byte gates, ordered finite comparisons, NaN/unordered operands, and infinities.

The append helper at raw `0xC97380` receives the descriptor pointer as `ECX`. Its observed header has begin, end, and capacity pointers at offsets `+0`, `+4`, and `+8`. At raw `0xC973BA–0xC973BF`, it tests the current end pointer: on the nonnull path it copies a local four-DWORD record sourced from fields `+0x338`, `+0x33C`, `+0x340`, and `+0x344` to the current end; on the null path it skips those copies. Both paths reach the `ADD [ESI+4], 0x10` at raw `0xC973D7`, so this does not establish that null is a valid buffer or that a record was successfully appended. Local record order is `+0x33C`, `+0x338`, `+0x340`, `+0x344`, as established by stores at raw `0xC9553A..0xC95549` to the record passed from `EBP-0x34`. An input source pointer within `[begin, end)` has its offset from begin saved. The full-capacity path reaches raw `0xC978F0`; after that helper returns, the saved source offset is aligned down to a 16-byte boundary and rebased against the current begin. This describes static control flow and pointer arithmetic, not successful append, valid null handling, or a successful helper return. These offsets support only a positional 16-byte native-record projection (the four source fields use bit-preserving MOVSS transfers), not semantic field names, rendering meaning, ownership rules, or a wire format.

After the append attempt, the producer also scans entries in pointer ranges whose begin/end pointers are loaded from object fields `+0x310`/`+0x314` and `+0x8C`/`+0x90`; each range advances by 8 bytes. For each range entry, it may recursively call the same producer with that entry as `ECX`; recursion requires a nonzero byte at the object pointed to by `entry+0x1C` plus `0x7F`, a nonzero entry byte `+0x40`, and entry DWORD `+0x70` not equal to `2` in the first range or equal to `2` in the second. The recursive return bytes are ORed into the local result. These are observed offsets and predicates only; array and flag semantics, callback effects, and recursion safety remain unknown, and the managed gate projection does not model these recursive calls.

A distinct enclosing range is handled by the candidate `uiFrame` routine at raw `0xC5EF40` / VA `0x105FB40`. Its assembly loads begin/end from `this+0x5C` / `this+0x60`, compares them, reads each 8-byte-stepped entry, and at raw `0xC5F01B` loads that entry into `ECX` before directly calling the producer at raw `0xC95400` / VA `0x1096000` (call at raw `0xC5F01D`). The candidate initializer at raw `0xC5CFE0` / VA `0x105DBE0` writes `uiFrame::vftable` and zeros `this+0x58`, `+0x5C`, `+0x60`, and `+0x64`. This constructor initializes the enclosing range; the producer's internal range initialization is addressed separately below, while the relationship between that constructor and the producer's object remains unresolved. Ghidra pseudocode/assembly Evidence: caller parent/view/assembly `ev_edf774c3a3fbf4ab89a37fc696251dedf1cc9bc4a2492e719ec3010671685b43` / `ev_68e76b38c40f5afc539b8702597edff7fc6ee209603ec84dcbbf6ecd06bf7` / `ev_586697824714be0009f533b74bb364a85a428f732312220f7197c8d7240b1a00`; initializer parent/view/assembly `ev_233b7f38abec1c877a814d6b8980badb385502aa5ef76e8d03cc50ca4974b967` / `ev_68c851b02330ac11f215a6964de2604b45fb0e8883d3ac3bf5db35ebafa888a3` / `ev_f528c90b0b9394c66acf756585baf84e6666cfed5cff5d0a24c88611fd261051.

A separate constructor candidate at raw `0xC91F10` / VA `0x1092B10` directly zeroes both producer-read range pairs: `[this+0x8C]` and `[this+0x90]` at VA `0x1092BB1` / `0x1092BBB`, and `[this+0x310]` and `[this+0x314]` at VA `0x1092CC6` / `0x1092CD0`. Its vtable assignment is `0x1C744EC`, different from the candidate `uiFrame` initializer above. This establishes that a constructor with these offsets initializes both pairs, but not yet that its object is the same type or instance passed to the producer, nor how either range is later populated. Ghidra assembly Evidence `ev_68e130ed01c14da177160f94cbd77a5ecc5420a85cebb0883b8d8681a8def90c`; direct IDA MCP decompilation at raw `0xC91F10` independently shows the same four zero stores against the matching binary hash.

Follow-up analysis found another use of `+0x310/+0x314` in `uiOverlayFrame`. Its constructor at raw `0xCF0DA0` / VA `0x10F19A0` calls the `uiFrame` constructor at VA `0x105DBE0` / raw `0xC5CFE0`, installs `uiOverlayFrame::vftable`, initializes `+0x310` to zero and later loads it from manager field `+0x5D0`, and sets `+0x314` to `0xFFFFFFFF`. Its configuration routine at raw `0xCF0EB0` / VA `0x10F1AB0` stores the `"texture"` lookup result at `+0x310`; for a nonempty `"region"` value, it invokes virtual slot `+0x34` on that texture object and stores the result at `+0x314`. Its render routine at raw `0xCF1470` / VA `0x10F2070` passes both fields to `0x10A8320`, then calls the base-frame routine at VA `0x105FB40` / raw `0xC5EF40`. Ghidra assembly Evidence: constructor `ev_12f4eeb6b36178bc65f882d69c89ce4a058cb8cf2817eb1bfc5b121eb922642f`, configuration `ev_c484baf54b2d80a71e7ea9e38508bdb3ca675afef2b05a2a9605119be6bcc795`, render `ev_8852b28407da1b26be7e6e28247016695f5284fb3ead88278df05e926de368ab`; the base `uiFrame` constructor pseudocode is `ev_84d2dda9c204e2c8d85c6afb68a2d8a19547126737a734dd882c88a75753882c`.

These observations show that matching offsets alone do not identify a
recursive-range owner: the overlay-frame path uses them for texture- and
region-associated values. The enclosing `uiFrame` caller passes child entries
to the producer, but current evidence does not establish that a
`uiOverlayFrame` instance is one of those entries and passes its gates, or that
the pair has uniform meaning across the producer's input types. Keep the
recursive field owners and population paths unresolved; REA unknown
`unk_f050a1bcd70858fe988c15a2c7eb61d99abcc78a0d1ba32f10acbe51a7295b6e`
tracks the open question. The separate agent report lacked MCP access and is
not independent verification of this owner relationship; the coordinator's
cited IDA/Ghidra checks do not resolve it. No runtime behavior or bug
conclusion is established.

The bounded `NativeRecordVectorCapacityProjectionRules` projects count arithmetic only. For validated counts no greater than `0x0FFFFFFF`, it reports the maximum-used-count guard before increment; otherwise it computes `required = used + 1`, then chooses `max(required, oldCapacity + oldCapacity/2)` when that addition stays within the maximum, and `required` when it would exceed the maximum. Its byte count is the projected count multiplied by 16, which fits in `uint` throughout the validated range. Counts above the maximum are rejected by this managed projection with `ArgumentOutOfRangeException`; that is input validation for the projection, not a claim about a native exception. `C97380` separately rebases an alias source offset after growth; this projection does not model pointers or aliasing.

The native failure evidence is separate from that arithmetic projection. At raw `0xC978F0`, the full-capacity path for `used == 0x0FFFFFFF` pushes `"vector<T> too long"` (VA `0x1C5EA14`) and calls `MSVCP120.dll!std::_Xlength_error(char const*)` through IAT VA `0x1AC45C0` at raw `0xC9791C`. This is consistent with the normal CRT contract of throwing `std::length_error`, but the EXE proves the call site, import, and message—not the external CRT implementation or its behavior at runtime. A separate count guard at raw `0xC97FA0` rejects `count > 0x0FFFFFFF`; the growth allocation helper at raw `0x12B7FB0` calls the allocator at raw `0x12C8A20`. The caller's null-result branch calls `MSVCP120.dll!std::_Xbad_alloc(void)` through IAT VA `0x1AC4424` at raw `0xC97FFB`. The normal CRT contract is to throw `std::bad_alloc`; if that imported call hypothetically returned, native control would continue at raw `0xC98001`. That fallthrough is not evidence that the old allocation remains preserved. The projection neither simulates these exceptions nor models hypothetical writes or allocation-failure behavior. Its `MaximumUsedCountGuardInvoked` decision name describes a projection result only; it is not a report of native runtime execution or a guard side effect. The projected capacity is an arithmetic request only and does not assert allocation success or failure.

Coordinator Ghidra evidence for the append/growth chain: append helper VA
`0x1097F80` / raw `0xC97380` mapping, pseudocode, and assembly are
`ev_65d9613469518ff5306c6cb598afd82981fe3da5bdc05fd55adbb403ea473bd6`,
`ev_2a0698c6aa2c63dc0561ce7f6b35f867bae49ad4ded7cee00fce6f62060fad79`, and
`ev_42489f38f8c93ee59ff467e4af5583df182722ff75d54127881d46bebdc6ae36`.
Capacity helper VA `0x10984F0` / raw `0xC978F0` mapping and pseudocode are
`ev_6f4f9ce5eaa8788e61817039ab0db0330924421e863ecea24d7f53d3ea101186` and
`ev_a367109b97678477c584fef97310d537041268856f0287dfc320faa1caafa970`;
growth helper VA `0x1098BA0` / raw `0xC97FA0` mapping, pseudocode, and assembly
are `ev_18453cbae32995f02c0e2e375784b3fdaca54ffbb7553238f1672c8ca3d2a298`,
`ev_dfe5396578fb74cb301cf1bbda59751f9003d77be89766e35646f9d80c4ecf7a`, and
`ev_0a7803f4e3f15a9371546f01c2637a3887419c86416b5125e8f148b8d00251d1`.
Allocator-wrapper VA `0x16B8BB0` / raw `0x12B7FB0` mapping, pseudocode, and
assembly are `ev_65997a82ab2a10939b5239e76fefcb75879b4649863c04ff927abc0000ce00a7`,
`ev_c4967622a2a72cdf9791bd901ae33ccffd83a606dcb26ed34126a4c86759d4c0`, and
`ev_b8334243cdb689c4f739ffd9c7a4c7de673fdeb15a4b322eea95d4101e0eeb01`.
These coordinator records substantiate static arithmetic/call sequences only;
they do not establish allocation success or external CRT behavior.

Separately, one concrete cursor registration at raw `0xBFD6D0` calls `LoadCursorA(NULL, 0x7F8A)` through IAT VA `0x1AC4C2C`, then inserts into the tree at UI-manager `+0x6C8` through raw `0xC06D40`. The observed node constructor at raw `0xC1675D` stores the key at node `+0x10` and payload at `+0x14`. This records one concrete registration only, not all cursor-tree payloads or registration behavior.

The startup path calls `0x30D150` at `0x30B209` only when the AL returned by `0x30B200` is zero; the branch at `0x30B204` skips that call on nonzero AL. The test does not constrain the upper bits of EAX. `0x30D150` is a conditional path, not a simple thunk; it can eventually tail-jump indirectly through vtable slot `+0x34` at `0x30D1EB`. The pinned table's slot contains VA `0x00FFACD0` (raw `0xBFA0D0`), but the runtime vptr and diagnostic return behaviors are unverified. `0xBFA0D0` is the gated bulk-shutdown method. It tests only byte `+0x671` (`0xBFA102`) and, when nonzero, clears the two-byte state beginning there (`0xBFA112`); when nonzero, it drains the payload tree at `+0x5E4`. For a node value at `+0x14`, the observed calls are internal close (`0xC33060`), native object free (`0x12C8D60`), identity removal (`0xBFCF30`), then key release (`0xC09D10`), called from `0xBFA278`, `0xBFA27F`, `0xBFA28B`, and `0xBFA29C`, respectively. Later tree clearing and pointer-set handling are separate operations. Within this same gated shutdown, a nonnull child pointer at manager `+0x24` is passed to reset method `0xCA7330` (call site `0xBFAD3B`); the caller then reloads and null-gates helper `0xBFAF40` (call site `0xBFAD48`) before clearing the manager field at `0xBFAD4D`. Thus this child path is within `0xBFA0D0`, not a separate `0xBF8AC0` destructor path.

The static `0xCA7330` reset layout records an eight-pair loop over child DWORD-pointer fields `+0x24, +0x28, ... +0x60` (16 ordered offsets). For each nonzero field, the observed path carries its value in ECX and on the stack, dispatches indirectly through virtual slot `+8`, then zeros that field. The two early call/store anchors are `0xCA734A`/`0xCA734D` and `0xCA735D`/`0xCA7360`. The later ordered fields are `+8`, `+0x14`, `+0x0C`, `+0x10`, and conditional `+0x74`; these also use slot `+8` and clear their fields. The child `+8` store at `0xCA7379` (`MOV [EDI+8], EBX`) uses the exhausted eight-pair loop counter, which is zero. Child `+0x13C` is checked for a conditional diagnostic, not cleared. The method loads child `+0x64` into `ECX` and calls `0x12C8D60` at `0xCA73F2`, then zeros child `+0x68` at `0xCA73F7` and returns at `0xCA7401`; it does not show a clear of `+0x64`. No meaning is assigned to `EDX` based on decompiler fastcall labeling.

The ordered `Child24ShutdownSequence` is a static trace that flattens the helper call and its internal steps, not an unconditional execution plan. Helper `0xBFAF40` uses ECX as the child receiver; the caller's pushed copy is unread, and the helper returns with `ret 4` at `0xBFAF90`. Its child `+0x150` cleanup call (`0xBFAF50 -> 0xCA6070`) and native free (`0xBFAF57 -> 0x12C8D60`) are conditional on that field being nonnull. It dispatches child `+4` through virtual slot `+8` at `0xBFAF82`, then frees the child itself at `0xBFAF87`. The child `+4` diagnostic does not establish an abort; its indirect virtual target is unresolved. The separate free calls do not prove that the two pointer values cannot alias. Child `+4` and `+0x150` are accessed by this helper, not directly by `0xCA7330`; called-target effects are not generalized. These observations do not establish reference-count semantics. Separately, slot `0xBF82A0` reaches the `0xBF8AC0` destructor, which releases copied-text fields at `+0x5C8` and `+0x34` via `0x30A9D0`; ownership of fields `+0x974` and `+0xA08` remains unresolved.

In the destructor listing `0xBF8AC0..0xBF91AD`, no instruction directly
references `[ebx+0x974]` or `[ebx+0xA08]`. It does invoke slot `+0x10` on a
nonnull pointer at `[ebx+0xA04]` (`0xBF8AFA..0xBF8B0B`) and calls helpers
on other subobjects. This bounded observation does not rule out aliases,
helper or indirect accesses to the two fields, or establish their cleanup.

The nested cleanup at raw `0xCA6070` receives its object through outer-child `+0x150`. It conditionally calls the nonzero nested `+0x1C` pointer through virtual slot `+8`, then clears `+0x1C`; for nonzero `+0x10`, it calls `0x12C8D60` at `0xCA60BB`, then clears `+0x10`, `+0x14`, and `+0x18`; for nonzero `+4`, it calls `0x12C8D60` at `0xCA60DC`, then clears `+4`, `+8`, and `+0x0C`. Each group's clears are skipped when its initial pointer is zero. The nested object's own storage is freed by caller `0xBFAF57`, not by `0xCA6070`; outer-child storage is separately freed at `0xBFAF87`. This static trace establishes no ownership or pointer-alias contract.

The child constructor at raw `0xCA6370` zeros fields `+0x64` and `+0x68` (`0xCA63D9`, `0xCA63E0`). Its initializer at `0xCA66F0` passes allocation size `0x800` at `0xCA6748` to allocator `0x12C8A20` (`0xCA674D`), stores the returned pointer at `+0x64` (`0xCA67A0`), writes `0x20` to `+0x68` (`0xCA67A3`), and zeros `+0x6C` (`0xCA67AA`). If `+0x64` was already nonzero, the observed diagnostic path continues to the allocation and pointer store if the diagnostic returns; that observation does not prove a failure or ownership contract. The `+0x68` and `+0x6C` names remain offset-only facts: the `0x800` request does not establish a record size or semantic capacity/count.

The backing allocation continuation is projected separately by `UiChildBackingAllocationProjectionRules.ProjectAtContinuation`. A zero captured allocator result reaches the join at raw `0xCA6799` only if its diagnostic returns; without that captured return, the projection is absent. At the join, child `+0x64` receives the captured result (including zero), `+0x68` receives `0x20`, and `+0x6C` receives zero. The later diagnostic branch at `0xCA67B1` uses the comparison of child `+0x74`, not another allocation-success test. This is a captured continuation, not a native OOM implementation or a successful-initialization result.

The child initializer's result is a separate captured two-helper gate in `UiChildInitializationResultProjectionRules`. A zero result from `0xCA6C20` (called at raw `0xCA6A61`) directly clears child `+0x6C`, returns zero, and skips the second helper. Otherwise it calls `0xCA6C80` at `0xCA6AA3` and normalizes its captured byte result to zero or one. Missing or impossible second-helper captures are rejected. The UI caller at `0xBFB542` tests this result: zero reaches the zero-result epilogue at `0xBFB668`, while nonzero continues initialization without yet setting ready `+0x672`. The projection does not infer indirect-helper side effects or treat continuation as full UI success.

The final tests in required-lookup helpers `0xCA7090` and `0xCA71F0` are captured by `UiChildRequiredLookupProjectionRules`: the signed dispatcher status must be nonnegative and the captured output DWORD nonzero. This predicate applies only after reaching that terminal stage; it does not replace earlier query gates. The helpers dispatch through dependency virtual slots `+0x16C` and `+0x1A8`, respectively. Output writes occur inside unresolved targets that receive the caller's output address; these helper bodies do not themselves initialize or clear it. No output-retention or refcount contract is inferred.

The success replacement loop in `0xCA6C80` writes eight captured scratch pairs to child offsets `+0x24/+0x28` through `+0x5C/+0x60`. `UiChildPairReplacementProjectionRules` copies exactly sixteen captured DWORDs into an immutable ordered destination-write list; it neither broadcasts a pair nor models old fields. Native callout order remains a separate boundary: the old second field is read after the first old-field virtual `+8` call, but before the first new-value store at `0xCA6F0A`; its own virtual call precedes the second new-value store at `0xCA6F22`. Thus the projection is not an atomic old-state snapshot or a native cleanup emulator.

The eleven required lookup gates in `0xCA6C80` share a failure target at `0xCA6F50`, before the destination replacement loop. This path conditionally dispatches each nonzero pointer in eight scratch pairs through virtual slot `+8`, then clears that scratch field. The initial direct-call failure bypasses this scratch cleanup. Failure sets BL to zero at `0xCA6FCF`, success sets BL to one at `0xCA6F49`, and the common tail transfers BL to AL at `0xCA7061`. `UiChildScratchCleanupNativeLayout` records these static boundaries without assigning virtual-call ownership semantics or ruling out called-target side effects.

The earlier calls through IAT VA `0x1AC40AC` are `D3DCOMPILER_43.dll!D3DCompile`, not generic status adapters. `UiChildShaderCompileProjectionRules` records the eleven captured arguments for raw calls `0xCA70FA` and `0xCA725A`: source pointer from virtual `+4`, source size from virtual `+0xC`, null source-name/defines/include pointers, entry/profile `general_drawing_vs`/`vs_3_0` or `general_drawing_ps`/`ps_3_0`, zero flags, and captured local code/error blob output addresses. The pure projection does not invoke compilation, validate pointers, identify the virtual implementations, or infer blob ownership.

The compiler blob cleanup paths remain distinct in `UiChildShaderBlobCleanupNativeLayout`. Negative compile status selects the error blob for diagnostic use and conditional virtual `+8` cleanup; this branch does not read the code-output local. Nonnegative status conditionally cleans and clears the error output before using the code blob through virtual `+0xC`. The code blob is conditionally cleaned after either terminal predicate outcome. Shared failure cleanup therefore handles the path-selected pointer, not both outputs unconditionally. These observations neither prove what an external compiler may output on failure nor assign cleanup to the source object.

## Historical repository/check coverage note

A bounded source/check inventory of this document and `StartupShaderPools.md`
found broad projection-level coverage for shader reset, but no clear dedicated
checks at that checkpoint for UI-manager initialization, angle correction, or
concrete append/growth/recursive-range behavior. This was a repository/check
review only, not binary evidence or proof that the native behaviors are
absent. The historical tracker snapshot reported 999 unchecked and 271
partial units; those counts are not current. Use the current tracker in
`docs\Handoff.md` for present coverage. The offline projections documented
here still do not establish native runtime effects.

## Remaining UI payload audit follow-up

Coordinator verification of the remaining partial UI payload claims is still
needed. Callback mutation, lifetime, runtime effects, and field/dynamic-type
ownership remain unresolved; the static traversal and projection evidence
above does not settle them. Use the current tracker and evidence ledger to
choose the next audit unit.
