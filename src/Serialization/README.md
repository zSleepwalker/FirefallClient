# SDB database loader

This C# code reconstructs the **SDB block envelope and schema metadata**, not the original source or the entire object database. The IDA database maps the raw `FirefallClient.exe` file at address zero: addresses below are **file offsets**, not process virtual addresses.

| Offset | Observed behavior |
| --- | --- |
| `0x130FEE0` | Conditionally resets state, then performs prefix-dependent source setup: a leading `!` is stripped before calling `0x12BCD80`; otherwise it builds a local object and calls `0x12BB2A0`. The successful setup path calls the distinct block loader `0x1310060` at raw `0x130FFF8` with object `+0x3C`. A zero loader result sets `AL=0`; a nonzero result followed by further calls reaches normal return with `AL=1`. These captures establish static control flow, not actual file opening, helper semantics, or runtime outcomes. |
| `0x1310060` | Checks magic `DA7ABA5E` and version `12`, scans blocks, selects the first block with matching bit `0x10`, requires build ID `prod-1962`, decrypts bit `0x01`, rejects wrong-endian bit `0x02`, inflates bit `0x04`. |
| `0x12EE010` | Reads the NUL-terminated block name. |
| `0x12F16D0` | FNV-1a name hash with additional integer mixing for the stream seed. |
| `0x12E2F70`, `0x12E3080`, `0x1317410` | MT19937 and payload XOR, one 32-bit output per word and one output per trailing byte. |
| `0x13172C0` | Expects a zlib payload preceded by a decoded-size DWORD and zero DWORD; checks input length is at least 8, the second DWORD is zero, and declared size is at most `0x10000000`, then initializes/calls output helpers and processes inflate. |
| `0x13106F0` | Parses record marker `1002`, a `u16` table count, all table headers, field descriptors grouped by table, and sorted row offsets/counts. |
| `0x1311BD0`, `0x1311100` | Maps fields by hash and converts values into runtime structures. The fallback data transform and identical-layout pass-through decision are reconstructed; the differing-layout path's row-buffer allocation, per-row initializer, conversion-status bitset, and final callback flow are documented below. |
| `0x1310600` | Compares two runtime table layouts to choose the identical-layout fast path. The checked descriptor subset is reconstructed in `SdbRuntimeLayout.cs`. |

On the non-`!` setup path, the caller saves whether `0x12BB2A0` returned
zero before a cleanup call. A zero result reaches a diagnostic and returns
false if it returns; nonzero proceeds to `0x1310060`
(`0x130FFA9–0x130FFF8`). The helper's success semantics and runtime results
remain unknown.
Before source setup, `0x130FF0A–0x130FF10` calls reset `0x1312030` only
when the incoming object's byte `+9` is nonzero. Its exact state meaning
and runtime value remain unknown.

All multibyte values are little-endian. File header is two `u32`s; each block starts `u32 payloadLength`, `u32 flags`, two presently unidentified `u32`s, a NUL-terminated single-byte build identifier, padding to the next `0x80`-byte file boundary, then payload. The loader compares that identifier to `prod-1962` at PE VA `0x1C15EAC` (raw `0x1814AAC`); the adjacent binary string says `Firefall (v1.5.1962)`. Decoded records start with `u32 1002`, `u16 tableCount`; native parsing first reads every table header (`u32 nameHash`, `u16 rowStride`, `u16 fieldCount`, `u16 nullBitmapOffset`, `u8 unknownC`; reads at raw `0x13108E5`–`0x1310A83` have widths 4, 2, 2, 2, 1), then reads each table's field descriptors together in table order (`u32 nameHash`, `u16 valueOffset`, `u8 nullBit`, `u8 type`; assignments at raw `0x1310B37`–`0x1310C6D` have widths 4, 2, 1, 1). An array of `u32 rowOffset, u32 rowCount` pairs follows, then a `u32` trailing-data offset. The table and field offset names are supported by parser assignments at raw `0x13107xx`–`0x1310Axx` and row mapper accesses at `0x1311C23`, `0x1311E65` and `0x1311E71`; the meaning of `unknownC` and the two envelope words remains unresolved.

Parser `0x13106F0` tests the low seven bits of its first argument at
`0x131074C`. Nonzero reaches a diagnostic, but both paths continue at
`0x131076B` if it returns; this is not a local rejection. The argument is
later placed in the reader's remaining-count field at `0x13107E1`.
Diagnostic disposition and subsequent parse success remain unknown.

For the `unknownC` read, raw `0x1310A29–0x1310A42` first checks the
remaining count and invokes a virtual helper when it is below one. After
that helper returns, `0x1310A48` reads the byte before the subsequent count
check at `0x1310A4E`; a still-short count calls the diagnostic and, if it
returns, continues to decrement the reloaded count and store the byte.
Backing-buffer validity, helper effects and runtime outcomes are unknown.

Within native `Sdb_InflatePayload` at raw `0x13172C0`–`0x13173FF`, no direct cumulative output-length cap or exact comparison of produced length with the declared size appears. Effects of the output helpers it calls remain unknown; this does not establish that native lacks indirect enforcement. Separately, managed `SdbDatabase.Inflate` enforces cumulative output length at most `MaximumDecodedLength` and requires produced length to equal the declared size as offline safety checks.

After `0x129D090` returns at `0x1317393`, only signed EAX values 0 and 1
pass the immediate status gate; negative values and values greater than 1
reach cleanup and an AL=0 return. Passing the gate is not itself success:
the following output-availability test decides whether to iterate or reach
the success epilogue, assuming intervening calls return normally.
Specifically, each iteration initializes a local DWORD to `0x4000` before
the inflate call. At `0x131739C–0x13173A9`, the caller subtracts that DWORD
from `0x4000`; if the difference is nonzero, it passes the difference and
local buffer to output slot `+0x18`, then reloads the DWORD. The subsequent
zero test at `0x13173C0–0x13173C2` loops on zero and otherwise reaches the
success cleanup. Thus the caller does not directly use accepted status 0
versus 1 to choose that branch. The output call's effects and the local
DWORD's precise contract remain unknown.

Flag `0x08` influences the original parser's runtime allocation path after the descriptors have been read; this offline parser retains the flag but does not emulate that runtime state.
At `0x1310F32–0x1310FE1`, the parser tests bit `0x08` of its third
argument. When set, it calls `0x12C8A20` with `0x10`, then stores the
result at `[EBX+0x30]`. A null result reaches diagnostics and, if they
return, skips initialization and stores zero; a clear bit bypasses this
block. Runtime flag values and helper effects remain unknown.

`SdbFieldTypes` exposes the 26 nonzero type IDs, labels and stored byte widths inferred from the descriptor table referenced at **PE VA** `0x1C5A3B8` (actual raw file offset `0x1858FB8`). The names are adjacent literal strings and repeated labels (notably vector and integer types with different widths) may encode handles or alternate representations; they are not definitive C# types. Type ID `0` is an unmapped sentinel. The managed parser preserves raw type bytes for inspection; native descriptor construction stores type `0` whenever the unsigned byte is at least `27` (comparison at raw `0x1310C74`). `SdbRuntimeTableLayout.FromSdbTable` applies this normalization while expanding parsed offsets, hash and null-bit index to the runtime layout model.

The broken type-dispatch decompilation at raw `0x1311100` can be diagnosed precisely: its jump table is at **PE VA** `0x1712490`, raw `0x1311890`. Its 13 absolute VA entries translate to raw code offsets `0x1311204`, `0x1311281`, `0x131130C`, `0x13113A3`, `0x1311413`, `0x131149F`, `0x131151A`, `0x131157F`, `0x13116CE`, `0x1311781`, `0x131116B`, `0x13115DB`, `0x1311847`. The current IDA raw mapping instead treats those VA values as code addresses in unrelated sections. Direct disassembly of the corrected targets establishes the subset implemented by `SdbFieldConversion`: identical known types copy their stored bytes, type IDs 1–8 convert among fixed-width integers by source-signed widening or low-bit truncation, and F32/F64 interchange uses SSE scalar widening (`0x131176C`) or narrowing (`0x131181F`). The float dispatch byte tables at raw `0x1311B68`/`0x1311BAC` and target tables at raw `0x1311B40`/`0x1311B84` confirm these destination cases. F16 to F32/F64 uses the 65536-entry lookup table at **PE VA** `0x1C165B8`, raw `0x18151B8`, through cases `0x131169B`/`0x13116B1`; all 65536 table entries were checked against the bit expansion implemented here. F32/F64 into F16 uses the helper at raw `0x12CB220` (F64 first narrows to F32), reached by wrappers including `0x1315850` and `0x1315990`. Unlike the standard C# `Half` conversion, the native path rounds halfway mantissas upward and maps both signs of zero, and underflow below half-subnormal range, to positive zero.

For source type 5 and destination type 2, the byte and pointer tables select
`0x1311413` and then `0x131142D`. The latter sign-extends the source byte
into a word and returns `AL=1`; for example `0xFF` produces `0xFFFF`
(`0x131142D–0x131143D`). This establishes the instruction outcome, not that
the pairing occurs in live data.

For source type 8 and destination type 1, selector bytes at raw
`0x13118CB` and `0x1311AE0` select `0x131157F` and then `0x1311185`.
The latter reads and writes one byte and returns `AL=1`
(`0x1311185–0x1311192`). The mapper's return gate then sets a bit
(`0x1311F81–0x1311F8C`); the bit's meaning, pointer validity and live
occurrence of this pairing remain unverified.

Ghidra evidence for the nested type-dispatch reconstruction: function dossier
`ev_95874da7b5ba6325247611794b49dad23258ccf651799b9ac84247a258ed5f66`,
PE-VA mapping `0x17124C4`
`ev_5f7521f8cf030c8da6a30f82c1888b07b64ab05be3d79006b1a3b1c2d014a0d7`,
PE-VA mapping `0x1C5A3B8`
`ev_70ea0cd6836925ccb9650f3f478e9d46fbef9dc23f0f998aabc5c8b40b0c8810`,
and pseudocode view
`ev_a094180f76985e1e2179c065b19615ef8d2c29bb0f20ff18b03511ab8d6e7ae5`.
The related raw-offset mappings and the limitation on reproducing IDA's exact
decompiler failure are documented in `docs\BinaryLayout.md`. This was a
read-only cross-check; the target was not executed or modified, and the IDA
database was not modified.

The integer-source dispatches at raw `0x1311204`–`0x131157F` select F32, F64 and F16 destinations via their translated byte/jump tables. IDs 1–2 and 5–7 sign/zero-extend to 32 bits before SSE `cvtdq2ps`/`cvtdq2pd` (for example `0x1311250`, `0x1311268`, `0x1311554`). Unsigned 32-bit input first becomes an exact double using a signed conversion plus `2^32` compensation (`0x1311357`, `0x131137F`, wrapper `0x1314FA0`), then narrows for F32/F16. The 64-bit inputs pass through signed/unsigned double-conversion helpers at `0x159E20F`/`0x159E17E` before optional F32/F16 narrowing (cases `0x13113DF`–`0x1311412` and `0x13115A7`–`0x13115DA`). C# `double` conversions model these numeric results; hardware rounding mode and exceptional runtime floating-point state are not modeled.

The F16, F32 and F64 source dispatches (`0x13115DB`, `0x13116CE`, `0x1311781`) directly use `cvttss2si`/`cvttsd2si` for byte, 16-bit and signed 32-bit destinations, then store only the destination's low bytes. The reconstructed direct subset covers destination IDs 1, 2, 5, 6 and 7, including SSE's `0x80000000` indefinite result on invalid/out-of-range 32-bit conversions when exceptions are masked. Destination IDs 3, 4 and 8 use 64-bit conversion helpers at `0x159DE70`/`0x159DE7F`/`0x159DE8E` for F32 (after F16 expands), and `0x159E051`/`0x159E060`/`0x159E06F` for F64. Their finite-value outputs truncate toward zero; the first returns only the low 32 bits, while the other two return 64 bits. Their guards use `[-2^63, 2^63)` for signed/low-32 paths and `[-2^63, 2^64)` for the unsigned-64 path, with `0x8000000000000000` as the invalid result (low 32 bits zero). The bound constants are at PE VAs `0x1B3F020`, `0x1B3F028`, `0x1B3F030` (raw `0x173DC20`, `0x173DC28`, `0x173DC30`). The C# reconstruction preserves these values but not the native x87 exception signaling or altered floating-point control state. Compound conversions remain unsupported.

### Floating-conversion audit limits

The value-level audit of nine selected F32/F64/F16-to-U32/U64/S64 paths is
not full verification: sentinel values can coincide with valid boundaries,
so output alone does not identify the path taken. Eighteen source assertions
were inspected but not run; the focused byte check covers only part of the
F64-to-U64 helper and bounds, not all nine paths. Native x87
exception/control-state behavior remains unmodeled. The exhaustive F16-table
comparison is a separate check, not an end-to-end conversion audit.

For the F64-to-U64 path, raw `0x159DFFB` calls the FP-state helper before
returning the invalid sentinel on normal continuation. That helper reads
the x87 control word and, on its load path, loads `0x133F` and calls the import
statically identified as `MSVCR120!_except1` (IAT VA `0x1AC46A4`) and
executes `fstp st(0)` (`0x159E00D–0x159E04D`). There is no explicit control
word reload in the inspected wrapper; the imported routine's runtime effects,
exception disposition and eventual FP state are not established. The
F64-to-U64 invalid branch sets `edx=8` at `0x159DFFB`, so its invocation
specifically takes the unconditional `fldcw` path at `0x159E025`; this does
not establish what `_except1` subsequently does. For other EDX values, the
helper tests the saved control-word low byte against the byte at
`VA 0x1B3F04F + EDX` and returns before `fldcw` and `_except1` if the test
is nonzero (`0x159E018–0x159E025`). Other callers and selector validity
remain unverified. The lower bound `-2^63`
itself does not take the finite range-invalid branch, whereas `2^64` does
(`0x159E161–0x159E173`). The small-nonzero magnitude branch at
`0x159E0ED–0x159E11D` is based on absolute
magnitude, not sign alone.

The three F32 helper entries at `0x159DE70`, `0x159DE7F`, and `0x159DE8E`
share the check at `0x159DE9B–0x159DEA9`: after clearing the sign bit of
the input's binary32 encoding, values at or above `0x7F800000` branch to
the same invalid continuation at `0x159DFFB` before `cvtss2sd`. This
includes both infinity encodings and NaN encodings. If the FP-state helper
returns normally, that continuation returns `EDX:EAX = 0x80000000:0`;
its exception disposition remains unknown. The F16 paths first load a table
entry into `XMM0`, so this does not establish that table's live contents.

`SdbRuntimeTableLayout.HasIdenticalStorageLayout` models the direct comparison at raw `0x1310600`, called from the row mapper at `0x1311CDB`. It compares table hash (+4), row stride (+8), field count (+20), and each 20-byte field descriptor's name hash (+4), value offset (+12), and type ID (+16), in order. It deliberately **does not compare** the table null-bitmap offset (+12) or a field's null-bit index (+8), even though the row mapper later reads those values. This is an observed fast-path decision, not a general-purpose schema equality test. In the matching catalog row-converter sequence at raw `0x1311C0D`–`0x1311C61`, a zero row count skips the range check; otherwise the code computes `rowStride * rowCount` as a 32-bit low product, adds `rowOffset` in 32 bits, compares the unsigned sum with `blockLength`, and rejects a zero stride. No overflow check is visible within this bounded sequence. This is based on the coordinator's read-only inspection of the pinned sample, whose pre- and post-inspection hashes matched; it does not establish that the wider native path has no other checks. Managed `ParseBlock` validates every nonempty table using `ulong` arithmetic before exposing descriptors, a stronger offline safeguard rather than exact native-equivalence.

After matching hash, count, and stride, the native comparator returns true
for zero fields before loading either descriptor-array pointer
(`0x1310610–0x131065F`). The row mapper branches to final selection on that
true result. This static short circuit does not establish that an empty-field
layout reaches the mapper or that either runtime descriptor is valid.

When layouts differ, the mapper at `0x1311BD0` scans source descriptor hashes in order for every destination field (`0x1311D26`–`0x1311D58`), recording the first match's zero-based index or `-1` when absent. `MapSourceFieldsByHash` reconstructs that map. The mapper checks per-row source null bits at row base + table null-bitmap offset (+12) + field null-bit index (+8) divided by eight; `0xFF` means the field has no null bit (`0x1311E65`–`0x1311EA6`). `IsSourceFieldNull` reconstructs this check with bounds validation. On a null source, a present destination null-bit index is set in its row (`0x1311EAC`–`0x1311ED2`); `MarkDestinationFieldNull` reconstructs that operation. The mapper calls `0x1311100` for present fields.

When a source null bit is set and the destination index is `0xFF`,
`0x1311EB1` skips the destination bitmap write and reaches the next-field
continuation at `0x1311ED4`, bypassing conversion for that field
(`0x1311EAC–0x1311EE7`). This does not establish the destination's prior
contents or that the branch occurs in a live table.

For a negative mapped index, including the absent-field sentinel `-1`,
the signed branch at `0x1311E49–0x1311E4B` skips descriptor handling,
null-bit propagation and conversion, then advances the field loop at
`0x1311ED7–0x1311EE7`. It does not immediately reject the row. Destination
contents after initialization and actual field values remain unknown.

For a nonempty table, the mapper first constructs a 0x20-byte result holder (`0x1311C7E`–`0x1311C95`) initialized with the destination layout and source row count. If the layouts compare identical, it skips the map, destination buffer allocation, per-row initializer, and field conversion; the decoded source's first-row address is held in ESI as an intermediate (`0x1311CD2`–`0x1311CE8`), not yet the final exposed pointer. The comparator's nonzero branch goes directly to final selection. If layouts differ, the captured caller sequence at raw `0x1311D6D–0x1311DCE` computes the low 32 bits of `rowCount * catalogStride` and passes `(product, 1)` to `0x12CBCB0`; this is an allocation request, not proof of a destination buffer allocation. It calls virtual slot `+4` on the embedded object at result-holder `+0x10` with `0` to obtain a pointer, then calls slot `+0xC` on that same object; those returns are passed as pointer and length, respectively, to a fill-shaped helper `(pointer, 0, length)`. In the per-row initialization loop, slot `+4` on the embedded object is called with `index * stride`, and its return is passed to the catalog `+0x1C` initializer. No multiplication-overflow or initializer-null check is visible in this capture; the helper effects and any zeroed contents are not established. A bitset sized to the destination field count (`Sdb_CreateFieldConversionWarnedBitset`, raw `0x1312B40`) is created once after the per-row initialization loop and before the separate per-row conversion loop (`0x1311DEC`), then reused across conversion rows. The constructor passes a pointer to byte 1; for a fresh container, the initial bit position is zero. Helper `0x4E4560` computes `p` and `p + requested field count`, and helper `0x4FBE00` assigns each bit from the supplied byte up to, but excluding, that endpoint. This supports an intended initial bit range set to 1 under valid backing and representable arithmetic, but does not establish allocation success. At `0x1311F40`–`0x1311F9A`, the conversion loop passes the current bit as `Sdb_ConvertFieldValueByType`'s sixth argument and writes the returned result back to it. The conversion-loop backedge bypasses bitset construction, but a successful conversion can set the bit again. Thus the earlier interpretation—that bits represent whether a warning has not yet been logged and enforce at most one warning per field—remains unverified, not an established monotonic suppression rule; converter dispatch is unverified, and not all unsupported pairings are proven to reach the diagnostic. At raw `0x1311847`, the handler checks its argument and skips the diagnostic when it is zero; for a nonzero argument it calls the diagnostic and, if that returns normally, returns failure. Actual log output is not established. The name-check instructions at raw `0x131184D`–`0x131186E` compare the relevant type-ID register (`EDX`/`EDI`) with `0x1A` and use `ja` for the invalid-name fallback; this is a strict unsigned `>` test, so IDs `> 0x1A` (not `>= 0x1A`) take that branch.

At final selection (`0x1311FDF`–`0x1312001`), if destination layout `+0x20` is non-null, the callback receives `(rowCount, ESI, &destinationRowStride)` and its returned EAX is stored in result-holder `+0x0C`; otherwise ESI is stored there directly. For zero rows, the mapper returns before constructing the result holder (`0x1311C18`). This recovers the branch and callback wiring, not pointer validity, ownership, or proof that the callback completes. The offline C# converter always returns independent byte arrays and does not emulate either native path.

For the `0x8E3A6BCC` example below, the file-image entry's `+0x20` is
nonzero (raw `0x19DB064` contains VA `0xB13420`, raw code `0x712820`).
The mapper's zero-row exit therefore bypasses this callback's own
zero-count return on that path; invocation still depends on reaching final
selection and the live callback pointer remaining unchanged.

One dispatch edge is now bounded: for unequal type IDs, the unsigned test at
`0x1311151–0x1311157` sends source ID 0 or greater than 26 to
`0x1311847`. On normal diagnostic return, that handler returns `AL=0`;
the row mapper clears the current bit and resumes field iteration at
`0x1311ED7` (`0x1311F73–0x1311F9F`), rather than immediately returning.
An in-range example also reaches that handler: with `[EBP+0x10] = 11` and
`[EBP+8] = 1`, byte-table entry raw `0x13118CE` is `0x0C`, selecting jump
table entry raw `0x13118C0` containing VA `0x1712447` (raw `0x1311847`).
If the handler's diagnostic is skipped or returns normally, its zero result
causes the same bit-clear path. This example does not establish live data
or the destination contents.
IDA instructions and pinned sample bytes support this local path, not all
unsupported pairs, overall conversion success, or runtime behavior.

**Correction to an earlier note:** the destination schema passed into the row mapper is the **table-catalog entry itself**, not a nested descriptor at `entry+0x14`. That `+0x14` offset instead belongs to the *locally parsed* table node found for this file (see below). The paragraphs below replace the previous (incorrect) "entry+0x14" description.

### The static table catalog

The parser reaches its destination-layout catalog through the database object at `this+4` (a plain field, not a pointer-to-pointer). At raw `0x1310E20`–`0x1310E34`, it reads that field and then the catalog count at `+4` and entry-pointer array at `+8`. The initializer at raw `0x130FCDA` stores populated catalog VA `0x1B42130` into global object `+4` (object PE VA `0x1E4BAB0`, field PE VA `0x1E4BAB4`). The header at raw `0x1740D30` is `3c21b4013f020000f09edd0173646200`: it encodes count `575` (`0x23F`) and entry-pointer array PE VA `0x1DD9EF0`, whose first entry is PE VA `0x1DDCC44`. This establishes the initial wiring and image-resident catalog data, not whether later code replaces the pointer or performs runtime registration; absence of either behavior is not established by this trace.

Each catalog-entry pointer references a struct (example 1 at PE VA `0x1DDCC44`, raw `0x19DB044`, table hash `0x8E3A6BCC`; example 2 at raw `0x19DC124`, table hash `0x4CCBB136`). `+0x00` is **not** a vtable: it points to NUL-terminated ASCII text for the entry's own hash (`"0x8e3a6bcc"` and `"0x4ccbb136"` respectively), matching the DWORD at `+0x04`. The entry fields are `+0x04` table hash, `+0x08` **destination** row stride, `+0x0C` unknown (`6` in example 1, `0x1B` in example 2), `+0x10` reserved/`0`, `+0x14` **destination** field count, `+0x18` destination field-descriptor array pointer, `+0x1C` per-row init callback, `+0x20` finalize/wrap callback (which can be `NULL`), `+0x24` optional teardown callback, and opaque raw DWORDs at `+0x28/+0x2C`.

A read-only scan of all 575 compiled catalog entries refines those last two fields: **573 entries** have a `+0x28` pointer to lowercase text of the form `"0x"` plus eight hex digits, and parsing that text gives the exact `+0x2C` DWORD. Entry index10 (table hash `0x69CE585D`) is an exception: `+0x28` points to `"hands"` and `+0x2C` is a relocated pointer to `"backpack"`. Entry index19 (table hash `0xFDA606A8`) stores `0xFFFFFFFF` in both slots. The PE relocation table has `HIGHLOW` entries for 574 of 575 `+0x28` slots and for only the pointer-valued `+0x2C` slot in entry10. Thus `+0x28` is usually a pointer, while `+0x2C` can be either a scalar-looking DWORD or a pointer; their repeated hex pairing is not a universal invariant. No traced parser, mapper, comparator, or reset path consumes either field, so keep both opaque and do not infer a checksum or semantic name.

For example 1, the optional `+0x24` callback is stored at raw `0x19DB068` as PE VA `0xB13520`, corresponding to raw `0x712920`; example 2 leaves it `NULL` alongside a `NULL` `+0x20`. The destination field-descriptor array uses the same 20-byte shape as decoded source descriptors: `+0x00` points to that field's hash-as-hex string (verified for field 0 of example 2: `"0xcffdfb53"`), `+0x04` hash, `+0x08` null-bit index or `0xFF`, `+0x0C` value offset, and `+0x10` type.

During parsing (`Sdb_ParseDecodedBlock`, raw `0x13106F0`, PE VA `0x17112F0`), the code walks **every** catalog entry (`0x1310E20`–`0x1310E8E`) and, for each one, searches a *separate*, per-parse red-black tree built from the file's own decoded tables (`Sd2_CreateFieldMapNode`/`Sd2_FieldMapInsertOrFind`, keyed by the file's table hashes) for a node whose key equals the catalog entry's hash. Raw `0x1310C00` is not a function entry; it falls inside a push immediate beginning at `0x1310BFF`. On a match, it calls `Sdb_ConvertRowsByFieldMapping(databaseObject, blockBase, blockLength, catalogEntry, matchedLocalNode + 0x14)` (`0x1310E91`–`0x1310E9E`): the **catalog entry pointer itself** is the function's `a4` destination-schema parameter, and `matchedLocalNode + 0x14` (a small 3-word struct: pointer to the file's own decoded 40-byte table descriptor, an extra word, and the row count) is `a5`, the source-schema parameter. So the catalog supplies what the compiled client *expects* a table named by that hash to look like (including C++-object construction callbacks); the decoded file supplies what is *actually on disk* for that same hash; `Sdb_ConvertRowsByFieldMapping` reconciles the two.

The tree walk and final unsigned key check select either a candidate or the
sentinel; only a non-sentinel candidate reaches conversion. The sentinel path
calls a diagnostic and, if it returns, advances to the next catalog entry
(`0x1310E37–0x1310E9E`). Diagnostic effects and runtime tree contents are
unverified. At each searchable node, keys greater than or equal to the
requested hash retain that node and traverse left; smaller keys traverse
right. The final gate rejects a candidate strictly greater than the hash
(`0x1310E40–0x1310E5B`). Under the ordered-tree invariant, the retained
candidate is a lower bound and acceptance implies equality; the instructions
do not independently validate tree ordering.

Catalog index 2 points to raw `0x19D9D5C`, hash `0x63B20BB7`, stride 8 and
two destination fields. Its initializer pointer at `+0x1C` resolves to raw
`0x683190`, which zeroes a DWORD at a non-null row pointer. The mapper invokes
it per row on the differing-layout path (`0x1311DA7–0x1311DCC`); the
identical-layout path bypasses this initialization. Matching source data,
field semantics and runtime invocation remain unverified.

Catalog index 9 points to raw `0x19DD77C`, hash `0xE4DD24DD`, stride
`0x4C` and four destination fields. Its initializer at raw `0x7532C0`
returns on a null argument; otherwise it writes a zero DWORD at row `+0x48`.
The descriptor at raw `0x178054C` names hash `0x2108BA1B`, offset `0x48`
and type ID 11. The entry's null `+0x20` callback selects the mapper's
direct result-pointer branch. These are conditional static paths; matching
source data, field semantics and runtime invocation remain unverified.

On the loader callback path, `0x32C09E–0x32C0AE` looks up table hash
`0x8E3A6BCC` and passes its holder's `+0x0C` pointer and `+4` count to
`0x712A00`. For each counted 8-byte wrapper, that routine loads the row
pointer at wrapper `+4`, reads the row's first DWORD and passes that value
paired with the wrapper address to `0x35AA00`. The helper hashes the
DWORD's bytes and, when an available slot is found, stores the pair in a
12-byte slot with an occupancy marker. A lookup miss supplies count zero;
positive counts rely on usable pointers. Key meaning, insertion success and
runtime invocation remain unverified.

Dispatcher `0x33253F–0x332560` selects a lookup when its `ECX` equals
`0x8E3A6BCC`, passing incoming `EDX` as the key to `0x3295E0`. That wrapper
searches the map at VA `0x1E4ED20` via `0x327890`: an empty bucket count or
miss returns null, while a matching key returns the stored wrapper address.
The table selector is not the lookup key; its full upstream provenance and
any actual hit remain unknown.

One direct dispatcher call at `0x1003C49` supplies `EDX` from a selected
12-byte record's `+8` and computes `ECX` from a NUL-terminated string via a
hash-and-mix sequence (`0x1003BF3–0x1003C46`). On the inspected normal path,
an end-pointer check and comparison gate the record, a separate map lookup
of its `+4` must yield a non-null object, and an additional comparison must
equal the context's `+4` or zero before dispatch. The record and string
semantics, terminating input and actual selector match remain unverified.

On a loader callback path, `0x32CCA6–0x32CCBB` looks up holder hash
`0x26918058` and publishes its returned `+0x0C` pointer and `+4` count to
VAs `0x1E5D280` and `0x1E5D284`. A miss publishes null and zero. The
consumer at `0x1003A5F–0x1003A85` forms the end address as base plus
count times 12 using 32-bit arithmetic; no overflow check is visible in that
slice. These globals lie in the virtual-only tail of `.data`. This traces
range publication, not the producer or meaning of individual record fields.
Catalog index 101, raw `0x19DE5DC`, has that hash, stride 12, and three
type-3 fields at offsets 0, 4 and 8; the third field hash is `0x05F38D1E`.
Its initializer at raw `0x7684A0` is a `RET`, and its finalizer is null.
Thus the mapper's identical-layout path can publish source rows directly;
its differing-layout path can publish converted rows without a wrapper.
Actual source descriptors, row contents and allocation effects are unknown.
If a differing-layout source has a matching, non-null field of type 3, the
same-type converter path at `0x1311110–0x131114A` uses the width-table value
4 and calls the `MSVCR120!memcpy` import, copying to destination row `+8`
before returning success. This is conditional on valid pointers and does not
establish that such a source field or runtime conversion exists.

The separate map at VA `0x1E5D2F8` used for the row `+4` lookup is populated
by `0x7685A0`, reached from a lookup of table hash `0x3D111D6E` at
`0x32CDE3–0x32CDF3`. Its loop advances by 16 bytes, using each record's
`+0x0C` DWORD as key and the record address as value. It does not test the
insertion helper's return; capacity, valid pointers and actual hits remain
unverified. The map VA is in `.data`'s virtual-only tail, not file-backed.
Catalog index 112 at raw `0x19DE5B4` has hash `0x3D111D6E`, stride 16 and
four fields at offsets 0, 4, 8 and 12; the last has hash `0x05F38D1E` and
type 3. Initializer `0x7684F0` zeroes only the first three DWORDs for a
non-null row; it does not write `+0x0C`. Its null finalizer permits the
mapper's source-row or converted-buffer result without a catalog wrapper.
Actual source descriptors, contents and path remain unknown.
The compiled descriptor for table `0x26918058` row `+4` has hash
`0x6DFD8AB5` (raw `0x1784E64`), distinct from the auxiliary row `+0x0C`
hash `0x05F38D1E` (raw `0x1784E3C`); that latter hash instead appears at
the first table's row `+8` (raw `0x1784E78`). The lookup compares stored
DWORD values, not descriptor hashes, so neither equality nor inequality of
the runtime values follows from these schema hashes.
On a non-null auxiliary-map hit, `0x1003ACE–0x1003AF0` passes the pointed
row's `+4` field to `0x13122D0` and classifies its result: `"both"` yields
0, `"client"` yields 1, and other strings yield 2. It accepts a classification
equal to context `+4` or zero. The accepted path obtains a string from the
row's `+8`, hashes its NUL-terminated bytes, and calls `0x3319D0` with that
hash and the original row's `+8` value (`0x1003BF3–0x1003C4E`). Helper
contract, valid pointers, loaded strings and dispatch results remain unknown.
Both calls pass a null length-output pointer and consume the returned pointer
without a null check. `0x13122D0` returns null for zero decoded length; on an
over-limit displacement-plus-length it calls a diagnostic but continues if
that returns. Neither caller establishes that its returned string is valid or
NUL-terminated; see the decoder details below.
On a map miss or null stored row, `0x1003BBD–0x1003BE8` calls a diagnostic
and logger, then retries if `EDI` is nonzero. The block has no explicit
assignment to `EDI`, so under the usual callee-saved convention it retries
the same candidate and key. A distinct incompatible-category path passes a
helper result to the same test. Callee or concurrent changes to the key or
map and runtime termination are not established.
The helper at raw `0xFE4600` searches 12-byte records using unsigned
comparisons on `+8`; for ascending data it implements lower bound. On the
incompatible-category path `0x1003B09–0x1003B47`, the old candidate's `+0`
is the new search key, and the returned candidate is compared against that
key before retry. This is a fresh search, not an unconditional advance:
depending on data it can select the same or another record. Ordering and actual
row values are unverified.

One worked callback example (table hash `0x8E3A6BCC`, destination stride 8 bytes, 3 fields at byte offsets 0/4/5 with types 3/1/1): the `+0x1C` init callback (`Sdb_RowInitCallback_ClearField_Example`, raw `0x712800`) zeroes a 16-bit field at `rowPointer+4` — exactly spanning the two 1-byte fields at offsets 4 and 5 — before real values are written. The `+0x20` callback (`Sdb_RowFinalizeCallback_BuildHandleArray_Example`, raw `0x712820–0x712919`) takes count, source base, and an output-stride pointer. Its zero-count branch returns `0`. A null output-stride pointer calls a diagnostic; if it returns, control still reaches the stride-8 write. For nonzero count with a null source base, it calls a diagnostic and falls through if the call returns. It calls a helper with `count * 8` modulo 2^32; no overflow check is present in this body. If the helper returns nonnull, the callback fills each 8-byte record with PE VA `0x1C6883C` at `+0` and `sourceBase + index * 8` at `+4`, writes the hard-coded stride `8`, and returns the saved pointer. If the helper returns null and its diagnostic returns, the loop skips its first record while `ECX` is zero; for counts of at least two, the static instructions attempt stores at addresses `8` and `12`. This describes the conditional code path, not runtime execution or a fault. The mapper stores the callback return in result-holder `+0x0C`. This static record layout is consistent with lightweight row-handle views into the source rows, but does not establish actual allocation success, lifetime, or runtime iteration. Both callbacks are schema-specific compiled thunks (the constants `4`, `8` are baked in per table), so other tables almost certainly have their own distinct init/finalize callback pairs with the same *shape* but different constants. A second, different example (table hash `0x4CCBB136`, raw entry at `0x19DC124`, stride 28, 9 fields) confirms the pattern generalizes but is not identical: its `+0x1C` init callback (`Sdb_RowInitCallback_SetDefaults_Example2`, raw `0x741A30`) is reached through catalog raw `0x19DC140`, which stores PE VA `0xB42630` (raw `0x741A30`); the next DWORD at raw `0x19DC144` is zero. At raw `0x741A30–0x741A5F`, it returns on a null argument; for a nonnull argument it writes DWORD `0x3F800000` at offsets `+0` and `+0x14`, zero DWORDs at `+8` and `+0xC`, and zero bytes at `+0x18` and `+0x1A`. Its `+0x20` finalize callback is **NULL**, establishing that the mapper's raw-row fallback (result `+0x0C` receives the raw converted-row buffer address directly, with no wrapping handle array) is statically present; this example does not establish that the fallback was exercised. **The callback's writes were cross-checked against the table's 9-field descriptor array (offsets/types: `0`/`9`, `4`/`3`, `8`/`9`, `12`/`11`, `16`/`3`, `20`/`9`, `24`/`1`, `25`/`1`, `26`/`1`)**: the written offsets and widths line up with `SdbFieldTypes`' documented storage sizes (type `9`=F32/4B, `3`=U32/4B, `11`=`char`/4B, `1`=U08/1B). It writes `1.0f` to the two F32 fields at offsets 0 and 20, zero to the F32 field at offset 8 and the `char`-typed field at offset 12, and zero to U08 fields at offsets 24 and 26. It does not write U08 offset 25 or U32 offsets 4 and 16; their prior contents are not established by this bounded check. These observations corroborate widths only for types 1, 9, and 11 in the fields written; the unwritten type-3 fields do not independently confirm type 3's width. This is static instruction evidence, not dynamic execution. `Sdb_OpenAndLoadDatabase` (`0x130FEE0`) supplies the database object and path that `Sdb_ParseDecodedBlock` uses to reach this catalog. At raw `0x712920–0x71296D`, the catalog `+0x24` callback has array pointer in `arg1` and count in `arg2`. With a null pointer and zero count it returns; with a null pointer and nonzero count it calls a diagnostic and returns if that call returns. With a nonnull pointer and nonzero count, it loops `count` times: loads the vtable from `[ESI]`, sets `ECX=ESI`, pushes zero, calls vtable slot 0, and advances `ESI` by 8. After the loop, including the zero-count case, it tail-jumps to raw `0x12C8D60` with the array pointer in `ECX`. The target's effects, ownership, and callback-slot semantics have not been audited. This evidence does not establish that the callback frees or disposes the elements or array, nor that it is the exact inverse of the `+0x20` builder. The callback is reached through the catalog entry's function pointer; no direct caller is established here.

The row-handle vtable pointer in that example is PE VA `0x1C6883C`, at raw file offset `0x186743C` according to the PE section table; its first two entries are `0x00B0DFF0` and `0x00B25720`, mapping to raw code offsets `0x70D3F0` and `0x716B20`. Slot 0's bytes begin `55 8B EC F6 45 08 01 56 8B F1 C7 06 30 88 C6 01`; it writes the object vtable to `unk_1C68830`, tests the low bit of the first stack DWORD, and conditionally calls raw offset `0x12C8D60`. Slot 1 begins `8B 0D 54 FC E4 01 A1 50 FC E4 01 C7 05 48 FC E4 01 00 00 00 00`; direct instruction decoding shows it clears several globals and zeroes a 16-bit member at `+8` in 12-byte entries across a global range. The purpose of those actions relative to this row-handle type is not established; neither slot is named as a generic destructor beyond the direct call behavior. `Sdb_InitConvertedTableResult` at raw `0x130FBD0` initializes holder `+0x18` to null, and the traced row mapper does not assign that field. Reset performs the observed counter updates and conditional slot calls for this field only when non-null; their semantics and ownership implications are not established, so its non-null producer, if any, remains unknown. `SdbNativeRowHandle32` and `SdbNativeRowHandleVTable32` preserve the observed pair layout and address constants without implementing either native call.

The reset's `+0x18` handle path reaches the `+8` decrement only when the
first decrement at handle `+4` produces zero and slot 0 returns normally.
A nonzero first result skips both slot 0 and the second decrement
(`0x13120AC–0x13120D9`). The earlier catalog callback may affect the
subsequently loaded handle.

If an element still has the builder's `0x1C6883C` vtable at cleanup, the
zero argument pushed at `0x712958` makes slot 0's bit test branch around
its conditional `0x12C8D60` call (`0x70D3F3–0x70D407`); slot 0 still
writes a different vtable pointer. Cleanup reloads each element's vtable,
so the original pointer and this slot target are not guaranteed at that
later point. The separate array tail-jump starts at `0x712968` and targets
`0x12C8D60`; neither path establishes runtime ownership or release.

The parser reports malformed inputs rather than guessing a schema; it returns decoded bytes and descriptors for later row analysis. `SdbBlock.GetRawRow(tableIndex, rowIndex)` copies the corresponding `rowStride` bytes from `rowOffset + rowIndex * rowStride`, mirroring row address calculations at `0x1311CD5` and `0x1311E1B`. `GetRawField` checks the field's null bit and returns `null` if set, otherwise copies its recorded storage width from `row + valueOffset`. The latter can represent an opaque handle or compound value; it is **not** a decoded object. Invalid field bounds or unknown widths fail explicitly. Memory consumption follows the original loader's generous decompression limit, so do not use this implementation on untrusted files without an application-level size cap. The database's original exception/logging and allocator behavior are not reproduced.

`SdbRowConverter.ConvertRows` applies the reconstructed fallback field-hash map to every source row, calls `SdbFieldConversion` for supported scalar type pairs, sets destination null bits for mapped null fields, and leaves unmapped destination bytes zero-initialized. It requires matching table hashes and returns independent row byte arrays. This is a standalone value-layout conversion, not the client's native result-holder, allocation/callback, or identical-layout fast path; it deliberately does not emulate per-row initialization, the conversion-status bitset, or unknown fields.

`Sdb_ResetLoadedDatabaseState` (`0x1312030`) is called before reloading a populated database and during client shutdown. It invokes the owning object's vtable slot `+8` when byte `this+9` is set, then clears that flag. For the tree rooted at `this+0x34`, each non-null node value at `+0x14` is a result holder. Reset loads the catalog pointer from holder `+0x00`; when catalog callback `+0x24` is non-null, it calls it with exposed rows pointer holder `+0x0C` and count holder `+0x04`. If holder `+0x18` is non-null, reset performs `lock xadd -1` at the referenced object `+0x04`; only when the updated counter is zero does it call slot 0. After that call returns, it performs `lock xadd -1` at referenced object `+0x08` and calls slot 1 only when that updated counter is zero. Reset then stores token `0x1C5FC14` at holder `+0x10` and calls allocator-release backend `0x12C8D60` at raw `0x13120E5`, with the holder pointer in `ECX`. This is a release request; it does not establish holder validity, ownership, or actual release. A node-cleanup traversal follows for this tree, then its header is self-linked; `this[14]` is cleared, `this[8]` and `this[9]` are zeroed, and a method at the object referenced by `this[15]` plus `0x14` is called. A flag at `this+0x1C` gates a walk over the separate tree at `this+0x28`; for each visited node, reset passes its `+0x14` value to helper `0x12C8D60`, whose effects and ownership implications are unknown. A separate node-cleanup traversal follows regardless of the gate; at raw `0x131221D` it loads the node pointer into `ECX`, then calls `0x12C8D60` at raw `0x131221F`. This call is distinct from the gated payload-value call, and its effects and ownership implications are unknown. The header is self-linked and reset zeros the count at `this+0x2C`, but does not clear the header pointer at `this+0x28`. Finally, reset calls helpers for the object at `this+0x30` when present and zeros fields at `this+0x10`, `this+0x14`, `this+0x18`, and `this+0x30`; those calls' effects are not established. These offsets describe observed operations, not reconstructed database field names.

**Two distinct database trees.** The cleanup code treats these as separate trees with different layouts:
- The tree rooted at `this+0x34` is the **payload tree**: the field holds a header pointer, and each node value at `+0x14` points to a result holder. Holder `+0x00` is a catalog-entry pointer, `+0x04` the row count, `+0x0C` the exposed rows pointer, and `+0x18` a pointer-like handle. During reset, the catalog's optional `+0x24` callback receives the exposed rows pointer and row count. If holder `+0x18` is non-null, reset performs `lock xadd -1` at the referenced object `+0x04`; only an updated counter of zero triggers slot 0. After that call returns, it performs another `lock xadd -1` at `+0x08`; only an updated counter of zero triggers slot 1. Reset then stores token `0x1C5FC14` at holder `+0x10` and invokes allocator-release backend `0x12C8D60` at raw `0x13120E5` with the holder pointer in `ECX`. This is a release request, not proof that the holder pointer is valid, owned by this path, or actually released. The slot semantics, deallocation details, and ownership are not established by this trace.
- The tree at database `this+0x28` is separate from the result-holder tree. The database field `+0x28` holds a pointer to a separately allocated `0x18`-byte header, and database `+0x2C` is its entry count. Header links are `+0x00` leftmost, `+0x04` root, and `+0x08` rightmost. Its `0x18`-byte nodes hold left/parent/right links at `+0/+4/+8`, balancing/sentinel bytes at `+0x0C/+0x0D`, an opaque DWORD key at `+0x10`, and a pointer-like value at `+0x14`; `SdbNativeDatabaseTree28.cs` preserves these as 32-bit address tokens and leaves the key uninterpreted.

  At raw `0x131233C`, the routine reads a tagged DWORD `value` from `*arg1`, then sets `ECX = value >> 1` and `AL = value & 1`. If `AL` is nonzero, the displacement is `ECX + 2`; before the bounds comparison, it loads the base pointer from the global slot at **PE VA** `0x1E4BAD0` and reads a little-endian `u16` at the loaded base pointer plus `ECX`. If `AL` is zero, the displacement is `ECX & 0x7FFFFF`, and the length is the high byte at `[arg1+3]`. The optional output receives the resulting length.

  The routine compares the 32-bit sum `displacement + length` with the value stored at the global slot at **PE VA** `0x1E4BAD4`. When the sum is above that value, it calls an indirect diagnostic; control flow continues if the diagnostic returns normally, which does not prove that the reference is rejected. Zero length returns zero. For nonzero length with a null cache global, the routine returns the loaded base pointer plus the displacement. On the observed non-null cache-global path at raw `0x13123B4–0x13123D5`, it passes the displacement DWORD to lookup `0x13125F0` and compares the returned node with the value loaded from the global slot at **PE VA** `0x1E4BAD8`. On the unequal-node path, it returns node `+0x14` after the helper call. On a miss, it rechecks; a second miss prepares the pair `(displacement, value pointer)` and calls raw `0x1316120`/`0x1316150`. The lookup at raw `0x13125F0–0x131263B` compares an unsigned 32-bit exact key against node `+0x10`; raw `0x1316120` copies the pair to node `+0x10/+0x14`. The indirect helper effects and insertion result are unknown, and the evidence does not establish that this runtime lookup/insertion uses the database tree at `this+0x28` or any other database-object alias. Treatment of references outside the compared range is not characterized. The low bit selects an encoding branch; whether the forms correspond to specific named string classes or producer-side types remains unresolved, and the bit is not evidence of a C++ RTTI/type-tag class or table hash.

  The second lookup's non-sentinel result saves node `+0x14` for return (`0x1312431–0x1312443`). On another miss, a global byte selects either the base-plus-displacement candidate or an allocation and copy; the null-allocation diagnostic does not itself prevent the copy if it returns. After the XOR and two node helpers, the caller returns the saved candidate rather than branching on the second helper's result (`0x13124BF–0x131250D`), assuming those calls return normally and preserve the calling convention. This does not establish successful insertion or candidate validity.

  The first lookup calls `0x12CD1A0` beforehand and calls `0x12CD270` on
  both the sentinel and non-sentinel branches (`0x13123B8–0x13123FC`).
  In `0x12CD1A0`, a file-image `GetCurrentThreadId` result equal to the
  receiver's first DWORD skips the atomic loop. Otherwise `lock cmpxchg8b`
  retries, with `pause` and conditional calls through the file-image
  `SleepEx` and `SwitchToThread` imports (`0x12CD1A9–0x12CD222`). This is
  a static synchronization-shaped path; its complete contract, live import
  targets, and any alias to a database object are not established. The
  lookup tests the node against the sentinel, not the node's value for null.

  The retry counter starts at zero and increments after a failed atomic
  attempt. Counter values not divisible by 64 take `pause`; on multiples
  of 64, a second thread-ID comparison against the DWORD at PE VA
  `0x1E4AC8C` also takes `pause` on equality. Otherwise multiples of 1024
  call the file-image `SleepEx` slot with `(1, 0)`, other multiples of 512
  call it with `(0, 0)`, and the remaining multiples of 64 call the
  file-image `SwitchToThread` slot (`0x12CD1D6–0x12CD222`). These are
  counter-value conditions, not observed scheduling behavior.

  **Caller-source sample (original client, base-zero IDA addresses are raw file offsets).** IDA reports 283 direct code-call xrefs. A static sample across the image found field addresses rather than a single shared constant source: raw `0x3090F0` passes two cells in a runtime table at `base + recordIndex*16` and offsets `+0/+4`; `0x38BCD0` passes input-record `+0x10`; `0x797580` first loads a cell from context `+4`; `0x63D160`, `0x4B6B40`, `0x6A8610`, `0xAB60C0`, `0x1333080`, and `0x9E6C50` pass member addresses reached through map lookups; `0x88BE20` passes a cache-derived member value; `0x1338B00` passes fields at `+0x94` and `+0xB0`. Thin wrappers at `0x2FE4D0`/`0x2FE4F0`, `0xA7F260`, `0x1340150`/`0x1340360`, and `0x11BC560` pass `this` or `this+fieldOffset`. These callers consume the results as string-like data (for example `strlen` at `0x88BECC` and text assignment at `0x7975F1`), supporting a shared string/buffer-reference interpretation. This 15-function sample is not a classification of all 283 xrefs, and it does not identify a common owner or prove how every field is constructed.

  Byte fingerprints from the same raw-offset IDB: decoder `0x131233C` begins `8B 0B 8A 03 D1 E9 24 01 74 05 8D 79 02 EB 08 8B F9 81 E7 FF FF 7F 00 84 C0 74 0B A1 D0 BA E4 01 0F B7 34 01 EB 04 0F B6 73 03`, directly showing the low-bit split, both displacement formulas, the load from the global slot at PE VA `0x1E4BAD0` followed by the 16-bit read, and the inline high-byte read. Wrapper `0x2FE4D0` begins `55 8B EC 56 8B 75 08 56 51 51 E8 ...` and calls with `arg1=this`; `0x2FE4F0` begins `55 8B EC 56 8B 75 08 8D 41 04 56 50 51 E8 ...` and passes `arg1=this`, `arg2=this+4`. No binary or IDB changes were made.

  A whole-file byte scan for the little-endian absolute VAs found `0x1E4BAD0` only at raw operand offsets `0x1312358`, `0x13123A7`, `0x1312449`, and `0x1E4BAD4` only at `0x1312371`; these are decoder reads. This bounded scan does not exclude base-relative, computed, indirect, or externally supplied writes. Neither global's writer, buffer lifetime nor producer-side termination guarantee is established.

  Database byte `+0x1C` gates a pass over the tree at `this+0x28`; for each visited node, reset passes node `+0x14` to helper `0x12C8D60`. This helper is an allocator-release backend: null `ECX` returns without action; nonnull input is used to derive a chunk header and process allocator metadata, free lists, and coalescing, with conditional `VirtualQuery`/`VirtualFree` handling for mapped blocks and an import-backed abort path for invalid metadata. These observations identify the helper's role, not whether the supplied value is valid, owned by this path, or actually released. A distinct node-cleanup traversal and header self-linking run regardless of the gate; during it, raw `0x131221D` loads the node pointer into `ECX` and raw `0x131221F` calls the same helper. This is likewise a release request, not proof that the node pointer is valid, owned here, or successfully released. Reset zeros count `this+0x2C` but does not clear the header pointer at `this+0x28`.

  The separate cleanup at `0x130FE30` passes the header's leftmost link and
  header as range endpoints for each tree at `+0x34` and `+0x28`. Assuming
  those header values remain stable through the respective range checks,
  helpers `0x13135E0` and `0x1313440` enter their full-tree clear paths.
  Clear helpers `0x13126C0` and `0x13125A0`, and their recursive subtree
  helpers `0x1312E40` and `0x1312D20`, pass node pointers to `0x12C8D60`;
  the caller subsequently passes each header pointer to it. These traced
  clear bodies do not directly load node `+0x14`. This differs from reset's
  separate value pass, but does not establish call ordering, ownership, or
  whether indirect calls and other paths handle values.

**Correction: the payload tree's mapped-table key/value and reset path are now resolved.** The mapper inserts the pair `[catalogEntry + 4 table hash, result-holder pointer]` into the red-black tree rooted at database `this+0x34`. `Sd2_CreateColumnMapNode` copies that pair to node `+0x10`/`+0x14`; reset retrieves the holder from node `+0x14`. The result holder is 0x20 bytes; its `+0x00` is the catalog-entry pointer, `+0x04` the row count, `+0x0C` the exposed rows pointer, and `+0x18` a pointer-like handle. During reset, a non-null catalog callback at `+0x24` is called with the exposed rows pointer and row count. If the handle is non-null, reset performs `lock xadd -1` at the referenced object `+0x04`, calls slot 0 only if the updated counter is zero, then after that call returns performs `lock xadd -1` at `+0x08` and calls slot 1 only if that updated counter is zero. Reset stores token `0x1C5FC14` at holder `+0x10` and invokes allocator-release backend `0x12C8D60` at raw `0x13120E5` with the holder pointer in `ECX`. This is a release request, not proof the pointer is valid, owned by this path, or actually released. The slot semantics, deallocation details, and ownership are not established by this trace. `SdbNativeMappedTableResult` records the observed fields and keeps native 32-bit addresses as opaque integer tokens. The separate tree at `this+0x28` remains distinct from the mapped-table result tree; its semantic key/value types and any relationship to the decoder's global slots remain unknown. Catalog `+0x28/+0x2C` also remain uninterpreted by the parser and mapper; no runtime consumer was established in the traced paths.

`tests\Serialization\` checks the standard MT19937 reference outputs, seed mixing (`"example"` → `0x137A58C4`), word-plus-tail-byte XOR, block selection, build-ID validation, compressed/encrypted synthetic data and truncation. No genuine SDB fixture was present in the workspace, so compatibility against shipped game databases has **not** been established.

The seed's per-byte/FNV32 final-mixing code is shared in
`src\Shared\EngineByteHash32.cs`, linked into Serialization and Startup.
The explicit-length native variant at `0x12F1780` is also used by the
reconstructed chat-log checksum. `ComputeNameSeed` hashes only the bytes before
the first zero terminator. Its Latin-1 conversion is reconstruction behavior;
the native caller's character encoding is unverified. The cipher's MT19937
behavior is unchanged.

Run `dotnet run --project src\Serialization\Tools\SdbInspect\SdbInspect.csproj -- <file.sdb>` to print the first ordinary block's metadata as JSON; add `--mode-10` to select a block with flag `0x10`. This requires a real SDB file; the executable itself is **not** an SDB database. The command deliberately does not print decoded row bytes.

**Later consumer trace correction:** although the parser functions do not read catalog `+0x24` and static code xrefs are absent, `Sdb_ResetLoadedDatabaseState` invokes it indirectly through each result holder's catalog pointer. The earlier note that the consumer had not been located is superseded; no direct code xref is expected for this function-pointer call. No consumer for catalog `+0x28`/`+0x2C` has been found.
