# Startup config pipeline (Round 4)

Addresses: file offsets (= IDA addresses); VA code = raw+0x400C00, .rdata = raw+0x401400. Strings are found in code by their VA immediate (IDA xrefs on raw string addresses return nothing).

## Observed
- GetCommandLineW: single reference 0x2EAA69 in 0x2EA990 (crash-dump/dumptruck command-line builder; appends `--bigdump` (0x173DE3C) and `--dumptruck-autosubmit` (0x173DE70) when 0x2EA6F0 finds them). GetCommandLineA: single reference 0x304D64 in 0x304BB0 (firefall:// protocol registration, `--open="%1"`).
- 0x2EA6F0 `bool(const char*)`: exact strcmp over argv[1..argc-1] (argc/argv via dword_1AC4874/dword_1AC4878).
- 0xE51590: reads argv[0], finds last `\`, copies the directory (<1024) and passes it to 0x12B70D0.
- Initialize (0x3063D0) strings: "Unable to load config (ini)" @0x30665B, "Failed to init write directory..." @0x306BDC, `system/vt/lowmiptextures.pak` @0x307089.
- 0x304170 loads `firefall.ini` (0x173E9BC, @0x3041BF) into the container at App+0xA6C, and `localassets/firefall.ini` (0x173E9A0, @0x304260) merged via 0x12DB5D0.
- 0x3047E0: "Missing [FilePaths]WritePath in firefall.ini" (0x173EBD0).
- 0x12DA710 (container loader, this=App+0xA6C): looks up text-registry entries by name (FindTextRegistryEntryByExactName 0x12BE6E0), base path via 0x12B6E90, splits lists via 0x12BE760, loads each file via 0x12DAC30 / 0x12DB5D0, logs per file.
- Other strings: `hotfix.ini` (0x1744318, ref 0x387225 in 0x386D90), `*.cfg` (ref 0x136191D), `AssetDB search paths` (ref 0x13185A7 in 0x1318400, which only logs lists from this+8/this+16), `localassets` (ref 0xE523BA in 0xE52370), RTTI fsAssetDB/tsAssetDB/tfAssetDB.
- File API callers: CreateFileW 18 sites (e.g. 0x12544C0, 0x1254C00, 0x126ADC0), CreateFileMappingW 0x12544C0/0x126E660, FindFirstFileW 0x126D270.

## Interpreted
- Pipeline: argv/dumptruck diagnostics -> firefall.ini + localassets/firefall.ini into App+0xA6C -> WritePath resolver -> write dir init -> mount lowmiptextures.pak -> hotfix.ini later.
- 0x1254xxxx/0x126Dxxxx/0x126Exxxx are probably the filesystem/archive layer.

## Unresolved
- (Corrected in Round 5: those strings are not obfuscated; the junk was an addressing error. See Round 5.)
- Not decompiled: 0x136191D (*.cfg), 0x2D2F74, 0x386D90 hotfix, pak/archive format, fsAssetDB mount calls.
- Negative scope: no general `--option` parser was seen among the functions examined (0x2EA6F0, 0x2EA990, 0xE51590); not claimed for the whole binary.

## Round 5: string addressing, decoded names, *.cfg loader, LMTD pak, hotfix

### Observed
- Addressing: IDA labels such as `asc_1B3FDCC` are VAs shown as raw offsets. The bytes live at raw = VA - 0x401400. `asc_1B3FDCC` -> raw 0x173E9CC `additionalini`; `asc_1B3FE88` -> 0x173EA88 `console`; `asc_1B3F23C` -> 0x173DE3C `--bigdump`. For the strings examined they are plain ASCII at rest; no de-obfuscation routine was found or needed. Not proven for every string in the binary.
- 0x304170 strings: `firefall.ini`, `localassets/firefall.ini`, `additionalini`, `.wedge`, `console` plus "Adding additional ini file %s" / "Failed to load additional ini file %s" / "Failed to load .wedge even though it was found".
- 0x3047E0: `WritePath`, `FilePaths`, `%LOCALAPPDATA%/Red 5 Studios/Firefall/`, `write_test.txt`, "Missing [FilePaths]WritePath in firefall.ini".
- Initialize 0x3063D0 key strings: `FirefallInstanceMutex`, `nowatchdog`, `exittimer`, `[Config]UsesLauncher`, `OperatorHost` (default `operator.firefall.com`), `RegistryBase`, `[Engine]maxFpsLimit`, `[Development]InstallDir`, `[Config]ForceLanguage`, `system/vt/lowmiptextures.pak`.
- Switch registry names read at raw 0x18559D4.. : `dir`, `platform`, `preview-ini`, `preview.ini`, `config`, `oconfig`, `dump-config`.
- 0x12BE6E0 `FindTextRegistryEntryByExactName`: linear strcmp scan over a vector (8-byte entries) at `[dword_1E004FC]`. 65 direct call sites.
- 0x12BDCA0 and 0x12BE230 reference `dword_1E004FC`, convert argv entries via WideCharToMultiByte(65001) and push entries with 0x12BEC70.
- `*.cfg` (raw 0x185BA4C) is referenced at 0x136191D inside the code starting 0x1361890 (not an IDB function). Its single direct caller is 0xF07FFB. It iterates a path vector, calls 0x12B6C60 with `*.cfg` per entry, and calls 0x12BBEC0 to compose candidate paths in local scratch; a composed candidate is copied into a vector slot at raw 0x13619E2. Later in the same code block, a collection is counted and iterated, with a call at raw 0x1361AF8 for each indexed item. The candidate records' meaning and their ultimate application use remain unresolved.
- 0x12B6C60: formats `dir/pattern`, normalizes `/` to `\`, and uses MSVCR120 CRT imports `_wfindfirst64i32` (IAT VA 0x1AC473C; call at raw 0x12B6D23), `_wfindnext64i32` (IAT VA 0x1AC4738; loaded at raw 0x12B6D3D and called indirectly at 0x12B6E3D), and `_findclose` (IAT VA 0x1AC4734; call at raw 0x12B6E4C). It skips `.`/`..` and directories and converts returned names to UTF-8; these are CRT find routines, not direct Win32 FindFirstFile/FindNextFile calls (a separate direct FindFirstFileW site is at raw 0x126D270).
- Pak: Initialize 0x307040-0x3070E6 calls 0x10D8A40 (engine init, one caller 0x30705A), then composes `[Development]InstallDir` + `system/vt/lowmiptextures.pak` and calls 0xEB38B0 (this=`dword_1E00178`, call site 0x3070E6). 0xEB38B0 opens the file, checks magic `LMTD` (raw 0x17E73D8), reads two uint32 (compressed/uncompressed sizes), decompresses via 0xEB3840, and reads an entry count. Its bounded entry loop computes in-memory destination rows as `[this+0x20] + index*0x90` (raw 0xEB3C48-0xEB3C51); that is not evidence of an on-disk record stride. It builds a name->entry map and a blob at this+0x2C, with a lock at this+0x38. Errors: "Wrong magic number.", "Could not decompress texture pak.".
- Hotfix 0x386D90 (wrapper 0x386D80): strings `hotfix.ini`, `[Hotfix]Download-Path`, "Hotfix download starting: level %u", "...finished: level %u" and failure messages (master ini open/write, path conflict, level not found, missing files).

### Interpreted
- 0x1361890 = `ExpandCfgFilesInSearchPaths`; 0x12B6C60 = `ListDirectoryFiles`; 0xEB38B0 = `LowMipTextureDb::LoadPak`; 0x10D8A40 = engine init; 0x386D90 = level-keyed hotfix downloader writing a master `hotfix.ini`.
- `dword_1E004FC` is the command-line switch/option registry; the listed switch names are looked up in it. (Section, key) pairings in Initialize are likely, not each proven.

### Unresolved
- Hotfix 0x386D90 not fully decompiled; its network transport is unidentified.
- The generic (non-texture) asset mount / `fsAssetDB` path is not found; `lowmiptextures.pak` is a texture pak only.
- The low-mip pak's serialized entry layout/stride is unresolved; the observed 0x90-byte destination rows do not establish an on-disk record stride (including 0x240). Although the `0x1361890` block copies candidates into a vector and later iterates a collection, the records' meaning and ultimate application after return to `0xF07FFB` remain unresolved; the registry-key names of 0x304BB0 are also not decoded.
- Unreferenced wide-string twins of some switches exist; their users are unknown.

## Round 6: URI registration and hotfix (static, partial)

### Observed
- 0x304BB0 registers a `firefall://` protocol handler under HKCU: key `Software\Classes\firefall`, value `URL Protocol`, `registered_build` compared with the build string `prod-1962`, and `shell\open\command` set to `%COMSPEC% /q /c start "%s" /D"%s" %s --open="%1"`. It also reads the `--open` switch and logs "Unable to open uri: %s". The earlier obfuscation claim was an addressing error (string raw = VA - 0x401400).
- 0x386D90 (hotfix download, `__thiscall`, level byte at this+28) logs "Hotfix download starting: level %u", reads `[Hotfix] Download-Path` from the ini container at App+0xA6C, opens `hotfix.ini`, and uses the `.include "%u\%s"` format. Its error strings are listed in the round-5 notes.
- 0x388330 builds `<this+12 root>\<%u level>\<name>` and a URL-or-path. It tests for the `http://` prefix on the string at `this[9]+36`. It then calls 0x388BD0 (which logs "unable to init http", "Bad md5sum: expected %s for %s") or 0x388800.
- 0x3878F0 is the post-download step: it logs "Hotfix OnPostDownload()", copies binaries into `bin\`, renames the prior destination, and reports copy failures.

### Coordinator Ghidra cross-check
- Raw `0x304BB0` maps to Ghidra VA `0x7057B0`. Its complete 5,362-code-unit pseudocode confirms the `HKCU\Software\Classes\firefall` registration path, the `registered_build` REG_SZ comparison with `prod-1962`, `URL Protocol` and `URL:firefall` values, and the shell command format `%COMSPEC% /q /c start "%s" /D"%s" %s --open="%1"`. The registration path writes the command as an expandable string; if existing-key verification/re-registration fails, it attempts to delete the protocol root key. The alternate URI path passes the input through a helper and logs `"Unable to open uri: %s"` when the helper fails and the output remains empty. Evidence: Ghidra pseudocode parent `ev_ff5714f3733e6404ff8b9f5ade9f5ebcc4c14754872a18826515c9293233af7a`, complete view `ev_afc3803fdee9949b305d95c75a7091e115aa4f5f31c15248c879812fac7eaaf6`. This is static control flow; no registry writes or URI launch were observed.

### Interpreted
- Transport is HTTP, with a local-path fallback, and downloaded files are md5-verified. 0x388BD0 is the HTTP route and 0x388800 is the non-HTTP route. Neither was fully decompiled.
- The level key is the `%u` directory under the download root.

### Unresolved
- The hotfix.ini schema beyond `[Hotfix] Download-Path` and the default URL are addressed in Round 12; the effective URL when configuration overrides the default and the relationship between `Base-Path` and `Download-Path` remain unresolved.
- At this round, the bodies of 0x388BD0, 0x388800 and 0x389090 were unresolved; Round 7 below records the later fetcher analysis.
## Round 7: hotfix fetchers (static)

### Observed
- 0x388330 selects the route: it checks the source string at `this[9]+36` with a 7-byte `strncmp` against `http://`, then calls 0x388BD0 on a match or 0x388800 otherwise.
- 0x388BD0 (HTTP route; Ghidra VA `0x7897D0`): converts `\` to `/` in the URL, creates a 0x78-byte `ClientApiRequest` via 0x3843F0, and attaches a 16-byte callback object. The context readiness check uses `this+0x59` and calls 0xBC39B0 with `this+0x38`; if both are false it logs "Hotfix download: unable to init http (%s)". Request submission/pumping uses 0xBC43C0 and 0xBC4550. The event wait starts at 100 ms, increases by 100 ms to 5000 ms, then repeats at 5000 ms; `this+4` can exit the wait path. It accepts only status `this+0x6C == 200` and a non-empty body at `this+0x7C`. If a 16-byte expected digest is supplied, the body digest is compared and mismatch logs "Bad md5sum: expected %s for %s". The destination and `"wb"` mode are passed to 0x12BA030; the helper converts UTF-8 path/mode strings and calls `_wfopen`. The route writes at most 0x2000 bytes per `fwrite`, closes the handle, and calls 0x12B76A0 (`_wunlink`) when the write count is short. The function returns false on readiness, response, digest, open, or write failure; the observed epilogue is `RET 0x10` at raw `0x389003`.
- 0x388800 (local route): opens the source with `"rb"` at raw `0x38885A` (mode string VA `0x1B45A44`) and destination with `"wb"` at raw `0x388868` (mode string VA `0x1B45A48`), copies in 4096-byte blocks while checking `this+4`, updates a progress float, and sleeps 3 ms per block when progress is reported. It closes both files and compares the copied byte count with the original size. When a digest is supplied, it reads the destination back through 0x16BBEA0, hashes it and compares the digest, logging "Bad md5sum" on mismatch.
- 0x389090 is a trivial accessor (`this+8`, asserts `*this`).

### Coordinator verification
- The pinned sample is SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`. The `.text` mapping is raw offset + `0x400C00`: raw `0x388330` maps to VA `0x788F30`, and raw `0x388BD0` maps to VA `0x7897D0`.
- Ghidra 12.1.2 pseudocode and assembly for raw `0x388BD0` cover VA `0x7897D0` through the return at `0x789C03`; IDA's active database independently disassembles raw `0x388BD0` through `0x389003` (344 instructions). IDA confirms the direct call targets at raw `0x388C3F` (`0xBC39B0`), `0x388CAA` (`0x3843F0`), `0x388D70` (`0xBC43C0`), `0x388D9C` (`0xBC4550`), `0x388E6F` (`0x12F14A0`), `0x388F68` (`0x12BA030`), and `0x388FDB` (`0x12B76A0`).
- The digest helper at `0x12F14A0` seeds the standard MD5 state, processes 64-byte blocks, pads with `0x80` and the bit length, then emits four 32-bit words. Compression function VA `0x170D150` (raw `0x130C550`) consumes 16 DWORDs, performs 64 rotate/mix steps across four MD5 rounds, and adds the result back to the four state DWORDs. Ghidra pseudocode and assembly confirm the transform; Evidence parent/view `ev_66213bd0cd111621b015043bb76fb33425243d7cb3c1ca2c727bfc7b00c6eb7d` / `ev_3aa22086ef2674e1350ffd5d568cda642414fbb8e116ec264af15ff1049b90ce`, assembly `ev_f2d95103292ee5cfb8361dc8ff87d30c456ea3f743eed28b885af05aee73dcf6`. The file helper at `0x12BA030` converts UTF-8 path/mode strings to wide strings before `_wfopen`; the cleanup helper at `0x12B76A0` converts the path and calls `_wunlink`.
- Evidence: route selector Ghidra pseudocode `ev_7631120d5a731d3b789f94787f5d3c604e4d8ec7c6e50a075d0bee5d8e864b4c` / view `ev_431bc16951057fcf5b8a0bfc365bce98da1d0b128eadb00e80920245f363f011`; HTTP route pseudocode `ev_0f9d689d9c6758e60ec348bb2e88c261be64cacff416a5bcd7b2037ba6edbe14` / view `ev_16a4b5d80662a39a0259c38344150602071d2306ed565a1b5594e8bbd2d57d8e`; HTTP route assembly `ev_cb625070e07979bd9a9f72c38fb468f03794f589eb81d24dc6f70022edd4348d`.
- Callee evidence: MD5 helper `ev_0863e3d9f666aa77aa4861d1dbfed0b628e973a8e5119f5f47872120c1ac0ecf` / view `ev_cc0af97e904ad1c204f4961aab1e18a6efe3289e9d98247d867245e90ab51db2`; update/finalization helpers `ev_ad2f5cae09509130919f59c320ebe28194ab8ab1f7439d8d5b22cf99392a53ea` / `ev_e40e521be361c9c21eebc8baef2bf7979620b7104ca062a340568abb7d1a9fb0` and `ev_affc5ba562a9e28185ddf213279977dda6a81fad95bfd7c9f2ccd2e51cf81ef6` / `ev_1f69186a2115e26220c0e723d02c266e0acb30fada2aa819f53bd2ed9b3c155b`; `_wfopen` helper `ev_a9acace260dfb6aee747ff456d12df291839ab526dc26a3f710a3d35ef783eb7` / view `ev_76cedb720bc494d25a7b10476ee6f0e6dd7d28e7f98cc42ee98d3323c4a85c32`; `_wunlink` helper `ev_b1bbf25c4d2619badaea2c4000c5e27432aacb0d17c23610dcd7e5cf453b72c9` / view `ev_362e1e37ded04a10ad0653c09a7e2eae8fef2960403e70ea944301cd589d2865`; local route `ev_0d5c479684e5799fd3283212a98ed31aaf3cc588f71ba4845f4477f2be0165bf` / view `ev_1d3ff640840d889a3f8f816ce95a7a3d7dd68e8c205ecb2aab29c87d8ada311b`.

### Interpreted
- Hotfix files are fetched over the game's HTTP client API with MD5 verification, or copied from a local path. The digest is the 16 bytes from the per-file entry (stride 120 in 0x411650). The standard state initialization, padding, 64-step compression transform and four-word output establish the MD5 implementation statically; no runtime digest was observed.

### Unresolved
- The remaining hotfix.ini schema details and default `Download-Path` are recorded in Round 12. The effective URL when configuration overrides the default and its relationship to `Base-Path` remain unresolved.
## Round 8: search-path writers and asset-path config loader

**Observed**
- `0x1318080` (add AssetDB path, list head this+16, count this+20) has one caller: wrapper `0x38D2B0`, called 4x from `0x38B310`. `0x1318300` (remove from this+16 list) is called from `0x38B310` (loop at 0x38B3DC). `0x1317F80` (remove from this+8 list) is also called from `0x38B310` (0x38B38C).
- `0x1317D00` (add ordinary, this+8) has one caller, wrapper `0xE56BD0`, called from `0xE52370` and `0x10D8A40`. Strings there: "localassets", "Engine", "system".
- `0x38B310` is an asset-path reconfigure routine. On the initializer path, raw `0x306D6B` loads global VA `0x1DFFFD4` into ECX and raw `0x306D77` calls it; the prologue copies ECX to EDI. It separately uses global VA `0x1DFFF5C` for search-list manager operations. It reads `Preview`, `searchlocalfirst`, `AssetPath` (default `system/assetdb`), `FilePaths`, and `InstallDir` / `Development`; the direct path from `AssetPath` reaches AssetDB-list addition, but the direct-call CFG does not establish a `FilePaths`-to-ordinary-list mapping.
- `0x1317AD0` normalises a path (length <= 0x200, appends separator, validates), logging on failure.
- `0x3289D0` is the TwitchTV worker (state `dword_1E6819C`, cases 1..4; strings "TTV_Start failed.", "TTV_Chat_Init failed.", etc.), not an app mode switch.
- Hotfix master ini lines are `.include "%u\%s"` with `hotfix.ini`; section `Hotfix`, key `Download-Path` read after fetch (0x386D90 state 1->2->3->4).

**Interpreted**: The direct path from `AssetPath` (default `system/assetdb`) to AssetDB-list addition is supported. `FilePaths`-to-ordinary-list mapping remains unproven; unresolved indirect calls may account for it.

**Unresolved**: on-disk AssetDB format; the `.include` parser inside ini object (0x12DAD70); caller(s) of `0x38B310`; the "AssetDB"/"fsAssetDB" strings were not located this round. Negative claims limited to xrefs IDA reported.
## Round 9: ini directives, hotfix path, AssetDB RTTI

**Observed**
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

**Unresolved**: AssetDB on-disk format; vtables of fs/ts/tfAssetDB; the meaning of the candidate records and their ultimate application after the expanded `*.cfg` collection returns to `0xF07FFB` (its only caller, in undefined code, is not decompiled). The `0x1361890` block does copy candidates into a vector and later iterates a collection. Negative claims are limited to IDA xrefs.
## Round 11: cfg/list expander, ini loader, oEngineSystem vtable

**Observed**
- `0x1361890` (`__fastcall`-like: ecx = input string vector, edx = output; stack arg = scratch) iterates a vector of strings, expands each through `0x12B6C60` (the same directory/wildcard enumerator used by `.include-all`; it uses MSVCR120 CRT imports `_wfindfirst64i32`, `_wfindnext64i32`, and `_findclose`, not direct Win32 FindFirstFile APIs; see Round 5), then calls `0x12BBEC0` to compose candidate paths in local scratch and copies a composed candidate into a vector slot at raw `0x13619E2`. Later in the same block, a collection is counted and iterated; each indexed item reaches a direct call at raw `0x1361AF8`, whose target is raw `0x12BB660`. The record semantics and ultimate application use after return to `0xF07FFB` remain unresolved. This is a `*.cfg` file-list/glob expansion block, not evidence of `.pak` handling. IDA would not decompile it, so this comes from disassembly. Its only caller is the undefined region at `0xF07FFB` (outputs to object+0xC0/+0xCC; the same function that calls `0x1319520` with `engine/autodetect`).
- `0x12DCE00` (ini file loader used by `.include`/`.include?`): returns false with a logged message if the name is empty, the open through `0x12BB660` fails, or the parsed content cannot be read (`0x12DB5D0`); otherwise it walks a section map (red-black tree) and merges each key/value into the target ini object (`this`), logging a message per key that cannot be inserted. In `.include?`, a false gate bypasses this loader; a true gate invokes it and propagates failure. A stat failure, including not-found at check time, is skipped successfully; a later open failure on the true-gate path is not.
- oEngineSystem constructor is `0xE4DFA0` (sole code xref `0xE4E6E3` in `0xE4E660`, which has no xrefs). The vtable is at file offset `0x187682C` / VA `0x1C77C2C` (slot 0 = `0xE54BF0`, slot +0x20 = `0xE55990`, slot -1 = `0x1CD439C`, likely RTTI locator); only code reference to the vtable VA is `0xE4DFDE`. Byte search for the slot-0 pointer (`F0 57 25 01`) found exactly one match.
- `dword_1E60EA4` has 424 data xrefs. Among them I scanned for `call [reg]` (slot 0) within 8 instructions: only `0xF54DAF/0xF54DFB`, which act on another object, so no slot-0 call on `[dword_1E60EA4]` was found. RunLoop uses slot +0x20 (0x3099DB); `0x3073F3` uses +0x54.

**Interpreted**: slot 0 is probably invoked through a different register path or a helper (e.g. via `0xE4E660` chain); unproven.

**Unresolved**: AssetDB on-disk format and fs/ts/tfAssetDB vtables (no constructor located; scoped to RTTI string/IDA xref search). The generic AssetDB `.pak` open path is not identified; the `0x1361890` `*.cfg` expander is not evidence for it.

## Round 12: hotfix config schema and path roots (static)

### Observed
- The hotfix setup routine at VA `0x787500` (raw `0x386900`) calls `FUN_016dd2d0("Hotfix", "Download-Path", "http://dl.firefall.com/hotfix")`. This establishes the configured default, not the effective URL when an INI value overrides it. Ghidra pseudocode Evidence: `ev_7174cf983edd3e4fc5b2a7dd3222ac14ebd22fc11f8847b2df8f0b29cbd2db8f`.
- The downloader at VA `0x787990` (raw `0x386D90`) opens `hotfix.ini`, calls the hotfix route for successive levels, and writes `.include "%u\%s"` lines for successful levels. It reads `[Hotfix] Download-Path` after this loop. Ghidra pseudocode pages: `ev_6b31bef650a83c816477c54627f2caf7e7f3b5131b5ba3092479903f7fa16079` and `ev_d84fd1c143f84d9cac29c967c9d7f702f18fde99fa65207c4622282621fe37b6`; direct-callee inventory: `ev_90f42b4ff1247cced6a5072399b5ddb1ac7201603a6047f9a6f737baf6e07685`.
- After loading the fetched master INI, the same downloader reads `[Hotfix] Download-Path` at VA `0x787FEE`, uses the empty-string fallback when absent, and copies the resulting shared-text reference into manager field `+0x34` at VA `0x788053`. It then enters a per-file loop that calls the route wrapper at VA `0x788E30` (raw `0x388230`); that wrapper calls the route at VA `0x788F30` (raw `0x388330`) and may retry with alternate arguments. Ghidra downloader/wrapper/route Evidence: `ev_58e6ff60444a695a8ed9c71c514060fd06d1edc476842fff8a6221975740fb7c`, `ev_7d16581f798093a2c2e151380dc4f66968fc9d47f64d36b19b3da738c61e3882`, `ev_66e0ff11eaaed396707fd3b9d957c2c31c30269680a3af000f385a57da2133a9`, and `ev_1fc73ed3fe1957d9a9b9bda75a806beb21ccf5acfb6f98a5307b211dc9f755a3`; the empty-string test and shared-text reference copy are corroborated by `ev_7830cc3564d3e0a7e2a5d53ccae2ac57238baf28dafc0ee7f56773052c828638` and `ev_f0cd20cafbeaf3c161b0410652bbe8d76bde5ef61335ac5e5f003689a232faf1`. Ghidra assembly establishes the string copy; IDA raw-coordinate disassembly independently cross-checks the wrapper/route calls and path-composition logic. The target SHA-256 and Ghidra `.text` mapping are unchanged.
- The route formats a level component with `%u`, composes path candidates from manager fields, tests a nested path string for the `http://` prefix, and selects `/` versus `\` accordingly. It dispatches to separate HTTP and local-copy routines. The route references manager `+0x30`, `+0x34`, and a nested `+0x24` path value; the selected root for each per-file request is not yet resolved.
- IDA raw-offset pseudocode for the wrapper and route confirms the retry selector values are `0, 0, 1`: the primary attempt and first fallback pass `0`, and the final fallback passes `1`. With selector `0`, the route composes one candidate from outer manager `+0x30`, the level, and argument `a4`, and another from outer manager `+0x34`, the level, and argument `a5`. The downloader assigns the parsed `Download-Path` to outer `+0x34`, so it participates in the latter candidate. With selector `1`, the route instead uses the nested object's `+0x24` path value as that candidate's base. The nested path's `http://` prefix selects the HTTP or local-copy dispatcher. This establishes attempt construction, not which attempt succeeds or the final effective path. Ghidra route analysis Evidence: `ev_e9d99130250f750e60bc10dbf6e4ef7dd8fe6bb6270b17aa4f267798c6c6aff0`; wrapper Evidence: `ev_66e0ff11eaaed396707fd3b9d957c2c31c30269680a3af000f385a57da2133a9`.
- The configuration helper at VA `0x812E00` (raw `0x412200`) reads `[Hotfix] Base-Path`, normalizes `/` to `\`, and constructs/logs a hotfix base path alongside the build value. The downloader invokes it on the nested object at outer `+0x24`; the helper assigns its constructed Base-Path text through nested member `+0x14`. Its fallback pointer at VA `0x1B74ACB` begins with NUL (empty string); this does not establish the final destination when other path state is applied. Ghidra function parent and pseudocode pages: `ev_42ff5cf4e5557851d146c9dab90e6b682e7a1e0d3709fa688df215001e6cd3ff`, `ev_809ce2ac05b21d65f70390ae7f002cbfb8e56151f2e1e1ec0ca44b664af1b6ba`, `ev_647de9d7f2c60c4154e01301b10faf49373ad66c0cee05468f95f0d1b2e251d9`, `ev_edc0b1686c8d1df037e0cc68cfe8d5df0de913fed6b40d9343e5da011bc2bc10`, and downloader Evidence `ev_58e6ff60444a695a8ed9c71c514060fd06d1edc476842fff8a6221975740fb7c`.
- The same helper scans section names beginning `Hotfix-`, parses the suffix numerically, reads `Id` and `Level`, recognizes `File-*` and `Asset-*`, handles `Description` and `Description-*`, and later reads `[Hotfix] Level`. The short `Id` key bytes at VA `0x1B4CB1C` are `49 64 00` (`Id\0`). Evidence for those bytes: `ev_3cb12929af2da72d40e90cd22ecb451760783fc1764e209f94da6cf1154e4dad`.

### Interpreted
- `Base-Path` and `Download-Path` are distinct configuration values: the former is assigned to nested state `+0x14`; the latter has a default HTTP root and is copied to outer manager `+0x34`. The key names and parser branches are established, but the exact mapping from each per-section value to a downloaded file or asset is not.
- The route wrapper tries selector modes `0, 0, 1`; its path candidates use outer `+0x30` and `+0x34`, while the last mode uses a nested `+0x24` path value. No direct dataflow from nested `Base-Path` member `+0x14` to outer `+0x30` or the nested `+0x24` route value is established. Which attempt succeeds and the resulting effective URL/local destination remain unproven.

### Unresolved
- Which route attempt succeeds for each request and the resulting effective URL when `Download-Path` is overridden; the relationship between `Base-Path`, build/level directories, and the route's local destination; and full per-file/per-asset field semantics. These are static-analysis unknowns, not observed runtime outcomes.