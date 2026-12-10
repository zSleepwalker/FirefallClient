# AssetDB-routed file-reader candidate

## Target and address convention

Target: `D:\SteamLibrary\steamapps\common\Firefall\system\bin\FirefallClient.exe`, 40,197,848 bytes, SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`. Code addresses below are raw file offsets. Data pointers are PE VAs and are mapped through their containing PE section when a raw offset is given.

## Observed

- Caller raw `0x1188860` loads the global at PE VA `0x1DFFF5C` into `ECX` (`0x118889B`), then calls raw `0x1318870` at `0x11888A9`, passing a path input and a local output object. The workspace's prior `AssetDB.md` identifies that global as the AssetDB-manager singleton; this trace confirms its use as the call receiver but does not independently establish its runtime value. Its file-image cell at raw `0x19FE35C` is zero.
- Direct calls to the candidate are present at raw `0x1187049` from the function at `0x1186F30` and at raw `0x1188808` from the function at `0x1188720`. Both pass the path as the first argument and a distinct output/object pointer as the second. The first caller passes the path saved from its input slot; the second passes its original `[ebp+8]` pointer unchanged in `ESI`. The higher-level purpose of either caller is not established here.
- The direct callers receive an input from helper raw `0x9A1850` at `0x9A1B91` and `0x9A1A91`. Each then calls a wrapper (`0x1186E70` or `0x1188660`) with that value. Both wrappers pass their input slot to helper raw `0x1320F20` together with the literal key `.scZone` (PE VAs `0x1C07CBC` and `0x1C07D0C`, both mapping to `.rdata` bytes containing `.scZone`). They use the resulting non-null slot value as the candidate's path argument; otherwise they pass the NUL string at PE VA `0x1C5EA68` (raw `0x185D668`).
- The shim at `0x1320F20` forwards the slot address, original 32-bit value, two zero-valued options, and key to implementation `0x1320F50`. The zero option bypasses the optional value-conversion call; the helper computes the original value rounded down to a 1000-unit boundary and formats that value, the original value, and `.scZone` with `%08d\%08d%s` (format string at PE VA `0x1C5AA8C`, raw `0x185968C`). It clears the supplied slot before storing a successfully constructed string and normalizes `/` to `\`. Thus the constructed path has the form `<value rounded down to 1000>\<original value>.scZone`, with each decimal field at least eight characters wide.
- **Conditional selector match:** if construction succeeds and the input is a nonnegative value no greater than `99,999,999`, both decimal fields fit the eight-character width. The first field's final three characters are `000`, and its first five characters match the original value's first five; the separator is at offset 8. The generated path therefore satisfies the selector's tested pattern. Round 14 maps the upstream helper's direct callers and branch-dependent return sources, but not the selected runtime value. This does not prove that either call actually supplies a matching path. Values outside that range are not classified here.
- The caller passes the returned object to raw `0x3A5910` at `0x11888BF`. That helper reads the object's `+4` field into an output pointer. The caller selects that pointer when nonzero, otherwise it uses PE VA `0x1C5EA68`; the corresponding `.rdata` bytes at raw `0x185D668` are zero.
- At `0x118891C`, the caller loads PE VA `0x1C585A4` as the mode argument. Its `.rdata` bytes at raw `0x18571A4` are `"rb"`. The caller passes the selected path and mode to wrapper raw `0x12BA030` at `0x118892A`.
- Wrapper `0x12BA030` converts its path and mode inputs to wide strings and calls IAT VA `0x1AC4704` at raw `0x12BA09B`. The PE import table identifies that slot as `MSVCR120.dll!_wfopen`; the IAT entry is at raw `0x16C3304`.
- If the open call returns non-null, the caller requests four bytes through an indirect call at raw `0x1188972`, then compares the buffer with `0x4E5A4353`. It makes another four-byte request at `0x11889A4` and compares the resulting DWORD with `1`. The locally installed file-image vtable VA `0x1C81190` has slot `+0x1C` at raw `0x187FDAC`, pointing to raw `0x12EFC40`. That target calls file-image `MSVCR120.dll!fread(destination, 4, 1, file)` and zeroes the four-byte destination on an incomplete item (`0x12EFC8C–0x12EFCB4`). The caller ignores both return values; with that target and compatible imports, a short read consequently fails the relevant comparison. Live targets, file contents and execution remain unknown.
- After that header, `0x12EF320` requests eight bytes and normally returns the first DWORD while writing the second as a length. If the pair equals `0xED5B12ED, 0x12ED5A12`, it instead requests two further four-byte values; any failed read returns `-1` (`0x12EF320–0x12EF395`). The caller treats `-1` as loop termination (`0x1188A30–0x1188A33`) and returns success if its existing success flag remains set (`0x1188D40–0x1188D78`). Thus, under the file-image reader and compatible CRT behavior, a valid header followed by an incomplete first record header can take the success path, subject to intervening indirect calls and diagnostics returning normally. It does not establish that such a file was encountered.
- In particular, an eight-byte file `53 43 5A 4E 01 00 00 00` satisfies the header checks. With normal CRT EOF semantics, the following eight-byte read fails and the `-1` path can return true; the initial EOF check need not report EOF until that read. The two direct callers test this result and can continue their success paths (`0x118704E`, `0x118880D`). Actual files and downstream outcomes remain unobserved.
- On the corresponding empty-collection path, `0x1188720` invokes `0x11893C0`, which clears existing target state, sets target `+0x14` to `0x3F800000`, and sets byte `+0x0E` to 1 before the caller returns success (`0x118941B`, `0x118A6B0`, `0x118A896`, `0x118881D–0x118882D`). On its cache-miss path, `0x1186F30` can instead store the reader object in a path-keyed map at `0x118805F` and return success. Neither inspected caller rejects the empty collections on these paths; allocations, diagnostics, indirect effects and runtime inputs remain unknown.
- The target reset at `0x1188E00` conditionally destroys and clears `+0x68`, empties several target collections and a map, and empties collections and a map in the object referenced by target `+0x54`; backing storage need not be freed. It conditionally destroys `+8` and clears `+4` according to flags at `+0x0D` and `+0x0C`. It also calls a virtual method through target `+4` before its later null check (`0x11890D9–0x11890F8`). Indirect effects, aliases, and whether this reset executes remain unknown.
- For record selector `0x200`, the caller requests 1, 4, 4, 16, and 12 bytes and accumulates the read results (`0x1188A70–0x1188AE8`). It still calls `0x116E400` at `0x1188B55` even if one of those reads failed; later seek and failure handling remain relevant. The data fields' meanings and runtime effects remain unknown.
- That call passes a temporary object rather than the output object directly. Before its EOF check, `0x116E400` can allocate and register two objects through global `[0x1DFFEE0]` (`0x116E45F–0x116E50B`). If an earlier failed fixed-field read left the accumulated success flag zero, the caller skips copying the temporary to output, destroys the temporary, and reaches output-collection cleanup on failure (`0x1188B5A–0x1188B98`, `0x1188D44–0x1188D60`). The inspected cleanup does not establish rollback of those global registrations or restoration of the fixed fields already written at output `+0xA0–0xC7`. Indirect behavior, aliases and execution remain unknown.
- In the non-`!` branch of helper raw `0x1318870`, the path is copied to a local buffer and passed through normalizer raw `0x12BA2F0` before selector raw `0x13210B0` at `0x13189EF`; the normalizer changes every `/` to `\`. Selector success chooses the manager list at `this+0x10`; failure chooses the list at `this+8` (`0x13189F7–0x13189FE`). `AssetDB.md` identifies these as the AssetDB and ordinary path lists, respectively. The selector optionally skips one leading `$` or `@`, then requires at least 17 bytes, `/` or `\` at offset 8, bytes 0–4 repeated at offsets 9–13, and ASCII `000` at offsets 5–7. On a match, it passes eight bytes beginning at offset 9 to indirect helpers and returns true; it can also write a pointer to offset 17 through an optional output argument, which this caller passes as null. A leading `!` takes a separate branch before this selector/list choice.

## Interpretation and limits

**Candidate, medium confidence:** raw `0x1188860` is a manager-routed binary-file consumer: it passes the manager cell to a helper, resolves through either the ordinary or AssetDB path list according to the selector's path-pattern check (with a separate leading-`!` branch), opens a selected path in binary-read mode, and inspects two DWORD-sized values.

**AssetDB archive identity, low confidence:** neither the manager receiver nor the selector proves that the opened file is an AssetDB archive. The branch-dependent integer returned to the `.scZone` helper, the actual path produced at either call site, the live reader target, and the header format remain unresolved. The manager cell is zero in the file image; runtime initialization and execution are unobserved.

Method: read-only local PE import/section parsing and x86-32 Capstone disassembly. Inspected candidate raw `0x1188860–0x11889B8`, direct callers at `0x1187049` and `0x1188808`, wrapper callers at `0x9A1A91` and `0x9A1B91`, path producers/wrappers at `0x9A1850`, `0x1186E70–0x1186EBE`, and `0x1188660–0x11886AE`, helper `0x1320F20–0x1321099`, formatter implementation `0x1320F50–0x1321086`, path helper `0x1318870–0x1318A24`, slash normalizer `0x12BA2F0–0x12BA332`, selector `0x13210B0–0x1321196`, resolver helper `0x3A5910–0x3A5949`, file wrapper `0x12BA030–0x12BA0B2`, import slot `0x16C3304`, and manager cell `0x19FE35C`.

## Upstream integer input (Round 14)

**Observed**

- IDA decompilation at raw `0x9A1850` shows the helper returns an integer selected by its parsed-state branch. It obtains an entry through `0xC27710`; for entry type nibble `3`, it may call `0xCD9E00`, reload the entry, and call `0xCD6550`. Type nibble `4` uses the selected entry directly. Other nibbles set the local comparison string to null.
- The helper passes the entry string and literals `default` and `refinery` at PE VAs `0x1B9A284` and `0x1B9A554` to file-image `MSVCR120.dll!_stricmp` at IAT VA `0x1AC48A8`; a zero result returns the DWORD at offset `+0x3C` from pointer cells at VAs `0x1E66564` or `0x1E665CC`, respectively. Otherwise it compares with `character_create02` at VA `0x1B9A560` case-sensitively; an exact match returns decimal `322763` (`0x9A18DC–0x9A1911`). A mismatch instead calls `0xC27FE0` and `0xCD0370` (`0x9A1912–0x9A1920`); the latter leads to a nonlocal transfer or termination path, not a demonstrated normal return of the constant.
- Direct callers are `0x9A1930` and `0x9A1AE0`, at call sites `0x9A1A91` and `0x9A1B91`. Each passes the result as an integer argument to a wrapper that feeds the `.scZone` path formatter. The formatter uses `%08d\%08d%s`, so the returned integer supplies both numeric path components.
- The pointer cells at PE VAs `0x1E66564` and `0x1E665CC` map to `.data` RVAs `0x1A66564` and `0x1A665CC`. Relative to `.data` RVA `0x19C5000`, their offsets `0xCA564` and `0xCA5CC` exceed the section's raw size `0x71800`; they lie in its virtual-only tail, without initialized bytes in the file. A flat-file read at the same numeric values is therefore not evidence of their PE initializer. IDA reports one direct xref to each cell, both reads in `0x9A1850`; no direct writer is shown by those xrefs.

**Interpretation and limits**

On the inspected normal-return branches, the `.scZone` integer comes from either a parsed-object field at `+0x3C` or the constant `322763`. The constant formats as `00322000\00322763.scZone` if construction succeeds. Runtime strings, live import binding, pointer-cell assignments, selected branch, and resulting integer remain unknown; indirect or base-relative writes are not excluded by the direct-xref results. This does not establish that either caller runs or that the generated path is opened.

## Conditional callback route (static)

The registration sequence associates `LoadZone` and `CacheZone` with tagged
callable values whose untagged PE VAs `0xDB2160` and `0xDB2170` map to
raw thunks `0x9B1560` and `0x9B1570`, respectively; those thunks jump to
`0x9A1930` and `0x9A1AE0` (`0x9AC6CD–0x9AC761`). Each 16-byte VM
value has tag `0x16` at `+8`; `0xCD0950` inserts the value with its
interned key. These are not vtable entries. The enclosing table is installed
under `Sinvironment` (`0x9AD4ED–0x9AD4F5`). The names are file-image
strings, not evidence of a live binding.

On the immediate branch of the separately registered
`callback(function, param, delay_sec)` binding, `0xC2A6A4–0xC2A6D8`
copies the callable and parameter to consecutive 16-byte slots and invokes
`0xC28830` with one argument. That dispatcher selects the callable slot
(`0xC28839–0xC28846`), and the call frame uses it as its base before the
indirect call (`0xCD7261–0xCD728C`). If the callable resolves to one of
these zone bindings, the copied parameter occupies its first argument slot,
which `0x9A1850` requests with index 1. Its value, runtime binding, branch
execution and other callers remain unknown.

A bounded whole-file case-insensitive ASCII search found `LoadZone` and
`CacheZone` only in usage strings and registration keys; a UTF-16 search
found neither name. A literal-pointer and `.text` relative-branch scan did
not identify a direct call supplying a concrete parameter. This does not
exclude dynamic lookup, indirect calls or encoded or compressed scripts.
