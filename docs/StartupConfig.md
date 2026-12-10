# Startup config pipeline (Round 4)

Addresses: file offsets (= IDA addresses); VA code = raw+0x400C00, .rdata = raw+0x401400. Strings are found in code by their VA immediate (IDA xrefs on raw string addresses return nothing).

## Observed
- GetCommandLineW: single reference 0x2EAA69 in 0x2EA990 (crash-dump/dumptruck command-line builder; when 0x2EA6F0 finds `--bigdump` at raw 0x173DE3C, it appends `--bigdump --debug `; when it finds `--dumptruck-autosubmit` at raw 0x173DE70, it appends `--dumptruck-autosubmit `). GetCommandLineA: single reference 0x304D64 in 0x304BB0 (firefall:// protocol registration, `--open="%1"`).
- 0x2EA6F0 `bool(const char*)`: inlined case-sensitive, NUL-terminated exact comparison of entries 1 through count-1, returning false for count <= 1. It dereferences pointers loaded from VAs 0x1AC4874/0x1AC4878 for the count/vector; their identification as argc/argv is inferred from this access pattern, not established by this bounded trace. The comparison is not a call to the imported `strcmp`.
- 0xE51590: reads argv[0], finds last `\`, copies the directory (<1024) and passes it to 0x12B70D0.
- Initialize (0x3063D0) strings: "Unable to load config (ini)" @0x30665B, "Failed to init write directory..." @0x306BDC, `system/vt/lowmiptextures.pak` pushed at raw `0x307088` (its immediate starts at `0x307089`).
- 0x304170 supplies `firefall.ini` (0x173E9BC, @0x3041BF) to the config setup routine for App+0xA6C. The fallback trace below establishes a conditional path to reading it, not that any particular launch reads it. `localassets/firefall.ini` (0x173E9A0, @0x304260) follows a conditional read/merge path via 0x12DB5D0.
- Ghidra cross-check of VA `0x704D70` (raw `0x304170`) confirms references to both config path strings. After `localassets/firefall.ini`, the pseudocode branches on `FUN_016BC260()`; only the nonzero branch logs that the file is being added, obtains an object from `FUN_016CC510(0)`, and passes it to `FUN_016DC1D0` (raw `0x12DB5D0`). The helper at VA `0x16BC260` normalizes a path, opens a file, queries metadata and conditionally reads content into an EDX-provided output object, then NUL-terminates it. Its Ghidra dossier is typed `void`; the subsequent instruction trace resolves its return path below. No file contents or runtime branch were observed. Evidence: caller dossier `ev_64b38b9df551e4d77ffce1898577de13eb03452ad23f75d19843803535a5e0d8` and pseudocode page `ev_6f37259f5c6dbf779b84b3e14822a47c29e36f42481c968c4094c3d33086a4a0`; helper dossier `ev_259cfb676c8973696dd8b5a6a9885938c5084d564ea2afed4f61324ad128e37f` and pseudocode page `ev_3af49add12e4a67bab1c31ff132a8cfbf0dbb5e2db608578315100ca4df3c0fe`.
- IDA and pinned bytes show `0x12BB660` returns status in `AL`: a null open result, nonzero `_fstat64` result, or mismatching `fread` count takes a zero-status path; a zero metadata DWORD at `[ebp-0x30]` or matching read count takes a one-status path after closing (`0x12BB6F0–0x12BB7B9`). The zero-DWORD path skips the read and terminator operations; this trace does not establish the full metadata field's width or a zero-byte file. After intervening cleanup, the caller tests the saved `AL` at `0x3042D5`; nonzero reaches the slot `+8` call and `0x12DB5D0` (`0x3042F6–0x304306`). These are conditional paths assuming intervening calls and the normal cookie check return; live IAT targets, file state, and merge outcome remain unobserved. PE-import identities are from `ev_b8bc84aa2f47b3d934d4c52bdf772548ade743a5b74a34e55d5a7b9183eff681`.
- A zero saved status branches past that merge call to cleanup at
  `0x30430B`; a nonzero status reaches the call, whose return is not tested
  before the same cleanup. Assuming intervening calls return, both paths
  continue to the `additionalini` lookup at `0x30433E–0x304343`. This
  establishes neither merge effects nor a runtime read or parse failure.
- At that lookup, an absent entry skips the block; a null value or a
  representation-derived zero length also skips the read. Otherwise,
  `0x3043CD` calls `0x12BB660`: zero status invokes a diagnostic and skips
  the merge; nonzero reaches `0x12DB5D0` at `0x3043FD`, whose return is not
  tested. These paths converge on the following setup if intervening calls
  return (`0x304348–0x304449`). The value's source, live filesystem result
  and merge effects are unknown.
- Caller assembly clarifies the setup boundary: VA `0x704D70` constructs a temporary string object containing `firefall.ini`, passes its address in EDX, and passes `App+0xA6C` in ECX to `FUN_016DB310`. The callee saves these separately. It first looks up `dir` (bytes at VA `0x1C56DD4` begin `64 69 72 00`); if a value is returned, it converts it as UTF-8 and calls `_wchdir`. It then looks up `platform`; a nonempty returned value is copied to path state and passed to `FUN_016DB830`. If that route does not succeed, it looks up `preview-ini`, selects its value or the literal `preview.ini`, and passes the selected path to `FUN_016DE4C0`, which checks its path input and conditionally calls `FUN_016DB830`. Later, `FUN_016DB310` reads the supplied EDX string (`*in_EDX`) when preparing config state, sets up the `config` selection, and calls `FUN_016BF360` to collect matching option records; it iterates nonempty record values and conditionally calls `FUN_016DB830`. The helper `FUN_016DB830` uses `FUN_016BC260` to read its selected path into a blob, then calls `FUN_016DC1A0` to parse it and logs load/parse success or failure. Thus `firefall.ini` is passed as an input/default to the config routine and consumed while it builds config state, but the current evidence does not prove that the parser reads that exact path; no runtime branch or file contents were observed. Evidence: caller dossier/pseudocode/assembly `ev_64b38b9df551e4d77ffce1898577de13eb03452ad23f75d19843803535a5e0d8` / `ev_6f37259f5c6dbf779b84b3e14822a47c29e36f42481c968c4094c3d33086a4a0` / `ev_f1d1340f2151b14f4c827c778c40add7d461bd43b8f90635e64be93ad3df9188`; setter dossier/page `ev_934f5da230f303c057539411091bb4660bd62a760a23e0784a751b07f61a088a` / `ev_4a0f888b4071e6cf8e8bba3d68eec68e09a3c0e52d222fa18c93f445929d7c7b`; `FUN_016DB310` dossier/pseudocode/assembly/strings `ev_54a70b38195d370e4142e99809ec9706b5d5d2e8ffc98958ee336060fd5f6b79` / `ev_b355f4dd9edd6d92a760eadb5146d781d2c9d990a6bd2181ea1d0d9155657796` / `ev_c3acdc15e3615a18afe449a987e873d12698d38588b0e2661367d01bd8c64662` / `ev_5a5bcf1283c17cf3ad5a75a29ffb954de6131c2d30ee5719958870424c33779a`; `dir` bytes `ev_bfec352abfeeb5d126ddb43f4099b74476df113886b097808c3bd188b29f47ed`; option lookup `FUN_016BF2E0` dossier/page `ev_c896c7e8023ec4f64a3c4d5e997171f9cf00711e17a109d322884d3fa9263ef8` / `ev_9adbbfb1494c6c452d540e946f79076b4d1837b8e0d62998cdf3c4931ebed1b1`; multi-match collector `FUN_016BF360` dossier/page `ev_33455f306033381c7a6477a23b0eac6cb8d0d2c980ae2ec6df0a758c69f326d9` / `ev_469746ac2152d040e61d92cbd94d5a43e55c585196e79c7bddeab921a80181e7`; `FUN_016DE4C0` dossier/pages `ev_24058c810163aa41298fa337cc8bb1ac985965d0e8a5e7b567ae07aa80e3ab06` / `ev_870bd1e68b1ecf91b6cd4fababc03a1baf59bd0dbdb15277d97a353806d0f5e8` and `ev_3c309bf64df5027a8aa3c3b838dd3c1ea2b1a5bf46fa94c43b34d44154c085a8`; `FUN_016DB830` dossier/page `ev_899c663c54ce6a8847d8f53f4829ca18f8fd135ed3f89662bdf3aaf63e812d8a` / `ev_6487817f2bd7f40dddeefa7e4dbf4053a2422b1209c1a5e654ce2f82693ddc04`.
- A subsequent pinned-image instruction trace resolves the earlier uncertainty about the supplied default: raw `0x12DA8DC–0x12DA917` builds a local `config`/input pair and collects `config` records. When the collection is empty, the comparison and branch at `0x12DA92C–0x12DA92E` fall through to append that pair at `0x12DA949`. The loop at `0x12DA967–0x12DA994` skips empty values and passes nonempty ones to `0x12DAC30`, aborting the loop on failure. That helper reads the path and invokes the data parser on successful read. Thus `firefall.ini` is a conditional fallback path candidate when no `config` records exist, not an unconditional runtime parse; record contents, execution, read and parse success remain unobserved. Independent Capstone inspection supplied this trace; the coordinator cross-checked the fallback and iteration instructions in IDA.
- Coordinator IDA disassembly of `0x12DAC30` shows a zero result from the read helper `0x12BB660` or the subsequent parse wrapper `0x12DB5A0` sets `BL=0`; success sets `BL=1`, and cleanup returns it in `AL` at `0x12DAD52`. The caller tests `AL` at `0x12DA992`, stores zero at `0x12DAACA`, and bypasses remaining entries. Its cleanup reloads that status into `AL` before return, provided the final stack-cookie check succeeds. This describes static paths, not observed failures.
- 0x3047E0: "Missing [FilePaths]WritePath in firefall.ini" (0x173EBD0).
- A separate pinned-image PE/Capstone trace found that `0x3047E0` selects the `FilePaths`/`WritePath` lookup result when non-null, otherwise the literal `%LOCALAPPDATA%/Red 5 Studios/Firefall/`; an empty or invalid selected value does not take this fallback. The code processes percent-delimited text and calls `_wgetenv` at `0x304919`. It combines the path with `write_test.txt` and calls the helper at `0x12BA030` with mode `"w"`; that helper calls `_wfopen`, and a successful open is closed. If executed successfully, this mode can create or truncate the probe file. The effective environment value, directory and probe outcomes were not observed.
- A follow-up pinned-image trace shows a non-null empty selection becomes an empty string in raw `0x2FCC90`; the length check at `0x30486A` then branches to the missing-WritePath log at `0x304B82` before environment expansion. This path does not reselect the default.
- Coordinator IDA disassembly shows the probe-open result tested at `0x304AEC`, with failure returning zero and success calling `fclose` at `0x304B3B` and returning one. No explicit delete appears in those bounded paths; cleanup helper internals and later deletion remain unverified. The initializer tests the resolver's `AL` at `0x306BD7` and takes its write-directory failure path on zero.
- 0x12DA710 (container loader, this=App+0xA6C): looks up text-registry entries by name (FindTextRegistryEntryByExactName 0x12BE6E0), base path via 0x12B6E90, splits lists via 0x12BE760, loads each file via 0x12DAC30 / 0x12DB5D0, logs per file.
- Other strings: `hotfix.ini` (0x1744318, ref 0x387225 in 0x386D90), `*.cfg` (ref 0x136191D), `AssetDB search paths` (ref 0x13185A7 in 0x1318400, which only logs lists from this+8/this+16), `localassets` (ref 0xE523BA in 0xE52370), RTTI fsAssetDB/tsAssetDB/tfAssetDB.
- File API callers: CreateFileW 18 sites (e.g. 0x12544C0, 0x1254C00, 0x126ADC0), CreateFileMappingW 0x12544C0/0x126E660, FindFirstFileW 0x126D270.

## Interpreted
- Candidate pipeline: config setup precedes the WritePath resolver, followed by write-directory initialization and other startup stages; the examined file reads, merges, and later mounts remain conditional and were not observed at runtime. Separate traces connect argv/dumptruck diagnostics and later hotfix handling; this is not a guaranteed execution sequence.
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
- In initializer `0x3063D0`, a nonempty `[Config]UsesLauncher` value is
  passed to that exact-name lookup at `0x306700–0x306712`. A missing match
  formats `Client requires %s, but was launched without it.`, calls
  `0x30BE50`, and returns `AL=0` on normal continuation
  (`0x306714–0x306776`). A null or empty value, or a match, bypasses this
  rejection. The diagnostic supports a required launch-token interpretation;
  actual configuration, registry contents and runtime outcome are unknown.
- 0x12BDCA0 and 0x12BE230 reference `dword_1E004FC`, convert argv entries via WideCharToMultiByte(65001) and push entries with 0x12BEC70.
- `*.cfg` (raw 0x185BA4C) is referenced at 0x136191D inside the code starting 0x1361890 (not an IDB function). Its single direct caller is 0xF07FFB. It iterates a path vector, calls 0x12B6C60 with `*.cfg` per entry, and calls 0x12BBEC0 to compose candidate paths in local scratch; a composed candidate is copied into a vector slot at raw 0x13619E2. Later in the same code block, a collection is counted and iterated, with a call at raw 0x1361AF8 for each indexed item. A Ghidra caller-side trace observes a selected record's `+0x18` value being used in a caller-state calculation; the record fields' broader meaning remains unresolved (Round 11).
- 0x12B6C60: formats `dir/pattern`, normalizes `/` to `\`, and uses MSVCR120 CRT imports `_wfindfirst64i32` (IAT VA 0x1AC473C; call at raw 0x12B6D23), `_wfindnext64i32` (IAT VA 0x1AC4738; loaded at raw 0x12B6D3D and called indirectly at 0x12B6E3D), and `_findclose` (IAT VA 0x1AC4734; call at raw 0x12B6E4C). It skips `.`/`..` and directories and converts returned names to UTF-8; these are CRT find routines, not direct Win32 FindFirstFile/FindNextFile calls (a separate direct FindFirstFileW site is at raw 0x126D270).
- Pak: Initialize 0x307040-0x3070E6 calls 0x10D8A40 (engine init, one caller 0x30705A), then composes `[Development]InstallDir` + `system/vt/lowmiptextures.pak` and calls 0xEB38B0 (this=`dword_1E00178`, call site 0x3070E6). 0xEB38B0 opens the file, checks magic `LMTD` (raw 0x17E73D8), reads two uint32 (compressed/uncompressed sizes), decompresses via 0xEB3840, and reads an entry count. Its bounded entry loop computes in-memory destination rows as `[this+0x20] + index*0x90` (raw 0xEB3C48-0xEB3C51); that is not evidence of an on-disk record stride. It builds a name->entry map and a blob at this+0x2C, with a lock at this+0x38. Errors: "Wrong magic number.", "Could not decompress texture pak.".
- Hotfix 0x386D90 (wrapper 0x386D80): strings `hotfix.ini`, `[Hotfix]Download-Path`, "Hotfix download starting: level %u", "...finished: level %u" and failure messages (master ini open/write, path conflict, level not found, missing files).

### Coordinator Ghidra cross-check
- VA `0x12B44B0` (raw `0xEB38B0`) opens the low-mip texture pack, checks its
  four-byte header against `LMTD`, calls decompressor VA `0x12B4440` (raw
  `0xEB3840`), reads an entry count, and writes parsed entries into in-memory
  rows at `[this+0x20] + index*0x90`. The header bytes are at VA `0x1BE87D8`,
  which Ghidra maps to raw file offset `0x17E73D8`; the bytes are
  `4C 4D 54 44 00 00 00 00`. Evidence:
  `ev_843a6d0d30b596d135e8d25951da30ccca15f6a57ee4c30d29cd08ad4fe1738f`,
  `ev_eb83dbb013740970ee366c0ffea4dc50d8a54d986d8711df0d4d28a5f6db4430`,
  `ev_9d9c5dac283dcd6539b14d842cbabca7407198869f16452f344e22e032dcaec0`,
  and `ev_1268b92631387da10bd65c436c2d80e746b11a4fa053e591f77c885ec364a878`.
- `index*0x90` is the in-memory destination stride, not evidence of an
  on-disk entry stride. This is a separate texture-pack reader and does not
  resolve the generic AssetDB file format. Static analysis only; no runtime
  file behavior was observed.
- A pinned-image trace follows the mismatch branch at raw `0xEB39D6–0xEB39FC`
  through the "Wrong magic number." and performance-warning diagnostics. It
  calls stream cleanup, then the common lock-release epilogue and returns
  false. Stream cleanup at raw `0x12EE300` conditionally calls `fclose`
  through IAT VA `0x1AC49A8` on stream `+0x10`, which the loader populated
  with the `_wfopen` wrapper's return. It also conditionally releases an
  object pointed to by stream `+0x1C`, with indirect virtual calls whose
  targets depend on the block's vtable. Actual callback execution and
  runtime outcomes remain unknown.
- If the `_wfopen` wrapper returns null, raw `0xEB390C` takes a separate
  branch that calls the diagnostic helper with "Could not open file. Does it
  exist?" and the performance warning, then reaches common cleanup and
  returns false without stream cleanup. The helper forwards these messages
  only if the category field at `+0x10` is not signed-greater than 5.
  Actual logging and caller behavior are unobserved.
- The initialized stream vtable at PE VA `0x1C8111C` has slot `+8` pointing
  to raw `0x12EE360`. If that vtable and the initialized embedded-object
  vtable remain installed, the read helper's slot `+8` dispatch can resize
  the embedded object;
  raw `0x12CBE07` can replace stream `+0x1C`. Thus the pointer's initial
  zero does not establish that the cleanup branch stays unreachable.
  On successful construction through this resize path, control-block vtable
  PE VA `0x1C80C8C` maps cleanup slots `+0/+4` to raw
  `0x12CC930/0x12CC940`; the alternative vtable `0x1C80CB0` maps them to
  `0x12CC980/0x12CC9A0`. These targets apply only if the corresponding block
  and vtable remain installed when cleanup dispatches. Other producers,
  allocation failures, intervening writes and runtime paths remain unresolved.

### Coordinator Ghidra stream-layout trace (static)
- After `LMTD`, the loader reads two 32-bit sizes: the first sizes the
  decompressed output buffer; the second sizes and reads the compressed input
  buffer. It diagnoses either value being nonpositive under signed comparison
  at raw `0xEB3ADC`, but continues buffer setup if the diagnostic returns.
  The decompressor wrapper at VA `0x12B4440` (raw `0xEB3840`) similarly
  diagnoses an input length of at most five under signed comparison, but
  continues if that call returns. It then passes the input after its first five
  bytes and length minus five to an internal decoder. The internal path is strongly
  LZMA1-compatible: VA `0x16AC690` computes a probability-model size of
  `0x736 + (0x300 << (a+b))`, and VA `0x16ABF50` initializes a range decoder
  from five bytes, requiring the first to be zero, setting range to
  `0xFFFFFFFF`, and loading code from the remaining four. The exact codec
  profile and meaning of the skipped five-byte prefix remain unknown. Evidence:
  `ev_6439003593d2d12ccd5bf24439e2e7f24bc4fda7939790eafc20a42ca523889c`,
  `ev_843a6d0d30b596d135e8d25951da30ccca15f6a57ee4c30d29cd08ad4fe1738f`,
  `ev_0bb9eaba0dbc2e099a36f2fdebbb08ff55705cae29cb3730d0922d70c99cd891`,
  `ev_489001f80fa254bdebf0c0d27c936ce0d8cf10f9b2f7094e612955943c379704`,
  `ev_fd9c9894f98c3b5bfe9f2be6842af9411a7f4d6014093455d26132344262cc0b`,
  `ev_db2188e563c8f64bc86cca42a9750b999c266aabaa17af0b1a9dbf19ac783596`,
  and `ev_74ddedfb9390b23ee2de23b6c1a03029681ade25e64f4c077d9f22d4e2dacf5d`.
- If the wrapper returns false, raw `0xEB3B61` branches to diagnostics,
  conditional cleanup of the output and input buffers, and stream cleanup.
  It then reaches the common lock-release call and returns false. Diagnostic
  behavior, indirect release targets, and runtime outcomes are unknown.
- The decompressed stream begins with a 32-bit entry count. Each entry starts
  with a NUL-terminated byte string read into the row's leading string member;
  the helper consumes it in chunks of up to 256 bytes until the terminator.
  Then the stream supplies 88 fixed bytes: six 32-bit values stored at row
  offsets `0x08`, `0x10`, `0x0C`, `0x18`, `0x14`, `0x1C`; 32 bytes at `0x4C`;
  16 bytes at `0x6C`; and four 32-bit values at `0x80`, `0x84`, `0x88`, and
  `0x8C`. The reader helper advances its cursor and decreases its remaining
  byte count on each read. Evidence:
  `ev_843a6d0d30b596d135e8d25951da30ccca15f6a57ee4c30d29cd08ad4fe1738f`,
  `ev_a65edc80c6f9574aceafcf0098c4c987e2224be606229746b58dba11c31e4bb7`,
  `ev_98b4161fd1d3e8f9e178d18b45f303e4a474f77fe03bf02a982ed7239c53b877`,
  and `ev_6439003593d2d12ccd5bf24439e2e7f24bc4fda7939790eafc20a42ca523889c`.
- The value stored at row offset `0x8C` is checked positive and accumulated
  across entries. The loader resizes its trailing byte vector to that sum,
  then reads exactly that many bytes from the decompressed stream. The other
  fields' meanings and any bytes remaining after this payload are not
  established. Evidence:
  `ev_843a6d0d30b596d135e8d25951da30ccca15f6a57ee4c30d29cd08ad4fe1738f`,
  `ev_f2e940f8fc524ed78543d414fcf5f6ca86279726424cfadc14b50af2f88cb3e3`,
  and `ev_6439003593d2d12ccd5bf24439e2e7f24bc4fda7939790eafc20a42ca523889c`.

### Interpreted
- 0x1361890 = `ExpandCfgFilesInSearchPaths`; 0x12B6C60 = `ListDirectoryFiles`; 0xEB38B0 = `LowMipTextureDb::LoadPak`; 0x10D8A40 = engine init; 0x386D90 = level-keyed hotfix downloader writing a master `hotfix.ini`.
- `dword_1E004FC` is the command-line switch/option registry; the listed switch names are looked up in it. (Section, key) pairings in Initialize are likely, not each proven.

### Unresolved
- Hotfix downloader raw `0x386D90` is not fully decompiled. Round 7 identifies
  the HTTP and local-copy routes, but the selected destination/retry, complete
  failure behavior, and downloader-to-apply sequencing remain unresolved
  (Rounds 7, 9, and 12).
- The generic (non-texture) asset mount / `fsAssetDB` path is not found; `lowmiptextures.pak` is a texture pak only.
- The low-mip pak's serialized entry layout/stride is unresolved; the observed 0x90-byte destination rows do not establish an on-disk record stride (including 0x240). The `0x1361890` block copies candidates into a vector and later iterates a collection; the caller at `0xF07FFB` reads a selected record's `+0x18` value to update fields at `this+0x492C/+0x4930`, but the record fields' meaning and wider use remain unresolved (Round 11). The registry-key names of 0x304BB0 are also not decoded.
- Unreferenced wide-string twins of some switches exist; their users are unknown.

## Round 6: URI registration and hotfix (static, partial)

### Observed
- 0x304BB0 registers a `firefall://` protocol handler under HKCU: key `Software\Classes\firefall`, value `URL Protocol`, `registered_build` compared with the build string `prod-1962`, and `shell\open\command` set to `%COMSPEC% /q /c start "%s" /D"%s" %s --open="%1"`. It also reads the `--open` switch and logs "Unable to open uri: %s". The earlier obfuscation claim was an addressing error (string raw = VA - 0x401400).
- A separate active-sample check of `0x304C77–0x304DB9` also finds
  `.nsr` formatted with `Software\Classes\%s` and passed to a creation call
  under HKCU; `firefall` and the command suffix are formatted separately.
  The file-image IAT identifies the calls as `RegOpenKeyExA`,
  `RegQueryValueExA`, and `RegCreateKeyExA`
  (`ev_b8bc84aa2f47b3d934d4c52bdf772548ade743a5b74a34e55d5a7b9183eff681`).
  These are conditional static paths; formatting, loaded targets, registry
  contents and actual API outcomes are unobserved.
- 0x386D90 (hotfix download, `__thiscall`, level byte at this+28) logs "Hotfix download starting: level %u" and, on paths reaching the later stages, opens `hotfix.ini`, uses the `.include "%u\%s"` format, and reads `[Hotfix] Download-Path`. Its error strings are listed in the round-5 notes.
- A pinned-image trace of the early path found that raw `0x386DCA` compares the DWORD pointed to by `this+0x28` with 1; equality skips an indirect call at `0x386DE0`, and both paths continue into the downloader. That comparison alone is not an early-return gate. The routine checks three nested shared strings at `this+0x24` offsets `+0x18/+0x1C/+0x20` for null or zero length; a failure reaches the "missing path" diagnostic and cleanup at `0x3877E4`. A zero `AL` from `0x12BA130` reaches the "could not create destination" diagnostic and cleanup. Under a zero global byte `[[0x1E4C26C]+0x40]`, a false result from a case-sensitive prefix helper reaches the "path conflict" diagnostic and cleanup. The detailed meanings of those inputs, indirect call and helper failure remain unresolved. The wrapper at `0x386D80` sets `this+4` to 1 after the downloader returns normally, without checking its result; this is not evidence that a download succeeded.
- The destination helper `0x12BA130` takes the nested `+0x1C` string, attempts directory creation for backslash-separated prefixes, ignores those intermediate results, and returns the result of the full-path attempt. Its helper `0x12B71A0` converts UTF-8 to a wide buffer without checking conversion, calls `_wmkdir`, and returns true for zero or, on failure, errno `0x11`. It does not check the existing object's type. For a nonzero result other than `-1`, an indirect call precedes the errno check; whether it returns or alters errno is unknown. These are static calls, not observed filesystem results.
- On the zero-global-byte path, the conflict check tests whether nested `+0x18` text is a case-sensitive prefix of nested `+0x1C` text, after requiring the latter's stored length to be at least the former's length. A false result reaches the conflict diagnostic; the nested `+0x20` text is not an operand of this comparison. Actual input values and the global byte's meaning remain unknown.
- In the inspected setup chain, `0x412200` constructs nested `+0x18` and `+0x1C` from a selected Base-Path and nested `+4` and `+0x0C`, respectively, then replaces `/` with `\` in both results. A conditional `hotfix.ini` path through `0x412140` and `0x412040` can call `0x412200` again before the comparison. The field meanings, text-storage aliasing, other writers, and actual configuration remain unresolved.
- On the normal-return path, `0x412140` skips the optional pass when nested `+0x1C` is null or empty. Otherwise `0x412040` checks the constructed `hotfix.ini` path with `0x12B78F0`; a failed stat or tested `0x4000` mode bit skips loading but still reaches `0x412200` at raw `0x41210E`. If the check succeeds, `0x12DAC30` reads and parses the file; a false result emits a bad-config diagnostic, then also reaches `0x412200`. There is no visible rollback before that call. The file reader checks open, `_fstat64`, and nonempty read results but not `fclose`; it does not reject an empty file at that stage. Neither setup helper provides a checked status to its caller. Exceptions, diagnostic behavior, parser failure conditions and actual filesystem outcomes remain unknown.
- A bounded parser trace shows one possible partial-mutation sequence: a successful include can merge entries into the supplied config and resume parsing; a later malformed quoted value can return false. The caller still passes that same config to `0x412200`, which looks up `[Hotfix] Base-Path`. Thus a prior merged value may be consulted after a parse error; this does not establish that any particular input does so, or that all failure paths retain changes.
- Later, the downloader opens its composed master `hotfix.ini` in `"wt"` mode; a null open takes cleanup before the level loop. For each level, a failed route logs and advances without an include line. A successful route writes an include line with `fputs`; a negative result records failure but does not stop the loop. After an unchecked `fclose`, a recorded write failure takes cleanup before reload. Otherwise the downloader calls `0x412200` and `0x412140` and continues to the `[Hotfix] Download-Path` lookup without checking the latter's return. A parse failure in that reload therefore does not itself abort the downloader, although later gates still apply. These are normal-return paths, not observed file or download outcomes.
- The initial contents of the indirect-call cell at VA `0x1C15EA0` point to raw thunk `0x12C2BC0`, which forwards to formatted-assert helper `0x12C38E0`. At the hotfix call site the supplied string pointers both point to empty strings and the line argument is `0x119`. With that initial target installed, the helper selects the `assert(%s) failed at: %s:%d` format, flushes streams, and calls the exception helper; it has a normal return path if its callees return. The cell's runtime value and non-normal outcomes remain unknown.
- 0x388330 builds `<this+12 root>\<%u level>\<name>` and a URL-or-path. It tests for the `http://` prefix on the string at `this[9]+36`. It then calls 0x388BD0 (which logs "unable to init http", "Bad md5sum: expected %s for %s") or 0x388800.
- The nested-path test is a case-sensitive seven-byte `strncmp` against
  `http://` (`0x388473–0x388490`), and its boolean selects those handlers
  at `0x38863F–0x38867E` when the dispatch is reached. A nested path starting
  with `https://` or `HTTP://` therefore takes the non-HTTP branch; this does
  not establish the final composed argument or effective runtime path.
- 0x3878F0 is the post-download step: it logs "Hotfix OnPostDownload()", copies binaries into `bin\`, renames the prior destination, and reports copy failures.

### Coordinator Ghidra cross-check
- Raw `0x304BB0` maps to Ghidra VA `0x7057B0`. Its complete 5,362-code-unit pseudocode confirms the `HKCU\Software\Classes\firefall` registration path, the `registered_build` REG_SZ comparison with `prod-1962`, `URL Protocol` and `URL:firefall` values, and the shell command format `%COMSPEC% /q /c start "%s" /D"%s" %s --open="%1"`. The registration path writes the command as an expandable string; if existing-key verification/re-registration fails, it attempts to delete the protocol root key. The alternate URI path passes the input through a helper and logs `"Unable to open uri: %s"` when the helper fails and the output remains empty. Evidence: Ghidra pseudocode parent `ev_ff5714f3733e6404ff8b9f5ade9f5ebcc4c14754872a18826515c9293233af7a`, complete view `ev_afc3803fdee9949b305d95c75a7091e115aa4f5f31c15248c879812fac7eaaf6`. This is static control flow; no registry writes or URI launch were observed.

### Interpreted
- Transport is HTTP, with a local-path fallback. When a digest is supplied, the fetchers compare MD5; an absent digest bypasses that comparison. 0x388BD0 is the HTTP route and 0x388800 is the non-HTTP route.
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
- A focused IDA disassembly confirms that HTTP status 200 and a nonempty response body gate the digest path at raw `0x388DC7–0x388E29`. When the supplied digest pointer is nonnull, the body pointer and length enter `0x12F14A0`; four DWORD comparisons at `0x388E84–0x388E9E` check its 16-byte result against the supplied bytes. A mismatch logs and takes the false return path before the destination open; equality or a null digest pointer reaches the open at `0x388F68`. The subsequent write-count failure reaches unlink at `0x388FDB`. This establishes the optional check, not how the supplied bytes were originally produced or any runtime response.
- The installed completion callback raw `0x389050` copies a ClientApi response into the handler at `+0x60` and signals its event. Source response `+0x0C` becomes handler `+0x6C`, while reference-counted source body `+0x1C` becomes handler `+0x7C`. In the traced ClientApi path, `HEADERS_AVAILABLE` queries numeric HTTP status into the former and nonzero `READ_COMPLETE` bytes append to the latter. The hotfix gate uses the body's stored length, not a NUL scan. Callback delivery, notification order and runtime contents remain unknown.
- Constructor raw `0x385BBB–0x385C12` initializes the response at `+0x60` and creates an initially nonsignaled auto-reset event at `+0x80`. No per-call response or event reset is visible in the HTTP handler. When submission at `0x388D70` returns false, request cleanup at `0x388DBF–0x388DC5` falls through to the existing status/body gate at `0x388DC7`, without waiting or clearing those fields. The downloader loop at `0x387659–0x38767F` and retries at `0x38826A`, `0x3882CA`, and `0x3882F2` reuse the receiver. Thus, conditionally, after a callback supplies a 200/nonempty response, a later HTTP submission failure can test the retained response; absent a digest or with a matching digest, it can pass the subsequent digest gate. Actual submission outcomes and callback ordering are unobserved. A successful wait consumes an auto-reset signal, not the retained response.
- On that conditional false-submission path, a passing retained body is written to the **current** route-built destination, not necessarily the prior destination: raw `0x388F68` opens it in `"wb"` mode, and `0x388F90–0x388FD3` writes and checks the selected body length. A complete write returns true and stops wrapper retries; a short write attempts unlink and returns false. The current entry's optional digest is checked against the retained body before the open. Effective paths, response bytes, submission failures and filesystem outcomes remain unobserved.
- Submission raw `0xBC43C0` returns false when manager `+0x21` is zero, manager `+0x20` is nonzero, or request validation fails. Validation requires a nonempty host, port in `1–65535`, nonempty slash-prefixed path, and matching emptiness of content type and body. A previously accepted request does not establish later entries' validity. The examined pump does not clear the enabled flag, and the known direct drain call at `0x3097B7` targets an application manager rather than the hotfix receiver's embedded manager; a normal later rejection on these paths is not established. Actual request values, indirect calls and concurrency remain unknown.
- Request constructor raw `0x3843F0` calls URL parser `0xBCE800` without testing its return. At the parser boundary, `http:///x` and `http://h:0/x` pass the seven-byte HTTP prefix test but fail the parser's host and port checks, respectively, before host/port fields are committed; the initialized empty host then fails submit validation. These are candidate strings, not proven effective hotfix URLs: whether route composition produces them and the readiness/allocation gates permit submission is unresolved.
- Route classification tests nested `+0x24` for `http://`, independently of the selector-0 URL base at receiver `+0x34`; selector 1 instead uses nested `+0x24`. Constructor `0x385BA3` clears receiver `+0x34`; a nonempty `Download-Path` later causes nested `+0x20` to be copied there at `0x387453–0x387456`. On the inspected fresh-object path the earlier selector-0 route occurs before that copy, so its return does not establish a prior successful HTTP response. Later attempts use selectors `0,0,1`; their actual constructed URLs and response ordering remain unobserved.
- Path join helper raw `0x12BBEF0` can replace the base with a colon-containing right operand such as `asset:name`, rather than retaining a valid HTTP root. A `File-001=asset:name` entry can reach this path if admitted by the local stat filter: stat error or a directory result admits it, while a successful regular-file stat excludes it. This is a conditional candidate for a later invalid request, not evidence that such a configuration, stat result, prior callback, or submission failure occurred.
- In the local-copy route, a successful copy with a nonnull digest invokes readback raw `0x12BB2A0` at `0x388AE7`, then hashes the read buffer and compares four DWORDs at `0x388B38–0x388B5B`. Readback failure and mismatch both reach the same `Bad md5sum` log and false return; neither branch calls unlink in this function. The earlier unlink at `0x388A5F` is on a separate copy-failure path. Caller cleanup and runtime file outcomes remain unknown.
- The local route opens the destination in `"wb"` before testing the
  source-open result (`0x38885A–0x38887D`). If the source open returned
  null but the destination open returned nonnull, the routine calls
  `fclose` on that destination and then calls the unlink helper before
  returning false (`0x388A4B–0x388A64`), assuming normal returns. Neither
  cleanup return is tested. Actual paths and filesystem outcomes remain
  unknown.
- Wrapper `0x388230` treats that false return like any route failure and can attempt selectors `0, 0, 1`. If all attempts fail, the per-entry caller logs and advances; no explicit destination unlink was found in those bounded wrapper/caller paths. Each attempt composes its destination from the same receiver `+0x30`, level, and unchanged route argument; the selector and changed argument affect the source candidate. With stable inputs, a later local `"wb"` open truncates that destination. Runtime equality and whether a later attempt opens the file remain unknown.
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
- `0x38B310` is an asset-path reconfigure routine. On the initializer path, raw `0x306D6B` loads global VA `0x1DFFFD4` into ECX and raw `0x306D77` calls it; the prologue copies ECX to EDI. It separately uses global VA `0x1DFFF5C` for search-list manager operations. It reads `Preview`, `searchlocalfirst`, `[FilePaths] AssetPath` (default `system/assetdb`), and `InstallDir` / `Development`; the direct path from `AssetPath` reaches AssetDB-list addition.
- `0x1317AD0` normalises a path (length <= 0x200, appends separator, validates), logging on failure.
- `0x3289D0` is the TwitchTV worker (state `dword_1E6819C`, cases 1..4; strings "TTV_Start failed.", "TTV_Chat_Init failed.", etc.), not an app mode switch.
- Hotfix master ini lines are `.include "%u\%s"` with `hotfix.ini`; section `Hotfix`, key `Download-Path` read after fetch (0x386D90 state 1->2->3->4).

**Interpreted**: The direct path from `[FilePaths] AssetPath` (default `system/assetdb`) to AssetDB-list addition is supported. Other configuration and indirect paths to the ordinary list remain unresolved; see `AssetDB.md` Round 8.

**Unresolved**: on-disk AssetDB format; the `.include` parser inside ini object (0x12DAD70); caller(s) of `0x38B310`; the "AssetDB"/"fsAssetDB" strings were not located this round. Negative claims limited to xrefs IDA reported.
## Round 9: ini directives, hotfix path, AssetDB RTTI

**Observed**
- `0x12DD300` (this = ini object) handles lines starting with `.`; after the dot it string-compares (`dword_1AC4894`, inferred strncmp) against `include ` (8), `include? ` (9) and `include-all ` (12). Other text logs "Did not understand INI processor instruction '%s'". `.include-all` logs ".include-all '%s': directory does not exist" if the directory is missing and otherwise loads each listed file via `0x12DCE00`; a failing file aborts it. `.include?` dispatches through gate `0x12B78F0`: a false gate skips the loader and succeeds; a true gate invokes `0x12DCE00` and propagates its result. Since a `_wstat64i32` error (including not-found at check time) yields a false gate, that case skips successfully; this is not a reliable existence guarantee, and loader failure on the true-gate path still fails the directive. See Round 10 for the predicate and CRT return-value source. The only caller of ini constructor `0x12DAD70` seen is hotfix `0x386D90`; other ini users use other paths (scope: IDA xrefs).
- For pinned `FirefallClient.exe` SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445` (IDA addresses are raw offsets), `0x12DD300` passes input+8 to `0x12DCB20` for both `.include` and `.include?` (raw `0x12DD34E`, `0x12DD3AA`): for `.include` this points after the separator space, while for `.include?` it points at the separator space. `.include-all` passes input+12 (raw `0x12DD402`), after its separator. IDA reports these three direct code xrefs. The helper skips leading space, tab, LF, and CR. For a single- or double-quoted argument it copies bytes through the first matching quote, excluding that quote and any trailing text; the observed scan has no escape handling. An unmatched quote logs and returns `dword_1E66BEC`, whose runtime value is unknown. Unquoted input is copied in full through its first NUL using `strlen` and `Runtime_CopyBytesThunk` (`0x2FCC90`, `0x12DCB96`); this copy does not trim the remainder. After extraction, `0x12DDEE0` is called with `@()` and `${}` delimiters. It returns zero for null/empty input, a nonmatching first byte, or when the first two bytes both equal the requested marker (`0x12DDF10–0x12DDF75`); these calls alone do not establish interior substitution without that initial-marker condition. Round 12 describes the callbacks (`@(...)` config lookup and `${...}` environment lookup). Later conditional use of object `[0]` and `0x12BAA00` composes paths, and `/` is replaced with `\` (`0x12DCD60–0x12DCD79`); absolute-path behavior and runtime outcomes are not established. These are static observations, not proof of a particular runtime directive result.
- For an unmatched directive, the logger call at `0x12DD50D` is followed
  by AL zero and the epilogue (`0x12DD515–0x12DD528`) if it returns.
  The file-image import at VA `0x1AC4894` is `MSVCR120.dll!strncmp`;
  its runtime binding and caller handling of this failure remain unknown.
- On the `.include-all` enumeration path, `0x12DD477` calls `0x12B6C60`
  with a zero-initialized output vector. The caller does not test the
  helper's return value; it computes `(end - begin) >> 2` using signed
  shift and, when that result is zero, skips the loader loop and selects
  `AL=1` after cleanup returns (`0x12DD44B–0x12DD491`,
  `0x12DD4CC–0x12DD4F4`, `0x12DD379`). An empty output alone does not
  establish why enumeration yielded no entries.
- That call supplies pattern `*.ini`. In `0x12B6C60`, `_wfindfirst64i32`
  returning `-1` branches past the append and `_findclose` paths to cleanup
  (`0x12B6D23–0x12B6D31`, `0x12B6E4C–0x12B6E62`). If the initially empty
  output remains unchanged by intervening calls, the caller selects the
  zero-count path. This sentinel alone does not distinguish no initial match
  from an error, nor establish a live filesystem result.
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
- Before that cvar gate, `0x3865C0` calls `0x494BF0` and sets a local low
  byte to 1 only when its result is nonnull and the returned object's byte
  `+0x890` has mask `0x04` set. Otherwise it sets that byte to 0
  (`0x386723–0x386739`). If the cvar gate permits reconfiguration, it
  passes the local DWORD as the second explicit argument to `0x38B310`;
  that callee tests its low byte and, if nonzero, calls `0x389F80` with
  the argument slot's address (`0x38673D–0x386756`,
  `0x38B446–0x38B45A`). The helper clears that slot and, if global object
  VA `0x1E000D8` field `+4` is nonnull and an intervening call returns,
  stores the field there (`0x389F89–0x389FA4`). The local's upper bytes,
  field meanings, and runtime values are not established.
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

**Unresolved**: the AssetDB on-disk format and file-open routines; vtables of fs/ts/tfAssetDB; runtime outcomes if the file changes between status check and open; the source/meaning of the `0x413960` records; the registry subkey and write success for `LastHotfixLevel`; any downloader-to-reconfiguration sequencing.
## Round 10: directory resolver, `.include?`, engine start

**Observed**
- `0x1319520(this=dword_1DFFF5C, out vector, name)` reads the ordinary list (this+8): converts `/` to `\`, a leading `!` marks the name as already absolute (stripped, returned as-is); otherwise it joins each root with `name`, converts UTF-8 to UTF-16 (code page 65001), calls an inferred GetFileAttributesW and keeps entries that are directories (attr 0x10). Guarded by the lock at this+24. Callers: `0xEE5030`, `0xEE5790` and `0xF07FD6` (with "engine/autodetect" at 0xF07FD0; that caller passes results to a helper that reads `*.cfg` and updates 36-byte records).
- `0x12B78F0` (the `.include?` gate): converts the UTF-8 name to UTF-16 (code page 65001) and calls the `_wstat64i32` import at IAT VA `0x1AC4714`. At raw `0x12B793C`, the gate returns true only when that call returns zero and the tested dword has bit `0x4000` clear; any nonzero result or set bit returns false. The dword begins at offset `+6` of the stat buffer. Under the compatible MSVC CRT layout, that offset is `st_mode` and `0x4000` is `_S_IFDIR` ([header](https://raw.githubusercontent.com/tpn/winsdk-10/master/Include/10.0.16299.0/ucrt/sys/stat.h), [types](https://raw.githubusercontent.com/tpn/winsdk-10/master/Include/10.0.16299.0/ucrt/sys/types.h), [Microsoft documentation](https://learn.microsoft.com/en-us/cpp/c-runtime-library/reference/stat-functions?view=msvc-170)). This header is not the shipped MSVCR120 implementation, and live binding is unobserved. Assuming compatible behavior, the true branch is a successful non-directory stat, not proof of a regular file. A stat failure, including not-found at check time, takes the false-gate skip-success path in `0x12DD300`; when the gate is true the later loader can still fail to open the path.
- `0xE54BF0` (oEngineSystem vtable slot 0, no direct xrefs because it is virtual) is the engine start routine: it logs "Operating System", "Total usable system memory", "Memory constrained mode", "Cinematic mode", "--- Initialization ---", "Initializing Main Window", populates display and window-related fields at this+312..340, requires a windowing callback ("Required windowing callback not set"), then "--- Finished Initialization (%.2f seconds) ---". A pinned-image PE/Capstone trace resolves the imports as `EnumDisplayDevicesA`, `EnumDisplaySettingsA` and `GetSystemMetrics`. The settings-or-metrics width, height and frequency triplet at `this+0x14C..0x154` is copied to `+0x138..0x140`; the separate `+0x144/+0x148` values come from global option objects and are passed to window helper `0xE546F0`. Display enumeration selects the settings call; a separate nonzero `this+0xC0` check gates the window-helper path. No exclusion between these paths is established, and the field's meaning is unresolved. This is static flow, not a runtime monitor or window observation.
- Coordinator IDA disassembly identifies the option pointer cells as VAs `0x1E6A9C4` and `0x1E6AA2C`: their pointees' `+0x3C` values supply `this+0x144/+0x148`. If either is signed less than one, both values are replaced by conversions of the respective `+0x20` texts. Raw `0xE53D52–0xE53D9A` associates the cells with descriptor addresses `0x1E6A968` and `0x1E6A9D0` through conditional virtual calls. The exact descriptor-name mapping and runtime option values are not established by this trace.
- A separate pinned-image PE/Capstone trace found that the device enumeration tests `StateFlags & 4` at `0xE54ED0`: a matching record enables `EnumDisplaySettingsA`; exhausting the enumeration skips it. A failed settings call or zero width/height uses `GetSystemMetrics(0/1)` for dimensions and explicitly sets frequency to zero at `0xE54F8C`. The structure layout identifies bit 4 as the primary-device flag; actual devices and results were not observed.
- Coordinator IDA disassembly shows that, when `this+0xC0` is nonzero, `0xE55050–0xE55084` requires six nonzero fields at `+0xF0/+0xF4/+0xF8/+0xFC/+0x104/+0x108`. A missing field branches to a virtual call with the recorded "Required windowing callback not set" message, then returns false. The bounded trace does not establish the individual fields' roles or invocation targets. If all pass, a false result from window helper `0xE546F0` also returns false; zero `this+0xC0` skips these checks.
- A pinned-image PE/Capstone trace found that the constructor initializes the `this+0xB8` block through raw `0x3248F0`, zeroing those six fields. On the non-bypassed startup path, raw `0xE54C33–0xE54C3A` copies an incoming argument into that block through `0xE551F0`; the argument's producer and contents remain unknown. The later helper `0xE53AC0` tests and calls the `+0xF0` value at raw `0xE53E5F–0xE53E69`. No other field's invocation was established in the bounded paths, and no indirect target or runtime call was observed.
- IDA instructions refine that copy: `0xE551F0` loads source `+0x38` and stores it at destination `+0x38` (`0xE552FF–0xE55302`). With destination `engine+0xB8` at the startup call, that writes `engine+0xF0` from the incoming descriptor's `+0x38`. This alone does not establish the descriptor producer, its live value, subsequent writes, or the invoked target.
- One candidate producer is `ClientApplicationInitialize`: after initializing a stack descriptor at `[EBP-0x12C]`, it stores literal `0x007036C0` at `[EBP-0xF4]`, its `+0x38` field (`0x306D7C–0x306D82`, `0x306E8C`). It passes that descriptor to `0x10D8A40` (`0x30704E–0x30705A`), whose candidate slot-zero call passes it onward at `0x10D8C66–0x10D8C7F`. If that call selects `0xE54BF0` and the value is unchanged, the copy supplies the literal to engine `+0xF0`. Under the pinned image's PE mapping, VA `0x007036C0` corresponds to raw `0x302AC0`; the file bytes there begin an x86 sequence ending in a return at `0x302B1F`. The literal is not raw offset `0x7036C0`. Intervening helper effects, instance/vptr identity, image relocation, and runtime invocation remain unproved.
- At raw `0x302AC0`, original-file x86 instructions test byte VA `0x1E4B096` and return if it is zero. Otherwise they call `0x302A60` and `0xBF2A70`, then check other globals and conditionally call `0x1010AC0` and `0x369A30` (`0x302AC1–0x302B1F`). These are static candidate callback effects, not evidence that the descriptor or target was used.
- Window helper `0xE546F0` registers procedure VA `0x01253940`, which maps to raw `0xE52D40` (not raw `0x1253940`). A pinned-image PE/Capstone trace found four stack arguments, message-specific dispatch and a common `DefWindowProcW` path at raw `0xE535C2–0xE535CC`. The procedure uses indirect callbacks whose targets remain unresolved; the trace did not observe Windows messages or establish the six guarded fields' roles.
- Coordinator IDA instruction and jump-table bytes (index table raw `0xE5371C`, target table raw `0xE53708`) show that `WM_DESTROY` (`2`) selects raw `0xE52FEC` and returns zero, while `WM_CLOSE` (`0x10`) selects `0xE52E94`, calls an unresolved pointer at `[EDI+0x50]`, then returns one on normal continuation regardless of that call's result. These routes bypass the common `DefWindowProcW` path; no runtime messages or callback invocations were observed.
- Message `3` (`WM_MOVE`) selects the common `DefWindowProcW` path: byte
  raw `0xE5371D` is 4, selecting target slot raw `0xE53718`, whose VA
  `0x12541C2` maps to raw `0xE535C2`. The path calls the file-image
  `USER32!DefWindowProcW` import and reaches the epilogue without a local
  result overwrite (`0xE535C2–0xE535ED`). This assumes preceding calls
  and the cookie check return normally; an optional earlier helper can
  affect a saved argument. Actual delivery and live import binding are unknown.
- Message `0x82` (`WM_NCDESTROY`) instead selects the common
  `DefWindowProcW` path at raw `0xE535C2` via byte raw `0xE537C6` and target
  raw `0xE53760`. The result reaches the epilogue without a local overwrite;
  this assumes the call and cookie check return normally. Runtime message
  delivery and teardown effects remain unknown.
- Message `0x84` (`WM_NCHITTEST`) selects handler raw `0xE530CB` through
  index byte raw `0xE537C8` and target slot raw `0xE53738`. The handler
  calls a getter at global VA `0x1DFE970` slot `+0x3C`, then slot `+0x13C`
  on its result. Zero AL selects the common `DefWindowProcW` path; nonzero
  returns 1 through the epilogue (`0xE530CB–0xE530F1`). Live receiver,
  callback target and message delivery remain unknown.
- Message `0x1C` (`WM_ACTIVATEAPP`) branches directly to `0xE52EA3`.
  A nonzero result from callback `[EDI+0x4C]` returns zero immediately;
  otherwise the handler calls slot `+0x13C` and compares `wParam` with 1.
  The unequal path conditionally calls slot `+0x138` with 0, calls slot
  `+0x128` with 0, optionally calls `[EDI+0x38]`, and repeats
  `ShowCursor(1)` while its signed result is negative
  (`0xE52F61–0xE52FB0`). Normal branches return zero, bypassing the default
  procedure. Callback targets and runtime message delivery remain unknown.
- Message `0x14` (`WM_ERASEBKGND`) selects raw `0xE52E23` via index byte
  raw `0xE5372E` and target slot raw `0xE53714`. Depending on global byte
  VA `0x1EDB5F8`, an indirect slot `+0x134` result and another object's
  byte `+8`, the handler may call slot `+0x13C`. If that call returns zero,
  it calls `GetClientRect` and helper `0xE52D00`, testing neither return.
  Normal continuations return 1 through the epilogue, bypassing
  `DefWindowProcW` (`0xE52E23–0xE52E8F`). Targets, rectangle validity and
  actual message delivery remain unknown.
- The same tables map message `5` (`WM_SIZE`) to raw `0xE533AA`
  (index byte raw `0xE5371F` is 1; target raw `0xE5370C` is VA
  `0x1253FAA`). A nonzero global byte VA `0x1EDB5F8` calls `InvalidateRect`
  and then returns zero on normal continuation. Otherwise the handler calls
  `GetClientRect` without testing its result, calls object slot `+0x58`,
  and, subject to message-parameter and rectangle gates, calls slot
  `+0x54` with a selected state and rectangle-derived dimensions
  (`0xE533C5–0xE5344B`). That path also clears EAX and jumps directly to
  the epilogue at `0xE535D2`, bypassing `DefWindowProcW`. Indirect targets,
  valid rectangle contents, message delivery and runtime effects remain
  unverified.
- Conditional on the engine-system instance and its constructor-installed
  vtable VA `0x1C77C2C` being in use at each call, file-image slots
  `+0x58/+0x54` select raw `0xE4FB20/0xE53FA0`, respectively. The former
  returns receiver field `+0x130`. Alias initialization copies the address
  of the factory's instance slot through globals at raw
  `0x2D2D60–0x2D2D75`; the handler reloads its global before the second
  virtual call. Neither actual receiver nor retained vtable is established
  at runtime.
- A pinned-image PE/Capstone trace connects that pointer to the guarded block on the normal helper setup path: raw `0xE55086–0xE55099` passes `this+0xB8` to `0xE546F0`, which passes that value to `SetWindowLongA` with index `-21` at `0xE548D8–0xE548DC`; the procedure retrieves index `-21` with `GetWindowLongA` at `0xE52DB5–0xE52DC5`. If that stored value is retrieved, `[EDI+0x50]` aliases `this+0x108`, copied from incoming argument `+0x50` by raw `0xE55323–0xE55326`. The bounded procedure path does not check the retrieved pointer or callback for null before the close call, and the helper does not establish that the store succeeded. The actual runtime target remains unknown.
- A null `CreateWindowExW` result branches away from the userdata store at
  `0xE54855–0xE54857`. On the nonnull path, the code does not test the
  `SetWindowLongA` return: the subsequent test at `0xE548E9` examines the
  result of the intervening call at `0xE548E3`, not the store. The PE import
  table identifies that call's IAT slot VA `0x1AC4BAC` as
  `USER32!IsWindowUnicode`; a zero result takes a reporting path and both
  branches rejoin at `0xE54906`. Subsequent work can iterate before the
  normal `AL=1` return at `0xE5499C`. Actual window creation, store success,
  live import binding and message delivery remain unobserved.
- A separate pinned-image trace found an app-local descriptor constructed at raw `0x306D82`, with PE VA `0x703AF0` (raw `0x302EF0`) stored at descriptor `+0x50` at `0x306EB4`. It is passed to raw `0x10D8A40` at `0x30704E–0x30705A`, which forwards it to a service's virtual slot 0 at `0x10D8C56–0x10D8C7F`. If the service cell holds an instance with the candidate `oEngineSystem` vtable VA `0x1C77C2C`, that slot targets `0xE54BF0` and the copy carries the field into `this+0x108`. Live instance and vptr identity and target selection remain unobserved.
- The pinned-image CRT initializer table places alias-copy routines
  `0x2D2D60` and `0x2D2D70` before factory registration `0x2D2E00`: the
  aliases copy the address of instance cell VA `0x1E00470`, not the instance
  itself. The factory walker at `0x2EAF3B` can populate that cell before the
  application initialization call at `0x2EB18F`; allocation failure stores
  null. The later indirect call does not check the cell's object or vptr.
  The initializer table's raw offsets `0x16C64C4`, `0x16C64C8`, and
  `0x16C64D4` map through their PE section to VAs `0x1AC78C4`,
  `0x1AC78C8`, and `0x1AC78D4`, respectively. Runtime execution and
  intervening changes remain unknown; table registration is not observed
  execution. See `CrashHandler.md`.
- The candidate callback at raw `0x302EF0` takes no explicit stack arguments. A pinned-image trace found that it calls `0x30BFE0` with `"login"` if `App+0xB80 == 1`, or with `"Forcing Shutdown"` if `App+0x0C` is already nonzero. Otherwise it sets that byte, may call a reporter if `App+0xA28` is null, calls `0x2FD8A0` using that field, stores `EDX:EAX` to `App+0x10/+0x14`, and calls `0x30D790(App, 0, 0)`. Reporter continuation and the latter calls' full semantics remain unresolved. No later explicit descriptor `+0x50` store was found between `0x306EB4` and `0x30705A`, but intervening indirect effects were not excluded.
- After that call to `0x30D790`, if `0x494BF0` returns a non-null object with non-null `+0x820` and signed `+0x0C > 3`, it calls `0x490150`. On the branch where state is not 6 or 7, or `+0x83D & 3` is nonzero, `0x490090` sets byte `+0xB94`, calls `0xBD2090` if `+0x820` remains non-null, clears it and sets `+0x0C` to 1, provided preceding calls return. States 6/7 with the bits clear follow a separate path. Otherwise `0x30D790` passes `{1,0}` to `0x30DEB0`; if `App+0x0C` is still nonzero there, that helper bypasses ordinary insertion at `0x30E00A`. Intervening callees, object identity, branch selection and runtime effects remain unobserved.
- Selector `0x494BF0` reads the global app and selects the field at `[App+0xB98]+0x1C`, `+0x10`, or `+0x58` for mode 1, 2, or 3 respectively; other modes return null. Recognized modes assert on a null `App+0xB98` then dereference it if the assertion call returns. These field sources do not establish which object or mode is present at the close-path call.
- The candidate callback's mode-1 and already-set `App+0x0C` branches both return before calling `0x30D790` (`0x302F15–0x302F62`). The later selector reads the mode again after intervening calls, so its value is not proven to remain the value tested earlier.
- In the state-6/7 branch of `0x490150`, if `+0x83D & 3` is clear, a nonzero `+0xB94` returns; otherwise it sets that byte, calls `0x49DCC0` and `0x4A7530`, then jumps to `0x4901F0`. That continuation constructs a local descriptor and calls `0x498350`, whose own gate requires non-null `+0x820` and signed `+0x0C > 4`. If its gate passes and calls return, it writes a time-derived pair at `+0xE0/+0xE4`, copies `+0x878/+0x87C` to descriptor `+0x18/+0x1C`, calls `0x499840`, and returns `AL=1` without testing that call's result. Intervening calls may affect the later gate; submission and delivery are unobserved.
- In `0x499840`, the encoder is passed code 24 and descriptor `+0x18/+0x1C`; a zero encoder result skips the `0xBD3B20` call, while a nonzero result reaches that call with channel 2 (`0x4998C4–0x49991A`), assuming intervening calls return. The earlier `0x498350` success byte does not report whether encoding succeeded or transport delivered anything.
- The same app-local descriptor has VA `0x703A50` (raw `0x302E50`) at `+0x5C`, written at raw `0x306E71`. On the conditional engine-copy path, `0xE55335–0xE55338` copies that field. For `WM_KEYDOWN` (`0x100`), the window procedure's index byte at raw `0xE53844` selects target-table slot 3, which points to raw `0xE52FFF`; that handler calls `[EDI+0x5C]` without a null check. If the candidate descriptor was copied and successfully stored as window userdata, this can call `0x302E50`. The callback returns zero when byte VA `0x1E4B096` is clear or the singleton's virtual slot `+4` returns false; otherwise it calls slot `+0x8C` with two arguments and returns one. The service selection, userdata store, message delivery and live callback target are unobserved, and slot `+0x8C` remains unresolved.
- On normal key-down callback return, `0xE53009` overwrites EAX without testing the callback result. Message `0x201` branches directly to that same continuation without the key-down callback. A global-derived object's slot `+0x12C` gates a path that may call `SetCursor` and further indirect callbacks; both paths normally reach `DefWindowProcW`. These targets, actual message delivery and API effects remain unobserved.
- For `WM_KEYUP` (`0x101`), index byte raw `0xE53845` selects slot 4 and handler `0xE52FF3`, which calls `[EDI+0x60]` without a null check and then reaches `DefWindowProcW`, without testing the callback result. The app descriptor writes candidate VA `0x703A90` (raw `0x302E90`) at `+0x60` at `0x306E82`; `0xE5533B–0xE5533E` copies that field on the engine path. This candidate has the same byte and singleton slot `+4` gates as the key-down callback, then calls unresolved slot `+0x90` with two arguments and returns one. The first is `wParam`; the second is the saved `lParam`. With the earlier helper enabled, that local is passed by pointer and reloaded after the call; its selected key-up path has no explicit write to it, though indirect or reentrant effects remain unknown. The copy, userdata store, message delivery and live targets remain unobserved.
- For `WM_CHAR` (`0x102`), table byte raw `0xE53846` selects handler `0xE5366D`. It calls `[EDI+0x4C]` without a null check; a true return exits with zero. Otherwise it saves high-surrogate-range values at VA `0x1EDB5F4`, and combines low-surrogate-range values with that saved value without validating a preceding high surrogate. It then conditionally calls singleton slot `+0x118` or callback `[EDI+0x44]`, with slot `+0x11C` as the latter's false-result fallback. Normal paths return zero rather than reaching `DefWindowProcW`; slot meanings and live targets are unresolved.
- On the non-high-surrogate path, slot `+0x110` returning false or the
  unsigned character value in ESI being below `0x20` reaches the
  `[EDI+0x44]` call without a null check (`0xE536C4–0xE536DD`). A true
  slot return with ESI at least `0x20` takes the other branch. This is
  conditional on the earlier callback returning false and the intervening
  indirect calls returning; live callback values remain unknown.
- The app descriptor writes candidates raw `0x302A50` and `0x302E00` at `+0x4C` and `+0x44` respectively; the conditional engine copy carries both fields (`0xE55311–0xE55320`). The first returns byte VA `0x1E4B0B0`. The second checks byte VA `0x1E4B096` and singleton slot `+4`, then conditionally calls slots `+0x9C` and `+0x88`, returning one on that enabled path. These candidates reach `WM_CHAR` only if the service, copy and userdata conditions hold; actual messages and singleton state remain unobserved.
- `StartupWindowProcedureProjection` models only the two identified message routes and optional 32-bit callback-slot address equality; it does not call native code or establish user-data provenance. Its close return is supplied only for a selected normal continuation; other messages remain unmodeled.

**Interpreted**: the dispatcher skips on any `_wstat64i32` error, including not-found at check time; under the compatible CRT layout it also skips a directory. The later open means this is not a reliable existence guarantee.

**Unresolved**: AssetDB on-disk format; vtables of fs/ts/tfAssetDB; the candidate records' field meanings and full application after the expanded `*.cfg` collection returns to `0xF07FFB`. Ghidra pseudocode for its containing function now shows a selected record's `+0x18` value feeding a calculation that updates caller fields `+0x492C/+0x4930`; see the Round 11 caller-side cross-check. This does not identify the fields' semantics or all uses. Negative claims are limited to IDA xrefs.
## Round 11: cfg/list expander, ini loader, oEngineSystem vtable

**Observed**
- `0x1361890` (`__fastcall`-like: ecx = input string vector, edx = output; stack arg = scratch) iterates a vector of strings, expands each through `0x12B6C60` (the same directory/wildcard enumerator used by `.include-all`; it uses MSVCR120 CRT imports `_wfindfirst64i32`, `_wfindnext64i32`, and `_findclose`, not direct Win32 FindFirstFile APIs; see Round 5), then calls `0x12BBEC0` to compose candidate paths in local scratch and copies a composed candidate into a vector slot at raw `0x13619E2`. Later in the same block, a collection is counted and iterated; each indexed item reaches a direct call at raw `0x1361AF8`, whose target is raw `0x12BB660`. The record fields' higher-level meanings remain unresolved. This is a `*.cfg` file-list/glob expansion block, not evidence of `.pak` handling. IDA would not decompile it, so this comes from disassembly. Its only caller is in the function at raw `0xF07900` / VA `0x1308500`, with the direct call at raw `0xF07FFB` / VA `0x1308BFB`; that function also calls `0x1319520` with `engine/autodetect`.
- A zero return byte from the per-candidate call at `0x1361AF8` skips the
  current candidate's remaining processing and increments the loop index;
  another candidate is attempted if the unsigned bound permits
  (`0x1361AFD–0x1361AFF`, `0x1361E34–0x1361E49`). This does not identify
  the cause of the failed read or establish that a later candidate succeeds.
- A Ghidra cross-check maps VA `0x1762490` to raw offset `0x1361890` and confirms the calls to VA `0x16B7860` (raw `0x12B6C60`) and VA `0x16BCAC0` (raw `0x12BBEC0`). The function also tokenizes text using the delimiter at VA `0x1C5CC44`, whose bytes are `2C 20 09 00` (comma, space, tab, NUL). When six tokens are collected, it parses the first two as hexadecimal, the third as signed decimal, the fourth and fifth as unsigned decimal, and sets a byte from whether the sixth token begins with `M`/`m`. It matches the first two values against 36-byte records at offsets `+0x04` and `+0x08`, clears `+0x0C`, and writes parsed values at `+0x14`, `+0x18`, `+0x1C`, and `+0x20`; a later pass logs remaining unmatched entries as missing graphics adapters. These observed fields do not establish their semantics. Evidence: function dossier/pseudocode `ev_96828ab36ec8d14e27418b072e08a09140c7394b80d9152c65458a4c175c6e3f` / `ev_5acd486f8c84b2037873e511cedec366113c7f559cd1285045b5d184cf24ca7c`, file-offset mapping `ev_3373621e987bcd6256d86bab0225af866b352b2aca1aea40452bc62378595579`, and delimiter bytes `ev_a7404d3ecdaec62e1be8b5ee94d9859e4b636142814340b923711f61b7c1501e`.
- File-image imports identify the tokenizer and numeric converters as `MSVCR120.dll!strtok_s`, `strtoull`, and `strtoll`. The token loop requests a seventh token but does not reject it; fewer than six skip the update (`0x1361C48–0x1361C77`). Numeric conversions pass null end pointers, and this traced path does not check conversion errors before using the low 32 bits (`0x1361C81–0x1361D11`). Consequently, subject to the live CRT behavior and a matching eligible record, a malformed numeric field can still reach a record update; actual files and execution remain unknown.
- The fifth nonempty token is passed to `strtoull(token, NULL, 10)` and its low 32 bits are stored at record `+0x1C` (`0x1361D02–0x1361D11`). Under the later same-receiver and file-image getter assumptions, the comparison treats those bits as signed: for example decimal `2147483648` yields `0x80000000`, which compares below 800. No numeric-range check is present on the inspected update path; file contents, matching and execution remain unknown.
- Each line scans all 36-byte records, updating every eligible match of the first two fields and clearing eligibility before the remaining writes (`0x1361CC0–0x1361D3B`). Subsequent lines and candidate files continue the scan; absent an intervening eligibility write, a later match skips a record already updated. The first matching line in traversal order therefore wins for that record, but actual file ordering, inputs and execution remain unknown.
- The traced path appends qualifying autodetect roots in their existing list order, expands `*.cfg` per root, processes candidate paths by increasing vector index and reads lines sequentially (`0x1319687–0x1319714`, `0x1361930–0x1361A5E`, `0x1361AF1–0x1361AF8`, `0x1361E34–0x1361E49`, `0x12B9EE5–0x12B9F4E`). No sort was found in those inspected stages. The preexisting root order and CRT enumeration order remain unknown.
- The caller constructs the matched records from a file-image `d3d9.dll!Direct3DCreate9(32)` result and calls its virtual slots `+0x10` and `+0x14` (`0xF07998–0xF07A86`). It copies identifier-buffer offsets `+0x428/+0x42C` to record `+4/+8` and initializes eligibility byte `+0x0C` to 1 (`0xF07CFA–0xF07D2E`); the append path copies those fields into the vector (`0xF0DACF–0xF0DADB`). Under the `IDirect3D9` and `D3DADAPTER_IDENTIFIER9` layouts, these correspond to adapter enumeration and vendor/device IDs. The identifier-call result is not checked before the reads in this path; live bindings, valid returned data, and actual adapters remain unknown.
- After the device-creation path, `0xF06BC0` selects an indexed 36-byte record and stores its `+0x1C` value at receiver `+0x9C` when record `+0x0C` is zero; otherwise it stores 9999 (`0xF06C18–0xF06C27`, `0xF06C7C–0xF06C90`). An out-of-range index reaches a diagnostic that may return before the indexed access. Selected values, indirect effects, field meaning, and execution remain unknown.
- A later static candidate reader is at `0xE9BF7F–0xE9BFF3`. When three separately loaded option bytes at `+0x40` are zero, it calls global `0x1DFE970`'s slot `+0x3C` and the returned object's slot `+0xA8`, then compares the result's `+0x18` signed against 800 and, on a second lookup, 1100. File-image slots at raw `0x1877348` and `0x1878B7C` point to raw `0xE96380` and `0xF05900`: these return `[0x1DE05FC]` and receiver `+0x84`, respectively. Under those targets the comparison reads receiver `+0x9C`; values below 800 take a fallback path, while the second lookup chooses 2 below 1100 or 3 otherwise. `0xDD5470` forwards a changed 2 or 3 to an indirect setter. The initializer at `0xED18F8` also dispatches on `[0x1DE05FC]`, but live slot targets, receiver continuity, the independent second lookup, setter behavior, field meaning and execution remain unknown.
- The three option initializers name those checked cells `rd.ati`, `rd.laptop`, and `rd.intel`, respectively, each with file-image default text `0` (`0x2DB6B0`, `0x2DB730`, `0x2DB6F0`). Any nonzero checked byte takes the choice-1 path; all three zero permit the threshold comparisons. These defaults do not establish live configuration or initializer execution.
- In the selected-record path, `0xF06BC0` classifies record `+4`: `0x1002` selects the ATI case and `0x8086` the Intel case (`0xF06C96–0xF06CD9`). It conditionally sends corresponding Boolean values to the `rd.ati` and `rd.intel` descriptors via console slot `+0x88` (`0xF06DA8–0xF06E0C`). `rd.laptop` is similarly set from receiver `+0x98`, copied from record `+0x20` if eligible data matched, otherwise zero (`0xF06C69–0xF06C76`, `0xF06D82–0xF06DA2`). The parser sets that byte according to whether token six starts with `M` or `m`; live setter dispatch, data and execution remain unknown.
- One conditional startup route places those setters before upload selection: engine slot zero at `0x10D8C7F` can select file-image target `0xE54BF0`, whose renderer setup can reach `0xF06BC0`; after a nonzero engine result and descriptor gate, `0x10D8D7F` calls `0xE9BDA0`, containing the option checks. The intervening renderer dispatches and branch conditions, live vtables, reentrancy, later writes and execution remain unobserved.
- In the candidate setter chain, `0xE41360` defers a value if live descriptor flags at `+0x0C` contain `0x400` and its fifth argument is zero: it stores pending text at `+0x24` and sets `+0x28`, without updating Boolean `+0x40` on that branch (`0xE414C3–0xE414DF`). Otherwise it may skip an equal value or update `+0x40` at `0xE415B3` before returning. The three relevant file-image initializers pass zero flags; this does not establish their live flags or a pending-update drain before selection.
- A whole-file exact-byte scan for the three descriptor VAs and their `+0x0C` addresses found the descriptor initializer, setter argument and registered-trampoline references, but no literal reference to those `+0x0C` addresses. This does not exclude indirect or computed writes; construction registers descriptors for lookup (`0xDD51F0–0xDD51F3`), and live flags remain unknown.
- On the construction path, `0xED17C7–0xED17DC` publishes the constructed object to `[0x1DE05FC]`. The constructor's file-image vtable VA `0x1C79ED4` has slot `+8` pointing to raw `0xF08680` (slot raw `0x1878ADC`). If the dispatch at `0xED18F8` selects that target, it retains the receiver and passes it to `0xF07900` at `0xF0871E`; after the relevant parser and device-result gates, the saved pointer is passed to `0xF06BC0` at `0xF082BA`. Thus the `+0x9C` write and the later getter can refer to the same object if the global and live vtables remain compatible. This is a conditional static path, not observed initialization or comparison.
- Choices 2 and 3 pass descriptor VA `0x1E6ECE0` to `0xDD5470`; fallback 1 passes the same descriptor to the setter directly. The file-image initializer at `0x2DA1D0–0x2DA1FF` constructs it with name `rd.vtUploadsPerFrame` and default text `3`; constructor `0xDD5158` writes the descriptor pointer to its own `+0x5C`, cell VA `0x1E6ED3C`. The constructed console's file-image slot `+0x88` selects `0xE41760`, which formats the integer and dispatches through slot `+0x98`; the file-image target `0xE41660` forwards through slot `+0x80`, whose file-image target is `0xE41360`. That routine can update or defer the value under its own gates. Independently, after an option-byte gate, `0xEA461C–0xEA46F6` reads `[0x1E6ED3C]+0x3C` as a loop bound. Initializer execution, later pointer writes, live setter targets and option value remain unknown.
- The `0xEA46F0` loop compares the option value with an attempt counter, not a count of successful uploads. Each call to `0xEA5560` increments that counter regardless of the helper's return (`0xEA4FEF–0xEA5008`); the helper's returned item count is accumulated separately. The bound is checked at the outer loop, so an entered inner batch may make multiple attempts before it is checked again. Buffer acquisition outcomes, actual work and execution are unknown.
- `0xEA5560` makes three slot `+0x50` acquisition calls using resource fields `+0x1A84`, `+0x1A88`, and `+0x1A8C`, before checking any result (`0xEA55EB–0xEA567D`). If any is zero, a diagnostic precedes reverse-order slot `+0x54` calls for the nonzero results, and the helper returns zero if those calls return normally (`0xEA58EA–0xEA5958`). All-nonzero acquisitions allow copies and bookkeeping; the caller can still increment its attempt counter and perform later cleanup after a failed acquisition. Live virtual targets and effects remain unknown.
- The later 32-record cleanup requires state `4` and all `+0xB0` bytes through count `+0x34` nonzero (`0xEA5031–0xEA5054`); zero count passes, negative count does not. It does not test the failed helper's return. An eligible record has `+0xA4` cleared and enters `0xE99EC0`, which can clear its state and return nonnull pointers to stacks (`0xEA50E8–0xEA50F4`, `0xE99F0F–0xE99FB8`). The failed acquisition bypasses the helper's completion-byte write, so an outstanding zero byte prevents that record's cleanup. These are conditional paths, not observed recycling.
- On the traced ordinary record path, reset clears the count and completion bytes; allocation sets count to 1, and append increments it (`0xE99F30–0xE99F46`, `0xEA40B0`, `0xEA400B`). An outstanding zero completion byte can produce a work descriptor for that record (`0xEA4962–0xEA4995`), and failed acquisition bypasses its completion-byte write at `0xEA586A`. Absent alias or intervening writes, that record therefore cannot pass the cleanup scan on the failed attempt; other records may already qualify. Other initialization paths and runtime ordering remain unknown.
- Records have `0xB8` stride, and reset clears two completion bytes at `+0xB0`. The append path selects state 1 and matching/adjacent data, uses count `+0x34` to index or size copies, then increments it and changes state when the signed result is at least 2 (`0xEA3EB0–0xEA401F`). Thus the ordinary serialized path limits appends, but the accesses precede that check; the completion scan compares against the signed count rather than an independent capacity of two. Corrupt or alias-modified counts, concurrent writes and runtime inputs remain unknown.
- A bounded decoded scan of `0xEA3000–0xEA5FFF` found two explicit non-stack `+0x34` writes: the ordinary initialization to 1 and append increment. In the normal serialized 1-to-2 case the latter changes state away from 1. This is not a global invariant: if state 1 already has count 2, the indexed 16-byte write at `0xEA3F67` spans `+0x28–+0x37`, including the count, before the increment and check. Other aliases, indirect writes and concurrency were not excluded.
- **Caller-side Ghidra cross-check:** The only documented direct caller is the function at VA `0x1308500` (raw `0xF07900`); the mapped call site is VA `0x1308BFB` (raw `0xF07FFB`). Its pseudocode clears the 36-byte record vector at `this+0xC0` before the expander call and, afterward, under a global-flag and positive-`this+0x492C` gate, reads the selected entry's `+0x18` value using index `this+0x240`. If nonzero, that value rescales `this+0x4930` by the prior `this+0x492C`, then replaces `this+0x492C`. The caller also calls `0x1319520` with `engine/autodetect`. This establishes one static downstream use of a parsed record field, not the field's semantic name, the purpose of the caller-state values, whether the gate executes at runtime, or exhaustive caller/use coverage. Evidence: caller function/pseudocode dossier `ev_fe5a5f2dc1a5cedaa9ca633870e741d4ae2de9d59395ea472f22f2baeaf52d8f`, selected pseudocode page `ev_37e1653df9022950521a2abad881273688c9922b3734b8b717391f2ec76bf350`, and prior raw-offset mapping `ev_d91160a9f326148b565a328872caf7415a36bb16a38e07a8d7419b572289c330`.
- **Instruction-level qualification:** At `0xF0807F–0xF080A0`, the
  multiplication keeps only the low 32 bits before unsigned division; it
  is not a full-precision product. The divisor is checked as signed positive
  earlier, but an out-of-range diagnostic can intervene and, if it returns,
  execution continues to the indexed access. At `0xF07A22–0xF07A30`,
  `[ebp-0x4B8]` receives `this+0xC0`; the two indexed reads therefore use
  that same descriptor and index, assuming the saved local remains intact.
  They reload the base pointer separately (`0xF0806F–0xF08077` and
  `0xF08096–0xF0809C`), so the same-value interpretation remains conditional
  on the relevant memory not changing between reads.
- `0x12DCE00` (ini file loader used by `.include`/`.include?`): returns false with a logged message if the name is empty, the open through `0x12BB660` fails, or the parsed content cannot be read (`0x12DB5D0`); otherwise it walks a section map (red-black tree) and merges each key/value into the target ini object (`this`), logging a message per key that cannot be inserted. In `.include?`, a false gate bypasses this loader; a true gate invokes it and propagates failure. A stat failure, including not-found at check time, is skipped successfully; a later open failure on the true-gate path is not.
- oEngineSystem constructor is `0xE4DFA0` (sole code xref `0xE4E6E3` in `0xE4E660`, which has no xrefs). The vtable is at file offset `0x187682C` / VA `0x1C77C2C` (slot 0 = `0xE54BF0`, slot +0x20 = `0xE55990`, slot -1 = `0x1CD439C`, likely RTTI locator); only code reference to the vtable VA is `0xE4DFDE`. Byte search for the slot-0 pointer (`F0 57 25 01`) found exactly one match.
- `dword_1E60EA4` has 424 data xrefs. Among them I scanned for `call [reg]` (slot 0) within 8 instructions: only `0xF54DAF/0xF54DFB`, which act on another object, so no slot-0 call on `[dword_1E60EA4]` was found by that bounded historical scan. The pinned-client follow-up identifies a conditional slot-zero call at `0x10D8C7F` through the final alias, superseding that negative as evidence of no candidate call. RunLoop uses slot +0x20 (0x3099DB); `0x3073F3` uses +0x54.

**Interpreted**: The earlier hypothesis that slot 0 is invoked through a different register path or helper is superseded by the static candidate at `0x10D8C7F`; its runtime target and execution remain unobserved.

**Unresolved**: AssetDB on-disk format and fs/ts/tfAssetDB vtables (no constructor located; scoped to RTTI string/IDA xref search). The generic AssetDB `.pak` open path is not identified; the `0x1361890` `*.cfg` expander is not evidence for it.

## Round 12: hotfix config schema and path roots (static)

### Observed
- The hotfix setup routine at VA `0x787500` (raw `0x386900`) calls `FUN_016dd2d0("Hotfix", "Download-Path", "http://dl.firefall.com/hotfix")`. This establishes the configured default, not the effective URL when an INI value overrides it. Ghidra pseudocode Evidence: `ev_7174cf983edd3e4fc5b2a7dd3222ac14ebd22fc11f8847b2df8f0b29cbd2db8f`.
- On paths reaching the later stages, the downloader at VA `0x787990` (raw `0x386D90`) opens `hotfix.ini`, calls the hotfix route for successive levels, and writes `.include "%u\%s"` lines for successful levels. It reads `[Hotfix] Download-Path` after this loop. Ghidra pseudocode pages: `ev_6b31bef650a83c816477c54627f2caf7e7f3b5131b5ba3092479903f7fa16079` and `ev_d84fd1c143f84d9cac29c967c9d7f702f18fde99fa65207c4622282621fe37b6`; direct-callee inventory: `ev_90f42b4ff1247cced6a5072399b5ddb1ac7201603a6047f9a6f737baf6e07685`.
- After the master-INI reload attempt, the downloader reads `[Hotfix] Download-Path` at VA `0x787FEE` and substitutes an empty string when absent. Missing or empty values skip the updates to nested `+0x24` and outer `+0x34`; their prior values remain unknown. For a nonempty value, helper raw `0x412D30` assigns it to nested `+0x24` and composes it with nested `+0x0C` into nested `+0x20`; the caller copies that composed value to outer `+0x34` at VA `0x788053`. This corrects the earlier claim that the raw lookup value is always copied directly to `+0x34`. The per-file loop calls wrapper raw `0x388230`, which calls route raw `0x388330` and may retry. Ghidra downloader/wrapper/route Evidence: `ev_58e6ff60444a695a8ed9c71c514060fd06d1edc476842fff8a6221975740fb7c`, `ev_7d16581f798093a2c2e151380dc4f66968fc9d47f64d36b19b3da738c61e3882`, `ev_66e0ff11eaaed396707fd3b9d957c2c31c30269680a3af000f385a57da2133a9`, and `ev_1fc73ed3fe1957d9a9b9bda75a806beb21ccf5acfb6f98a5307b211dc9f755a3`; empty-string test and reference-copy Evidence `ev_7830cc3564d3e0a7e2a5d53ccae2ac57238baf28dafc0ee7f56773052c828638` and `ev_f0cd20cafbeaf3c161b0410652bbe8d76bde5ef61335ac5e5f003689a232faf1`. Static observations do not establish an effective URL or successful route.
- On the observed construction path, raw `0x386900` obtains App-config `Download-Path` with default `http://dl.firefall.com/hotfix` and passes the selected text through `0x412D30` to the nested object before constructing the outer manager. The outer constructor raw `0x385B10` initializes its own `+0x34` to zero; its installed vtable's `+0x0C` slot points to the downloader wrapper. Thus the default may populate the nested path, not outer `+0x34` directly. Later writes, reused objects, lookup selection and runtime order remain unknown.
- The App-config accessor selects the supplied default only when its lookup returns null. A found key with an empty value returns a nonnull empty string rather than the HTTP default; the caller builds empty shared text from it. Null may also arise through unexamined error paths, so it is not unconditionally proof of a missing key.
- The underlying lookup raw `0x12DC190` follows its `+0x10` linked configuration only if the local section is absent. If the section exists but the key does not, it returns null without consulting that link. A missing section with no parent also returns null: both branches reach `0x12DC2D8`, which returns the still-zero `EBX`. The key helper itself clears only `AL` on a miss, but its full `EAX` is not propagated by the outer lookup. A found empty key passes unchanged through the two observed expansion calls and shadows any linked value. The post-increment `+0x14` guard uses signed `JLE`: ordinary values through eight proceed, while a positive value above eight reaches a diagnostic and null return if the diagnostic returns. Negative or wrapped values can pass.
- The diagnostic text names an INI recursion limit. Normal returns decrement `+0x14`, so it counts active nesting rather than lifetime calls; updates are not atomic. Recognized `@(...)` expansions can call back into lookup on the same receiver; the `${...}` callback uses `getenv` instead. Parent recursion uses the linked receiver, which may be the same only with a self-link or cycle; neither was established. Actual concurrent or recursive calls remain unknown.
- Callback `0x12DA630` selects `0x12DC080` for one token and re-enters
  `0x12DC190` on the same receiver for exactly two (`0x12DA69E–0x12DA6B0`);
  other token counts reach a diagnostic. The one-token path passes the
  current section and token as key to `0x12DC080`, which constructs lookup
  arguments and calls `0x12DC190` with the same receiver at `0x12DC0D8`.
  The two-token path supplies its first token as section and second as key.
  Either lookup may subsequently follow the parent for a missing section.
  At lookup entry, pre-increment
  depth 7 becomes 8 and passes the signed guard; 8 becomes 9 and reaches the
  limit diagnostic. Explicit decrements occur on the normal limit, miss,
  expansion and parent-return paths. The bounded lookup body has no local
  exception-registration prologue; an exception leaving before an epilogue may
  therefore leave the count incremented, subject to unexamined exception
  handling and side effects. No such exception outcome is observed.
- When either callback returns null on the **later-marker delimiter scan**,
  their shared expansion helper `0x12DDEE0` selects the extracted body as
  the replacement,
  or an empty string if its
  pointer is null, before replacing the formatted token at `0x12DE0B8`.
  After replacement it searches again from the initially saved match offset plus two
  (`0x12DE0DD–0x12DE0FF`), so later markers in returned text can be
  processed in the same invocation; markers before that scan position are
  not revisited by this search. These are conditional static paths, not
  observed environment values or expansion outcomes.
- The `@(...)` callback tokenizes the extracted body using delimiter bytes
  `(|)` at VA `0x1C56DBC`; `0x12B8580` skips delimiter runs and empty spans,
  while spaces are not delimiters. In the later-marker scan, if one- or
  two-token lookup returns null, the fallback uses the original extracted
  body rather than a single split field. Other token counts reach a diagnostic and, if it returns
  normally, the callback returns the original body itself. A nonnull empty
  lookup value is distinct from null and does not select that fallback.
- The direct single-marker path is different: if there is no later marker
  and the second character is not a quote, `0x12DDFC7–0x12DDFD9` passes
  the entire text after the initial marker to the callback, then assigns
  its result to the original string. A null or empty result follows the
  empty-assignment branch at `0x2FCC90`. For a lone `${NAME}`, this passes
  `{NAME}` to the `getenv` callback rather than stripping the braces. Braced
  extraction above requires a later marker; shorthand `${...}` in these notes
  does not establish conventional single-marker environment expansion.
- In the helper's later-marker scan, `0x12DE010–0x12DE040` skips a
  candidate if the marker is not followed by its opening delimiter, or if
  the matching closing delimiter is absent or immediately follows the
  opening delimiter. That candidate does not reach the callback or the
  replacement call. A wrong opening delimiter searches again from the
  current marker plus one (`0x12DE013–0x12DE018`, `0x12DE0EE`); a missing
  or immediate closing delimiter searches from the initially saved marker
  offset plus two (`0x12DE0DD–0x12DE0F2`), which is not updated in the
  inspected loop. That latter scan can rediscover a later candidate, so
  termination is not guaranteed by this bounded trace. For example, with
  marker `$`, opener `{`, closer `}`, synthetic input `${a}${}${}` saves
  the first later marker's offset 4; the rescan starts at 6 and can repeatedly
  rediscover the empty candidate at offset 7 without invoking a callback.
  This is a static path, not an observed runtime hang. After the scan,
  `0x12DE105–0x12DE185` separately constructs
  a result beginning after the initial marker and strips matching surrounding
  quotes when present. Therefore a skipped candidate is not proof the entire
  input remains unchanged. This is the scanner branch only; the separate
  single-marker path has different behavior.
- The App constructor initializes the embedded config object at App `+0xA6C` directly; raw `0x3032B9` zeros its parent `+0x10`, and `0x3032C0` zeros its recursion field `+0x14` (App `+0xA80`). A bounded inspection of the startup loader and parser did not find a receiver-proven subsequent parent write; indirect/deeper writes and runtime values remain unknown. Other config objects need not share this initialization.
- The downloader also constructs a separate stack-local config with raw `0x12DAD70` at call site `0x3873B3`, passing a null parent; the initializer writes that argument to receiver `+0x10` and clears `+0x14`. A bounded direct-call scan found no other direct callers of that initializer. This local object is used on the optional hotfix-INI load path, not proven to alias App `+0xA6C`; indirect callers, later mutation and runtime execution remain unknown.
- In the inspected include path, raw `0x12DCE00` constructs another stack-local config whose `+0x10` points to that downloader-local object; this is a child-parent link, not a write to the downloader-local object's parent field. Receiver-proven direct parser paths examined did not write the latter's `+0x10`; indirect helper effects remain unexamined.
- The include loader tests the child parser's result at raw `0x12DCF2E` before its merge loop: child parse failure bypasses that direct copy-back, while success enters incremental insertion into the receiving config. A successful include can thus mutate the receiver before the surrounding parser later fails; helper exceptions, indirect effects and rollback outside the inspected paths remain unknown.
- Section and key tree comparisons call IAT VA `0x1AC48A8`, identified from the PE import descriptors and original lookup table as `MSVCR120.dll!_stricmp`, at raw `0x12DE91F`/`0x12DF59F` and `0x12DE7DF`/`0x12DF1CF`, respectively. Under a stable comparator, equality accepts an existing node: section insertion raw `0x12DE3E0` retains that node and its key map, while key insertion raw `0x12DE1E0` returns false without replacing the existing key or value. The include caller logs the duplicate and continues on normal return. Ordinary ASCII case variants therefore conflict; non-ASCII comparison depends on CRT locale and does not establish Unicode folding or normalization. The on-disk IAT DWORD is an import-name thunk, not a code address; runtime locale and actual keys remain unknown.
- In the successful child-parse path, section insertion at `0x12DD016` precedes the child-key empty check at `0x12DD021`, so a new section can be installed before key processing. Duplicate keys reach a diagnostic at `0x12DD105–0x12DD146`, then rejoin traversal at `0x12DD1A7` on normal return without overwriting the existing value. The inspected child destructor releases its own state and shows no parent-map rollback; no ordinary post-merge false return was found in the loader body. Allocation or helper exceptions and effects beyond this bounded trace remain unresolved.
- A null result from the four-byte allocation at `0x12DD030` enters an OOM diagnostic and, if its indirect call returns normally, continues merge without setting a failure flag. On the null-holder path, an absent key can be inserted with a null value pointer; duplicate insertion instead retains the existing key. This is conditional on subsequent helper behavior and the child field tested at `0x12DD092`; the field's post-parse value and later null-value handling remain unresolved.
- Child `+8` is initialized to zero at `0x12DCEC0`; no receiver-proven write to it was found in the bounded parser, line-parser, directive, or include-loader trace. If it remains zero after allocation failure and the diagnostic returns, the null holder reaches insertion at `0x12DD0F8`; constructor raw `0x12DFAB2–0x12DFAB4` stores that null into a newly constructed node. Indirect effects, concurrent mutation, and consumers beyond the lookup below remain unverified.
- For a successfully inserted null payload, key lookup helper `0x12DE2D1–0x12DE2D6` returns success with that null value. Lookup `0x12DC190` diagnoses it at `0x12DC25C`; if the diagnostic returns, it passes null to raw `0x12DDEE0`, which reads through it at `0x12DDF10` without a preceding null check. This requires the exceptional allocation-failure path, successful insertion, a later lookup of the same key, and normal return from both diagnostics. Runtime exception handling and indirect diagnostic effects are unknown.
- The diagnostic slot VA `0x1C15EA0` initially points to raw thunk `0x12C2BC0`, which reaches formatted assertion helper `0x12C38E0`. That helper raises exception `0x012ED502` through `RaiseException` with flags zero, then has a normal return path if exception dispatch resumes. An unhandled exception may terminate execution; runtime slot contents and exception disposition remain unknown.
- The route formats a level component with `%u`, composes path candidates from manager fields, tests a nested path string for the `http://` prefix, and selects `/` versus `\` accordingly. It dispatches to separate HTTP and local-copy routines. The route references manager `+0x30`, `+0x34`, and a nested `+0x24` path value; the selected root for each per-file request is not yet resolved.
- IDA raw-offset pseudocode for the wrapper and route confirms the retry selector values are `0, 0, 1`: the primary attempt and first fallback pass `0`, and the final fallback passes `1`. With selector `0`, the route composes one candidate from outer manager `+0x30`, the level, and argument `a4`, and another from outer manager `+0x34`, the level, and argument `a5`. A nonempty parsed `Download-Path` can contribute to outer `+0x34` through the composition above; missing or empty values leave it unchanged. With selector `1`, the route instead uses the nested object's `+0x24` path value as that candidate's base. The nested path's `http://` prefix selects the HTTP or local-copy dispatcher. This establishes attempt construction, not which attempt succeeds or the final effective path. Ghidra route analysis Evidence: `ev_e9d99130250f750e60bc10dbf6e4ef7dd8fe6bb6270b17aa4f267798c6c6aff0`; wrapper Evidence: `ev_66e0ff11eaaed396707fd3b9d957c2c31c30269680a3af000f385a57da2133a9`.
- The configuration helper at VA `0x812E00` (raw `0x412200`) reads `[Hotfix] Base-Path`, normalizes `/` to `\`, and constructs/logs a hotfix base path alongside the build value. The downloader invokes it on the nested object at outer `+0x24`; the helper assigns its constructed Base-Path text through nested member `+0x14`. Its fallback pointer at VA `0x1B74ACB` begins with NUL (empty string); this does not establish the final destination when other path state is applied. Ghidra function parent and pseudocode pages: `ev_42ff5cf4e5557851d146c9dab90e6b682e7a1e0d3709fa688df215001e6cd3ff`, `ev_809ce2ac05b21d65f70390ae7f002cbfb8e56151f2e1e1ec0ca44b664af1b6ba`, `ev_647de9d7f2c60c4154e01301b10faf49373ad66c0cee05468f95f0d1b2e251d9`, `ev_edc0b1686c8d1df037e0cc68cfe8d5df0de913fed6b40d9343e5da011bc2bc10`, and downloader Evidence `ev_58e6ff60444a695a8ed9c71c514060fd06d1edc476842fff8a6221975740fb7c`.
- The Base-Path object holds 120-byte section records in its `+0x2C..+0x30` vector. The downloader selects a record by that stride and calls the consumer at VA `0x812250` (raw `0x411650`), which iterates the record-relative `+0x14` child list. For each child entry, the consumer checks the UTF-8 path at `+0x3C` with `_wstat64i32`; on stat failure or a directory result it emits a 32-byte route-entry record containing the child entry's `+0x10` shared text, `+0x18` byte, `+0x20` flag, and optional 16-byte payload at `+0x28`. The downloader walks those entries in `0x20` strides and calls wrapper VA `0x788E30` with the entry text, byte, optional payload pointer, and a level predicate. Thus per-file child entries feed route arguments through a conversion step; the 120-byte parent record is not passed directly to the route. Ghidra consumer and append-helper Evidence: `ev_599ef59500c3181bd0a1e2b9e38141e6e7b609f830f74ba167db1a26fde75a50` and `ev_55580408ecaecc94796ef3355a2da223f4939f1ef7c7ae7144ce9890f7179592`; downloader Evidence: `ev_d5c5fe4892754acba82d85d0165e10acba0f4203f38aa013ba9efeee2665e0e3`. IDA raw-offset pseudocode independently confirms the `0x411650` call, the 120-byte selection stride, the `0x4141F0` 32-byte append, and the per-entry call to `0x388230`.
- The Base-Path helper composes the configured value into nested member `+0x14`, then with nested `+0x0C` into `+0x1C` (IDA raw `0x41229E–0x4123E4`). It passes that `+0x1C` value to the 120-byte section-record initializer at raw `0x4109C0` (call at `0x412593`), which stores it at record `+0x0C`. However, the earlier claim that the per-child helper at raw `0x410F60` composes record `+0x0C` and a byte into child `+0x28/+0x2C` is contradicted by its Ghidra pseudocode: VA `0x811B60` formats the input byte at `+0x08` with `%u` into input-structure `+0x28`, copies another shared-text value to `+0x2C`, and clears `+0x30`. It does not show the claimed record-field composition. Its callers, VA `0x8117F0` and `0x811A10`, copy four dwords from their incoming optional value at `+0x08` into a local structure at `+0x18..+0x24` and set a presence flag at `+0x10`. The insertion path resolves the object bases: `0x811D50` passes that record to `0x818E00`, which constructs a wrapper and copies the record at wrapper `+0x08`; `0x818E80` passes the wrapper to `0x81C7C0`, which stores the shared-text pointer at node `+0x08` and calls `0x8199B0` with source `wrapper+0x08` and destination `node+0x10`. Since the copy constructor preserves dwords `[6..9]`, the four callback dwords land at linked child-node `+0x28..+0x34`. The consumer's `piVar5` is that node base and it reads `piVar5[10..13]` (the same `+0x28..+0x34`) when its flag at `+0x20` is set. Thus the optional callback value's byte-for-byte path to the consumer payload is established; its meaning and whether it is derived from Base-Path remain unknown. Evidence: callbacks `ev_23392436407598d8ad2b43ada60b6c2d255725e1f01bbf9d3611a09cdd599725` and `ev_2f2170d8d236ee1bf977b39f4e925c50f63b7cbefe5e0c3b833edf68ca9ed0fc`; builder `ev_de99bba912eb60bc26939d4eb8848b004acb22a7db86343f52c4c222fea50d32`; insertion dossier `ev_18b6af9387d3313fe4f23dffa61e85a438073151af9c188c29ce0cd4f3c8d5b8` and assembly `ev_1c8d398fa4ac84591d8ded678c5e16c172add1d3464e5c5dfdbfb5c758df2827`; wrapper constructor assembly `ev_f76c2fb528fc787f159a46d42ef7f40362dc00a3172222499d4e4df12192ceb4`; list insertion pseudocode/assembly `ev_992f06e05ab5400c9d25e5fe6fcdd7149026aac7409258b78d1cc10213c38d4c` and `ev_19a37eddaa9f713d062ad51fcee0ece4971cec340c83b76630fe7d9d45f9d396`; node allocator assembly `ev_b9651e53d3d12a8a5267ff0ccc2bb7561bc961a3748ece4954f823bc130bfe5e`; copy constructor `ev_d9d7f6669b5eae125f39ff391d3cc3d99a89bf573f5faee1cb7b0f3760458984`; consumer `ev_25837fd2eca80bab1b5cfb9fb9281f89e9ffe32ab8f9c6382d14b6caecf220dd`.
- Wrapper VA `0x788E30` passes its third argument (the optional payload pointer from the downloader) as the route's fourth explicit parameter at VA `0x788F30`; the route forwards that value as the HTTP handler's third explicit parameter at VA `0x7897D0`. The route's sixth explicit parameter is instead the retry selector, with wrapper calls using `0`, `0`, then `1`. The HTTP handler compares an optional 16-byte value with response-derived data and emits `Bad md5sum: expected %s for %s` on mismatch; its 16-byte formatter renders 32 hexadecimal characters. These observations support MD5-related handling at the HTTP layer, but do not prove that the callback's optional bytes are a computed MD5 or that they derive from the Base-Path string. Evidence for the wrapper/route mapping: `ev_66e0ff11eaaed396707fd3b9d957c2c31c30269680a3af000f385a57da2133a9` and `ev_e9d99130250f750e60bc10dbf6e4ef7dd8fe6bb6270b17aa4f267798c6c6aff0`; HTTP handler and formatter Evidence: `ev_621bded9953c12d923aa9e9a13db6f8ca6f8e78226e22537acc7dd9f8fed9462` and `ev_4f7148fac2b365af264364419f7d595e539906bc4315fdd0702e4ad26d8c0950`.
- The same helper scans section names beginning `Hotfix-`, parses the suffix numerically, reads `Id` and `Level`, recognizes `File-*` and `Asset-*`, handles `Description` and `Description-*`, and later reads `[Hotfix] Level`. The short `Id` key bytes at VA `0x1B4CB1C` are `49 64 00` (`Id\0`). Evidence for those bytes: `ev_3cb12929af2da72d40e90cd22ecb451760783fc1764e209f94da6cf1154e4dad`.
- Before calling payload constructor `0x413AD0`, the parser tests stored key
  length at least 5 for `File-` or 6 for `Asset-`, then calls the statically
  imported `MSVCR120!strncmp` (IAT VA `0x1AC4894`) for that prefix at raw
  `0x4125CA–0x4125F8` and `0x41263C–0x41266E`. The prefix-only keys pass
  these local gates; the constructor formats `MD5-File-` and `MD5-Asset-`
  for their respective lookups. Each branch proceeds to its builder even if
  the optional digest is absent; the final paths remain unresolved.
- A pinned-image instruction trace supersedes the earlier uncertainty about
  child `+0x3C` provenance. In `0x410F60`, the receiver is the parent record
  and the explicit argument is the builder's temporary. It normalizes the
  temporary text, formats its byte `+8` with `%u`, and calls `0x12BBEC0`
  with parent `+0x0C` and that formatted text; the result goes to temporary
  `+0x28`. A second call composes that result with the temporary text and
  stores the output at temporary `+0x2C` (`0x410F92–0x4110D2`).
  `0x411150` inserts or updates a child before temporary cleanup. Both the
  new-node copy and existing-node assignment preserve temporary `+0x2C` at
  node `+0x3C`, where `0x4116E6` reads it for the stat check. The File
  builder copies the configured value into the temporary text; the Asset
  builder formats text from its arguments. The join helper has conditional
  absolute/colon and separator handling, so the exact effective path depends
  on the values and helper branches. Runtime configuration and stat results
  remain unknown.
- The byte formatted by that helper comes from the current `Hotfix-*`
  section's `Level` key: `0x41253A–0x412571` calls `atoi` when the lookup
  succeeds, keeps its low byte, and skips section processing if that byte is
  zero. Section constructor `0x4109FC–0x4109FF` stores it at record `+8`;
  both entry builders copy it to their temporaries. The separately parsed
  section `Id` is stored at `+4`, not `+8`. This trace does not equate the
  section byte with the later `[Hotfix] Level` value or establish runtime
  inputs.
- The later `[Hotfix] Level` lookup instead stores the full `atoi` result at
  the Base-Path object `+0x28` (`0x412993–0x4129B0`). The downloader selects
  a section using its own `+0x1C` byte: after a low-byte count check and a
  helper call, it decrements the stored selector as a byte and indexes the
  vector at a `0x78` stride (`0x3874C7–0x3875BE`). A separate per-entry
  `cmp`/`setbe` at `0x387647–0x38764A` passes the unsigned predicate
  `entry byte <= downloader+0x1D` to the route wrapper. The inspected paths
  do not establish that either downloader byte is the parsed global level.
  The full-width index check invokes a diagnostic on failure; if it returns,
  the code continues to the indexed access, so it is not a guaranteed bounds
  rejection. Runtime selectors, diagnostic disposition and effects are unknown.
- Downloader constructor `0x385B51–0x385B5A` initializes `+0x1C` and
  `+0x1D` from the low bytes of its first two arguments. On the observed
  setup path, `0x386900` snapshots the byte at its receiver's `+8` object's
  `+0x38` and supplies it as the second argument; its own first argument
  becomes the selector (`0x3869AD–0x3869B7`, `0x386B67–0x386B6E`).
  One caller at `0x386CB5` obtains that selector from the final `%u`
  conversion of a version-like string, after `sscanf` reports three
  conversions and two additional comparisons succeed. These facts do not
  establish a direct connection to the separately stored global level, nor
  runtime allocation or selection.
- Startup allocates the setup receiver at `0x306D23–0x306D4F` and installs
  the returned pointer at app `+0xC64` via `0x310B4C`. Its constructor
  `0x3860A0` allocates a `0x3C`-byte object, calls `0x411C60`, and stores
  the result at receiver `+8` (`0x3860E5–0x38610E`). Constructor `0x411C60`
  stores zero at that object's `+0x38` at `0x411CF5`, then calls `0x412BC0`
  at `0x411CF9`. Zero is a constructor store, not necessarily the value at
  constructor return or at a later snapshot: intervening helper effects are
  not excluded. `0x412E95` can subsequently write a selector to `+0x38`,
  including through the `0x386A13` fast path on receiver `+8`; the completion
  path can replace receiver `+8` with receiver `+0x14` at
  `0x3864D8–0x3864E4`. Allocation outcomes, object identities, runtime inputs
  and execution ordering remain unobserved.
- The constructor conditionally reads registry value `LastHotfixLevel`
  (`0x3861DA`) and calls `0x386BF0` with a non-null output flag
  (`0x3861EB–0x3861FD`). That parser uses
  `%63[^-]-%u%*[-+/\*.,;:|vrh]%u` (`0x386C16–0x386C28`); after three
  conversions and matching the first two fields against the `+8` object,
  the last conversion supplies the selector's low byte
  (`0x386CA4–0x386CB5`). The fast path requires receiver `+0x61` and
  `+0x14` to be zero, the current `+0x38` to differ from the selector, a
  non-null output flag, the low-byte count check to pass, and `0x385970`
  to return nonzero (`0x386937–0x386A04`). Then `0x386A13` calls `0x412E50`
  on receiver `+8`; `0x412E95` stores the selector byte at object `+0x38`.
  The helper's out-of-range diagnostic may return before that store. The
  fast-path check admits selector zero, but `0x385970` decrements it as a
  byte to index 255 and invokes a diagnostic if that index is out of range;
  if the diagnostic returns, indexing continues.
- For a well-formed vector of `N = (end - begin) / 120` records, the
  unsigned check at `0x3869EC` admits zero against the low byte of `N`.
  `0x385974–0x38597E` wraps zero to index 255; its full-count unsigned
  comparison at `0x38599A–0x38599C` invokes the diagnostic at `0x3859AF`
  when `255 >= N`. If that diagnostic returns, `0x3859B8–0x3859C8` still
  calls `0x411650` on `begin + 0x7788`; the first record access is `+0x74`
  at `0x411686`. Index 255 is in range when `N >= 256` under the stated
  vector assumptions. If all preceding fast-path checks succeed and
  `0x385970` returns nonzero, `0x412E77–0x412E95` compares zero unsigned
  against the full count, bypasses its diagnostic, and stores zero at
  object `+0x38`. If that stored zero remains unchanged until the reread
  at `0x386A20`, `0x386A27–0x386A39` passes a null receiver to `0x411830`,
  which reads `[ecx+0x14]` at `0x411867`. This is a conditional null-relative
  access, not a guaranteed crash: relevant diagnostics must return where
  applicable, and runtime execution, intervening effects and mapped memory
  remain unknown.
- If the selector is zero and equals the current `+0x38`, `0x3869B7–0x3869BA`
  returns before the fast path. On the alternative construction branch,
  `0x386AE8` instead selects `0x386BA7–0x386BBC`, which writes zero through
  `0x412E50` to the new `+0x14` object and sets state 4 without constructing
  a downloader. The completion path may later promote that object to `+8`,
  subject to its checks and successful intervening operations. The registry
  parser can supply a zero selector statically; actual input and branch
  execution are unobserved.
- A later `0x386900` call can snapshot that fast-path write at
  `0x3869AD–0x3869B3`, and can pass it to a downloader when a different
  nonzero selector takes the construction branch. For example, `0x308B8D`
  can pass the `hotfix_level` lookup result to the parser with a null output
  flag, which precludes that call's fast path. This is a conditional static
  scenario, not observed ordering: it requires the same live receiver and
  `+8` object, an unchanged byte and applicable state gates. Intervening
  writes or aliases, calls, diagnostics, concurrency, or replacement of
  `+8` can change the outcome; allocation, input values and execution remain
  unknown.
- On the downloader-construction path, the threshold snapshot comes from
  setup receiver `+8`; a newly allocated object is assigned to receiver
  `+0x14` at `0x386A58–0x386AA8`. Helper `0x312250` returns that latter
  pointer, which the downloader constructor stores at `+0x24`
  (`0x386B56–0x386B6E`, `0x385B8A–0x385B8D`). The selector helper later
  modifies the downloader's `+0x24` object, not the snapshot source by direct
  field provenance. Allocation failure, intervening helper effects and
  runtime object identities remain unobserved.

### Interpreted
- `Base-Path` and `Download-Path` are distinct configuration values: the former is assigned to the Base-Path object's `+0x14` and flows through nested `+0x1C` and section-record `+0x0C`; a nonempty `Download-Path` can contribute to outer manager `+0x34` through composition, while a missing or empty value leaves the prior fields unchanged. The prior assertion of an automatically selected default HTTP root is not established by this lookup. Do not conflate the object's `+0x14` string with the separate `+0x14` child-list member inside each 120-byte section record. The old claim that the per-child helper composes record `+0x0C` into child `+0x28/+0x2C` is withdrawn; Ghidra shows `%u` formatting at input-structure `+0x28` and another text field at `+0x2C`. The callback's optional 16-byte value is copied through the insertion wrappers into the linked child node's `+0x28..+0x34`, which the consumer reads under its presence flag. Its meaning and derivation from Base-Path remain unproven. The route wrapper maps its optional pointer through route parameter 4 to the HTTP handler's parameter 3; route parameter 6 is the retry selector. The HTTP layer has MD5-related comparison behavior, but the link from Base-Path text to that value is not established.
- The route wrapper tries selector modes `0, 0, 1`; its path candidates use outer `+0x30` and `+0x34`, while the last mode uses a nested `+0x24` path value. No direct dataflow from nested `Base-Path` member `+0x14` to outer `+0x30` or the nested `+0x24` route value is established. Which attempt succeeds and the resulting effective URL/local destination remain unproven.
- A subsequent upstream trace resolves the optional payload's input: for `File-*` and `Asset-*` entries, raw `0x413AD0` formats `MD5-%s` with the full current key and looks it up in the current section. If found text has exactly 32 characters, it converts 16 successive pairs with `MSVCR120!strtoul(pair, NULL, 16)` and marks the output present; a missing or differently sized value leaves it absent. The loop retains only each result's low byte and does not check conversion status or an end pointer, so presence does not establish valid hexadecimal text. The callback and child-node copies above convey those bytes to the route. This supersedes the earlier uncertainty about their immediate source; actual INI values and upstream generation remain unverified.
- Consequently, a 32-character value with malformed pairs can still produce
  a present byte sequence that is compared; an absent optional value skips
  the digest comparison. The HTTP comparison precedes destination open,
  whereas the local route compares after copying and readback. This is
  conditional digest equality, not evidence of signature or authenticity
  verification.

### Unresolved
- Which route attempt succeeds for each request and the resulting effective URL when `Download-Path` is overridden; actual digest text and upstream INI generation; the relationship between `Base-Path`, build/level directories, and the route's local destination; and full per-file/per-asset field semantics. These are static-analysis unknowns, not observed runtime outcomes.

## InstallDir consumer descriptor gates

App initialization calls descriptor constructor raw `0x3248F0` at raw
`0x306D82`. The constructor zeros descriptor `+0x24/+0x28`; normal startup
replaces them before passing the descriptor to `0x10D8A40` at `0x30705A`.
Raw `0x306FC6` stores `&var_138` in `+0x24`, and raw `0x307048` stores
`&var_14C` in `+0x28`. Both are nonnull structure pointers on this path,
not boolean configuration flags; the second consumer reads through at least
pointee `+0x10`, whose full layout remains unknown.

The `+0x24` pointer test at `0x10D8D50` gates the InstallDir text call to
`0xE9BDA0` at `0x10D8D7F`. A separate consumer at `0xEBA0E0` receives the
text as its sixth argument and passes it to `0xEC2D60` at `0xEBA1EE` while
building/registering configuration state. Its call at `0x10D8DC9` is gated
by the descriptor's separate `+0x28` pointer test at `0x10D8D8C–0x10D8D91`;
a null `+0x24` pointer reaches that test rather than skipping it. These
static initialization routes do not establish a physical read root or write
destination.
Within `0xEBA0E0`, a `0x160` request to `0x12B7FB0` yields a value tested
at `0xEBA1C9`; zero skips the `0xEC2D60` call and supplies zero at the
subsequent global store, while nonzero reaches the call
(`0xEBA1B3–0xEBA20F`). Intervening helper effects and runtime outcomes are
not established.