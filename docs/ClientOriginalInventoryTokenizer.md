# Supplied client: inventory parsing

These observations apply only to the supplied 40,197,848-byte
`FirefallClient.exe`, SHA-256
`e0e8448393ac1ce05be73e06f62dd70e3eff3404cc2e7aaf3f04c79dec0de235`.
It matches the previously recorded `.original` identity, not the paused
audit's pinned executable. Analysis is static and the sample was not run.

## Inventory parser setup

The receiver at `0x8D0440` checks for an inventory object and, when present,
constructs a parser from the update text before calling `0xCB87B0`
(Evidence `ev_90257e2d494634d41eec01b82fd52eba25d3c702396be8e3a28c33ab05d7de0a`,
`ev_0fa610104ec5817a2d6cb6bea4558e43ab01a1a9b4e7218e0d3bbd726a75a4dd`).
The parser initializer at `0x16E6E50` sets its start and cursor to the
supplied buffer, its end to buffer plus supplied length, its depth to zero,
and its depth limit to 32. For nonzero length it checks the byte at the end
for a NUL and calls a reporting helper if the check fails; the reporting
helper's full effects are not established (Evidence
`ev_ceacbf245144739893a2e8402a4c1c2122c5e9dd9f054973b20b9c46e2b19e5c`).
The input-buffer accessor at `0x7261E0` can call a string-storage helper
before returning its current pointer (Evidence
`ev_dc72645eb03a97476278cef202744f0be6644983075e141b8ccc5f8ad12d7953`);
the actual allocation and lifetime depend on its caller and helper.

On the version-2 inventory path, `0xCB87B0` reads each definition's
`length` and each slot's `item_sdb_id` with `strtoull` using base zero and
no end-pointer output, except that a token starting with `-` produces zero.
It stores the low 32 bits of the conversion result. `quantity` is read with
`strtoll`, likewise with base zero and no end-pointer output, and its low
32 bits are stored. No conversion-error checks are visible at these call
sites; exact library overflow and downstream interpretation are not
established. Assembly is in `files/client-inventory-reader.json`.

The `item_guid` reader at `0x7854F0` follows the same leading-minus and
base-zero unsigned conversion rule but stores all 64 result bits
(Evidence `ev_9fba1392ac5754825f906162ee01511724d3a842b1eabed4adabb2dc1818948f`).
For each `accept_types` array element, `0xCBFC70` appends a 32-bit value
using that unsigned conversion rule; catalog-dependent transformation
afterward is separate (Evidence
`ev_ba7d24b5b42403667dbc518cc077d2d1b167b05c1cef69fab3a7a4653b79f8da`).
The required-array wrapper at `0xA4A3B0` performs required-key lookup before
consuming `[` (Evidence
`ev_4ebd9a61d2821540ceb041e3715fdc959b43e9c1b3984972594f06ed140ebe73`).

The reader copies that numeric array into a temporary worklist and invokes
`0xCB80A0`. This clears the definition's destination set, then iterates
over the worklist, inserting each current value into the set. For a nonempty
global pointer array, it searches a range by each pointed-to record's `+4`
field and appends the matched records' `+0x14` values when they are not yet
in the destination set. The loop rechecks the worklist length, so appended
values can themselves be processed; duplicate values already queued are not
skipped merely because insertion finds an existing entry. The range search
uses binary-search logic, so a complete match range depends on the global
array's ordering. Its actual contents, provenance and runtime results are
unknown. Evidence:
`ev_0739d058551b9c87a511c4e4a7394acc4d99cb9c1dbc5012703f6f7532a2268f`,
`ev_7eeea1fbe6eda79495bce76bc674cc94ac19ca0d71a905a1f173dc09b5b9c4f5`,
`ev_f4869f9b9ca2f5c0d6c64efd37b6a179fc279f11a3ecd8609cf1ed90d016ba6d`,
`ev_477cf7ee58a631e1139743e824a7308a1aacdddf6c63d0a13f8c111666baf051`,
and `ev_6e39df140b947cab279a593cd0a54659ecde919536bbcde684fa78244574c98b`.

The pointer array has a bounded construction lead: `0xA89270` receives a
record base and count, steps over 28-byte records, and appends pointers for
records whose `+4` field is nonzero. It then invokes `0xA90D00` on the
resulting pointer range. This function does not itself reset the previous
array length before appending. The schema-index builder `0x72CC70` calls it
with the result and count from `0x1711270` using identifier `0x3E4D63F0`;
the exact table name, lifetime and runtime invocation remain unverified.
Evidence:
`ev_4bf31de1ba9cf9887e231e5f018d699151ed4d082310a21c7103743ec7b69121`,
`ev_92707c00c7f3aeb4b243e170edde291fb68563431069dfe977c73d102bdc74da`,
and `ev_0e1d387c36b98f7d7fc0896731c862c5c49ac6902a369b007bf264c5e151c7ad`.
The lookup helper searches a tree for the exact 32-bit identifier and, on a
miss, returns a null pointer and sets the output count to zero. On a hit it
returns the entry's stored pointer and count (Evidence
`ev_3889bb9ef373a5383cbc61270fec9e0407760e2fd72b3bf61a49dac18ea77d50`).

The builder has a conditional schema-root dispatch lead in this same
image. Static initialization sets the global object at `0x1E4BAB0` to a
candidate vtable beginning at `0x1C61D7C`; its second entry is
`0x72CC70`. The adjacent MSVC RTTI data names `sdb::SdbRoot`. A load site
passes that global as the receiver to `0x1710AE0`, which passes the same
receiver to `0x1710C60`. On the latter's success path, it calls the
receiver's virtual function at offset `+4`. If the initialized vptr is
still in place, that dispatch selects the index builder. The load site
also uses `FilePaths`/`DBPath`, default `system/db`, and constructs a
`clientdb.sd2` string before the call; exact effective path, intervening
vptr writes, actual table contents, and runtime invocation remain unknown.
Evidence:
`ev_33397e12a24c94a294961bfb3a0051b1d5fcdcd9fb73d5ea634e97e284582cba`,
`ev_f627432f9fe00792c9fcd9c17a08d64437898fc196c04efbd14639e61c7a25ec`,
`ev_b6ee33ea49a04b882092fc78fb8e5dc4815034fc919059965b815bce4492a9f4`,
`ev_f71fa62bb178c68dadd198e505d262194ab9dec509d7a2fe22999c96e2b470cc`,
`ev_b6168616b2b79879db4db96f356d1761ecf29291d53ff5dec1e0bad7bbd5b7fb`,
`ev_6f713aa4d8208e381cda7ca3916961d5ee33311bb40af831e0a592967b824359`,
`ev_597beb3eb0979c6d42008bf5c09bdb1e359b1462f3aa483662dbb50f3eb25c9d`,
and `ev_f7c4bb92de1e59fd9c4332ce816d91dd452049dd95adb302240ef77ce21fe609`.

For at most 32 pointers, `0xA90D00` uses `0xA97190`, which orders by the
unsigned record field at `+4` (Evidence
`ev_915f7c9553b66219a086e122949a3178873b7909dfe9a63ecf24a609815c1157`).
For larger ranges, inspected merge and partition helpers
`0xA97450`, `0xA974F0`, `0xA996D0`, and `0xA99720` also compare that
unsigned field; other helper paths in the full sort remain unverified
(Evidence
`ev_4ded66bec79b0c01605fd9cb2d3000fa20a1c4fc13c112095e3a48322574f79b`,
`ev_19eb7d3fd51845c421d4dbafc481be64dde444fa46ab575c806e2592360b1de3`,
`ev_83107e8af094e9ab2c83912facbb811ef744dd5879b793af82b4cb2c3b3a11ed`,
`ev_0ebbad8d1604239bf0e476be689249b732ebd75d52503c9336323b6ab00d13fa`,
`ev_0167196c24ffa0971545535edef56ff163dc75baa58fd09eb46704844d8e64e9`,
`ev_aebe92ecea0ca0a381f9affafefb9ce4bd547c0d7d33faf73cbb6431a545329b`).
The buffered-sort branch `0xA931D0` invokes the small-range sorter on
32-pointer chunks, then alternates merge helpers `0xA97240` and
`0xA97360` as its run size grows. The former calls `0xA994A0`, which
compares the same unsigned `+4` field while merging; the latter calls the
previously inspected `0xA97450`. Pointer-transfer and rotation paths also
invoke additional helpers and `memmove`; complete ordering, allocation
failure behavior and actual data remain unverified. Evidence:
`ev_43f1a8fea26a81c2c559cba1b54449487353cb7d8d2e972d9ed28dca8613bf60`,
`ev_f6414c95c8593fdb85b3231f4012b5906d3adc3670221b540f027fa75da38d5b`,
`ev_062d024eb98ff1d9ea042f802ca9199c0c716d406109adfc9699fb89a8942b2b`,
`ev_913d0deda90efebc467cd1e6a34e64994d8606851a3d5d182bb0b8234b5cdb31`,
`ev_41d075d6dd65c938a2f4a4dd15401e9761a0c6e0db90da17753c812725c35425`.

## Lookup and cursor behavior

The function at PE VA `0x7852A0` (REA/Ghidra Evidence
`ev_29a9f8b7694e533ce5bc57b7752e2d7d25ceecb0fd1ec8217c17027ec79f924a`)
saves the parser's pointer at `+4`, obtains a candidate token, requires a
colon, and compares the candidate with the requested key byte by byte,
case-sensitively through the terminating NUL. A match returns true in the low
return byte with the cursor after the colon. For a nonmatch it invokes the
value-skip helper and tries the next candidate. When token extraction returns
null, the normal false-return path restores the saved cursor; an exception
does not pass through that restoration. This describes this lookup's static
flow, not every caller or the validity of arbitrary input.

The required-key wrapper at `0x785350` calls the lookup and throws when
it returns false, with a diagnostic naming the requested key (Evidence
`ev_b9fb761723b08038a96683c3776224a0fec7481fd2da7a4be821edea0e681e8b`).
The inventory reader uses this wrapper for fields including `length`,
`accept_types`, `item_guid`, `item_sdb_id`, and `quantity`.

The colon helper at `0x16E6FC0` skips spaces, tabs, CR, LF and commas before
requiring `:`. With the lookup's second argument of zero, an unexpected
character or reaching the end takes an exception path (Evidence
`ev_cf8ebf8d37c6430c50c17646492e0c79e9a1a2c620ca7201a2c33627e37c2098`).
Thus comma skipping also applies between a candidate key and its colon.

## Token storage and unmatched values

With the lookup's arguments, token extraction at `0x16E7240` accepts either
single or double quotes and decodes quoted token bytes in place when no
destination buffer is supplied. For a closing quote, it writes a terminating
NUL at the decoded end and advances the parser cursor past that quote. It also
recognizes raw tokens through a separate branch. The initial separator scan
accepts the same five bytes listed above. Restoring the cursor on a normal
lookup miss does not undo those earlier in-place writes. REA Evidence
`ev_f7d9cd7396b16a410c777ab66e7925865e1745581eb060ef700c0f61ba1b697f`.
Exact malformed-input, escape and buffer-boundary behavior needs further
bounded analysis; these observations do not establish JSON compliance.

Raw tokens use ASCII letters, digits, underscore, plus, minus or period,
including as the first byte. They are copied into the parser's internal
buffer, with a maximum of 255 bytes before the terminator; longer raw
tokens take an exception path. The exact raw token `null` returns a pointer
to a shared `null` literal rather than the internal token buffer; it is not
a null pointer. Other raw tokens return the internal buffer. Evidence:
`ev_ea8ac2fdc668a42b66b1588a020697053d6385a7e918c27318f3ee698119afa2`
and the token-helper evidence above.

Quoted tokens recognize `\b`, `\f`, `\n`, `\r`, `\t`, and `\v`, emitting
the corresponding control byte. They also recognize `\x` followed by two
hex digits and `\u` followed by four; the hex helper accepts ASCII digits
and either letter case and throws on another character. For `\x`, values
below `0x80` emit one byte, while larger values use the character-emission
helper. Each `\u` value is separately passed to that helper, which emits
one to three UTF-8-shaped bytes for the 16-bit value. It does not combine
surrogate pairs in this path: for example, `\uD83D\uDE00` emits
`ED A0 BD ED B8 80`, not the UTF-8 encoding of a combined character.
This is a static byte-level conclusion, not an observed runtime result.
Evidence:
`ev_568aa75d540f19346a19cfdb9889c577ae24ecb896ef68fea01e229396df66c5`,
`ev_292dd9cf3cbfd0368c14e570227e51e13a8104f0cdcef01a265b094364aa14c1`,
and the token-helper evidence above.

The escape dispatch also starts a numeric escape on `0` through `7`; it
consumes up to two following bytes when each is `0` through `8`, combining
them by multiplying the previous value by eight and adding the next digit,
then storing the low byte. For example, `\08` emits byte `08`, whereas
`\8` follows the ordinary escaped-byte path and emits ASCII `8`. The range
is derived from the dispatch table in the supplied image and instructions
`0x16E757D–0x16E75D6`, not from a standard JSON grammar.

For the quoted-token branch, assembly loads the byte after the opening quote
at `0x16E7418` before comparing that position with the parser's end pointer
at `+8`. Likewise, after a backslash it increments the cursor and loads the
next byte at `0x16E7445` without first checking that new position against the
end. If either position equals the logical end, the load is outside that
logical range; the backing allocation and any runtime fault are unknown.

The unmatched-value helper at `0x16E6F50` branches on the next value after
skipping separators: arrays are traversed recursively, object handling is
delegated to other helpers, and the remaining branch invokes token extraction
(Evidence
`ev_a5b4f6c308cec3a22d660785827435d12138e0fd24f63034520d22ceccde4f4c`).
For an object, `0x723B50` consumes `{`, then `0x785250` repeatedly checks
for `}`, otherwise reads a key, requires `:`, and skips the value recursively.
For an array, `0x784C40` consumes `[`, then the skip helper repeatedly checks
for `]` or recursively skips a value. Both entry helpers increment the signed
depth at `+0x10C`, throwing when it exceeds the limit at `+0x110`; successful
closing paths decrement the depth. The receiver's initializer sets that limit
to 32; exception cleanup remains unestablished. Evidence:
`ev_76f4144b26ac6fffa02767fca1770d988e1670874258534e3680313f565752e5`,
`ev_176de4afdb24988567b9ce3548195002056a42b36a0d74b4ec360ebaf36c2087`,
`ev_00d7007ed44ede3ae990ad22ac6cd6aa6154577835e4fca8599e63a565f8553c`,
and `ev_82bbde7299df34eff304d0e44bfe69909779e1490ce438825a83d77de31780a8`.
Malformed structures and runtime effects remain unknown.

Session Evidence files are `files/client-inventory-token-lookup.json`,
`files/client-token-helper.json`, `files/client-token-delimiter.json`, and
`files/client-token-skip.json`, `files/client-object-skip.json`,
`files/client-parser-0x723b50.json`, `files/client-parser-0x784c40.json`,
and `files/client-parser-0x16e7170.json`.
Setup and receiver evidence is in `files/client-inventory-receiver.json`,
`files/client-inventory-reader.json`, `files/client-parser-0x16e6e50.json`,
`files/client-parser-0x7261e0.json`, `files/client-parser-0x16e6d30.json`,
`files/client-parser-0x785350.json`, `files/client-parser-0x16e6d70.json`,
`files/client-parser-0x16d0aa0.json`, `files/client-parser-0x7854f0.json`,
`files/client-parser-0xcbfc70.json`, `files/client-parser-0xa4a3b0.json`,
`files/client-parser-0x87c230.json`, `files/client-parser-0xcb80a0.json`,
`files/client-parser-0x78f820.json`, `files/client-parser-0xbe1d30.json`,
`files/client-parser-0xb0aee0.json`, `files/client-catalog-population.json`,
`files/client-catalog-0x72cc70.json`, `files/client-catalog-0xa90d00.json`,
`files/client-catalog-0x1711270.json`, `files/client-catalog-0xa97190.json`,
`files/client-catalog-0xa931d0.json`, `files/client-catalog-0xa93290.json`,
`files/client-catalog-0xa97450.json`, `files/client-catalog-0xa974f0.json`,
`files/client-catalog-0xa996d0.json`, and `files/client-catalog-0xa99720.json`.
