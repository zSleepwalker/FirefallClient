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
  their lookup order and use by a reader are not established by the logging
  routine.

## Unresolved
- The asset DB file format, the code that populates the two lists, and the name-to-file open path. Not decompiled this round.
## Round 7: search roots and file opening (static)

### Observed
- 0x13178B0 (on the AssetDB singleton) gets a base path from `VIBE_LoadBasePathFromSystemWideApi` (0x12B6E90) and passes it to 0x1317810.
- 0x1317810 logs `Setting file search root directory to "%s"`, stores the string at this+0, converts `/` to `\`, and appends a trailing `\` if missing. An empty argument logs an error instead.
- 0x1319520 resolves a relative name to directories. It converts `/` to `\`. If the name starts with `!`, it strips that character and returns a single-entry result without searching. Otherwise it walks the ordinary list (this+8), appends the name to each root, converts the path from UTF-8 to wide, calls GetFileAttributes-like `dword_1AC4318`, and keeps entries whose attributes include the directory bit (0x10). The result is a 3-dword vector, and the list is guarded by a lock at this+24.
- 0x12BA030 `(path, mode)` converts both UTF-8 arguments to wide (code page 65001, 1024 and 256 wide-char buffers) and calls `_wfopen` through IAT `dword_1AC4704`. Callers use modes such as `"wb"`.

### Interpreted
- Loose files are found by joining a root from the ordinary list with the relative name. `!` marks a name that bypasses the search.
- 0x12BA030 is a UTF-8 `fopen`, not an archive reader.

### Unresolved
- The AssetDB database file format and the "AssetDB" list (this+16) population, since 0x1319520 only reads the ordinary list (this+8). Other readers and writers of the lists were not located.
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
- These are static cross-checks only. They do not identify the AssetDB file
  format, show runtime filesystem results, or establish that a different
  AssetDB open path is absent.

## Round 8: search-path writers and asset-path config loader

**Observed**
- `0x1318080` (add AssetDB path, list head this+16, count this+20) has one caller: wrapper `0x38D2B0`, called 4x from `0x38B310`. `0x1318300` (remove from this+16 list) is called from `0x38B310` (loop at 0x38B3DC). `0x1317F80` (remove from this+8 list) is also called from `0x38B310` (0x38B38C).
- `0x1317D00` (add ordinary, this+8) has one caller, wrapper `0xE56BD0`, called from `0xE52370` and `0x10D8A40`. Strings there: "localassets", "Engine", "system".
- `0x38B310` is an asset-path reconfigure routine. On the initializer path, raw `0x306D6B` loads global VA `0x1DFFFD4` into ECX and raw `0x306D77` calls it; the prologue copies ECX to EDI. It separately loads global VA `0x1DFFF5C` for the search-list manager's lock and list operations. It reads config via `0x12DC080` (ini get) for `Preview`, `searchlocalfirst`, `AssetPath` (default `system/assetdb`), `FilePaths`, and `InstallDir` / `Development`; the parsed `AssetPath` value reaches the AssetDB-list add wrapper `0x38D2B0` / `0x1318080`.
- `0x1317AD0` normalises a path (length <= 0x200, appends separator, validates), logging on failure.
- `0x3289D0` is the TwitchTV worker (state `dword_1E6819C`, cases 1..4; strings "TTV_Start failed.", "TTV_Chat_Init failed.", etc.), not an app mode switch.
- Hotfix master ini lines are `.include "%u\%s"` with `hotfix.ini`; section `Hotfix`, key `Download-Path` read after fetch (0x386D90 state 1->2->3->4).

**Interpreted**: The direct path from `AssetPath` (default `system/assetdb`) to the AssetDB-list add route is supported by the observed control flow. Although `0x38B310` also reads `FilePaths`, its direct-call CFG does not establish that `FilePaths` populates the ordinary list; unresolved indirect calls leave that mapping open.

**Unresolved**: on-disk AssetDB format; the `.include` parser inside ini object (0x12DAD70); caller(s) of `0x38B310`; the "AssetDB"/"fsAssetDB" strings were not located this round. Negative claims limited to xrefs IDA reported.

### Ghidra cross-check

- On the pinned sample, Ghidra 12.1.2 decompiles VA `0x78BF10` (raw
  `0x38B310`) clearing the ordinary and AssetDB lists through VA `0x1718B80`
  and `0x1718F00`, then reading `FilePaths.AssetPath` with default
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
- This corroborates the `AssetPath`-to-AssetDB-list route only. It does not
  show `FilePaths` populating the ordinary list, establish runtime list
  contents, or resolve the on-disk format. Ghidra pseudocode and caller
  results are static observations, not runtime behavior.

## Round 9: ini directives, hotfix path, AssetDB RTTI

**Observed**
- Coordinate convention for this round: code addresses are flat IDA/raw file
  offsets. In particular, parser entry `0x12DD300` maps to PE VA `0x16DE900`;
  raw `0x12DC700` is only the preceding routine's short epilogue, not the
  parser entry. The absolute data operands `0x1C80D04`, `0x1C80D10`, and
  `0x1C80D20` are PE VAs; they map to raw `0x187F904`, `0x187F910`, and
  `0x187F920`, where the literals are `include `, `include-all `, and
  `include? ` respectively.
- `0x12DD300` (this = ini object) handles lines starting with `.`; after the dot it string-compares (`dword_1AC4894`, inferred strncmp) against `include ` (8), `include? ` (9) and `include-all ` (12). Other text logs "Did not understand INI processor instruction '%s'". `.include-all` logs ".include-all '%s': directory does not exist" if the directory is missing and otherwise loads each listed file via `0x12DCE00`; a failing file aborts it. `.include?` dispatches through gate `0x12B78F0`: a false gate skips the loader and succeeds; a true gate invokes `0x12DCE00` and propagates its result. Since a `_wstat64i32` error (including not-found at check time) yields a false gate, that case skips successfully; this is not a reliable existence guarantee, and loader failure on the true-gate path still fails the directive. See Round 10 for the predicate and CRT return-value source. The only caller of ini constructor `0x12DAD70` seen is hotfix `0x386D90`; other ini users use other paths (scope: IDA xrefs).
- `0x38B310` (the asset-path reconfigure, this = `dword_1DFFFD4`) callers: `ClientApplicationInitialize` (0x306D77), `0x3865C0` and `0x9B2F10` (called from Login_PickBackgroundZone, AppMode_LookingGlass_Initialize, ReplayReader_Initialize).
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
- RTTI strings exist for `tsAssetDB`, `fsAssetDB`, `tfAssetDB` (slSingleton); no xrefs to their type descriptors were found in IDA, so vtables were not located. "AssetDB search paths" is logged by `0x1318400`.
- `0x3289D0` (Twitch worker) is called from `ClientApplicationBootstrap` (0x2EB216) and `ClientApplicationRunLoop` (0x309B08), i.e. it is polled per frame by RunLoop. Config cvars `twitchtv_username/password/authkey/width/height`, console command `twitch_auth`. A hardcoded client-ID-like string exists at 0x1B41BD8 (not reproduced). API endpoints were not recovered (the TTV SDK is imported).

**Interpreted**: The `\clientdb.sd2` literal is matched against prepared
records; this evidence alone does not establish that the file is opened or
reloaded. The cited evidence also does not establish a direct edge from
downloader `0x386D90` to `0x3865C0`.

**Unresolved**: the AssetDB on-disk format and file-open routines; vtables of fs/ts/tfAssetDB; semantic meaning of the tested `0x4000` field bit and runtime outcomes if the file changes between status check and open; the source/meaning of the `0x413960` records; the registry subkey and write success for `LastHotfixLevel`; any downloader-to-reconfiguration sequencing.
## Round 10: directory resolver, `.include?`, engine start

**Observed**
- `0x1319520(this=dword_1DFFF5C, out vector, name)` reads the ordinary list (this+8): converts `/` to `\`, a leading `!` marks the name as already absolute (stripped, returned as-is); otherwise it joins each root with `name`, converts UTF-8 to UTF-16 (code page 65001), calls an inferred GetFileAttributesW and keeps entries that are directories (attr 0x10). Guarded by the lock at this+24. Callers: `0xEE5030`, `0xEE5790` and `0xF07FD6` (with "engine/autodetect" at 0xF07FD0; that site is a data-loading routine with 36-byte records, not a file-open routine).
- `0x12B78F0` (the `.include?` gate): converts the UTF-8 name to UTF-16 (code page 65001) and calls the `_wstat64i32` import at IAT VA `0x1AC4714`. At raw `0x12B793C`, the gate returns true only when that call returns zero and the tested dword has bit `0x4000` clear; any nonzero result or set bit returns false. Microsoft documents `_wstat64i32` as returning `0` when status is obtained and `-1` on error, including `ENOENT` ([CRT return values](https://learn.microsoft.com/en-us/cpp/c-runtime-library/reference/stat-functions?view=msvc-170)). Thus a stat failure, including not-found at check time, takes the false-gate skip-success path in `0x12DD300`; a zero result with bit `0x4000` set does too. This is not a reliable existence test: the bit's meaning is unresolved, and when the gate is true the later loader can still fail to open the path.
- `0xE54BF0` (oEngineSystem vtable slot 0, no direct xrefs because it is virtual) is the engine start routine: it logs "Operating System", "Total usable system memory", "Memory constrained mode", "Cinematic mode", "--- Initialization ---", "Initializing Main Window", queries monitors (inferred EnumDisplayDevices/EnumDisplaySettings), sets up window size at this+312..340, requires a windowing callback ("Required windowing callback not set"), then "--- Finished Initialization (%.2f seconds) ---".

**Interpreted**: the dispatcher skips on any `_wstat64i32` error, including not-found at check time, but the additional bit gate and later open mean this is not a reliable existence guarantee. The meaning of bit `0x4000` remains unresolved.

**Unresolved**: AssetDB on-disk format; vtables of fs/ts/tfAssetDB; the meaning of candidate records and their ultimate application after the expanded `*.cfg` collection returns to `0xF07FFB` (its only caller, in undefined code, is not decompiled). The `0x1361890` block does copy candidates into a vector and later iterates a collection. Negative claims are limited to IDA xrefs.
## Round 11: cfg/list expander, ini loader, oEngineSystem vtable

**Observed**
- `0x1361890` (`__fastcall`-like: ecx = input string vector, edx = output; stack arg = scratch) iterates a vector of strings, expands each through `0x12B6C60` (the same directory/wildcard enumerator used by `.include-all`; it uses MSVCR120 CRT imports `_wfindfirst64i32`, `_wfindnext64i32`, and `_findclose`, not direct Win32 FindFirstFile APIs; see StartupConfig round 5), then calls `0x12BBEC0` to compose candidate paths in local scratch and copies a composed candidate into a vector slot at raw `0x13619E2`. Later in the same block, a collection is counted and iterated; each indexed item reaches a direct call at raw `0x1361AF8`, whose target is raw `0x12BB660`. The record semantics and ultimate application use after return to `0xF07FFB` remain unresolved. This is a `*.cfg` file-list/glob expansion block, not evidence of `.pak` handling. IDA would not decompile it, so this comes from disassembly. Its only caller is the undefined region at `0xF07FFB` (outputs to object+0xC0/+0xCC; the same function that calls `0x1319520` with `engine/autodetect`).
- `0x12DCE00` (ini file loader used by `.include`/`.include?`): returns false with a logged message if the name is empty, the open through `0x12BB660` fails, or the parsed content cannot be read (`0x12DB5D0`); otherwise it walks a section map (red-black tree) and merges each key/value into the target ini object (`this`), logging a message per key that cannot be inserted. In `.include?`, a false gate bypasses this loader; a true gate invokes it and propagates failure. A stat failure, including not-found at check time, is skipped successfully; a later open failure on the true-gate path is not.
- oEngineSystem constructor is `0xE4DFA0` (sole code xref `0xE4E6E3` in `0xE4E660`, which has no xrefs). The vtable is at file offset `0x187682C` / VA `0x1C77C2C` (slot 0 = `0xE54BF0`, slot +0x20 = `0xE55990`, slot -1 = `0x1CD439C`, likely RTTI locator); only code reference to the vtable VA is `0xE4DFDE`. Byte search for the slot-0 pointer (`F0 57 25 01`) found exactly one match.
- `dword_1E60EA4` has 424 data xrefs. Among them I scanned for `call [reg]` (slot 0) within 8 instructions: only `0xF54DAF/0xF54DFB`, which act on another object, so no slot-0 call on `[dword_1E60EA4]` was found. RunLoop uses slot +0x20 (0x3099DB); `0x3073F3` uses +0x54.

**Interpreted**: slot 0 is probably invoked through a different register path or a helper (e.g. via `0xE4E660` chain); unproven.

**Unresolved**: AssetDB on-disk format and fs/ts/tfAssetDB vtables (no constructor located; scoped to RTTI string/IDA xref search). The generic AssetDB `.pak` open path is not identified; the `0x1361890` `*.cfg` expander is not evidence for it.