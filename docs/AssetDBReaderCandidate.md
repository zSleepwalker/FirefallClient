# AssetDB-routed file-reader candidate

## Target and address convention

Target: `D:\SteamLibrary\steamapps\common\Firefall\system\bin\FirefallClient.exe`, 40,197,848 bytes, SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`. Code addresses below are raw file offsets. Data pointers are PE VAs and are mapped through their containing PE section when a raw offset is given.

## Observed

- Caller raw `0x1188860` loads the global at PE VA `0x1DFFF5C` into `ECX` (`0x118889B`), then calls raw `0x1318870` at `0x11888A9`, passing a path input and a local output object. The workspace's prior `AssetDB.md` identifies that global as the AssetDB-manager singleton; this trace confirms its use as the call receiver but does not independently establish its runtime value. Its file-image cell at raw `0x19FE35C` is zero.
- Direct calls to the candidate are present at raw `0x1187049` from the function at `0x1186F30` and at raw `0x1188808` from the function at `0x1188720`. Their call setup differs, but the higher-level purpose of either caller is not established here.
- The caller passes the returned object to raw `0x3A5910` at `0x11888BF`. That helper reads the object's `+4` field into an output pointer. The caller selects that pointer when nonzero, otherwise it uses PE VA `0x1C5EA68`; the corresponding `.rdata` bytes at raw `0x185D668` are zero.
- At `0x118891C`, the caller loads PE VA `0x1C585A4` as the mode argument. Its `.rdata` bytes at raw `0x18571A4` are `"rb"`. The caller passes the selected path and mode to wrapper raw `0x12BA030` at `0x118892A`.
- Wrapper `0x12BA030` converts its path and mode inputs to wide strings and calls IAT VA `0x1AC4704` at raw `0x12BA09B`. The PE import table identifies that slot as `MSVCR120.dll!_wfopen`; the IAT entry is at raw `0x16C3304`.
- If the open call returns non-null, the caller requests four bytes through an indirect call at raw `0x1188972`, then compares the buffer with `0x4E5A4353`. It makes another four-byte request at `0x118899E` and compares the resulting DWORD with `1`. The indirect method's implementation and these values' meanings are not established.
- In the non-`!` branch of helper raw `0x1318870`, the path is passed to selector raw `0x13210B0` at `0x13189EF`. Selector success chooses the manager list at `this+0x10`; failure chooses the list at `this+8` (`0x13189F7–0x13189FE`). `AssetDB.md` identifies these as the AssetDB and ordinary path lists, respectively. The selector optionally skips one leading `$` or `@`, then requires at least 17 bytes, `/` or `\` at offset 8, bytes 0–4 repeated at offsets 9–13, and ASCII `000` at offsets 5–7. On a match, it passes eight bytes beginning at offset 9 to indirect helpers and returns true; it can also write a pointer to offset 17 through an optional output argument, which this caller passes as null. A leading `!` takes a separate branch before this selector/list choice.

## Interpretation and limits

**Candidate, medium confidence:** raw `0x1188860` is a manager-routed binary-file consumer: it passes the manager cell to a helper, resolves through either the ordinary or AssetDB path list according to the selector's path-pattern check (with a separate leading-`!` branch), opens a selected path in binary-read mode, and inspects two DWORD-sized values.

**AssetDB archive identity, low confidence:** neither the manager receiver nor the selector proves that the opened file is an AssetDB archive. The path pattern's meaning, actual caller-supplied paths, indirect reader method, and header format remain unresolved. The manager cell is zero in the file image; runtime initialization and execution are unobserved.

Method: read-only local PE import/section parsing and x86-32 Capstone disassembly. Inspected candidate raw `0x1188860–0x11889B8`, its direct caller sites at `0x1187049` and `0x1188808`, path helper raw `0x1318870–0x1318A24`, selector raw `0x13210B0–0x1321196`, resolver helper raw `0x3A5910–0x3A5949`, wrapper raw `0x12BA030–0x12BA0B2`, import slot raw `0x16C3304`, and manager cell raw `0x19FE35C`.
