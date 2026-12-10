# Matrix secondary-protocol reader evidence

This note supplements `MatrixSecondaryGameProtocol.md` with a bounded trace of
the reader helpers and three handler bodies associated there with selectors
`0x74`–`0x76`. Addresses below are raw offsets in the pinned
`FirefallClient.exe`/flat IDA database. This is static analysis; it does not
establish that these paths execute at runtime.

## Selector-case construction

Read-only instruction decoding at the three case addresses cited in the main
protocol note shows each path allocating and initializing a message object
before invoking its reader:

- `0x81D649` allocates `0x40` bytes, calls `0x5263D0`, then calls `0x5EF1F0`.
  The constructor at `0x5263D0` calls `0x5A12C0` with decimal type value `116`
  (`0x74`).
- `0x81D69A` allocates `0x40` bytes, calls `0x5264C0`, then calls `0x5EF090`.
  The constructor at `0x5264C0` calls `0x5A1330` with decimal type value
  `117` (`0x75`).
- `0x81D6EB` allocates `0x38` bytes, calls `0x5265B0`, then calls `0x5EEE60`.
  The constructor at `0x5265B0` calls `0x5A13C0` with decimal type value
  `118` (`0x76`).

This directly ties the three case paths to their respective object constructors
and reader shapes. It does not establish semantic field names or connect these
parsed objects to the handler methods below.

## Reader behavior

- `0x5EF1F0` and `0x5EF090` have the same decompilation. Each calls
  `0x3370A0` twice with destinations at `this + 10` and `this + 11`
  (`+0x28` and `+0x2C` bytes), then reads the remaining input length from
  `a2[2]`. If nonzero, it calls a virtual method at `*(this + 12) + 16`
  with the current input pointer and all remaining bytes, advances the input
  pointer by that length, and subtracts it from the remaining count.
- `0x3370A0` ensures at least four bytes are available, copies one 32-bit word
  from the input cursor to its destination, advances the cursor by four bytes,
  and reduces the remaining-byte count by four.
- `0x5EEE60` has a related tail-read shape: when input bytes remain, it calls a
  virtual method at `*(a2 + 40) + 16` with the current input pointer and all
  remaining bytes, then consumes those bytes from the cursor.
- `0x12CB9D0` resizes an `slBlob` with preserve disabled and, when its storage
  pointer is non-null, copies the supplied byte count into the blob data area.
  The decompilation is consistent with a raw byte copy. The constructor-
  installed `slBlob` vtable VA `0x1C80CC4` maps to raw `.rdata` offset
  `0x187F8C4`; its `+0x10` entry is VA `0x16CC5D0`, which maps to raw `.text`
  offset `0x12CB9D0`. This confirms the slot target in the pinned file image.
  Whether an object's vtable remains unchanged before a reader call is not
  established.

These observations support the bounded layout claim that the first two reader
helpers consume two 32-bit words followed by a variable-length tail, while the
third consumes a variable-length tail. They do not identify the words' domain
meaning, prove the tail's encoding, or establish that a specific packet's
remaining bytes are exactly that tail.

## Handler bodies

- `0xACDD40` reads words at `a1 + 48` and `a1 + 52`, passes a pointer at
  `a1 + 40` to `0x90ABA0`, stores the two words in the selected record at
  offsets `+24` and `+28`, then calls `0x909B40` with the `a1 + 40` pointer.
- `0xACDDE0` passes pointers at `a1 + 40` and `a1 + 48` to `0x909C60`.
  The latter initializes/updates a container and iterates a list supplied
  through the second pointer. Its precise application-level record semantics
  are not established here.
- `0xACE210` computes a count from the range `[a1 + 40, a1 + 44)` in units of
  `0x40` bytes. For each record it conditionally selects pointers at offsets
  `+8` and `+12`, then calls `Chat_ProcessIdAuthorAndText` with the record
  address, those pointers, byte fields at `+16`, `+17`, and `+18`, and the
  address of the field at `+20`.

The handler decompilations show data movement and called routines, not the
semantic names of the fields. The three handler VAs do occur as adjacent
32-bit entries at raw `0x1870C14`, `0x1870C18`, and `0x1870C1C`:
`0xECE940`, `0xECE9E0`, and `0xECEE10`. Applying the `.text` raw-to-VA
offset documented in `BinaryLayout.md` maps them to raw handler offsets
`0xACDD40`, `0xACDDE0`, and `0xACE210`. Each byte pattern was unique in the
IDB search. The main protocol note independently maps selectors `0x74`–`0x76`
through dispatcher `0x81BB90` to receiver slots `+0x154`, `+0x158`, and
`+0x15C`; those slots match the three adjacent entries in this vtable. The
table alone does not establish that a parsed object reaches the receiver
unchanged or that the conditional callback route executes at runtime.

## Evidence boundary and next check

Evidence: IDA decompilations for `0x5EF1F0`, `0x5EF090`, `0x5EEE60`,
`0x3370A0`, `0x12CB9D0`, `0xACDD40`, `0xACDDE0`, `0xACE210`,
`0x909B40`, and `0x909C60`; plus byte-pattern searches for the three handler
VAs. A read-only raw `.text` scan for `E8 rel32` calls to constructors
`0x5263D0`, `0x5264C0`, and `0x5265B0` found one match apiece at
`0x81D66A`, `0x81D6BB`, and `0x81D70C`; direct instruction decoding confirms
the targets. Each is followed in its case path by the matching reader call at
`0x81D680`, `0x81D6D1`, or `0x81D722`. The handler xref query returned no
direct references, although the raw pointer table entries above were found
by byte search. These scans do not exclude indirect calls or computed aliases.

The main protocol note traces the conditional selector-to-handler path and
compares its receiver offsets with the parser's object layout. The remaining
gaps are runtime reachability and application-level field semantics; preserve
both as unresolved unless new evidence establishes them.
