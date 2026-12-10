# Matrix secondary selectors: character actions

**Route correction:** The Character factories in the selector sections below
are keyed factories; the `tfGameProtocolHandler` switch is the ordinary
zero-key callback route. The same selector can name different classes on
those routes. Historical parser/consumer comparisons here do **not** establish
reachable layout mismatches or post-parse delivery; see
`MatrixSecondaryCore.md` for the ordinary factories and receivers.

### Selector 0x65: `JumpActioned`

Entry18 maps selector `0x65` to VA `0xC1DDF3` / raw case `0x81D1F3`. It
allocates `0x30` bytes, stores local DWORD `0x6D` (role unknown), then calls
constructor `0x525AF0`. The constructor passes `0x65` to helper `0x5A0C20`
and installs vtable VA `0x1C67168` (RTTI
`firefall::Character::JumpActioned`).

On the successful allocation path, the case jumps to shared reader
continuation `0x81D21F`, which reads a WORD into object field `+0x28`
through helper `0x336AC0`; nominal body length is two bytes. The allocation
failure branch at `0x81D20B` instead enters `0x81D21D`, zeroes ESI, and
continues into the same field reader, which forms destination address
`0x28`. The runtime consequence of that abnormal path is unresolved.
Field meaning remains unknown; RTTI alone does not establish jump-action
semantics.

#### Selector 0x65 ordinary receiver

The distinct ordinary factory constructs `EncounterUIUpdate` with a
`0x50`-byte allocation. Reader `0x842940` consumes a QWORD at `+0x28`,
a WORD-length-prefixed blob at `+0x30`, then the remaining input slice into
the blob at `+0x40` (minimum body length 10 bytes). Constructor `0x819310`
initializes both blob objects. With the key's low byte zero and the other
callback gates satisfied, the handler switch maps selector `0x65` through VA
`0xC1D307` / raw `0x81C707`, then calls slot `+0x118` at raw `0x81C726`. The protocol-handler
vtable entry at raw `0x1870BD8` contains VA `0xECD970`, mapped to the receiver
at raw `0xACCD70`. It checks the handler context at `+0x10`; a null value logs
diagnostic `91`, then execution still calls `0x977750`. The call passes the
address of message `+0x28`, then addresses `+0x30` and `+0x40`.

The `0x977750` helper performs a keyed lookup using the DWORD pair at
message `+0x28/+0x2C`. It treats the addresses at message `+0x30` and `+0x40`
as polymorphic objects: it reads each address's first DWORD as a vtable and
calls virtual slot `+0x0C`. The `+0x40` object's returned range is iterated to
build event `360` records. When the keyed entry has a nonzero-length
associated field, a separate branch can dispatch event `359` using the key.
The `+0x30` object's returned byte sequence is also traversed, including
eight-byte reads and special `0xFF` handling; the exact record meaning remains
unresolved.

REA/Ghidra independently maps receiver VA `0xECD970` to file offset
`0xACCD70` and confirms the null-context diagnostic followed by a call with
addresses `+0x28`, `+0x30`, and `+0x40`. Its analysis of helper VA `0xD78350`
(file offset `0x977750`) reports five unresolved call targets, so it does not
independently establish every helper path.

The historical extent comparison against the keyed `JumpActioned` allocation
conflated distinct routes. With its key unchanged, that object does not take
this zero-key callback branch; runtime binding and delivery remain unproved.

### Selector 0x66: `JumpRolled`

Entry19 maps selector `0x66` to VA `0xC1DE47` / raw case `0x81D247`. It
allocates `0x30` bytes, stores local DWORD `0x6E` (role unknown), then calls
constructor `0x525B70`. The constructor passes `0x66` to helper `0x5A0C90`
and installs vtable VA `0x1C67148` (RTTI
`firefall::Character::JumpRolled`).

On the successful allocation path, the case jumps to the same reader
continuation `0x81D21F` used by selector `0x65`; it reads a WORD into object
field `+0x28` through helper `0x336AC0`, for a nominal two-byte body.
Selector `0x66` has its own RTTI and constructor, so the shared parser does
not establish semantic equivalence with `JumpActioned`. The allocation
failure branch at `0x81D25F` enters `0x81D21D`, zeroes ESI, and continues
into the same reader, which forms destination address `0x28`; the runtime
consequence remains unresolved. Field meaning is unknown.

#### Selector 0x66 ordinary receiver

The distinct ordinary factory constructs `EncounterUIScopeOut`; reader
`0x356F80` consumes a QWORD at `+0x28` (eight body bytes). With the key's
low byte zero and the other callback gates satisfied, the handler switch maps
selector `0x66` through VA `0xC1D332` / raw
`0x81C732`, then calls slot `+0x11C` at raw `0x81C751`. The protocol-handler
vtable entry at raw `0x1870BDC` contains VA `0xECD9B0`, mapped to the receiver
at raw `0xACCDB0`. It checks handler context `+0x10`; a null value logs
diagnostic `91`, but execution continues and calls `0x977F20` with the address
of message `+0x28`.

The helper looks up the eight-byte key at message `+0x28/+0x2C`. On a hit,
`0x977E20` conditionally emits event 361 if associated text is nonempty;
the helper then removes the entry and drains its `+4` count by calling
`0x977630` for each linked item before finalizing with `0x975020` and
releasing through `0x12C8D60`. Entry type and indirect per-item effects
remain unknown. The keyed `JumpRolled` WORD reader above is not evidence
about the ordinary receiver's QWORD input.

REA/Ghidra independently confirms the receiver's null-context check,
diagnostic `0x5B`, and continued call to its helper with the address of message
`+0x28`.

### Selector 0x67: `Respawned`

Entry20 maps selector `0x67` to VA `0xC1DE71` / raw case `0x81D271`. It
allocates `0x30` bytes, stores local DWORD `0x6F` (role unknown), then calls
constructor `0x525BF0`. The constructor passes `0x67` to helper `0x5A0D00`
and installs vtable VA `0x1C67138` (RTTI
`firefall::Character::Respawned`).

On the successful allocation path, the case calls body reader `0x5F1550`.
That reader reads a WORD into object `+0x28` through `0x336AC0`, then bytes
at `+0x2A` and `+0x2B` through `0x356CF0` and `0x337180`; the nominal body
length is four bytes. Allocation failure branches at `0x81D289` to
`0x81D29B`, zeroes ESI, then joins the body-reader setup at `0x81D29D`;
the consequence of that abnormal path remains unresolved. The field meanings
are unknown, and the RTTI name does not establish respawn semantics.

#### Selector 0x67 ordinary receiver

The distinct ordinary factory constructs `DisplayUiNotification`, with a
`0x90`-byte allocation. Reader `0x8428B0` consumes two LE DWORDs, a chunked
collection, and a byte; each collection entry is a tag byte, NUL-terminated
text, LE DWORD and four raw bytes interpreted as a float by the receiver
(`0x842400`). A count of `0xFF` continues; a smaller count ends the
collection. The minimum body is 10 bytes.

With the key's low byte zero and the other callback gates satisfied, the
handler switch maps selector `0x67` through VA `0xC1D35D` / raw
`0x81C75D`, then calls slot `+0x120` at raw `0x81C77C`. The protocol-handler
vtable entry at raw `0x1870BE0` contains VA `0xECD9F0`, mapped to receiver raw
`0xACCDF0`.

The receiver compares message `+0x30` and `+0x34` as begin/end pointers and,
when nonempty, computes a count using a `0x10`-byte stride. It processes each
record by the byte at entry `+0`: kind `0` uses the pointer at `+4` as shared
text, kind `1` formats the DWORD at `+8` with `%u`, and kind `2` formats the
float at `+0xC` with `%.2f`; other kinds are skipped. For an empty range it
instead resolves text from message `+0x28`. The event has a `text` property;
nonzero DWORD `+0x2C` and byte `+0x8C` add numeric `dur` and `banner_type`
properties. It dispatches event `167`; resolver behavior and delivery remain
unresolved.

REA/Ghidra independently maps receiver VA `0xECD9F0` to file offset
`0xACCDF0` and corroborates the `0x10`-byte stride, three handled kinds,
empty-range path, and dispatch value `0xA7` (167). It also observes the literal
field label `"banner_type"` for the nonzero byte at `+0x8C`; this label alone
does not establish the field's semantics. Ghidra reports two unresolved call
targets in this receiver; their effects remain unknown.

The historical extent comparison against keyed `Respawned` conflated distinct
routes; its unchanged key does not take this zero-key callback branch.

### Selector 0x68: `CalledForHelp`

Entry21 maps selector `0x68` to VA `0xC1DEC2` / raw case `0x81D2C2`. It
allocates `0x30` bytes, stores local DWORD `0x70` (role unknown), then calls
constructor `0x525C70`. The constructor passes `0x68` to helper `0x5A0D70`
and installs vtable VA `0x1C67118` (RTTI
`firefall::Character::CalledForHelp`).

On the successful allocation path, the case jumps to reader continuation
`0x81D21F`, shared by selectors `0x65` and `0x66`; it reads a WORD into
object field `+0x28` through helper `0x336AC0`, for a nominal two-byte body.
The allocation-failure branch at `0x81D2DA` enters `0x81D21D`, zeroes ESI,
and continues into the same reader, which forms destination address `0x28`.
The runtime consequence of that abnormal path is unresolved. Field meaning
remains unknown; shared parsing does not establish semantic equivalence with
the other selectors.

#### Selector 0x68 ordinary receiver

The distinct ordinary factory constructs `DisplayMoneyBombBanner`, with a
`0x38`-byte allocation. Reader `0x8420B0` consumes an LE DWORD at `+0x28`,
NUL-terminated text at `+0x2C`, and an LE DWORD at `+0x30`; the minimum
body is nine bytes. With the key's low byte zero and the other callback
gates satisfied, the handler switch maps selector `0x68` through VA
`0xC1D388` / raw
`0x81C788`, then calls slot `+0x124` at raw `0x81C7A7`. The protocol-handler
vtable entry at raw `0x1870BE4` contains VA `0xECE040`, mapped to receiver raw
`0xACD440`. It reads the DWORD at message `+0x28` and looks it up in registry
`0x1E5A830` through `0x327890`. If the lookup has no usable entry, it logs the
key through `0x2FC4F0` with format `"Requested MoneyBombBanner %u is invalid"`.
On a hit, it emits event `176` with converted registry DWORDs at indices `0`,
`4`, and `2` under literal labels `title_label`,
`sponsor_label`, and `brand_label`; registry DWORD index `1` is labeled
`icon_id`. Message `+0x30` is labeled `duration`, and message `+0x2C` is
passed as `sponsored_by_name`. These are observed output labels and sources;
the underlying field semantics remain unresolved.

REA/Ghidra maps receiver VA `0xECE040` to file offset `0xACD440`. Its
pseudocode corroborates the lookup/miss flow and exposes the literal output
labels and registry/message field sources above. The field names alone do not
establish runtime meaning.

The historical extent comparison against keyed `CalledForHelp` conflated
distinct routes; its unchanged key does not take this zero-key callback branch.
That keyed reader writes only the WORD at `+0x28`, not the previously claimed
additional bytes at `+0x2A/+0x2B`.

### Selector 0x69: `TookHit`

Entry22 maps selector `0x69` to VA `0xC1DEF3` / raw case `0x81D2F3`. It
allocates `0x60` bytes, stores local DWORD `0x71` (role unknown), then calls
constructor `0x525CF0`. The constructor passes `0x69` to helper `0x5A0DE0`,
installs vtable VA `0x1C67128` (RTTI
`firefall::Character::TookHit`), clears byte `+0x28`, and clears WORD
`+0x50`.

The case calls body reader `0x5F0FC0`. Its first sub-reader `0x5F0CF0`
consumes a gate byte for the record at `+0x28`; when set, it reads a QWORD,
then `0x5FDA00` consumes another gate byte and an optional QWORD, followed by
a DWORD and byte. The temporary values are routed through `0x5F0B20` or
`0x5F0C30`, which copy QWORDs at `+0x30` and optionally `+0x40`, a DWORD at
`+0x48`, and a byte at `+0x4C`; the higher-level meaning of these state
helpers remains unresolved. The body reader then reads bytes at `+0x50` and
`+0x51`, a WORD at `+0x58` via `0x336AC0`, and a byte at `+0x5A`.
With the outer gate clear the body consumes six bytes; when set, its length
depends on the nested gate. Field meanings remain unknown.

#### Selector 0x69 ordinary receiver

The distinct ordinary factory constructs `SetPreloadPosition`, requesting
`0x68` bytes. Reader `0x6087E0` consumes 16 LE DWORDs into `+0x28..+0x67`
(64 body bytes). With the key's low byte zero and the other callback gates
satisfied, the handler switch maps selector `0x69` through VA `0xC1D3B3` / raw
`0x81C7B3`, then calls slot `+0x128` at raw `0x81C7D2`. The protocol-handler
vtable entry at raw `0x1870BE8` contains VA `0xECE210`, mapped to receiver raw
`0xACD610`. The receiver copies `0x40` bytes from message `+0x28` using
`0x37F810`; that helper performs four 16-byte reads and writes, including the
block at source `+0x30`.

The receiver then adds the global float at VA `0x1C81CA8` to the copied float
whose message source is `+0x60`. It calls `0x49DDD0`; if the result is
nonzero, it reads a pointer at result `+0x4D20`, otherwise it uses zero. It
then tests byte `+0x18C` and pointer `+0x14C8` on that selected base. If both
tests pass, it sets byte `+0x108` on the pointed-to object and copies the
modified `0x40`-byte block to its `+0xC8` field. A null result from `0x49DDD0`
therefore reaches a static read at address `0x18C`; whether that path occurs
at runtime is unknown. The meanings of this copied record, the global
adjustment, and the state fields are unresolved.

REA/Ghidra maps receiver VA `0xECE210` to file offset `0xACD610` and helper
VA `0x780410` to file offset `0x37F810`. Its assembly shows the copy helper
called with the message `+0x28` source and stack-buffer destination; the helper
pseudocode confirms 16 DWORDs are copied. The receiver assembly also confirms
the float load from global VA `0x1C81CA8`, the checks, flag write, and copy to
`+0xC8`. Ghidra's pseudocode renders the adjustment as `+1.5`, but the
instruction stream identifies a global-memory operand; its value was not read
in this pass.

The historical extent comparison against keyed `TookHit` conflated distinct
routes; its unchanged key does not take this zero-key callback branch. The
ordinary reader supplies the entire copied block.

### Selector 0x6A: `AlmostHit`

Entry23 maps selector `0x6A` to VA `0xC1DF44` / raw case `0x81D344`. It
allocates `0x30` bytes, stores local DWORD `0x72` (role unknown), then calls
constructor `0x525DD0`. The constructor passes `0x6A` to helper `0x5A0E50`,
installs vtable VA `0x1C67108` (RTTI
`firefall::Character::AlmostHit`), and clears the QWORD at `+0x28`.

The successful path joins the shared continuation at `0x81F72E`, which forms
the destination `object+0x28` and calls `0x356F80` to read one QWORD (nominal
body length eight bytes). Allocation failure branches at `0x81D35C` to
`0x81F72C`, zeroes ESI, then joins the same reader setup, which forms address
`0x28`; the consequence of that abnormal path is unresolved. The field
meaning remains unknown; the RTTI name does not prove message semantics.

This is a different parser case from `PlaySoundId` in
`MatrixSecondaryCore.md`: that separate selector table also has an entry
numbered `0x6A`, but targets raw `0x8210DE`, requests `0x38` bytes, and
constructs a different message with two QWORD fields. Equal selector numbers
do not establish that the two objects or their routes are identical.

#### Selector 0x6A ordinary receiver

The ordinary `PlaySoundId` reader `0x841F80` consumes two QWORDs at `+0x28`
and `+0x30` (16 body bytes). With the key's low byte zero and the other
callback gates satisfied, the handler switch maps selector `0x6A` through VA
`0xC1D3DE` / raw `0x81C7DE`, then calls slot `+0x12C` at raw `0x81C7FD`. The protocol-handler
vtable entry at raw `0x1870BEC` contains VA `0xECEAD0`, mapped to receiver raw
`0xACDED0`. Binding to this file-image receiver and runtime delivery remain
unproved.

The receiver first requires the global object at VA `0x1DFFFE8` to have a
nonzero pointer at `+0x28`. It treats the QWORD at message `+0x30` as a lookup
key, rejecting zero and values from `0xFFFFFFFFFFFFFF00` through
`0xFFFFFFFFFFFFFFFF`. For other values, it clears the low byte of the key's
low DWORD and searches the table obtained through `0x35E700` using `0x4093E0`.
If the found entry has a nonzero pointer at `+0x10`, it calls that object's
virtual slot `+0x70`; the return value is then passed to `0x369080` along with
the QWORD at message `+0x28` and constant `12`. That helper branches on the
signed QWORD and routes through distinct manager-side helpers; their meanings
remain unknown.

REA/Ghidra maps receiver VA `0xECEAD0` to file offset `0xACDED0`. Its
pseudocode corroborates the global-pointer guard, QWORD key rejection tests,
low-byte clearing, lookup, conditional virtual call, and final helper
arguments from message `+0x28/+0x2C` with constant `12`. This is static
cross-checking; the helper and record semantics remain unresolved.

The historical extent comparison against keyed `AlmostHit` conflated distinct
routes; its unchanged key does not take this zero-key callback branch. The
ordinary reader supplies both QWORDs used by the receiver.

### Selector 0x6B: `DealtHit`

Entry24 maps selector `0x6B` to VA `0xC1DF75` / raw case `0x81D375`. It
allocates `0x58` bytes, stores local DWORD `0x73` (role unknown), then calls
constructor `0x525E60`. The constructor passes `0x6B` to helper `0x5A0EC0`,
installs vtable VA `0x1C670F8` (RTTI
`firefall::Character::DealtHit`), clears byte `+0x28`, and clears WORD
`+0x50`.

The successful path joins the reader setup at `0x81D3A1` and calls
`0x5F0800`. Its first sub-reader `0x5F0CF0` consumes a gate byte for the
record at `+0x28`; when set it reads a QWORD, a nested gate byte and optional
QWORD, then a DWORD and byte. The temporary values are routed through
`0x5F0B20` or `0x5F0C30` into offsets `+0x30`, `+0x38`, `+0x40`, `+0x48`,
and `+0x4C`. The reader then consumes bytes at `+0x50` and `+0x51`. With the
outer gate clear, the nominal minimum body length is three bytes; a set gate
adds the record fields. Allocation failure branches at `0x81D38D` to
`0x81D39F`, zeroes ESI, and continues into the same reader; its abnormal
runtime consequence is unresolved. Field meanings and message semantics
remain unknown.

#### Selector 0x6B post-parse receiver

This is the ordinary zero-key route, not the keyed `Character::DealtHit`
route described above. Ordinary selector `0x6B` constructs
`PlaySoundIdAtLocation`, whose reader `0x841ED0` consumes a QWORD at `+0x28`
and three DWORDs at `+0x30`, `+0x34`, and `+0x38` (20 body bytes). A
nonzero key selects keyed dispatch at `0x7FDC60`; an unchanged Character key
does not take the zero-key callback branch. Ordinary factory prefixes
`0xF0–0xFF` are also nonzero at that branch.

The outer handler switch maps selector `0x6B` through VA `0xC1D409` / raw
`0x81C809`, then calls slot `+0x130` at raw `0x81C828`. The protocol-handler
vtable entry at raw `0x1870BF0` contains VA `0xECEB70`, mapped to receiver raw
`0xACDF70`. That wrapper calls `0x368EA0` with the address of message `+0x30`,
the QWORD at `+0x28`, constant `12`, and duration value `0x3C`.

REA/Ghidra maps receiver VA `0xECEB70` to file offset `0xACDF70` and helper
VA `0x769AA0` to file offset `0x368EA0`. Its pseudocode corroborates the
wrapper arguments: message `+0x30`, DWORDs at `+0x28/+0x2C`, `0xC`, and
`0x3C`. It does not independently verify the shared helper's deeper branches
or callback semantics.

The shared helper treats the bytes at `+0x30/+0x34/+0x38` as three floats,
updates position-related state when manager byte `+0xE1` is set, and can
compute their Euclidean distance from the global vector at VAs
`0x1E62C44/0x1E62C48/0x1E62C4C` before a conditional callback through
`0x100AE90`. It also sends the QWORD at `+0x28` through `0x369080` and
registers a follow-up timer for `0x3C * 1000` milliseconds. The meanings of
the QWORD, callback, and timer action remain unresolved.

The historical comparison of the Character parser's `+0x38` gate to the
receiver's third float conflated two routes and does not establish a reachable
overlay. The ordinary reader's three DWORDs occupy the same offsets that the
conditional receiver passes as floats; runtime binding and delivery remain
unproved.

### Selector 0x6C: `Killed`

Entry25 maps selector `0x6C` to VA `0xC1DFC6` / raw case `0x81D3C6`. It
allocates `0x40` bytes, stores local DWORD `0x74` (role unknown), then calls
constructor `0x525F20`. The constructor passes `0x6C` to helper `0x5A0F30`,
installs vtable VA `0x1C670E8` (RTTI
`firefall::Character::Killed`), and clears the QWORD at `+0x30`.

The success path joins reader setup at `0x81D3F2` and calls `0x5F0560`. In
reader order it reads a WORD into `+0x28`, a QWORD into `+0x30`, then bytes
into `+0x38`, `+0x39`, and `+0x3A` (13 nominal input bytes). Allocation
failure branches to `0x81D3F0`, zeroes ESI, and reaches the same reader setup;
the abnormal-path consequence is unresolved. The RTTI label does not prove
message semantics, and all field meanings remain unknown.

#### Selector 0x6C ordinary receiver

The distinct ordinary factory constructs `PlayDialogScriptMessage`, requesting
`0x38` bytes. Reader `0x841DE0` consumes a DWORD at `+0x28` and a chunked
vector at `+0x2C` of eight-byte records; `0xFF` continues, while a smaller
count terminates. The minimum body is five bytes. With the key's low byte
zero and the other callback gates satisfied, the handler switch maps selector
`0x6C` through VA `0xC1D434` / raw
`0x81C834`, then calls slot `+0x134` at raw `0x81C853`. The protocol-handler
vtable entry at raw `0x1870BF4` contains VA `0xECEBA0`, mapped to receiver raw
`0xACDFA0`. This wrapper passes global `0x1DFFFFC`, the DWORD at message
`+0x28`, constant `12`, zero, and the address of message `+0x2C` to helper
`0x466790`.

The helper looks up an object using the DWORD through `0x421640`; depending on
the returned object's fields and the vector at message `+0x2C`, it either
updates or searches manager-owned contexts. Several paths
allocate a `0xB0`-byte context and call update routine `0x465A10`; other paths
log or return without that update. The object's role, message fields, and
context semantics are unresolved.

The historical comparison with the keyed `Killed` reader conflated distinct
routes; its unchanged key does not take this zero-key callback branch. The
ordinary reader supplies the DWORD and vector used here.

REA/Ghidra maps receiver VA `0xECEBA0` to file offset `0xACDFA0`. Its
pseudocode corroborates the wrapper call to VA `0x867390` (file offset
`0x466790`) with the DWORD at message `+0x28`, constant `0xC`, zero, and the
address of `+0x2C`. This does not independently verify the helper's manager
context branches or semantics.

### Selector 0x6D: `WarnLockTargeted`

Entry26 maps selector `0x6D` to VA `0xC1E017` / raw case `0x81D417`. It
allocates `0x28` bytes, stores local DWORD `0x75` (role unknown), then calls
constructor `0x525FB0`. The constructor passes `0x6D` to helper `0x5A0FA0`
and installs vtable VA `0x1C670C8` (RTTI
`firefall::Character::WarnLockTargeted`). This case path has no explicit
body-reader call. At raw `0x81D435` it loads the two DWORDs at `[esi+4]` and
`[esi]`, passes them to constructor `0x525FB0` at `0x81D43C`, then reaches the
common return epilogue at `0x81D441` without another parser/read call.
Allocation failure branches to `0x8217D9`, the switch's zero-return epilogue.
The common decoder `0x821BA0` has already read a raw QWORD and compact
positive-UInt16 selector before calling `0x81CC50`. When the QWORD's first byte
selects the secondary table, the compact selector is passed as the parser's
selector argument; the `0x6D` case uses the two DWORDs at the QWORD address as
constructor arguments. The base initializer stores those words at object
`+0x18/+0x1C`, zeros `+0x20/+0x24`, and finishes at the requested allocation
end `+0x28`. It invokes no additional selector-specific body reader. This
narrows the no-reader observation to bytes beyond the shared QWORD/selector
preamble; whether such trailing bytes are valid or accounted for elsewhere
remains unresolved, as do all field meanings.

#### Selector 0x6D ordinary receiver

The distinct ordinary factory constructs `StopDialogScriptMessage`, requesting
`0x40` bytes. Reader `0x841D40` consumes an LE DWORD at `+0x28`, a chunked
vector at `+0x2C` whose entries are eight raw bytes, then a byte at `+0x38`.
Count `0xFF` continues; a smaller count ends the vector. The minimum body is
six bytes. With the key's low byte zero and the other callback gates satisfied,
the handler switch maps selector `0x6D` through VA `0xC1D45F` / raw
`0x81C85F`, then calls slot `+0x138` at raw `0x81C87E`. The protocol-handler
vtable entry at raw `0x1870BF8` contains VA `0xECEBC0`, mapped to receiver raw
`0xACDFC0`.

The receiver calls `0x465D40` only if the global object at VA `0x1DFFFFC`
contains a nonzero manager pointer. It forwards the DWORD at message `+0x28`,
constant `12`, the manager pointer, and a normalized Boolean from byte
`+0x38`. The helper maintains manager-owned entries keyed by the DWORD,
removes matching entries, and can update manager state; when its Boolean and
stored-key conditions hold it may also query a selected object and dispatch
additional state. The behavior of that state and the message's semantics
remain unknown.

The historical extent comparison against keyed `WarnLockTargeted` conflated
distinct routes; its unchanged key does not take this zero-key callback branch.
The ordinary object supplies the fields used by the receiver; its vector is not
passed to the helper.

REA/Ghidra maps receiver VA `0xECEBC0` to file offset `0xACDFC0` and helper
VA `0x866940` to file offset `0x465D40`. Its pseudocode corroborates the
global manager-pointer guard and helper arguments: key DWORD at `+0x28`,
constant `0xC`, manager pointer, and Boolean normalization of byte `+0x38`.
It does not independently establish the helper's manager-entry semantics.

### Selector 0x6E: `CurrentPoseUpdate`

Entry27 maps selector `0x6E` to VA `0xC1E054` / raw case `0x81D454`. It
allocates `0x58` bytes, stores local DWORD `0x76` (role unknown), and calls
constructor `0x526030`. The constructor passes `0x6E` to helper `0x5A1010`
and installs vtable VA `0x1C670D8` (RTTI
`firefall::Character::CurrentPoseUpdate`).

Reader setup at `0x81D480` calls `0x5EFE30`. The reader uses the raw control
byte at `+0x28`: bit `0x01` selects a byte at `+0x29` instead of a WORD at
`+0x2A`; it always reads a byte at `+0x2C`; when bit `0x02` is clear it reads
a WORD at `+0x2E`. If `(control & 0x0C) == 0`, it reads DWORDs at
`+0x34/+0x38/+0x3C`; otherwise it copies three bytes into the field starting
at `+0x30`. The `control & 0x30` cases select four WORDs at `+0x44..+0x4A`,
one byte at `+0x40`, three bytes at `+0x41..+0x43`, or no mid-group read
when the mask is `0x30`. Finally, `control & 0xC0` selects three WORDs at
`+0x50/+0x52/+0x54` when clear, a three-byte copy at `+0x4C` for `0x40` or
`0x80`, or no tail-group read for `0xC0`. Allocation failure zeroes ESI and
uses the same reader setup. These are observed branch masks and field widths;
their meanings and message semantics remain unknown.

#### Selector 0x6E ordinary receiver

The distinct ordinary factory constructs `PingMap`, requesting `0x38` bytes.
Reader `0x841C60` consumes four DWORDs at `+0x28/+0x2C/+0x30/+0x34`
(16 body bytes). With the key's low byte zero and the other callback gates
satisfied, the handler switch maps selector `0x6E` through VA `0xC1D48A` / raw
`0x81C88A`, then calls slot `+0x13C` at raw `0x81C8A9`. The protocol-handler
vtable entry at raw `0x1870BFC` contains VA `0xECE2A0`, mapped to receiver raw
`0xACD6A0`.

The receiver creates an event payload, formats message fields `+0x28/+0x2C/
+0x30` as three floats using distinct label strings, and optionally looks up
the DWORD at `+0x34` in registry `0x1E5A4F0`. A usable entry is converted to
text through `0x13122D0` and appended. It dispatches event `239` through the
object at global `0x1E002B8`, vtable slot `+0xAC`, then cleans up the payload.
The historical comparison with the keyed `CurrentPoseUpdate` reader conflated
distinct routes; its unchanged key does not take this zero-key callback branch.

REA/Ghidra maps receiver VA `0xECE2A0` to file offset `0xACD6A0`. Its
assembly confirms float loads from message `+0x28/+0x2C/+0x30` before
distinct label-helper calls, then reads the optional registry key at `+0x34`
and dispatches event `0xEF` (239). The pseudocode view omits those float
arguments, so this cross-check relies on instruction-level evidence.

The ordinary object supplies all fields read by this receiver. The event's
downstream effects and the fields' semantic roles remain unknown.

### Selector 0x6F: `ConfirmedPoseUpdate`

Entry28 maps selector `0x6F` to VA `0xC1E0A6` / raw case `0x81D4A6`. It
allocates `0xC0` bytes, stores local DWORD `0x77` (role unknown), and calls
constructor `0x5260B0`. The constructor passes `0x6F` to helper `0x5A1090`,
installs vtable VA `0x1C670B8` (RTTI
`firefall::Character::ConfirmedPoseUpdate`), initializes WORD `+0x88` to
`0x0101`, and clears DWORD `+0xB0`.

Reader setup at `0x81D4D5` calls `0x5EFAB0`, which reads a record through
`0x5EF8D0` at `object+0x28` and then a WORD at `+0xB8`. The record reader
first reads a WORD at `+0xB4` and gate bytes at `+0xA6/+0xA7`. If bit `0x01`
of `+0xA6` is set, it reads DWORDs at `+0x2C/+0x30/+0x34`, a four-DWORD
block copied to `+0x78..+0x87`, and a WORD at `+0xA4`. It always reads
DWORDs at `+0x98/+0x9C/+0xA0`; bit `0x02` of `+0xA6` adds DWORDs at
`+0x8C/+0x90/+0x94`. It then reads WORDs at `+0xA8/+0xAA/+0xAC` and
processes the field at `+0xB0` through byte-gated nested reader `0x5FFB00`.
Allocation failure zeroes ESI before the same reader setup. Nested contents, field
meanings, and message semantics remain unresolved.

#### Selector 0x6F ordinary receiver

The distinct ordinary factory constructs `PingMapMarker`. Reader `0x841B70`
consumes a QWORD at `+0x28` and a DWORD at `+0x30` (12 body bytes). With the
key's low byte zero and the other callback gates satisfied, the handler switch
maps selector `0x6F` through VA `0xC1D4B5` / raw
`0x81C8B5`, then calls slot `+0x140` at raw `0x81C8D4`. The protocol-handler
vtable entry at raw `0x1870C00` contains VA `0xECE400`, mapped to receiver raw
`0xACD800`.

The receiver creates an event payload and appends a typed value of kind `5`
using message DWORDs at `+0x28/+0x2C`. If the DWORD at `+0x30` is nonzero, it
looks it up in registry `0x1E5A4F0`; a usable entry is converted to text by
`0x13122D0` and appended. It dispatches event `239` through the object at
global `0x1E002B8`, vtable slot `+0xAC`, then releases the payload.

REA/Ghidra maps receiver VA `0xECE400` to file offset `0xACD800`. Its
pseudocode corroborates the `+0x28/+0x2C` typed value, exposes the literal
label `"encounterMarkerId"`, reads the optional key at `+0x30`, and dispatches
event `0xEF` (239). The observed label does not establish the field's full
semantic meaning.

The historical comparison with the keyed `ConfirmedPoseUpdate` reader conflated
distinct routes; its unchanged key does not take this zero-key callback branch.
The ordinary reader supplies the fields used by the receiver. Downstream event
delivery remains unproved.

### Selector 0x70: `PublicDebugMovementUpdate`

Entry29 maps selector `0x70` to VA `0xC1E0FA` / raw case `0x81D4FA`. The case
allocates `0x5A0` bytes, stores local DWORD `0x78` (role unknown), and calls
constructor `0x526180`. The constructor passes `0x70` to helper `0x5A1100`,
installs vtable VA `0x1C670A8` (RTTI
`firefall::Character::PublicDebugMovementUpdate`), then runs initializer
`0x60E6A0`.

The allocation is exactly a `0x28`-byte object prefix followed by seven
`0xC8`-byte records. In each record, the reader consumes a WORD at `+0x00`;
uses the record at `+0x04` for three DWORDs at record `+0x04/+0x08/+0x0C`,
a 16-byte block at `+0x50`, a WORD set to 1 at `+0x60`, and three DWORDs at
`+0x64/+0x68/+0x6C`; consumes another WORD at `+0x70`; and reads a gate byte
at `+0x74` before a conditional helper-managed nested value. The constructor
initializes each record's WORD `+0x60` to `0x0101` and gate byte `+0x74` to 0;
the reader overwrites the WORD with 1. Record starts are object offsets
`+0x28 + i*0xC8`, for `i=0..6`. The gate's variable payload and field meanings
remain unresolved. Allocation failure zeroes ESI before entering the shared
reader setup; the consequences of that path are not inferred.

The distinct ordinary factory constructs `EncounterPublicInfo`, requesting
`0x40` bytes. Reader `0x841AA0` consumes a QWORD at `+0x28` and copies the
remaining input into the initialized blob at `+0x30`; the minimum body is
eight bytes. With the key's low byte zero and the other callback gates
satisfied, the ordinary receiver dispatches through slot `+0x144` (table VA
`0xC1D6DC`, raw table `0x81CADC`) to VA `0xECEBF0` / raw function
`0xACDFF0`. Its switch case is VA `0xC1D4E0` / raw `0x81C8E0`, with the
indirect call through slot `+0x144` at raw `0x81C8FF`. The receiver adds a
kind-5 `encounter` value from message DWORDs `+0x28/+0x2C` through helper
`0xC245A0`. For a nonempty blob at `+0x30`, it appends a NUL
(`0x12CBA10`, byte VA `0x1B53F77`, raw `0x1752B77`) and passes the blob
to `0xC24780` as a type-7 `data` property. It dispatches event 363 through
`uiManager` global VA `0x1E002B8`, slot `+0xAC`, regardless of blob presence.
The label literals are file-backed at raw `0x17AD9A8` and `0x17AD9E4`.
Blob schema and actual event delivery remain unknown. The historical
comparison with the keyed Character record
conflated distinct routes; its unchanged key does not take this zero-key
callback branch.

REA/Ghidra maps receiver VA `0xECEBF0` to file offset `0xACDFF0`. Its
pseudocode corroborates the typed `encounter` value from `+0x28/+0x2C`, the
conditional nested-object calls at virtual slots `+0x0C/+0x18`, helper use
with the message `+0x30` object, and event `0x16B` (363). The helper call
passes a pointer to `DAT_01BAEDE4`, the object pointer, and value 1; Ghidra
maps helper VA `0x1025380` to file offset `0xC24780`. The static match does
not establish the field or event semantics.

### Selector 0x71: `ForcedMovement`

Entry30 maps selector `0x71` to VA `0xC1E14F` / raw case `0x81D54F`. It
allocates `0x1E8` bytes and writes stack local `[esp+0x20]=0x79` at raw
`0x81D560` (role unknown; not the message discriminator), then calls
constructor `0x526230`. The constructor passes `0x71` to helper `0x5A1170`,
installs vtable VA `0x1C67098` (RTTI
`firefall::Character::ForcedMovement`), and initializes the nested state at
object `+0x28` through `0x92B8A0`.

The initialized nested state spans `+0x28..+0x1DF`. Constructor writes are:
zero DWORDs at `+0x28/+0x2C/+0x30`, `+0x114/+0x118`, `+0x138/+0x13C`,
and `+0x1B8/+0x1BC/+0x1C0/+0x1C4`; WORDs `+0x34=0`, `+0x94=0x0101`,
`+0x100=0x0101`, `+0x110=0`, `+0x19C=0x0101`, and `+0x1CC=0`.
Reader `0x5EF690` invokes `0x92F800` on the nested state, then reads a
separate WORD at object `+0x1E0`. The nested reader reads a DWORD at `+0x2C`,
a discriminator byte at `+0x30`, a conditional pair at `+0x138/+0x13C`,
and dispatches 14 discriminator cases. The case-specific tail layouts and
field meanings remain unresolved. Allocation failure zeroes ESI before the
reader setup.

The distinct ordinary factory constructs `RequestActiveEncounters_Response`,
whose reader `0x841950` copies the remaining input into an initialized blob
at `+0x28`; the minimum body is zero bytes. With the key's low byte zero and
the other callback gates satisfied, the receiver dispatches through slot
`+0x148` (table VA `0xC1D6DC`,
raw table `0x81CADC`) to VA `0xECED30` / raw function `0xACE130`. Its switch
case is VA `0xC1D50B` / raw `0x81C90B`, with the indirect call through slot
`+0x148` at raw `0x81C92A`. The receiver passes the ordinary blob at message
`+0x28` to helper `0xC24780` with label `data` (VA `0x1BAEDDC`, raw
`0x17AD9DC`) and flag 1. For a nonempty blob, the helper inserts a type-7
value retaining its backing reference; for an empty blob it inserts nothing.
The receiver then dispatches event 365 through `uiManager` global VA
`0x1E002B8`, slot `+0xAC`, even if the property container is empty. The
receiver does not parse the blob; its schema and actual event delivery remain
unresolved.

On the traced deferred VM-conversion path, `0xC25E30` passes the type-7 value
to `0xC25880`. Its file-backed jump-table entry 7 (raw `0xC25AD4`) selects
raw `0xC259EB`, which calls `0xC25790` with the stored flag; a nonpositive
return causes a VM nil push (`0xC25A14–0xC25A4B`). `0xC25790` appends a NUL
if needed and calls the text-value parser `0xC25190` with extensions enabled
by that flag. This conversion is conditional on the callback path, not
network framing or proof of a server payload schema. Malformed-input effects
and actual listener binding remain unknown.

REA/Ghidra maps receiver VA `0xECED30` to file offset `0xACE130` and
corroborates the helper call with the blob address, symbol
`DAT_01BAEDDC`, and literal 1, followed by numeric dispatch `0x16D` (365).
The historical comparison to the keyed `ForcedMovement` inline state
conflated distinct routes.

### Selector 0x72: `ForcedMovementCancelled`

Entry31 maps selector `0x72` to VA `0xC1E1A3` / raw case `0x81D5A3`. It
allocates `0x30` bytes, stores local DWORD `0x7A` (role unknown), and calls
constructor `0x5262C0`. The constructor passes `0x72` to helper `0x5A11E0`
and installs vtable VA `0x1C67078` (RTTI
`firefall::Character::ForcedMovementCancelled`). Reader `0x5EF490` reads a
DWORD at object `+0x28` with `0x3370A0`, then a WORD at `+0x2C` with
`0x336AC0`. The derived constructor does not initialize those two fields.
Allocation failure zeroes ESI before the reader setup. Field meanings remain
unknown.

### Selector 0x73: `GrappleClimbPermission`

Entry32 maps selector `0x73` to VA `0xC1E1F4` / raw case `0x81D5F4`. It
allocates `0x1E0` bytes, stores local DWORD `0x7B` (role unknown), and calls
constructor `0x526340`. The constructor passes `0x73` to helper `0x5A1250`,
installs vtable VA `0x1C67088` (RTTI
`firefall::Character::GrappleClimbPermission`), and initializes a `0x1B8`-byte
nested state at object `+0x28` through `0x92B8A0`. Its explicit initialized
DWORD and WORD offsets/values match selector `0x71`; the state reaches the end
of this allocation, with no trailing WORD.

The body reader is `0x92F800`, shared with selector `0x71`: it reads the
DWORD at nested `+0x04`, discriminator byte at `+0x08`, and conditional pair
at `+0x110/+0x114`, then dispatches 14 discriminator cases. Those nested
offsets correspond to object `+0x2C`, `+0x30`, and `+0x138/+0x13C`.
Case-specific tail layouts and field meanings remain unresolved. Allocation
failure zeroes ESI before the reader setup.

### Conditional ordinary receivers for selectors 0x70–0x73

The inspected route-0 factory selects prefix low bytes `0x01–0x0E`.
Without a subsequent key change, these objects take keyed dispatch rather
than the zero-key callback below; no such rewrite is established.

When callback routing selects the protocol handler, dispatcher raw `0x81BB90`
subtracts `0x20` from the message discriminator and indexes its selector table
at VA `0xC1D6DC` / raw
`0x81CADC`. For selectors `0x70`–`0x73`, the table targets dispatcher cases
at VA/raw pairs `0xC1D4E0/0x81C8E0`, `0xC1D50B/0x81C90B`,
`0xC1D536/0x81C936`, and `0xC1D561/0x81C961`. Each case calls
`tfGameProtocolHandler` at `4 + 4*(selector - 0x20)`, respectively slots
`+0x144`, `+0x148`, `+0x14C`, and `+0x150`. The vtable is VA `0x1C71EC0`,
mapped through the PE `.rdata` section to file offset `0x1870AC0`; the slot
entries resolve to handler VAs `0xECEBF0`, `0xECED30`, `0xECB670`, and
`0xECB6C0` (raw `.text` offsets `0xACDFF0`, `0xACE130`, `0xACAA70`, and
`0xACAAC0`, using VA = raw + `0x400C00`). RTTI is
`.?AVtfGameProtocolHandler@@`. These are receiver methods reached from the
dispatcher; selector RTTI alone is not used to infer their behavior.

| Selector | Receiver slot / raw handler | Observed application path |
|---|---|---|
| `0x70` | `+0x144` / `0xACDFF0` | Passes message DWORD reads at `+0x28/+0x2C` to `0xC245A0`. It then treats the DWORD at `+0x30` as a virtual object, probes slot `+0x0C`, and conditionally invokes slot `+0x18` and helper `0xC24780`. Dispatches numeric application/UI code `363` through global `0x1E002B8`, vtable slot `+0xAC`. |
| `0x71` | `+0x148` / `0xACE130` | Passes the ordinary blob at message `+0x28` to `0xC24780`, whose first operation calls its vtable slot `+0x0C`; if nonempty, it copies the blob. Dispatches numeric application/UI code `365` through the same manager slot. |
| `0x72` | `+0x14C` / `0xACAA70` | Gets an owner-state pointer at singleton `0x49DCC0` offset `+0x43C8` (diagnostic `1651` if null), then passes the address of message `+0x28` to list walker `0x9090A0`. It visits nodes, passes each node's DWORDs at `+0x10/+0x14` to updater `0x909120`, and has no numeric event dispatch in this receiver method. |
| `0x73` | `+0x150` / `0xACAAC0` | Gets an owner-state pointer at singleton `0x49DCC0` offset `+0x43B8` (diagnostic `1646` if null), then calls `0x8EDD10` with the DWORD at message `+0x28` and the address of `+0x2C`. That helper updates its `+0x28/+0x2C` state, compares incoming nodes against existing 20-byte-stride entries, and dispatches numeric application/UI code `213` through manager slot `+0xAC`. A lookup path calls `0xCECF40`, which fills entries using a `0x54`-byte stride; its relation to the incoming node remains unknown. |

Further static inspection of helper VA `0x1025380` (file offset `0xC24780`)
shows that it first calls the nested state's vtable slot `+0x0C`. On a
nonzero result it obtains a pointer from `0x1026E60`, writes `7` to its first
DWORD, passes the nested-state address plus 4 to `0x16CCAA0`, and conditionally
calls `0x16CC8B0` when the observed modulo check is nonzero. It stores the
third argument in the pointed-to byte at `+0x18`, passes the first argument
to `0x6EDE50`, and calls `0x1024A30` with a stack buffer and the pointer. The
literal argument `1` and label pointer are observed, but their semantics and
the resulting runtime behavior remain unknown.

REA/Ghidra maps selector `0x72`'s receiver VA `0xECB670` to file offset
`0xACAA70`. Its pseudocode corroborates the owner-state check at `+0x43C8`,
diagnostic `0x673` on the null path, and the call to list walker VA `0xD09CA0`
with message `+0x28`. The walker VA maps to file offset `0x9090A0`; its
pseudocode iterates sentinel-linked nodes and calls updater VA `0xD09D20`
(file offset `0x909120`) with each node's DWORDs at `+0x10/+0x14`. Neither
the field semantics nor runtime effects are established.

REA/Ghidra maps selector `0x73`'s receiver VA `0xECB6C0` to file offset
`0xACAAC0`. Its pseudocode corroborates the owner-state check at `+0x43B8`,
diagnostic `0x66E` on the null path, and the helper call with the DWORD at
message `+0x28` and address of `+0x2C`. Ghidra maps helper VA `0xCEE910` to
file offset `0x8EDD10`. The helper pseudocode shows a walk over existing
20-byte-stride entries, a comparison using each linked node's DWORD at `+8`,
a search of a separate 36-byte-stride table using its DWORD at `+0x1C`, and
a conditional write of `3` at `+4` of a lookup result. It also calls helper
`0x1024FE0` with literal label `playVO` and a flag derived from a time
comparison against `300`, then dispatches numeric `0xD5` (213) through the
manager slot. The label, key fields, time units, and runtime effects remain
unresolved.

The lookup function VA `0xCECF40` maps to file offset `0x8EC340`. Its
pseudocode calculates vector length using `0x54`-byte entries, requests space
for an additional indexed entry, writes fields into that entry, and destroys
entries with the same stride. This corroborates the 84-byte stride but does
not identify the entry's semantic type or prove it represents the input node.
Its result is conditionally used by the caller to write `3` at result `+4`;
the meaning of that field and value remains unknown.

The former producer-consumer mismatch claims for these four selectors
conflated keyed Character factories with ordinary receivers. The corresponding
ordinary `0x70` and `0x71` objects are described above. Ordinary `0x72`
constructs `ShoppingListInit`; reader `0x5B9670` consumes a chunked sequence
of two-DWORD entries into the tree at `+0x28`. Ordinary `0x73` constructs
`SetClientDailyInfo`; reader `0x8417D0` consumes a DWORD at `+0x28` followed
by chunked DWORD entries at `+0x2C`. In both collections, `0xFF` continues
and a smaller count terminates. These layouts match the corresponding ordinary
receiver accesses; runtime binding and delivery remain unproved.

The nested table at raw `0x821844` has 40 four-byte entries for selectors
`0x53` through `0x7A` inclusive; entry `0x7A` is the last one and points to
VA `0xC1E3EF` / raw `0x81D7EF`. The decoder's secondary dispatch subtracts
`0x20` and accepts values through `0x5A`, giving an inclusive upper bound of
`0x7A`; values above it take the default path.

### Outgoing vehicle spawn candidate

The VM builder associates `RequestSpawnVehicle` with thunk
`0xA46C80 → 0x9F58D0` (`0xA3118C–0xA311A6`, key raw `0x17A7F10`).
After readiness and argument-frame checks, the callback converts two VM
values to DWORDs, substituting zero when conversion fails, and calls
`0x9951E0` with the second as station and first as vehicle
(`0x9F58D7–0x9F59B0`). The helper's unsigned elapsed-versus-interval gate
can suppress the request; otherwise it formats
`{station: %u, vehicle: %u}` and passes `SpawnVehicle` and that text to
`0x926940` (`0x995208–0x995257`; literals raw `0x1798760/0x179877C`).

`0x926940` requires a non-null selected view. Gate `0x9293F0` requires view
`+0x820 != 0` and signed `+0x0C > 4`, then copies view `+0x878/+0x87C`
into the descriptor (`0x92696D–0x9269B6`, `0x9293F7–0x92947F`). The
writer emits those DWORDs little-endian, compact ID `0x11`, then three
NUL-terminated strings: the sender object's `+0x0C` text, `SpawnVehicle`,
and the formatted text (`0x92B191–0x92B1A9`, `0x837F60–0x838019`). For
first-string length `L` and decimal digit counts `dS/dV`, the application
buffer has `46 + L + dS + dV` bytes. A successful serialization reaches the
channel-2 submit call (`0x92A88B–0x92A8BE`). The first string's runtime value,
allocation and socket outcomes, actual delivery, and any response pairing
remain unknown.

The neighboring `RequestVehicleMenu` entry instead uses thunk
`0xA46C70 → 0x9F54B0` (`0xA3116A–0xA31187`, key raw `0x17A7FF0`). It
checks readiness and one VM argument, then uses its DWORD value or a
conversion result, substituting zero on conversion failure
(`0x9F54B6–0x9F555B`). Helper `0x995280` applies an elapsed-versus-interval
gate and, when due, sends `GetVehicles` with formatted text `{station: %u}`
through the same builder and channel-2 path (`0x9952A8–0x9952F4`, literals
raw `0x1798744/0x1798754`). Its application buffer uses the same context
pair, ID `0x11`, and three-string framing; for first-string length `L` and
station digit count `d`, its length is `34 + L + d` bytes. Delivery and
response pairing remain unestablished.

The separate `GetVehicleMenu` entry uses thunk `0xA46C60 → 0x9F55B0`.
After readiness and argument checks, it looks up the converted DWORD in the
object at root `+0x43D4`. A null object or empty result takes an empty VM-table
path (`0x9F55BC–0x9F56B9`). For a nonempty result, it searches a separate
`0x14`-stride catalog and filters using unsigned WORD values before building
entries through `0x9F5130` (`0x9F572B–0x9F579C`). That builder uses literal
keys `name`, `stage`, `available`, `description`, `vehicle_id`, and `icon_id`;
`name` uses an indirect resolver on catalog DWORD `+0`; `vehicle_id` is the
catalog WORD at `+0x10`, while `icon_id` is derived through additional
lookups on catalog DWORD `+8`. When the optional associated record exists,
`stage` uses its DWORD `+0`, `available` its Boolean-normalized byte `+4`,
and `description` an indirect resolution of DWORD `+0x0C`
(`0x9F515F–0x9F51E8`, `0x9F5272–0x9F545F`). The enclosing construction
uses `vehicles`. The catalog base/count originate from lookup key
`0x5603A577` (`0x32C672–0x32C68D`). Neither its runtime contents nor a
network writer for the object cache has been established.

### Outgoing arc start candidate

The VM builder associates `RequestStartArc` with thunk
`0xA46BF0 → 0x9F5DF0` (`0xA31071–0xA3108C`, key raw `0x17A7E3C`). After
readiness and argument checks, it takes a DWORD VM argument directly or via conversion, using zero
on conversion failure, and calls `0x927B10` (`0x9F5DF6–0x9F5E9B`).
That helper applies an unsigned elapsed-versus-interval gate and requires a
nonzero lookup in table VA `0x1E559F0`. It proceeds only when byte `+0x50`
equals 15 or the argument appears in the DWORD range at `+0x90`
(`0x927B38–0x927B93`, `0x928590–0x9285B3`). It formats
`{arc: %u, board: %u}` using the argument and object DWORD `+0x54`, then
passes `StartArc` and the result to `0x926940`
(`0x927BBB–0x927BE2`, strings raw `0x1794F90/0x1794F84`).
Table `0x1E559F0` is initialized from lookup key `0xED3248C9`; builder
`0x73DF80` indexes `0x10`-byte source rows by their DWORD at `+0x0C`
(`0x32D4FB–0x32D50B`, `0x73DF80–0x73DFE9`). The gate's byte `+0x50`,
board DWORD `+0x54`, and range at `+0x90` are on the helper object, not on
the matched row. Actual table contents and field semantics are unknown.

The shared vehicle-request writer and selected-view gate above emit the
context pair, compact ID `0x11`, sender-object text, `StartArc`, and formatted
text, with all three strings NUL-terminated. For sender text length `L` and
decimal digit counts `dA/dB`, the application buffer is `36 + L + dA + dB`
bytes. The successful serialization path calls channel 2; runtime delivery,
table values, first-string content, and any response pairing are unknown.

The neighboring `RequestCancelArc` entry uses thunk
`0xA46C00 → 0x9F5EF0` (`0xA31091–0xA310AB`, key raw `0x17A7FB8`).
It checks readiness and converts one VM argument similarly, then calls
`0x927C10` (`0x9F5EF6–0x9F5F9B`). That helper applies the cadence gate and
requires a nonzero entry in the same table, but does not apply the start
path's `+0x50`/`+0x90` gate (`0x927C3A–0x927C7B`). It passes `CancelArc`
and formatted `{arc: %u}` to the shared builder (`0x927C7D–0x927CA1`,
strings raw `0x1794FA8/0x1794FB4`). With sender text length `L` and argument
digit count `d`, the shared ID-`0x11` application buffer is `28 + L + d`
bytes. These conditional static paths do not establish live delivery.

### Outgoing arc-ledger removal candidate

The VM builder associates `RequestRemoveArcFromLedger` with thunk
`0xA46C40 → 0x9F6400` (`0xA3110D–0xA31127`, key raw `0x17A8004`). Its
one-argument path calls `0x927D50`, which applies the elapsed-versus-interval
gate and requires a nonzero lookup in table `0x1E559F0`
(`0x927D58–0x927DA2`). Helper `0x928400` also requires the DWORD in the
object's local `+0x90` range and removes it **before** constructing or sending
the request (`0x92842A–0x92846D`).

It constructs metadata ID `0xD7` with text `Remove` and a singleton DWORD
vector when allocation succeeds, using an owner-derived pair whose low byte
is replaced with `2`
(`0x928471–0x9284F1`, string raw `0x179502C`, `0x3264C0`). A non-null
selected view and gate `+0x820 != 0`, signed `+0x0C > 3` are required for
the send path (`0x9284FD–0x928509`, `0x9298B6–0x92990A`). Serializer
`0x92B4E0 → 0x5B6FA0 → 0x608D10` emits two little-endian DWORDs, compact
`0xD7`, `Remove\0`, one count byte, and, for the successfully allocated
singleton, the argument DWORD: 21 application bytes (`0x92B551–0x92B569`, `0x5B6FAB–0x5B6FF1`,
`0x608D26–0x608D68`). After serialization the sender calls channel 2
(`0x92AF94–0x92AFDE`). Local removal is not proof of submission or delivery.

### Outgoing arc-ledger addition candidate

The VM builder associates `RequestAddArcToLedger` with thunk
`0xA46C30 → 0x9F62F0` (`0xA310EE–0xA31108`, key raw `0x17A7FA0`).
After argument conversion, `0x927CD0` applies the unsigned cadence gate
using `WINMM!timeGetTime`, requires a nonzero table `0x1E559F0` lookup and
object byte `+0x50 == 15` (`0x927CD8–0x927D43`). The helper `0x9282C0`
returns without sending if the DWORD is already in its local vector;
otherwise it appends the DWORD before constructing the outgoing message
(`0x9282EA–0x928327`).

The construction and send gates match the removal path above, except the
image text is `Add` (VA `0x1B96418`, raw `0x1795018`). With a successful
singleton allocation and this text unchanged, the ID-`0xD7` application
buffer is two LE context DWORDs, compact `0xD7`, `Add\0`, count `1`, and the
argument DWORD: 18 bytes. The local insertion and return value do not prove
submission or delivery. Allocation failure can leave the vector empty
(`0x928800–0x928820`); runtime text and delivery are not observed.

### Job-ledger VM projection

The VM builder associates `GetLJobLedgerList` with thunk
`0xA46C50 → 0x9F6510` (`0xA3112C–0xA31146`, key raw `0x17A8020`). On
the normal zero-argument, ready-state path it passes the vector at owner
field `+0x43D0` plus `0x90` to `0xA3BDD0`, which creates a VM table and
inserts its DWORD values using sequential indices starting at one
(`0x9F6515–0x9F6586`, `0xA3BDD9–0xA3BE65`).

The local add and remove paths above mutate this vector before conditional
submission. Separately, zero-key secondary selector `0x57` has a file-image
dispatch route to `0xACE310`, which replaces the vector from message
`+0x28/+0x2C` and dispatches event `227` (`ON_JOB_LEDGER_UPDATED`); see
`MatrixSecondaryCore.md`. The image association does not establish live
callback binding, server transaction pairing or delivery.

### Outgoing token-vendor reward claim candidate

The VM builder associates `ClaimTokenVendorRewards` with thunk
`0xA46DA0 → 0xA18C70` (`0xA313C0–0xA313DA`, key raw `0x17A8034`).
The callback requires one argument. VM tag `0x13` supplies its DWORD
directly; otherwise `0xCD05E0` attempts conversion and a failed conversion
passes zero to the builder (`0xA18C77–0xA18CE4`). The normal path returns
zero VM results.

Builder `0x4D5BE0` requires owner `+0x18`, its `+0x174` pointer and the
pointed object's byte `+0x40 == 12`. It constructs ID `0xC8` with byte
fields `3, 0`, that object's DWORD `+0x44` and the argument DWORD
(`0x4D5C0D–0x4D5CB7`, `0x5397B4–0x5397E4`). The owner-derived context pair
has its first DWORD's low byte replaced with `2`. The selected-view caller
does not null-check its result; for a usable view, `0x4F3130` requires
`+0x820 != 0` and signed `+0x0C > 3`.

The application writer emits two LE context DWORDs, compact ID `0xC8`, bytes
`03 00`, the object DWORD, and the argument DWORD: 19 bytes
(`0x508AE1–0x508B1F`). On serializer success the sender calls channel 2
(`0x500264–0x5002AE`). Object and context meanings, outer framing, server
response pairing and delivery remain unproved.

### Token-vendor response event candidate

Handler candidate `0x4CCBE0` walks the message pointer range at `+0x38`
and `+0x3C` in 12-byte strides. For each entry it builds an event record
with `id` from `+0`, `quantity` from `+4`, and `quality` from `+8`
(`0x4CCD1A–0x4CCD73`, key strings raw `0x17589B0`, `0x17589B4`,
`0x17589C0`). It dispatches event `374`, registered as
`ON_TOKEN_VENDOR_RESPONSE` (`0x4CCD75–0x4CCD89`,
`0x3DA6B2–0x3DA6BE`, string raw `0x1749D70`).

The Character factory's selector `0x95` entry points to `0x81E028`, which
constructs the message and calls reader `0x5D3FE0`. Its body is, in order:
two bytes, two LE DWORDs, one byte, and a chunked vector of three-LE-DWORD
records. Each count byte precedes that many records; `0xFF` continues with
another count, while a smaller count terminates. The minimum body is 12
bytes (`0x5D3FEA–0x5D4021`, `0x5D3D8A–0x5D3EBE`). The receiver's `id`,
`quantity`, and `quality` labels describe the corresponding vector records;
the scalar meanings and truncated-input behavior remain unknown.

A separate conditional keyed dispatch maps selector `0x95` to a call through
slot `+0x7C` (`0x540899–0x5408B9`); the file-image vtable entry at raw
`0x18632C4` points to `0x4CCBE0`. This is not the zero-key secondary factory.
Live callback binding, delivery, subscriber effects and relationship to the
claim request above are not established.

### Token-vendor information projection

The VM builder associates `GetTokenVendorInfo` with thunk
`0xA46D80 → 0xA18370` (`0xA31382–0xA3139C`, key raw `0x17A8060`). It
converts an argument, lazily invokes `0x9D9A50` when its vendor tree is
empty, and searches the tree; a missing entry takes the `Unknown vendor id:
%u` error path (`0xA1839F–0xA184B1`, `0xA18B46–0xA18BAC`).

On the successful path it projects `name`, `description`, `vendor_id`, and
one-based `tokens`. Each token contains `token_id`, `web_icon_id`,
`description`, `reward_slot_count`, and one-based `chance_items`; a zero icon
field selects `0x3891A` (`0xA184E4–0xA18B22`). These are client data and VM
projections, not an observed network payload. Dataset contents, localization
results and any relationship to a server event remain unknown.

The local builder uses four data sources selected by keys `0xEC15D8FD`,
`0x3ACB651C`, `0x327A94B0`, and `0x08556923` (`0x32FB65–0x32FC23`).
Vendor rows have stride `0x1C` and use `+0x18` as the lookup key; token rows
have stride `0x10`, joining vendor `+8` and using `+0x0C` as token key.
Reward rows have stride `0x10`: matching vendor `+4` and token `+8`
increments the token's count. Chance rows have stride `0x0C`: matching
vendor `+0` and token `+4` appends row DWORD `+8` to the token vector
(`0x9D9B30–0x9DA040`). Missing token matches in the latter two loops are
skipped. A dependent-row loop calls the builder again if the vendor tree is
empty; successful initialization in that case is not established.

### Recipe-cart callbacks and conditional provider request

The VM builder maps `AddRecipeToCart` to `0xA46D20 → 0xA17C40` and
`RemoveRecipeFromCart` to `0xA46D30 → 0xA17D20`
(`0xA312C5–0xA312FE`, key strings raw `0x17A80E0` and `0x17A80F0`).
After readiness and argument gates, the add callback passes literal type
`1` and the converted argument to `0x909120`; remove passes the argument to
`0x9091D0` (`0xA17C45–0xA17CA4`, `0xA17D24–0xA17D82`). These manipulate
the same local tracking state used by the zero-key `0x58/0x59` paths in
`MatrixSecondaryCore.md`.

An absent nonzero add key clears the existing state and enters `0x9092A0`.
After insertion, if the resolver `0x9D4C00` sets its output flag, the
helper calls `0x909980(1)` (`0x90917B–0x9091B7`,
`0x9093AB–0x9093F5`). The resulting ID-`0xC3` application buffer contains
two LE context DWORDs, compact `0xC3`, and byte `01`, for 10 bytes; it does
not include the recipe argument (`0x538EE6–0x538F04`,
`0x9101A1–0x9101BE`). The first context DWORD is formed as
`(owner_low & 0xFFFFFF04) | 4` (`0x9099AF–0x9099C1`).
A non-null selected view, `+0x820 != 0`, and signed `+0x0C > 3` gate the
send path. This conditional provider request does not establish an outgoing
`TrackRecipe` or `ClearTrackedRecipe` message, server pairing or delivery.

The same tracking state's dirty byte `+8` can trigger a separate, delayed
`UpdateShoppingList` message: `0x49B3D0` compares unsigned elapsed
`timeGetTime` ticks to interval `+0x0C`, advances tick `+0x10`, then clears
the dirty byte **before** calling builder `0x9095B0` (`0x49B3D5–0x49B40A`).
The builder's observer and connection gates can still skip submission. Its
ID-`0xC2` writer emits two context DWORDs followed by two chunked
collections, respectively DWORD pairs and DWORD/byte pairs
(`0x9100B1–0x9100D7`, `0x5BA110`, `0x5BA240`). Counts of `0xFF` continue;
an exact multiple of 255 needs a final zero count. See
`RemoteCharacterDispatch.md` for the collection sources. A dirty state
alone does not prove a send or delivery.

### Outgoing unslot-all-modules candidate

The VM builder maps `RequestUnslotAllModules` to
`0xA473E0 → 0x9FF1A0` (`0xA31F9A–0xA31FB4`, key raw `0x17A8710`). The
callback requires exactly one argument and readiness gates, converts it to a
64-bit value and rejects zero and the masked all-ones sentinel
(`0x9FF1AD–0x9FF232`). Builder `0x4D6520` requires state at owner `+0x4130`,
a resolved item and at least one nonzero entry from index 3 onward in that
item's DWORD range `+0x34/+0x38` (`0x4D654A–0x4D663E`).

On that path it constructs ID `0xCD` from the original argument and an
owner-derived context pair whose first DWORD's low byte is replaced with `2`
(`0x4D6640–0x4D6669`, `0x53A166–0x53A18C`). The selected-view caller does
not null-check its result; for a usable view, `0x4F33B0` requires
`+0x820 != 0` and signed `+0x0C > 3`. The application writer emits two LE
context DWORDs, compact `0xCD`, and the argument's two LE DWORDs, for 17
bytes (`0x508FE1–0x508FFE`). Serializer success conditionally submits on
channel 2 (`0x500885–0x5008BC`). This is distinct from incoming zero-key
`SlotTech` selector `0x5A`; response pairing and delivery are unproved.

### Outgoing module-slot candidate

The VM builder maps `RequestSlotModule` to `0xA473D0 → 0x9FEE50`
(`0xA31F7B–0xA31F95`, key raw `0x17A8754`). It accepts an item value and
either a table of `module_id`/`slot_idx` records or a scalar module value
and slot argument. The converted item must be nonzero and outside
`0xFFFFFFFFFFFFFF00–0xFFFFFFFFFFFFFFFF`. Each module's converted low DWORD
must be nonzero; its slot's low byte is incremented by two modulo 256 and the
result must be below six (`0x9FEF0C–0x9FF127`, key strings raw `0x17A119C` and
`0x17A11A8`). Builder `0x4D62B0` requires a nonempty vector, inventory
state and a resolved item, then applies two checks to each module
(`0x4D62DD–0x4D63F5`).

On that path it constructs ID `0xCC` with the original 64-bit item value
and the vector; the owner-derived context pair has its first DWORD's low
byte replaced by `2` (`0x4D63F7–0x4D6424`, `0x539F96–0x539FBC`). The
selected-view caller does not null-check its result; for a usable view,
`0x4F3340` requires `+0x820 != 0` and signed `+0x0C > 3`.

The application writer emits two LE context DWORDs, compact `0xCC`, the
item's two LE DWORDs, and a chunked vector of `(LE32 module, byte adjusted
slot)` entries (`0x508EF1–0x508F18`, `0x510D27–0x510D8D`). Each count
`0xFF` continues, including a terminal zero count for exact multiples of
255. For `n` entries the application length is `18 + 5*n + floor(n/255)`
bytes. The primitive writes are at `0x325C1A–0x325C27`,
`0x32734A–0x327352` and `0x32740A–0x327412`; the ID uses the one-byte
branch of `0x320900`. Serializer success conditionally submits on channel 2
(`0x500755–0x50078E`); runtime delivery and response pairing remain unknown.
The scalar zero-module case follows the argument-error path (`0x9FF0D7`);
it is not evidence of an individual-unslot command. A case-insensitive ASCII
search of the pinned image found no `UnslotModule` substring; other names,
encodings and indirect bindings remain possible.

### SlotTech VM callback candidate

The VM builder maps `SlotTech` to `0xA47720 → 0x9FBC60`
(`0xA3255D–0xA32577`, key raw `0x17A8AFC`). After readiness gates, it
requires at least two arguments and converts them via `0xC54BC0`. The
optional third argument defaults the internal slot byte to `9`; when
provided, its converted low byte is incremented by `8` modulo 256 and the
result must be `9..12` (`0x9FBCA8–0x9FBD41`).

A nonzero low DWORD of argument two calls `0x4BCBD0`; zero calls
`0x4BCB90` (`0x9FBD47–0x9FBD92`). Both paths can reach local helper
`0x4AF9C0` and event `50`, with branch-dependent additional effects
(`0x4BCB90–0x4BCBB0`, `0x4BCC90–0x4BCCC0`,
`0x4BCD27–0x4BCD4A`). The zero branch does not explicitly initialize EDX at
the helper call site; its effect is unresolved. The traced callback alone
does not establish an outgoing message, the effects of indirect calls, or
pairing with the separate incoming zero-key selector `0x5A`.

### ActivateTech VM callback candidate

The VM builder maps `ActivateTech` to `0xA47730 → 0x9FBE20`
(`0xA3257C–0xA32596`, key raw `0x17A8AC4`). After readiness checks it
requires exactly two arguments, calls `0xC54BC0` for each, and uses the
second result's low DWORD after further gates to call `0x4BCDE0`; the first
conversion result is not used by the traced path. The helper's result is
returned as a VM boolean (`0x9FBE28–0x9FBEC5`).

On conditional branches `0x4BCDE0` calls local slot helper `0x4AF9C0` with
slot `15`, updates owner `+0x490`, and can call `0x4AD360` and `0x4AF940`
(`0x4BCE92–0x4BCF96`). No outgoing message is established by this trace;
indirect effects, runtime invocation and delivery remain unknown.
