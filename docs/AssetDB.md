# AssetDB (partial, static)

## Observed
- 0x1318400 (`__thiscall`) logs the AssetDB search paths. Output is a banner of asterisks, "Search paths in order of access", "Ordinary search paths" (list at this+8), then "AssetDB search paths" (list at this+16), each printed as `%2i) %s`. Lists are circular doubly-linked, with the head sentinel at the list pointer. It also takes a lock at this+24.
- The singleton is `dword_1DFFF5C`. 0x13178B0 and 0x1319520 are called on it from startup (see round 3 and 4).
- Generic UTF-8 file-open wrapper: 0x12BA030 calls `_wfopen`; the separate
  `lowmiptextures.pak` loader uses it, but that does not establish an
  AssetDB reader or format. Evidence: `ev_1c26d65a8799ed75bf42d3b1c4bc56903a801504873a9a6f8f01356da23d5981`
  and caller inventory `ev_7791abca2192fc6eb40c46328d0af8ce236b703523fb1078300ce1abf6ee6e3d`.

## Interpreted
- The logger labels two distinct path lists "Ordinary" and "AssetDB", but
  the later rounds establish that the ordinary-list resolver at raw
  `0x1319520` reads `this+8` and that the `AssetPath` configuration route
  writes through raw `0x1318080` to the AssetDB list at `this+16`. The logger
  itself does not establish lookup order or file-opening behavior.

## Unresolved
- The on-disk AssetDB format and a complete name-to-file open path remain
  unresolved. `AssetPath` population of the `this+16` list is established in
  Round 8 through raw writer `0x1318080`; other configuration and indirect
  paths to the ordinary `this+8` list remain unresolved.
## Round 7: search roots and file opening (static)

### Observed
- 0x13178B0 (on the AssetDB singleton) gets a base path from `VIBE_LoadBasePathFromSystemWideApi` (0x12B6E90) and passes it to 0x1317810.
- 0x1317810 logs `Setting file search root directory to "%s"`, stores the string at this+0, converts `/` to `\`, and appends a trailing `\` if missing. An empty argument logs an error instead.
- A bounded trace of `0x12B6E90` shows two calls to `GetCurrentDirectoryW`; neither return is checked before the subsequent allocation or conversion respectively. The conversion helper also does not test its path-validation subhelper's status before copying its zero-initialized scratch buffer. `0x13178B0` ignores the resulting nonempty Boolean and passes the output or an empty-string fallback to `0x1317810`; on empty input the latter logs and leaves the existing root unchanged. An empty result and later relative composition are possible static paths, not observed API failures or proof of a runtime root.
- The traced callers load VA `0x1DFFF5C` as a pointer cell and use its value as the receiver; the zero in that cell's on-disk initializer does not establish the pointed object's `+0` root value. A bounded direct-reference scan found a zeroing stub for the cell but no direct nonzero store; indirect initialization and runtime object identity remain unresolved.
- 0x1319520 resolves a relative name to directories. It converts `/` to `\`. If the name starts with `!`, it strips that character and returns a single-entry result without searching. Otherwise it walks the ordinary list (this+8), appends the name to each root, converts the path from UTF-8 to wide, calls GetFileAttributes-like `dword_1AC4318`, and keeps entries whose attributes include the directory bit (0x10). The result is a 3-dword vector, and the list is guarded by a lock at this+24.
- A pinned-image trace shows the ordinary path skips `INVALID_FILE_ATTRIBUTES` at raw `0x13196FB–0x13196FE` before testing bit `0x10`; the leading-`!` branch bypasses the attribute query, so it does not establish that the stripped path exists.
- The ordinary-list writer at raw `0x1317D00` inserts a nonempty normalized
  entry before the current first node. The resolver traverses forward and
  collects all accepted directory candidates in that order; it does not open
  a file or stop at the first accepted entry. Newest-first ordering is bounded
  to entries added through that writer, not a complete runtime priority.
- One shader-module consumer at raw `0xEE5030` combines each returned
  directory with a module name and `.shdmod`, then calls `_wstat64i32`. It
  stops on a successful stat only when the tested `0x4000` bit is clear.
  After the loop it calls the loader once: if the vector was empty it passes
  an empty path; if all stat checks failed and the last constructed path
  pointer is nonnull, it passes that last path. A loader failure does not
  retry another candidate. The flag's meaning and runtime results are unknown;
  this consumer does not establish a generic AssetDB file lookup.
- 0x12BA030 `(path, mode)` converts both UTF-8 arguments to wide (code page 65001, 1024 and 256 wide-char buffers) and calls `_wfopen` through IAT `dword_1AC4704`. Callers use modes such as `"wb"`.

### Interpreted
- The ordinary resolver constructs root/name candidates and filters them as
  directories. `!` marks a name that bypasses the search and attribute check.
- 0x12BA030 is a UTF-8 `fopen`, not an archive reader.

### Unresolved
- The AssetDB database file format and full lookup path remain unresolved.
  At this round, other readers and writers had not been located; later
  rounds trace `AssetPath` to the separate list at `this+16`.
- Scope: only the functions above were read; a different open path may exist elsewhere.

### Ghidra cross-check

- VA `0x17184B0` (raw `0x13178B0`) receives the base-path string from VA
  `0x16B7A90` (raw `0x12B6E90`) and calls setter VA `0x1718410` (raw
  `0x1317810`), passing the returned path or a static fallback. The setter
  rejects an empty path, logs and stores the root, converts `/` to `\`, and
  appends `\` when the stored path lacks a trailing separator.
  Evidence: `ev_d1f350d11639ee871571aa4d9322ed19dd2461917ee8c248c5d7fd7156ad919b`
  and `ev_148d6b28f618ecd8f4b7433368e93352e6a5ad9e3fa1ae8dce2b06a8885b8d99`.
- VA `0x1719000` (raw `0x1318400`) prints the ordinary and AssetDB lists
  separately, walking manager offsets `+8` and `+0x10`; each item is formatted
  as `%2i) %s`.
- VA `0x171A120` (raw `0x1319520`) normalizes `/` to `\`. A leading `!`
  yields a single-entry result; otherwise it walks the ordinary list at `+8`,
  constructs each candidate path, converts UTF-8 to UTF-16 with code page
  `0xFDE9`, and keeps paths for which `GetFileAttributesW` reports the
  directory bit `0x10`.
- Raw `0x12BA030` maps to VA `0x16BAC30`. That routine converts its two
  UTF-8 arguments into 1024- and 256-character wide buffers and calls
  `_wfopen`. Evidence: `ev_24ee727dc002e6285c5913c8b9b1f51add4f42c2948eb4e8f2df171511b21d71`
  and `ev_1c26d65a8799ed75bf42d3b1c4bc56903a801504873a9a6f8f01356da23d5981`.
  A separate pinned-image PE/Capstone trace found no local checks of either
  conversion result or the `_wfopen` result; callers' failure handling was
  not examined in that pass.
- These are static cross-checks only. They do not identify the AssetDB file
  format, show runtime filesystem results, or establish that a different
  AssetDB open path is absent.

## Round 8: search-path writers and asset-path config loader

**Observed**
- `0x1318080` (add AssetDB path, list head this+16, count this+20) has one caller: wrapper `0x38D2B0`, called 4x from `0x38B310`. `0x1318300` (remove from this+16 list) is called from `0x38B310` (loop at 0x38B3DC). `0x1317F80` (remove from this+8 list) is also called from `0x38B310` (0x38B38C).
- `0x1317D00` (add ordinary, this+8) has one caller, wrapper `0xE56BD0`, called from `0xE52370` and `0x10D8A40`. Strings there: "localassets", "Engine", "system".
- In `0x10D8A40`, raw `0x10D8B32–0x10D8B42` passes the literal `system`
  (VA `0x1C03574`, file offset `0x1802174`) to the ordinary-list wrapper.
  Later, `0x10D8B9E–0x10D8BDA` passes a nonempty argument-object `+0x18`
  string, or the literal `localassets` otherwise, to `0x1317970`. That helper
  operates on the manager's separate string at `+4`, not its `+0` search root;
  it does not establish a configuration-derived ordinary-list entry. The
  earlier add's normalized result and runtime manager state remain unknown.
- The removal calls above are not an exhaustive direct-call inventory.
  Wrapper `0x38D2E0` unconditionally calls AssetDB remover `0x1318300` at
  `0x38D2ED` with its argument and manager VA `0x1DFFF5C`; a direct `E8`
  scan found no caller of the wrapper, but indirect invocation is unresolved.
  Ordinary-list remover `0x1317F80` is also called at `0xE52497` in
  `0xE52370`, after a nonempty result from a `localassets` list query.
- `0x38B310` is an asset-path reconfigure routine. On the initializer path, raw `0x306D6B` loads global VA `0x1DFFFD4` into ECX and raw `0x306D77` calls it; the prologue copies ECX to EDI. It separately loads global VA `0x1DFFF5C` for the search-list manager's lock and list operations. It reads config via `0x12DC080` (ini get) for `Preview`, `searchlocalfirst`, `[FilePaths] AssetPath` (default `system/assetdb`), and `InstallDir` / `Development`; the selected `AssetPath` value reaches the AssetDB-list add wrapper `0x38D2B0` / `0x1318080`.
- `0x1317AD0` normalises a path (length <= 0x200, appends separator, validates), logging on failure.
- For null, empty, or longer-than-`0x200` input, `0x1317AD0` calls
  `0x2ED250` with its output and an empty literal (`0x1317B01–0x1317B2F`,
  `0x1317CD7–0x1317CE4`). The helper clears the output DWORD and returns
  on the empty-literal path (`0x2ED27D–0x2ED294`). On normal return,
  writer `0x1318080` tests that DWORD and skips insertion when zero, but
  returns the output-object pointer on either path (`0x13180CB–0x1318136`).
  Runtime input and helper effects outside this bounded path are unknown.
- At the later `0x1317C63` continuation, a byte argument controls a
  diagnostic call before `0x1317C89` clears the output DWORD. If the
  temporary string pointer at `[EBP+0x0C]` is nonzero, normal continuation
  then stores it to the output and atomically increments its preceding
  DWORD (`0x1317C95–0x1317CAA`) before releasing the temporary
  (`0x1317CAE–0x1317CBC`). Thus this path is not an unconditional empty
  result; the live pointer and any downstream insertion remain unknown.
- A pinned-image follow-up distinguishes the query result from the add input:
  `0xE52370` queries the ordinary list for literal `localassets` via
  `0xE56C00`/`0x1317DC0`. If its argument is nonnull and the byte at its
  nested `+0x5C` object's `+0x40` is nonzero, a nonempty query result skips
  addition; an empty result calls `0xE56BD0` with the literal `localassets`,
  not the query result. The alternate gate removes that literal only after a
  nonempty query result. The writer normalizes the literal, including a
  trailing backslash, then inserts only a nonempty result into the `+8` list.
  Both the writer and query call `0x1317AD0`; they pass 1 and 0 respectively
  for its last argument. That argument gates a diagnostic call at
  `0x1317BFF–0x1317C34`, not root composition: both paths converge on the
  `0x12BBEC0` call at `0x1317C40` after successful validation. For
  `localassets\`, `0x12BBEF0` copies it unchanged if manager `+0` is empty;
  otherwise it joins that root and candidate, adding a separator if the root
  lacks one (`0x12BBF60–0x12BC11C`).
- Query `0x1317DC0` compares the normalized, potentially root-prefixed query
  against node `+8` strings using `MSVCR120!_stricmp` (IAT VA `0x1AC48A8`;
  raw `0x1317E13–0x1317E3F`). In contrast, the removal branch passes a copy
  of the literal `localassets` to `0x1317F80` (`0xE5247C–0xE52497`), which
  performs a case-sensitive byte comparison without calling the normalizer
  (`0x1317F80–0x1317FE7`). Thus a successful normalized query does not by
  itself establish that removal matches the same entry. Runtime root and list
  values, indirect effects and the gate's meaning remain unknown.
- At `0x38B36D–0x38B3B1`, the reconfigure routine iterates its own
  `this+0` vector of string pointers, passes each pointer slot to
  `0x1317F80`, and then resets the vector end to its beginning. The remover
  dereferences the slot and unlinks the first byte-for-byte, case-sensitive
  matching node, if any; the loop advances without checking the return.
  The next vector at `this+0xC` is handled separately through `0x1318300`.
  Neither loop establishes that every manager-list entry was removed.
  After the ordinary removals, `0x2F89A0` decrements each nonnull tracked
  string's reference count and clears its slot. Node construction
  `0x7048C0` increments the inserted normalized string's reference count;
  vector append `0x310280` likewise increments the appended string's count.
  A vector entry that owns a reference to the same buffer therefore keeps it
  alive through the node's unlink. The first vector's population and its
  concrete contents remain unestablished; the append at `0x38B4E9` instead
  follows an AssetDB add and targets the second vector. Runtime results remain
  unknown.
- A read-only pinned-image follow-up checks all four `0x310280` direct-call
  byte candidates in `0x38B310`: `0x38B4E9`, `0x38B7B1`, `0x38B9CC`, and
  `0x38BA47`. At `0x38B3B9` the original `this` in EDI is advanced by
  `0xC` and saved at `[ebp-0x14]`; the four calls use that second-vector base,
  including the saved copy loaded into ESI at `0x38B958` for `0x38B9CC`.
  A whole-file scan found 49 relative `E8` byte-pattern candidates for
  `0x310280`, not an instruction or writer inventory; indirect calls and
  other append mechanisms remain outside its coverage.
- Two further paths load the same global cell VA `0x1DFFFD4` used by the
  reconfigure call: `0xAB7135` calls `0x38BDB0` and `0xAB79AF` calls
  `0x38AE40`. This establishes a shared pointer source, not identical live
  values. In the reviewed bodies, `0x38BDB0` forwards its saved receiver to
  `0x38BCD0`, whose visible stores use output-argument pointers and whose
  recursive call returns to `0x38BDB0`; `0x38AE40` forwards its saved
  receiver on recursion while its other observed callees receive argument
  or global-derived bases. None of these three bodies has a direct
  `0x310280` call. Aliasing, indirect effects, other writers and live vector
  contents remain unresolved.
- A bounded whole-file scan for the little-endian bytes of global PE VA
  `0x1DFFFD4` found eight occurrences. Decoding the corresponding code sites
  found reconfigure calls at `0x306D77`, `0x386756` and `0x9B301A`, getters
  at `0x2FD930` and `0x310D60`, other method calls at `0xAB7135` and
  `0xAB79AF`, and a zero store to the global pointer at `0x31C654`.
  This scan does not identify the object's constructor or first-vector writer:
  addresses may be obtained indirectly or through a base-plus-offset access.
- `0x3289D0` is the TwitchTV worker (state `dword_1E6819C`, cases 1..4; strings "TTV_Start failed.", "TTV_Chat_Init failed.", etc.), not an app mode switch.
- Hotfix master ini lines are `.include "%u\%s"` with `hotfix.ini`; section `Hotfix`, key `Download-Path` read after fetch (0x386D90 state 1->2->3->4).

**Interpreted**: The direct path from `[FilePaths] AssetPath` (default
`system/assetdb`) to the AssetDB-list add route is supported by the observed
control flow. `FilePaths` is the section name in that lookup, not a separately
established path value. On the traced branches, a selected/copied path or a
helper-derived version reaches calls at `0x38B7A4` and `0x38BA3A`; these call
the AssetDB add wrapper, not the ordinary-list add wrapper. Other configuration
or indirect paths to the ordinary list remain unresolved.

The local gate for the later `FilePaths` / `AssetPath` lookup is set by a
nonzero byte argument, a true `Preview` / `SearchLocalFirst` configuration
conversion, or a non-null lookup result for the lowercase
`searchlocalfirst` registry name (`0x38B401–0x38B43F`). With the gate clear,
`0x38B543–0x38B547` skips that block; with it set, the path lookup selects
the configured value or `system/assetdb`. Depending on the separate
`[ebp+8]` branch, the subsequent route reaches one of the AssetDB add
calls at `0x38B7A4` or `0x38BA3A`. The lowercase lookup is tested for a
non-null result, not parsed as a Boolean at that site. These static gates
do not establish live configuration or a separate ordinary-list writer.

**Unresolved at this round**: on-disk AssetDB format; the `.include` parser inside ini object (0x12DAD70); caller(s) of `0x38B310`; the "AssetDB"/"fsAssetDB" strings were not located this round. Later rounds below and `StartupConfig.md` trace the directive parser and some callers; runtime behavior remains unobserved. Negative claims are limited to xrefs IDA reported.

### Ghidra cross-check

- On the pinned sample, Ghidra 12.1.2 decompiles VA `0x78BF10` (raw
  `0x38B310`) invoking the ordinary and AssetDB removers through VA `0x1718B80`
  and `0x1718F00` for tracked entries, then reading `FilePaths.AssetPath` with default
  `system/assetdb`. The value passes through VA `0x78DEB0` (raw `0x38D2B0`),
  which directly calls the AssetDB add routine at VA `0x1718C80` (raw
  `0x1318080`). That routine calls the shared normalizer at VA `0x17186D0`
  before inserting into the manager list at `this+0x10`, count `+0x14`.
  Evidence: `ev_30125cf0ce9a76f42195c66ffab181ede4433d1418587f473bfe2f6a03fa0c02`,
  `ev_32c89bd8c0f70deaa46e3b7fd2126177464848cdbe98c5db0c38680dbd86d535`,
  `ev_6c80380a8a43895ce0a87b4681aba2ccfd16ee8d38c70423203b347b100085cd`.
- Ghidra decompiles the ordinary-list add at VA `0x1718900` (raw
  `0x1317D00`) inserting at `this+8`, count `+0xC`; wrapper VA `0x12577D0`
  calls it. Recovered direct callers of that wrapper are VAs `0x1252F70` and
  `0x14D9640`. The recovered direct caller of the AssetDB add is VA
  `0x78DEB0`; Ghidra reports caller discovery as unknown, so these results
  do not prove exhaustive xref counts. Evidence:
  `ev_6c80380a8a43895ce0a87b4681aba2ccfd16ee8d38c70423203b347b100085cd`,
  `ev_99795db4706992cfe927ff8e4656a6221c40808659f0b0cc212c23d5d55f0916`,
  `ev_9df0da164f1852e5ae566f00f53bb60c7542c0a5ffe4c95516b79416ee4e4b46`,
  `ev_3fc26a3c2e3a8d2964d71dd7e53a29848707f6f2794cc90d00b4632f94e60081`,
  `ev_4dd685f743fcc5778de925e1b8298b282a5b16e634f4b6dabfc28e0825150b62`.
- An independent IDA decompilation of the pinned active sample
  (SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`)
  confirms raw `0x1318080` calls normalizer `0x1317AD0`, inserts through
  manager `this[4]` (`+16`), and increments `this[5]` (`+20`). Wrapper
  `0x38D2B0` passes global `0x1DFFF5C` as the manager. Loader `0x38B310`
  calls the wrapper directly at `0x38B4DD`, `0x38B7A4`, `0x38B9C0`, and
  `0x38BA3A`; it invokes their removers for tracked entries under the
  manager's `+24` lock. This bounded call-site result does not exclude indirect routes
  or additional writers. `0x1DFFF5C` is a PE VA data operand, not an IDA-flat
  code offset; see `BinaryLayout.md` for address mapping.
- This corroborates the `[FilePaths] AssetPath`-to-AssetDB-list route only. It
  does not establish other configuration paths to the ordinary list, runtime list
  contents, or resolve the on-disk format. Ghidra pseudocode and caller
  results are static observations, not runtime behavior.

## Round 9: ini directives, hotfix path, AssetDB RTTI

**Observed**
- Coordinate convention for this round: code addresses are flat IDA/raw file
  offsets. In particular, parser entry `0x12DD300` maps to PE VA `0x16DE900`;
  the alternative VA `0x16DD300` maps to raw `0x12DC700`, only the preceding
  routine's short epilogue, not the parser entry. The absolute data operands
  `0x1C80D04`, `0x1C80D10`, and
  `0x1C80D20` are PE VAs; they map to raw `0x187F904`, `0x187F910`, and
  `0x187F920`, where the literals are `include `, `include-all `, and
  `include? ` respectively. Ghidra mapping Evidence IDs: parser entry
  `ev_6d5506f127bd5d796035435eaae523814ab6a6227ee97f58f5843e7a21bcfcc2`,
  the preceding epilogue coordinate
  `ev_6c857d7f4dab5ad42a273675eb9c804d17a7cea71a47b8c7c30f55c046e43a95`,
  and directive strings `ev_5ba1ecb16b1ae4455fb76c2401e248e544184792eae7e8559406fc7ac33b4ec6`,
  `ev_d043adfed322fcd41ba2bae6d7f0f91c4571cff57d98eecdfc0c522d2a58d188`,
  `ev_2e44b719f3fb0a3551d69713f0d8785ce5d07621a1acaa17a90775418c59121e`.
- `0x12DD300` (this = ini object) handles lines starting with `.`; after the dot it string-compares (`dword_1AC4894`, inferred strncmp) against `include ` (8), `include? ` (9) and `include-all ` (12). Other text logs "Did not understand INI processor instruction '%s'". `.include-all` logs ".include-all '%s': directory does not exist" if the directory is missing and otherwise loads each listed file via `0x12DCE00`; a failing file aborts it. `.include?` dispatches through gate `0x12B78F0`: a false gate skips the loader and succeeds; a true gate invokes `0x12DCE00` and propagates its result. Since a `_wstat64i32` error (including not-found at check time) yields a false gate, that case skips successfully; this is not a reliable existence guarantee, and loader failure on the true-gate path still fails the directive. See Round 10 for the predicate and CRT return-value source. The only caller of ini constructor `0x12DAD70` seen is hotfix `0x386D90`; other ini users use other paths (scope: IDA xrefs).
- `0x38B310` (the asset-path reconfigure, this = `dword_1DFFFD4`) callers: `ClientApplicationInitialize` (0x306D77), `0x3865C0` and `0x9B2F10` (called from Login_PickBackgroundZone, AppMode_LookingGlass_Initialize, ReplayReader_Initialize).
- In `0x9B2F10`, the call to `0x38B310` is at raw `0x9B301A`; it follows
  the call to `0x12CCF80` on the straight-line continuation, without a
  preceding return-value test. A null global VA `0x1E46784` takes a
  diagnostic path first and is reloaded if that call returns; this does not
  guarantee that it is nonnull. The `this+0x2F0` check at `0x9B301F` occurs
  after reconfiguration, not before it. This establishes only the normal
  returning control path, not helper success or runtime reachability.
- `0x3865C0` is called from `0x386430`. It passes two local arrays through
  `0x412FC0`, then calls `0x413960` against `bin\`, `\clientdb.sd2`, and
  `components\`. `0x413960` scans two arrays of 32-byte records using
  `0x12B9D60`; it is not itself a directory enumerator, and the upstream
  record-building/source path is not fully traced. A cvar byte read by
  `mov eax,[0x1E4C2FC]; mov al,[eax+0x40]` at raw `0x38673D..0x386745` gates
  the block containing `0x38B310`, conditional helper `0x309190`, and
  follow-on state/vtable updates through raw `0x38679E`; those later operations
  have their own predicates. When the byte is zero, control branches to the
  skip log at `0x3867A0` and rejoins at `0x3867B2`, bypassing that block, not
  the rest of the routine. Common-path bookkeeping continues to a
  `LastHotfixLevel` registry-write attempt and the applied-level log at raw
  `0x386888`.
- Raw `0x386813..0x386829` formats `"%s-%u/%u"` and passes value name
  `"LastHotfixLevel"` to `0x389760`; `0x30F5F0` calls `RegSetValueExA` with
  type 3 (`REG_BINARY`). The caller does not check the setter result, so
  successful persistence is not established; the subkey is unresolved.
- RTTI strings exist for `tsAssetDB`, `fsAssetDB`, and `tfAssetDB` (slSingleton). The initial bounded IDA xref queries at the `tsAssetDB`/`fsAssetDB` type-descriptor offsets returned no references, so that pass did not locate their vtables. A later Ghidra RTTI-layout follow-up found candidate `tsAssetDB`/`fsAssetDB` hierarchy records and two associated vftables; see Round 13. `tfAssetDB` remains unresolved. "AssetDB search paths" is logged by `0x1318400`.
- `0x3289D0` (Twitch worker) is called from `ClientApplicationBootstrap` (0x2EB216) and `ClientApplicationRunLoop` (0x309B08), i.e. it is polled per frame by RunLoop. Config cvars `twitchtv_username/password/authkey/width/height`, console command `twitch_auth`. A hardcoded client-ID-like string exists at 0x1B41BD8 (not reproduced). API endpoints were not recovered (the TTV SDK is imported).

**Interpreted**: The `\clientdb.sd2` literal is matched against prepared
records; this evidence alone does not establish that the file is opened or
reloaded. The cited evidence also does not establish a direct edge from
downloader `0x386D90` to `0x3865C0`.

**Unresolved**: the AssetDB on-disk format and file-open routines; `tfAssetDB` vtable; runtime outcomes if the file changes between status check and open; the `+0x40` cvar byte's meaning and runtime effect beyond the observed zero/nonzero branch; the source/meaning of the `0x413960` records; the registry subkey and write success for `LastHotfixLevel`; any downloader-to-reconfiguration sequencing. Candidate `tsAssetDB`/`fsAssetDB` vtables are recorded in Round 13, but their broader virtual-method roles remain unknown.
## Round 10: directory resolver, `.include?`, engine start

**Observed**
- `0x1319520(this=dword_1DFFF5C, out vector, name)` reads the ordinary list (this+8): converts `/` to `\`, a leading `!` marks the name as already absolute (stripped, returned as-is); otherwise it joins each root with `name`, converts UTF-8 to UTF-16 (code page 65001), calls an inferred GetFileAttributesW and keeps entries that are directories (attr 0x10). Guarded by the lock at this+24. Callers: `0xEE5030`, `0xEE5790` and `0xF07FD6` (with "engine/autodetect" at 0xF07FD0; that caller passes results to a helper that reads `*.cfg` and updates 36-byte records).
- `0x12B78F0` (the `.include?` gate): converts the UTF-8 name to UTF-16 (code page 65001) and calls the `_wstat64i32` import at IAT VA `0x1AC4714`. At raw `0x12B793C`, the gate returns true only when that call returns zero and the tested dword has bit `0x4000` clear; any nonzero result or set bit returns false. The dword starts at stat-buffer `+6`; under a compatible MSVC CRT layout, this is `st_mode` and the bit is `_S_IFDIR`, as detailed in `StartupConfig.md`. Thus the true branch indicates a successful non-directory stat under that assumption, not necessarily a regular file. Stat failure skips successfully, and the later loader can still fail to open the path.
- `0xE54BF0` (oEngineSystem vtable slot 0, no direct xrefs because it is virtual) is the engine start routine: it logs "Operating System", "Total usable system memory", "Memory constrained mode", "Cinematic mode", "--- Initialization ---", "Initializing Main Window", queries monitors (inferred EnumDisplayDevices/EnumDisplaySettings), sets up window size at this+312..340, requires a windowing callback ("Required windowing callback not set"), then "--- Finished Initialization (%.2f seconds) ---".

**Interpreted**: the dispatcher skips on any `_wstat64i32` error, including not-found at check time; under the compatible CRT layout it also skips a directory. The later open means this is not a reliable existence guarantee.

**Unresolved**: AssetDB on-disk format; `tfAssetDB` vtable and broader roles of the candidate `tsAssetDB`/`fsAssetDB` vtables; the meaning of candidate records and their ultimate application after the expanded `*.cfg` collection returns to `0xF07FFB` (its only caller, in undefined code, is not decompiled). The `0x1361890` block does copy candidates into a vector and later iterates a collection. Negative claims are limited to the bounded IDA xref searches.
## Round 11: cfg/list expander, ini loader, oEngineSystem vtable

**Observed**
- `0x1361890` (`__fastcall`-like: ecx = input string vector, edx = output; stack arg = scratch) iterates a vector of strings, expands each through `0x12B6C60` (the same directory/wildcard enumerator used by `.include-all`; it uses MSVCR120 CRT imports `_wfindfirst64i32`, `_wfindnext64i32`, and `_findclose`, not direct Win32 FindFirstFile APIs; see StartupConfig round 5), then calls `0x12BBEC0` to compose candidate paths in local scratch and copies a composed candidate into a vector slot at raw `0x13619E2`. Later in the same block, a collection is counted and iterated; each indexed item reaches a direct call at raw `0x1361AF8`, whose target is raw `0x12BB660`. The record semantics and ultimate application use after return to `0xF07FFB` remain unresolved. This is a `*.cfg` file-list/glob expansion block, not evidence of `.pak` handling. IDA would not decompile it, so this comes from disassembly. Its only caller is the undefined region at `0xF07FFB` (outputs to object+0xC0/+0xCC; the same function that calls `0x1319520` with `engine/autodetect`).
- `0x12DCE00` (ini file loader used by `.include`/`.include?`): returns false with a logged message if the name is empty, the open through `0x12BB660` fails, or the parsed content cannot be read (`0x12DB5D0`); otherwise it walks a section map (red-black tree) and merges each key/value into the target ini object (`this`), logging a message per key that cannot be inserted. In `.include?`, a false gate bypasses this loader; a true gate invokes it and propagates failure. A stat failure, including not-found at check time, is skipped successfully; a later open failure on the true-gate path is not.
- The loader constructs a child config, sets its `+0x10` to the parent receiver,
  copies the parent's `+0x0C` to the child at raw `0x12DCEE8`, and copies the
  passed name to child `+0`. After `0x12BB660` returns nonzero it calls
  `0x12DB5D0` at raw `0x12DCF29`; a zero status propagates through
  `0x12DCF53`. Thus the recursion guard below does not prevent that earlier
  open/read helper call.
- In `0x12DB5D0`, a null receiver `+0x0C` is replaced by a local initially
  empty vector at raw `0x12DB61B–0x12DB625`. For a nonempty `+0` name,
  existing entries are compared via IAT VA `0x1AC48A8` at raw `0x12DB688`
  (the pinned PE import is `MSVCR120.dll!_stricmp`; see `StartupConfig.md`).
  A zero comparison logs `Recursively included '%s'. Stack follows:` (string
  raw `0x1855C0C`) at `0x12DB6BF`, logs entries via `0x12DB6EA`, and returns
  zero at `0x12DB6F9–0x12DB6FE` before parsing. Otherwise, a nonempty name
  is pushed at `0x12DB70B`, then parsing is called at `0x12DB715`. On normal
  return, the last entry is removed only if helper `0x322E40` tests true at
  `0x12DB73C–0x12DB751`; a locally installed vector is cleared from `+0x0C`
  at `0x12DB758–0x12DB760`. This establishes comparisons of stored strings,
  not canonical filesystem identity, hardlink handling, concurrency, or
  runtime execution; live import binding, locale, and exceptional cleanup
  remain unobserved.
- Shared reader `0x12BB660` has a zero-size success path: after a nonnull
  open and successful status call, size zero branches at `0x12BB71D` to
  the cleanup path, sets its result byte to 1, and returns it without the
  nonempty read (`0x12BB79F–0x12BB7B9`). In caller `0xEE4D10`, that
  nonzero result makes `sete bl` clear the failure flag; on normal cleanup
  continuation the caller takes its parser path at `0xEE4DEB` instead of
  the read-failure diagnostic branch (`0xEE4D74–0xEE4D82`,
  `0xEE4DCD–0xEE4DF3`). This is conditional static flow: it does not
  establish an empty file at runtime, parser success, or subsequent effects.
- oEngineSystem constructor is `0xE4DFA0` (sole code xref `0xE4E6E3` in `0xE4E660`, which has no xrefs). The vtable is at file offset `0x187682C` / VA `0x1C77C2C` (slot 0 = `0xE54BF0`, slot +0x20 = `0xE55990`, slot -1 = `0x1CD439C`, likely RTTI locator); only code reference to the vtable VA is `0xE4DFDE`. Byte search for the slot-0 pointer (`F0 57 25 01`) found exactly one match.
- `dword_1E60EA4` has 424 data xrefs. Among them I scanned for `call [reg]` (slot 0) within 8 instructions: only `0xF54DAF/0xF54DFB`, which act on another object, so no slot-0 call on `[dword_1E60EA4]` was found. RunLoop uses slot +0x20 (0x3099DB); `0x3073F3` uses +0x54.

**Interpreted**: slot 0 is probably invoked through a different register path or a helper (e.g. via `0xE4E660` chain); unproven.

**Unresolved**: AssetDB on-disk format and fs/ts/tfAssetDB vtables (no constructor located; scoped to RTTI string/IDA xref search). The generic AssetDB `.pak` open path is not identified; the `0x1361890` `*.cfg` expander is not evidence for it.

## Round 12: ordinary search-root consumer boundary

**Observed**
- Ghidra pseudocode for VA `0x12E5C30` (raw `0xEE5030`) calls the directory resolver at VA `0x171A120` with `engine/shadermodules`. It appends `.shdmod` to each returned path and checks candidates with `_wstat64i32`; after the search loop it passes the selected name to `0x12E5910`. The containing function's purpose beyond this static sequence is not inferred.
- `0x12E5910` logs `LoadShaderModule`, calls `0x16BC260` on the selected name, then validates and parses the loaded blob through helper calls including `0x12E5420`. In `0x16BC260`, the candidate path and static `"rb"` string are passed to `0x16BAC30`, the previously mapped `_wfopen` wrapper. The routine uses `_fileno`/`fstat64`, reads the reported file size with `fread`, terminates the blob buffer, and closes the file.
- Ghidra's direct-caller query for `0x171A120` returns `0x12E5C30`, `0x12E6390`, and `0x1308500`; caller discovery remains unknown. The second caller, `0x12E6390` (raw `0xEE5790`), logs `Loading shader modules` and calls the resolver with the same `engine/shadermodules` string. Its no-directory branch logs a shader-module-directory warning. Its later enumeration and file-open path are traced below.
- The third caller, `0x1308500` (raw `0xF07900`), calls the resolver with `engine/autodetect` and passes its result to `0x1361890` at raw `0xF07FFB`. That helper enumerates `*.cfg`, reads candidate files through `0x12BB660`, and parses records as detailed in `StartupConfig.md` Round 11. This is distinct from the shader-module path and is not evidence of an AssetDB file reader.

The second shader caller enumerates each resolved directory through
`0x12B6A00`, which separates child directories from files; it searches
each child directory for `*.shdmod` at `0xEE5BFB` rather than using the
root's file-results vector (`0xEE5A19–0xEE5C14`). A case-insensitive
lookup skips existing keys (`0xEE5F20–0xEE5F84`). For a new candidate,
`0xEE6201` calls the same loader `0xEE4D10`; a false result triggers
record destruction and removal (`0xEE6206–0xEE622D`). The loader calls
the shared reader `0x12BB660` at `0xEE4D74`, then passes the blob
pointer and length to `0x12ED1C0` (`0xEE4DFD–0xEE4E10`). A zero
length makes that parser return false (`0x12ED218–0x12ED22A`). Actual
directory contents, enumeration order, successful reading, and parsing
remain unobserved.

For nonempty input, `0x12ED1C0` passes the blob pointer and length to
`0x13632F0`, then passes that helper's returned buffer to `0x1364780`.
The latter overwrites the last converted-buffer byte with zero
(`0x13647B7–0x13647C1`); `0x1364220` also writes through a
converted-buffer cursor. The loader reloads its blob pointer and length
before the 64-bit calculation at `0xEE4E3E–0xEE4E51`. These observations
do not prove the original blob immutable: live allocator targets, buffer
aliasing, indirect effects, and bounds are not established.

**Interpreted**: Two observed callers in the shader-module subsystem use the ordinary search-root resolver and can reach the same `.shdmod` loader. The `engine/autodetect` caller is a separate data-processing route. These results do not show an AssetDB database-file read or generic `.pak` path.

**Unresolved**: Whether any caller of the resolver uses the AssetDB list at `this+0x10` for database-file lookup; AssetDB file format and generic AssetDB reader remain unidentified. The search results for the decorated `CacheAnimationNetwork` string do not resolve a procedure: Ghidra found one string and no start-address references, while its procedure inventory returned no name match; these searches are bounded to Ghidra's reported inventories and are not proof of absence.

Evidence: caller mapping `ev_b26819491bd9eab02b2665350e7ed5a34bf240ba5c035e0d2c18aea15022d3a7`; resolver callers `ev_6459b3fd2570bdebecd483e327267101651487adc43205bc77a3cda3df11d488`; first caller, loader, and blob-reader pseudocode `ev_b8cd10548152bf873678b6dc78d9e0617d96665ccc51ac874dda905b0cbdec01`, `ev_0604db2d31b13b3d88a40161ed61c2d3e0490058f39bf2498ed20c6217d60a2c`, and `ev_259cfb676c8973696dd8b5a6a9885938c5084d564ea2afed4f61324ad128e37f`; second caller analysis and pseudocode `ev_cd6ff8a194835b750b8667ce8952d24f74cc76863bce6d87c99085f20395301f` and `ev_5a47b25fabb16abb360747ec18746508e9011bdc9fb2ee99dbb1ab4c97c6e3f8`; `engine/shadermodules` string `ev_74b4d35bd0ca2c39cb03f8d0359d447aadd8920cb4b631645c65127bc9b575a8`; `engine/autodetect` caller pseudocode `ev_54e5a07d305df06096b8b3836c826f84c9f4597f8716feb196de86e18a03e0ab`; blob-reader assembly `ev_7d3fe8e9fc2c5a824d1334eb55dffdb061d0fad86ce282964fa849113ce63b22`; `"rb"` bytes `ev_0a50f0fadaaaed85f08d554637afbb0608cf335a83b63b998d4dc9f30bad3198`; `_wfopen` wrapper `ev_24ee727dc002e6285c5913c8b9b1f51add4f42c2948eb4e8f2df171511b21d71`; string search `ev_9554072e5d4f5c061ce55d2877caa96dca273dee3cadfa616e5a641695f753af`; procedure search `ev_4ec615ac987f8679af5697c40cf495d26cc8d568ec8413465804d3682d0ccd1a`; feature trace `ev_28093f2ebc908dc0401e26deafe2ed25241238d7a63f873614b96db679e03e7d`.

### Conditional AssetDB-list resolver

Before the operation switch containing the call to `0x1318C50`, handler
`0xED91D0` checks DWORD `+0x0C` of its second stack argument. When it is
2, the handler optionally calls slot 0 of receiver field `+0x28` with 1,
then clears that field and returns EAX 1 if the call returns, bypassing the
switch and resolver (`0xED9201–0xED923A`). Value 1 instead calls a
diagnostic-shaped target, then reaches the switch if it returns
(`0xED923D–0xED9269`). Field semantics and live indirect targets are unknown.
Constructor `0xED8FB0` installs vtable VA `0x1C799DC` on its receiver;
the file-image slot `+4` at raw `0x18785E0` contains VA `0x12D9DD0`,
selecting handler `0xED91D0` (`0xED8FD6–0xED8FF3`). This conditional
receiver mapping does not identify the handler's separate second argument
or the producer of its `+0x0C` value.

The distinct resolver at raw `0x1318C50` can traverse the manager's
`this+0x10` list. At raw `0xED92A9–0xED92B4`, a caller loads the manager
from global cell VA `0x1DFFF5C` and calls it with an object-derived path or
fallback. On the resolver's list-search branch, it locks `this+0x18`, calls
selector `0x13210B0`, and selects `this+0x10` when the selector returns
nonzero or `this+8` otherwise (`0x1318FE5–0x1318FF4`). It reads the chosen
count and node strings, then forms and tests path candidates. Other branches,
including the leading `!` path and an extension-dependent path, can bypass
this list selection.
Null and empty path arguments also bypass scanning and list selection
(`0x1318CFC–0x1318D07`), reaching `0x1318BB0` with a local three-DWORD
value initialized to `{0, 0, 1}` (`0x1318CD7–0x1318CF2`,
`0x131923F–0x1319248`). The resulting status semantics remain unknown.
For unchanged local values, `0x1318BB0` writes `{0, 0, 1}` to the result
destination; its conditional reference increments are skipped for the two
zero source pointers (`0x1318BE5–0x1318C37`). This branch contains no
direct store to the separately supplied index output; the caller subsequently
reads that output, whose prior value and possible indirect changes are not
established by this trace.
The caller at `0xED928F–0xED92B4` substitutes VA `0x1C5EA68` when its
`+0xC` member is null; the pinned file image at raw `0x185D668` begins with
a NUL byte, so an unchanged fallback takes that empty-path branch. A nonnull
member pointing to an empty string also takes it. Runtime contents and
member semantics remain unknown.
For a nonempty path, the NUL-terminated scan computes a length excluding
the terminator; lengths unsigned greater than `0x200` take a separate
early helper/finalization path, while exactly `0x200` passes this check
(`0x1318D0D–0x1318D21`, `0x131922B–0x131923D`). Input readability and
the result's meaning are unestablished.

On the matching selector path, `0x1321138–0x1321156` copies eight bytes
from the second component, terminates the copy, calls the file-image
`MSVCR120!atoi` IAT slot at VA `0x1AC48D4`, and writes its result through
the output pointer. Assuming normal imported calls and a valid stack cookie,
the match returns `AL=1` independently of that result. At this resolver
call site, the output points to `[ebp-0x8CC]`; `0x1318FF0–0x1318FFE`
selects the list using `AL` and overwrites that local with the selected
count before reading the parsed value. This does not establish how other
callers use the output or what the number means.
After the optional leading `$` or `@`, the eight-byte copy spans relative
positions `+9..+16`. The match checks equality only for `+9..+13`; it has
no character-value comparisons for `+14..+16`, though the preceding
minimum-length test requires those positions to be non-NUL
(`0x13210E9–0x132114D`). These bytes still reach the imported `atoi` call;
their interpretation and live input values remain unknown.
On the successful selector path, its stack argument is an optional output
pointer: if nonnull, the selector writes the adjusted input pointer plus
`0x11` through it (`0x1321158–0x1321161`). The resolver at `0x1318FD7`
passes zero for that argument and therefore skips this write; it still uses
the selector's return to choose a list.

For the extension-dependent branch, raw `0x1318D36–0x1318D61` scans backward
for `\`, `/`, `:`, or `.`. At `0x1318E66–0x1318E7B` the selected character
must be a dot beyond the first input character, and the byte at `[ebp+0x18]`
must be zero; a nonzero byte instead branches to `0x1318F04`. On the zero
path, when the relevant output and vector pointers are nonzero, an indirect
call through file-image IAT VA `0x1AC48A8` compares a vector entry with the
dot suffix at `0x1318EA8` (the import table identifies `_stricmp`). The
nonzero-byte branch at `0x1318F04` instead computes the prefix length and
rejoins the common path at `0x1318D6B`: after its length check and path
construction, a name not beginning with `!` reaches list selection at
`0x1318FBA`. Thus this guard alone does not bypass list selection. The
caller at `0xED92A0–0xED92B4` pushes zero for that byte argument. The
argument's meaning, pointer validity, loaded target and later runtime
outcomes remain unknown.

On the separate leading-`!` branch at `0x1318DA2`, if reached after the
earlier extension handling, the resolver walks the supplied pointer array
and appends each entry to a scratch candidate. Entries longer than `0x40`
bytes are skipped; a combined length of at least `0x441` invokes a
diagnostic before the copy, which still follows if that call returns
(`0x1318DC2–0x1318E1C`). For an entry reaching `0x1318E1E`, a null next
pointer bypasses `0x12B78F0` and finalizes that candidate; otherwise a true
status result finalizes it and a false result advances to the next entry.
Finalization optionally writes `(entry_address - array_base) / 4` and sets
the local value passed to `0x1318BB0` to zero for the null-next case or two
for the status-true case (`0x1318F11–0x1318FB0`). The caller at
`0xED92A3` passes VA `0x1DFFC30` as the array address; its live contents,
the result values' meaning, and filesystem outcomes remain unknown.

On the inspected candidate-test path, `0x1319165` calls `0x12B78F0` with
the constructed path. That helper's `_wstat64i32` result and `0x4000` bit
gate are described in Round 10. A true return accepts the candidate; a
false return advances the search. Another conditional branch at
`0x131914A–0x131915B` can accept without calling the status helper: the
outer traversal's incremented index must equal its saved count, and the next
candidate-list DWORD at `[edi+4]` must be zero. The first predicate is saved
by `setz` at `0x131901C`; the candidate-copy loop exits with CL zero before
the test. This describes the observed count and pointer tests, not a guarantee
that either list is stable or valid. The status check is not evidence that
the selected file is opened.

On ordinary-search acceptance, the resolver writes the selected vector
index through its optional out-pointer (`0x1319187–0x1319194`); this is not
a file handle. The caller at `0xED92B4` reads that index at `0xED92C4`. A
nonzero index first triggers `0x1319290`, which lazily applies the same status
gate when result field `+8` is zero and returns whether that field is 2. A
passing index 1 takes a separate call to `0xED8D60`; other passing indices
take the result-copy path. No-match initialization, indirect callees and
downstream opening are not established by this trace.
If the index is nonzero and `0x1319290` returns false, the caller invokes
a diagnostic, writes 4 to output `+0x0C`, and branches to the common
continuation (`0xED92D0–0xED9303`), assuming the diagnostic returns.
An index of zero bypasses that helper and reaches the result-copy path.

After `0xED8D60` returns on the index-1 path, the caller stores its EAX at
object `+0x28` and writes 3 to output `+0xC` without testing EAX
(`0xED933D–0xED9350`). The status write alone therefore does not prove a
non-null return or successful allocation. The callee's allocation-null path
has additional calls and a later read through the zero-derived object
pointer before its return; that path reaching the caller is not established.

For the index-1 callee, a separate read-only check of the active sample
(SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`)
shows `0xED8D60` requesting `0x1C` bytes and initializing fields including
the file-image vptr VA `0x1C799F4` and WORD `+0x18 = 1` when allocation
is non-null (`0xED8D8D–0xED8DD1`). The null branch continues with a zero
object pointer; after intervening calls, the routine passes the derived
address `object+8` to `0xEDA860` and reads `object+0xC`
(`0xED8E48–0xED8E78`). Further paths call indirect slots `+0x20`,
`+0x1C`, or `+0x18` on a receiver obtained through global VA `0x1DFE970`
and conditionally store results at an address derived from that
`object+0xC` field (`0xED8E7D–0xED8EF5`). These static observations do
not identify the live indirect targets, establish a file open or format,
or demonstrate allocation failure at runtime.

More precisely, if the low byte of `arg_0` is nonzero, the code calls slot
`+0x44` through global VA `0x1DFE970` and calls slot `+0x20` on the returned
receiver with `&arg_0`, the saved helper result and zero. If the low 24 bits
of `arg_0` after that call are not `0xFFFFFF`, it stores the full value at
`[EDI-0x50]` and calls slot `+0x1C` on a newly obtained receiver
(`0xED8E74–0xED8EC2`). Independently, the following field test calls slot
`+0x18` when the low 24 bits at `[EDI-0x50]` equal `0xFFFFFF`, and stores
the DWORD read from the returned pointer there (`0xED8EC5–0xED8EF5`).
Indirect side effects can affect the latter test; the three accessor calls
are not proven to return the same receiver. IDA instructions and matching
sample bytes support these conditions, not their live outcomes.

The file-image vptr at global VA `0x1DFE970` is `0x1C7870C`; its slot
`+0x44` holds VA `0x1296F60` (raw `0xE96360`), whose body returns the
DWORD at VA `0x1DE0604`. That cell initially holds VA `0x1E73230`, whose
virtual-only object is initialized with vptr `0x1C7927C` at raw `0xED0BD5`.
Separately, the code at `0xED1825–0xED1840` can store a constructed
receiver with vptr `0x1C7A618` at that cell. These are candidate states,
not proof that any of the accessor calls above uses either one.

The first candidate table's slot `+0x1C` points to raw `0xED0F70`, which
returns false. The second points to `0xF60820`: after checks on its
receiver and lookup result, and checks excluding leading `$` and `@`, this
body calls the path resolver at `0xF608E6` and `0x131B380` at `0xF60962`.
The latter calls `0x131C3C0`, and conditionally calls `0x131A5C0`
(`0x131B3E4–0x131B480`). This is a candidate route into provider processing,
not proof of an open or of the live receiver. Downstream indirect calls and
filesystem effects remain unresolved.

If the initial receiver byte is nonzero, the first `0xF74890` result and
its `+0x18` are nonzero, the byte remains nonzero, and the second lookup
returns null, `0xF6088F` selects VA `0x1B63C2B`, an empty string in the
file image (raw `0x176282B`). The `$` and `@` checks then fall through
(`0xF608A3–0xF608AF`). If the intervening calls return and the byte remains
zero, the resolver takes its empty-path branch to the `{0, 0, 1}` local
result described above. The two lookup results need not be equal; no file
open or runtime provider outcome follows from this static path.

After `0x131C3C0`, `0x131B380` tests the returned flag byte: zero takes
the enqueue-and-return path, while nonzero reaches `0x131A5C0`. Its first
return of 0 or 1 exits; 2 or 3 trigger an indirect slot `+0xC` call before
another `0x131A5C0` call, and other values also repeat the call
(`0x131B3E4–0x131B488`). Within `0x131A5C0`, the instruction at
`0x131A8E9` calls slot `+4` of the receiver loaded from the record's first
DWORD, with record `+0x1C` and two local addresses. That target and its
effects are unknown; this trace does not establish a file open or read.
When record `+0x50` is zero, `0x131A686` skips the preceding range-processing
block and joins the `0x131A490` call. If that helper and any diagnostic
return normally, execution still reaches the indirect provider call at
`0x131A8E9` (`0x131A889–0x131A8E9`). The caller at `0x131B452` stores
1 to record byte `+0x22` before entering this routine, but the intervening
helper's effects and the live provider target remain unknown.

Before that test, `0x131B3DA` ORs the byte with `[ESI+4]` and passes its
address to `0x131C3C0`. If it is zero afterward, `0x131B3F1–0x131B416`
passes the callee's return without a null test to queue helper `0x12CE310`,
using receiver `EDI+0xD8+index*0x18`, calls an unresolved IAT target with
`[EDI+0x1D0]`, and returns the saved value if calls return. The helper
increments queue `+0x10`, allocates a node, exchanges a tagged pair with
`lock cmpxchg8b`, and stores the value and link (`0x12CE32A–0x12CE3ED`).
Its null-allocation branch reaches a write through zero; successful enqueue
and runtime execution are not established.

Before those indirect calls, `0xED8DE5–0xED8DF6` selects either the
nonzero pointer read from the text-wrapper result or a constant fallback,
passes it in ECX to `0xDD87A0`, and saves EAX for later use. The helper
scans the NUL-terminated input and searches backward for a dot, excluding
the first character. If found, its offset is used; otherwise the full
length is used (`0xDD87B5–0xDD8809`). It passes that count, input pointer,
and a stack buffer through IAT VA `0x1AC486C`, writes a zero at buffer plus count,
and passes the buffer and a constant address to `0xDD89B0`
(`0xDD880A–0xDD8830`). This body does not establish a file open, the
loaded call target, a bound on the input length, or the live outcome.
`0xDD89B0` obtains two pointers through helpers and calls through IAT VA
`0x1AC49B0` with the second pointer, `0xFFFF`, its first argument, and the
address of its second argument. If that result is `-1`, it returns
constant VA `0x1BD9820` after other calls. Otherwise, it checks the
32-bit sum of the result, one, and a cursor at the first pointer's
`+0x10000`; if the sum is at least `0x10000` unsigned, it resets the
cursor to zero. It copies bytes from the second pointer through the
terminating zero to the resulting cursor position, then adds the result
plus one to the cursor and returns that position after further calls
(`0xDD8A2B–0xDD8B22`). The result's relationship to the copied
length, pointer validity, concurrent use and runtime behavior are unknown.
REA's PE import parser identifies the file-image IAT entries as
`MSVCR120.dll!strncpy` and `MSVCR120.dll!_vsnprintf`, respectively
(evidence `ev_b8bc84aa2f47b3d934d4c52bdf772548ade743a5b74a34e55d5a7b9183eff681`).
This import metadata does not observe the loaded IAT or execution.

The called `0xEDA860` compares its argument against the range described by
receiver `+0/+4`, and calls `0xEDAA90` if receiver `+4` equals `+8`.
After reloading `+4`, it conditionally calls `0xEDE900` with either the
original argument or an address derived from the receiver's current
`+0` and a `0x54`-byte stride. It then adds `0x54` to receiver `+4`
(`0xEDA885–0xEDA8FA`). The helper's direct body has no file-open call;
its callees and the meaning of the elements remain unresolved.
`0xEDE900` copies selected DWORDs and bytes from its argument to the
receiver, calling `0x659660` with their respective `+8` addresses between
the initial and remaining copies (`0xEDE900–0xEDE9CA`). Its direct body
does not identify a file-open operation; the helper's effects and field
meanings remain unknown.
`0x659660` clears receiver `+0/+4/+8`, computes a value from the first two
source DWORDs, and calls `0x659390`. If its `AL` is nonzero, the helper
calls `0x659530` using source-derived values and stores the result at
receiver `+4` (`0x65968B–0x6596E4`). Source contents and ownership are
not established.
`0x659390` clears the same three receiver fields and returns `AL=0` for
zero input. For input above unsigned `0x35E50D7` it calls an indirect
target; if that returns, it multiplies the then-current `EAX` by `0x4C`
and passes the low DWORD to `0x12B7FB0`. A non-null result is stored at
receiver `+0/+4`, with result plus the product at `+8`, and returns
`AL=1`; a null result calls another indirect target followed by `int3`
(`0x659393–0x6593F3`). Indirect effects, allocation outcomes and runtime
execution remain unknown.
`0x659530` copies `0x4C` bytes per iteration and advances source and
destination by `0x4C` until the source equals the end pointer
(`0x659530–0x659586`). A zero destination skips the current copy, but
the pointer is still advanced before a possible next iteration. Range
validity, termination and element semantics are unobserved.
`0xEDAA90` calculates from receiver `+0/+4/+8`; if the calculated
available count is below one, it computes a candidate count and calls
`0xEDACC0` on one of two arithmetic branches
(`0xEDAA91–0xEDAB1F`). A bounds-related branch calls an indirect target
before continuing, if that target returns (`0xEDAACD–0xEDAADF`).
For valid nonnegative, bounded range differences, let `used` and `capacity`
be the respective byte differences divided by `0x54`, and let
`M = 0x30C30C3`. When `M - floor(capacity/2) >= capacity`, the requested
count is `max(used+1, capacity+floor(capacity/2))`; otherwise it is
`used+1` (`0xEDAAF3–0xEDAB18`). These interpretations require valid
ranges and, if the indirect bounds call is reached and returns, preserved
state; wraparound and indirect effects are not characterized.
Allocation, relocation and the indirect target's effects remain to be
established in the callees.
`0xEDACC0` requests `count * 0x54` bytes from `0x12B7FB0` for nonzero
counts up to `0x30C30C3`. A larger count or null allocation calls an
indirect target; if it returns, execution continues with the locally
held allocation pointer (`0xEDACED–0xEDAD1C`). It then passes the old
range and that pointer to `0xEDEA10`, conditionally calls `0xEDE150` and
`0x12C8D60` for the old `+0` pointer, and updates receiver `+0/+4/+8`
(`0xEDAD23–0xEDAD7C`). The invoked helpers' effects, allocation
outcomes and actual relocation are not established.
`0xEDE150` traverses the old range in `0x54`-byte steps. When an
element's `+8` DWORD is nonzero, it calls `0x12C8D60` with that value
and, if the call returns, clears element `+8/+0xC/+0x10`
(`0xEDE150–0xEDE18B`). Null element `+8` skips the clear and call.
Range validity, aliasing and runtime release outcomes are unknown.
`0xEDEA10` loops from its `ECX` source toward `EDX` in `0x54`-byte
steps, conditionally calling `0xEDE900` with the current source and stack
destination, then advances the destination by `0x54` as well
(`0xEDEA3B–0xEDEA74`). A zero destination skips the current call but is
still advanced; a later iteration can therefore call through a
zero-derived address. Range validity, termination and runtime effects
remain unknown.

On the passing nonzero, non-1 index path, raw `0xED935C–0xED9364` copies
the local three-DWORD result to the consumer at `ESI+0x1C` through
`0x393B30`. For each of its first two differing fields the helper releases
the old value and, for a non-null new value, atomically increments the DWORD
at pointer-minus-four; it copies the third DWORD directly. A zero index also
branches to this copy without that status check, but its result initialization
is unresolved. Neither the record's field meanings nor a later file open are
established.

On a separate case path in that method, `0xED9540–0xED954A` passes the same
object member `+0x1C` to `0x1319290`. When record `+8` is zero, the helper
uses record `+4` (or a fallback) as the status-check name and caches 1 or 2
at `+8`; it returns true only for 2. A true result takes the output
`+0x0C = 3` path and false takes `+0x0C = 4`, subject to intervening
diagnostic calls returning. The copy and read are separate cases, not proven
sequential invocations, and the status check does not establish a file open.
The switch at `0xED925C–0xED9269` selects the status-containing case for
argument 2; argument 1 selects the resolver-copy case. In case 2, null
values at the two fields of the structure addressed by `[EBX]` lead to
the status call (`0xED9457–0xED9471`); `EBX` comes from `[EBP+0x0C]`.
The structure's provenance and field meanings remain unknown.

The selector optionally skips a leading `$` or `@`, requires at least
`0x11` remaining characters, a separator at index 8, matching bytes at
indices 0–4 and 9–13, and `000` at indices 5–7. Its meaning and runtime
inputs remain unknown. This static consumer does not establish a database
file open, its format, or a connection to the candidate RTTI objects below.
IDA pseudocode was checked against pinned-image instructions; the on-disk
manager cell is zero and its live value is unobserved.

## Round 13: AssetDB RTTI and candidate vftables

**Observed**
- Ghidra reads at VAs `0x1E334B8` and `0x1E334D0` contain decorated names `.?AVtsAssetDB@@` and `.?AVfsAssetDB@@` following the same type-descriptor header bytes. The 192-byte data region at `0x1CD99C0` contains pointer/count records consistent with MSVC-style base-class and class-hierarchy metadata: candidate hierarchy records at `0x1CD9A00` and `0x1CD9A4C` have counts 3 and 2, respectively, and their referenced arrays include descriptors associated with the two named types. This structure interpretation is inferred from the bytes and pointers; it has not been validated against a formal RTTI parser.
- Candidate complete-object-locator records at `0x1CD9A10` and `0x1CD9A5C` point to the respective `tsAssetDB` and `fsAssetDB` type descriptors and hierarchy records. Ghidra xrefs show those locator addresses stored immediately before candidate vftable starts `0x1C7C298` and `0x1C7C2A0`. The 80-byte table region at `0x1C7C280` contains these locator pointers, followed by function pointers `0x14B3AD0` and `0x14C00B0` at the candidate table starts; the direct raw IDA read at file offset `0x187AE80` matched those bytes.
- The same region contains a separate candidate vftable at `0x1C7C284`, preceded by locator pointer `0x1CD99A4`. Its candidate locator points to a decorated type name `.?AV?$_Ref_count@VComponentDef@vcs@@@std@@`, not either AssetDB type; instructions at `0x14B0788` and `0x14B0809` store this separate table address. Do not attribute its entries to `tsAssetDB` or `fsAssetDB`.
- Decoded instructions store `0x1C7C298` into object fields at `0x14B3A12` and `0x14B3B5D`, and store `0x1C7C2A0` at `0x14B39B9`, `0x14B3D37`, `0x14C00D3`, and `0x1721A9C`. Ghidra pseudocode for `0x14B3990` and `0x1721A70` shows object initialization around the respective table stores, consistent with constructor roles; this remains static evidence and does not establish runtime reachability or object lifetimes.
- In `0x14B3990`, Ghidra pseudocode shows an initial `fsAssetDB::vftable` store, initialization of fields, assignment of a static pointer `DAT_01E4B190`, then a `tsAssetDB::vftable` store and several helper calls. `0x1721A70` initializes fields, stores `fsAssetDB::vftable`, and assigns the same static pointer. These functions support the candidate class attribution and a singleton-like global use, but do not reveal an AssetDB file-open/read operation.
- The separate table at `0x1C7C284` is further associated by Ghidra pseudocode with `std::_Ref_count<vcs::ComponentDef>` initialization in `0x14B0730` and `0x14B07F0`; this supports keeping that candidate distinct from the AssetDB tables. Ghidra's decompiler labels are not original source.
- Ghidra pseudocode for `0x14B3AD0` and `0x14C00B0` shows each wrapper calling `0x14B3B30` or `0x14C00D0`, then conditionally calling `0x16C9960` when the low bit of its byte argument is set. In `0x14B3B30`, the decompiler labels an initial vptr store `tsAssetDB::vftable` and, on a cleanup branch, a later store `fsAssetDB::vftable`; `0x14C00D0` also stores `fsAssetDB::vftable`. This order is consistent with staged derived/base cleanup, but the decompiler labels and Ghidra's terminal-call flag do not prove source-level destructor semantics or runtime execution.
- In the pinned file, the `0x14B3AD0` wrapper's raw instructions
  `0x10B2EDB–0x10B2EEC` test argument bit 0, conditionally call raw
  `0x12C8D60`, then return the saved receiver in EAX without testing the
  callee's return value. The callee's side effects remain unestablished.
- The initial IDA queries at flat offsets `0x1A318B8` and `0x1A318D0` returned no xrefs to the two type descriptors. Those bounded negative results remain valid for that IDA query; the later Ghidra structure/xref evidence is a separate discovery route. No matching vtable was established for `tfAssetDB`.

**Interpreted**: If the pointer/count records are parsed as MSVC RTTI, they are consistent with `tsAssetDB` deriving from `fsAssetDB`, with two corresponding vftables. The pseudocode's conditional `tsAssetDB::vftable` to `fsAssetDB::vftable` transition supports that interpretation. The evidence still does not identify the database reader, format, or semantic roles of other virtual methods.

**Unresolved**: Formal validation of the RTTI record layout and inheritance relationship; the identities and behaviors of the vtable methods beyond the first slots; `tfAssetDB`'s hierarchy; and the AssetDB on-disk format and generic database-file open/read path.

Evidence: type-descriptor bytes `ev_31dc6923e17f4b128f54b1bec08c823e58e62baee2baa7d902ae2ff4137a75bb`, `ev_27e17ff886f3f66d087fc27b59539a5d962ba7e61b5bcd20ea3eae6d9ed4b731`; hierarchy region `ev_9ed6dc20ea282e0c584bfcf2297f5e3451062ba95306769daef40927004f55b4`; candidate hierarchy xrefs `ev_55c6ca0bcf827d771e058034c0c82bcec3332f3b64edebaa470dd9c0810fe8a9`, `ev_4c7961a3e0dcc65b82cb6ff25722ea85b9c78917d6e97d120590bfd07b9460e5`, `ev_1eeabe57286abe29bac68402639d3ea1c3a834912077c4309a34dde81409c4a0`, `ev_572e12eb73ddd3b5e217840910ff2e117f3fba268511609821f0a815412d85fa`; candidate locator references `ev_6c47c85cf82964514a38a7417d694fa466321d8333ec921f93f1c77c635adf57`, `ev_a1781946d5b831b9e33b40e1bcafe93886b6a73148c70d85f1a156dcc02f3be6`; vftable references `ev_f5148ebf247af193e4f0e57059fe90b8941e7ca928f5098b88a249f06c4a4248`, `ev_3a3e6263f4cadc4776b9bd5762d4cdbb147277e875f355a43879a45f2b9f05e5`; pointer-store instructions `ev_a8f7d8f0e46d19b17f3c80609b443013fda3fb6d3bd3756d79d3e5fcd4f28bf4`, `ev_53d58ac85904be616d3ef748285ddb62428854419d4db751e846895dc541dce8`, `ev_69852a41531749b292c88ebf7fdd78c7a0c51510f7b451b3775099060435aee5`, `ev_545198c83d7586a0508ed7d98297fd678029ea9c2c9362979f2cd6e9c503caee`, `ev_0222e22f1a6e12dd65fbb912791cbb7ec2dd2875fdf805aa7b1204cb03142a8a`, `ev_ed9b84a37b132c49906d19484994b19e2fec7f03ea15126cbda7ee17cda28b61`; adjacent refcount locator bytes `ev_895f9e0d361d5741749c204704fb2836ea64179e77c5b77e607d2197321a1212`, descriptor `ev_2fdc3dbad0911bbd908d2a5f46c647b3b292e9225985ce6ddf32defd1677d132`, locator/table xrefs `ev_7680ff0e6578e17834959f026292f630707a18fe92fe7c2c418b2ebbac644a68`, `ev_83f0be7e81d9025deedb7870ba97c993d09d9ca33122c9639f6fb1df44be58f9`, `ev_b8b3e3656543bb0df12227cd5ed9f8214159e9a44c33e758477685a2ed52d932`, and pointer stores `ev_f8022805da7ca35bde39434738fff6d81c9d09579339dd94c4153dc6ce2904a9`, `ev_d380b063728385c2fc52173fa34456c472b4923fb18cb0587b57bb2d763a09cb`; constructor pseudocode `ev_958d89205b46f57b5131b2e7cb58d025b016ee3a20199c38efb25dea3706f426`, `ev_816c418c4080cc5b26644c5d28e9935e226620c596233c9e6c916362615cb5e2`, `ev_9d30a0af991ba4cc0e4b3f26d1fb31a5c82e9c0dae7f49e231fdf46c2f742205`; refcount pseudocode `ev_e75764fc7a960cfa1fb2e4a693706136390b6d5e0f6e6ba09a1471176a797c78`; destructor pseudocode `ev_8cce93e6329fb1b4aa10a5cd1f0b63ec6eb42c76c9462d45ea5a2786a8365079`, `ev_b83f9ad469e35e4557145ae2183ae7ac8e3552a21cbbaf886778a7a1e3bda230`, `ev_d0850d2dce36edba5d7799c1f350b0cada0012e2f0cde24d77495656e6496818`, `ev_d510de8492c140eec03c747198004250b4e36e23f3a6cb599efa964111682d26`; source-offset mapping `ev_6995de858a8bad4637348cb1ed8e0c76e9463146547671c8f1b37cd9f87f3c8d`.