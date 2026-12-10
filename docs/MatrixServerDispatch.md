# Matrix server dispatch and parsed receivers

## Decoded server-message dispatch and msg-35

Channel1 wrapper `0x4904A0` adjusts `this` by4 before calling `0x33CE40`.
This is a **secondary receiver subobject**, not the primary transport
handler interface and not a byte-stream decoder. The dispatcher reads
the supplied object's DWORD at `+0x10` as an ID, asserts outside34..68,
and dispatches through the translated table at raw `0x33D424`. All35
cases exist. They use receiver virtual slots `+4..+0x8C`, in ID order.
Optional logs supply only names `msg-34` through `msg-68`.
The constructor installs receiver vtable VA `0x1C6423C`, raw `0x1862E3C`.
`MatrixServerMessages\MatrixServerMessageCatalog.cs` saves the complete
ID/slot/handler mapping without assigning unsupported semantic names or
claiming descriptor dispatch itself decodes bytes. The wire-header connection
is established separately below.

`MatrixServerMessageNativeTypes.cs` separately records all35 **original**
`matrix_fury` RTTI identities with factory-case, constructor, vtable-store,
COL, type-descriptor and name addresses. The factory at raw`0x33D4B0`
indexes raw`0x33E250` by ID minus34. Each case calls its recorded constructor;
the constructor passes that ID to its base initializer and installs the
recorded vtable. Vtable[-1] leads through COL+0C to the type descriptor and
its exact decorated name at+8. These are independently recovered paths,
not a mapping inferred from neighboring RTTI entries. Numeric log names
are retained unchanged; `MatrixServerMessageCatalog.Get(id).OriginalType`
exposes the separate identity. See the [body index](MatrixServerMessageBodies.md)
for all names. Class names alone do not prove scalar field meanings.

Message35 routes to `0x490AD0`. Its `this` is connection+4, so the
native `this+8` state accesses are **connection+0xC**, not socket state.
It asserts connection state3, then:

| Descriptor source | Connection destination | Observation |
| ---: | ---: | --- |
| `+0x28` DWORD | `+0x860` | Low half of an opaque decoded QWORD |
| `+0x2C` DWORD | `+0x864` | High half of that QWORD |
| `+0x34` field | `+0x86C` | Reference-backed copy; full representation unresolved |
| Injected clock sample | `+0x818` QWORD | Socket clock helper `0xBE8410`, or `timeGetTime()*1000` fallback |
| Runtime configuration | `+0x83D` byte | Clears then combines independent masks1,2,4 |

It writes **connection state4** at raw `0x490BB4`. This is a concrete
server-descriptor-driven advance beyond successful transport opening.
The handler logs the original text **"Connected to matrix"**; state4's
formal enum name and relationship to World construction remain unresolved.
`MatrixMessage35NativeLayout.cs` saves only the scalar
update with an injected clock sample; it explicitly does not replace the
reference-backed copy or a wire decoder.

## EnterZone descriptor, preview overrides and state6

Message37 routes to `0x490C10`, whose original log is
`EnterZone "%s": zone %u, instance %016llx, match %016llx`.
The argument pushes establish descriptor fields:
instance ID `+0x28` QWORD, zone ID `+0x30` DWORD, match ID `+0x58`
QWORD, and zone-name shared text `+0x68`. This establishes their logged
meaning; their packed wire encodings are described below. The handler asserts connection
state4, then writes **connection state6** at raw `0x490CAA`.

Its instance guard rejects zero and every value with all-FF upper56 bits,
not merely the single all-FF QWORD. Copy helper `0x491070` transfers the
zone-field region from descriptor+28 to connection+878, including
reference-counted text and a nested field. A separate copy transfers64
opaque bytes from descriptor+80 to connection+8D0. Neither that block's
contents nor the complete nested/reference-backed representation is
modeled as recovered source.

Preview byte descriptor+40 goes to connection+890. The literal
`Preview` / `Disabled` option clears its low-three flags first;
`ForceZonePreview`, `ForceAssetPreview`, and `ForceDataPreview` then
independently **set**, not toggle, masks1,4,2 respectively. Other bits are
preserved. The resulting low-three flags select15 or30 for a DWORD at
global-object pointer `0x1E46770` +34; its metric/units remain unknown.
Descriptor byte+C0 causes the log **"Set to connect as spectator"** and
sets connection byte+83D mask2; false does not clear an existing mask.

The handler also initializes downstream objects, can emit runtime
message110 with a `paused` value, and can submit outgoing message24.
Those selections and the response body are now traced below; a World
mode queue request is still not established. `MatrixEnterZoneNativeLayout.cs` reconstructs only the identified
scalar fields, instance guard, state4→6, preview choices and spectator
mask. It does not silently substitute for those remaining side effects.

## Reliable receive window and descriptor creation boundary

Reliable receive `0xBE51F0` requires an active queue and returns false
when its failure flag is set. It computes WORD-wrapped distance between
fragment sequence and queue's next expected sequence `+0x2A`:
0..255 is in-window;256..32767 is beyond the window;32768..65535 is
treated as before-window. The exact native gate is
`(ushort)(distance - 256) > 0x7EFF`. Before-window and duplicate-slot
fragments are released as successfully handled drops; beyond-window
fragments also drop but skip the sequence-tracker call at queue+47C.

New in-window fragments occupy pointer ring `+0x78`, slot
`(headIndex(+0x478) + distance) % 256`. Duplicate occupancy must match
the same sequence. Only a new fragment applies the attempt-marker XOR
in place before storage, over payload length `declaredLength - 4`, using the
body-slice offset at fragment `+4` and the embedded body object at `+8`.
Receive-side XOR reverses the previously saved send transform; it is not a
second protocol or cryptographic layer.

`0xBE56D0` consumes only contiguous available head slots through
`0xBE5440`. Continuation fragments append to queue's reassembly buffer
`+0x594` without producing a decoded object. A final fragment calls the
queue's **plain function pointer at+0x14**, not an owner virtual method:
directly on a single fragment slice, or on the accumulated payload at offset0.
The receive queue's `+0x04` channel DWORD is written to decoded-object `+0x20`,
and payload size to `+0x24`; the object is enqueued at queue `+0x60` for the
previously traced owner delivery. The consumed ring slot is cleared, head
advances modulo256, expected sequence advances modulo65536, the native
fragment is released, and ACK-pending byte `+0x32` is set.

A nonzero DWORD limit at socket `+0x120` is checked only on the continuation
path, using `accumulatedSize + currentPayloadLength >= limit`; zero skips
that check. No equivalent comparison is visible when the final fragment is
appended, so this is not evidence of a complete final-message size cap.
Continuation-limit failure sets queue failure flag `+0x1C` and code `3` if
no code was already set. A null decoder result likewise sets the failure
flag and code `4` if unset. Neither path produces a decoded object.

`0xBD5080` drains reliable queues `+0xD6C` and `+0xD70` in order. If either
drain fails, it atomically stores that queue's failure code at socket `+0x124`
if no earlier error is present, snapshots socket state `+0x108` to `+0x128`,
and requests pump close with the failure code.
Decoder addresses and the header reader are established below; the complete
accumulator ABI and per-message field decoding remain partial.

`GameSocketReliableReceiveWindow.cs` saves the exact classification and
ring-slot math, exhaustively checked over all65536 sequence distances.
It does not implement acknowledgment tracking, buffer ownership, or a
success-shaped replacement for the unresolved decoder.

## Installed channel codecs

The MatrixConnection constructor explicitly installs:

| Channel | Opaque tag WORD | Connection tag/callback fields | Decoder VA → raw |
| ---: | ---: | --- | --- |
| 1 | `0xB968` | `+0x824` / `+0x828` | `0x73EEE0` → `0x33E2E0` |
| 2,3 | `0x4C5F` | `+0x82C` / `+0x830` | `0xC227A0` → `0x821BA0` |

`MatrixConnection_OpenTransport` passes `this+0x824` at raw callsite
`0x4961AD` to GameSocket open `0xBD0960`. Open copies the first pair from
configuration offsets `+0/+4` into queue `+0xD6C` fields `+0x10/+0x14`;
it copies the second pair from `+8/+0xC` into queues `+0xD70` and `+0xD74`.
Thus channel3 shares channel2's configuration. Reliable-queue constructor
`0xBE3CE0` zeros its tag/decoder slots, and activation `0xBE3F60` logs when
both the tag WORD and decoder pointer remain zero. The low tag WORDs also
become socket `+0x30/+0x32`, explaining the default values of POKE/KISS's
previously opaque WORDs. The second tag numerically matches Login's zone-list
protocol filter; its derivation/checksum meaning is **not** established.

For an accepted channel-3 result, the state-5 drain conditionally invokes
the owner's slot `+8` with flag zero (`0xBD542B–0xBD5491`). The file-image
connection slot resolves to `0x4904C0`, which forwards through its `+0x910`
receiver's slot `+8` (`0x4904FC–0x49052B`). The constructor installs a
`0x7FD670` object there (`0x48EEC8–0x48EF0A`); its file-image slot resolves
to `0x7FDC00` (slot raw `0x186C22C`). If the receiver mode byte `+0x18`
is nonzero, that handler calls `0x7FDC60`, where a nonzero low byte of
the message key selects keyed dispatch at `0x800420`
(`0x7FDC09–0x7FDC52`, `0x7FDC6E–0x7FDD59`). EnterZone can enable the
mode on its corresponding receiver (`0x490F61–0x490FAA`). These are
conditional file-image bindings, not observed delivery; channel 1 has a
separate descriptor-dispatch path.

Channel1 decoder `0x33E2E0` builds a bounded read view from the supplied
buffer, or an optional alternate buffer, reads a compact message code through
`0x34A020`, then calls descriptor factory `0x33D4B0`. IDA flags a bad stack value in this
function, so its inflated virtual-call argument lists are not reliable
prototypes. The callback address and its call edge are established, but
per-message wire fields and complete error handling still require instruction
verification. `MatrixChannelCodecNativeLayout.cs` records the connection
fields and queue-copy offsets, without pretending this is a usable replacement
decoder.

## Compact message-code header

Instruction inspection corrects the initial factory assumption:
`0x34A020` is the compact positive16-bit header reader; `0x33D4B0` is
the descriptor factory. The decoder's call at raw `0x33E3F1` passes the
decoded code to that factory. Its translated table at raw `0x33E250`
covers34..68, matching the secondary receiver's descriptor IDs.

The compact format uses a nonzero byte for1..255. A zero byte escapes to
a **little-endian WORD**, which must exceed255. The native reader throws
on noncanonical extended values0..255; this is not a three-level varint
and cannot encode zero. Matching writer `0x320900` asserts positive
values no wider than16 bits and emits the same form. Thus the known
server IDs34..68 normally have single-byte headers, but header acceptance
alone does not validate their bodies.

`CompactPositiveUInt16Codec.cs` saves both directions, explicitly reports
truncation/noncanonical input, and rejects invalid encoder values.
All65535 supported values are round-trip checked. It reads only a header,
does not discard trailing payload, and does not simulate cursor mutation
or C++ exception unwinding.

## Shared channel-2/3 compact-code dispatcher

Decoder, case-block, factory, serializer and secondary-dispatch function
addresses below are raw file offsets; lookup arrays and vtables are labeled
by VA, with raw offsets where available.
Decoder `0x821BA0` compares primary-view size with `offset+length` and calls
the native diagnostic if the slice is short; no early return for that mismatch
is visible. It then reads a raw QWORD and a compact positive16 code. The
QWORD is copied as two native DWORDs (little-endian on this x86 client); its
semantic meaning is unknown. A nonnull alternate buffer is read from its own
start for these fields, although the primary-slice diagnostic still runs.
If both the primary length and alternate buffer are empty, this decoder
returns0.

Codes1..9 select a route by indexing byte map VA `0xC229C8` (raw `0x821DC8`)
with `code-1`, then indexing the three-entry DWORD table VA `0xC229BC`
(raw `0x821DBC`):

| Compact code | Route-table index | Native case (raw file offset) | Observed result path |
| ---: | ---: | ---: | --- |
| 1-6, 9 | 0 | `0x821CF7` | Builds an RTTI `nl::RoutedMessage` via `0xBC9B80` |
| 7 | 2 | `0x821D7C` | Enters the secondary dispatcher `0x81CC50` |
| 8 | 1 | `0x821D41` | Builds an RTTI `nl::RoutedMultipleMessage` via `0xBC9DB0` |

Codes outside1..9 bypass the table and branch to shared secondary-dispatch
block `0x821D7C`, which calls `0x81CC50`; code7 reaches the same block
through route index2. `0x81CC50` is a large separate dispatcher; its own
byte/argument tables are not mapped here. The two factories produce
different result layouts. RTTI identifies the first vtable at VA `0x1C7394C`
as `nl::RoutedMessage`; its embedded blob is at `+0x28`, with the source
extent copied to `+0x34`, and a DWORD blob-slice offset/length pair at
`+0x38/+0x3C`. Serializer `0xBCB070` writes the slice length then copies that
slice from the embedded blob; its deserializer sets the offset to zero and
reads a DWORD length.
The second vtable at VA `0x1C7395C` is
`nl::RoutedMultipleMessage`; its embedded blob is at `+0x28`, with source
extent at `+0x34` and a WORD slice offset/length pair at `+0x38/+0x3A`.
Serializer `0xBCB120` writes the WORD length and copies that slice; its
deserializer resets the offset and reads a WORD length. RTTI for the base
vtables identifies `nl::MessageBaseT<nl::RoutedMessage>` and
`nl::MessageBaseT<nl::RoutedMultipleMessage>`. These names and slice shapes do
not establish message semantics. The raw QWORD's identity and the complete
factory/callback ABI remain unresolved.
`MatrixOtherChannelDecoderNativeLayout.cs` records dispatch only, not a
replacement decoder.

## Secondary command dispatcher and verified selector cases

The detailed dispatch tables and selector-reader analyses are maintained in [MatrixSecondarySelectors.md](MatrixSecondarySelectors.md).

## Keyed Character receiver dispatch for IDs 0x77..0x7A

The QWORD-keyed factory table distinguishes the two Character receiver
classes: selector `0x02` installs `Character::BaseController`, whose primary
vtable `+0x04` target is raw `0x540380` (VA `0x940F80`); selector `0x03`
installs `Character::NPCController`, whose `+0x04` target is raw `0x54F4A0`
(VA `0x94F0A0`). Thus `0x54F4A0` is the NPC controller method, not the
selector-`0x02` BaseController method. These are factory selector identities;
this mapping does not establish which selector is used by a particular runtime
key.

For selector `0x02`, the factory case at raw `0x81B1F2` allocates `0xB80`
bytes and calls the constructor at `0x53F980` (`0x81B21B`). Immediately before
that call, it loads the new object into `ECX` and passes the two factory
arguments from `[ebp+0x08]` and `[ebp+0x0C]`; the registry-side indirect
factory call at `0x800151` forwards its two words from `[ebp+0x18]` and
`[ebp+0x1C]`. The selector-`0x03` factory case similarly allocates and
constructs the NPCController at `0x54E7B0`. These arguments establish
factory/key provenance, not a callback pointer.

The keyed envelope dispatcher at raw `0x800420` first obtains the registry
receiver from the QWORD at envelope `+0x18/+0x1C`. It uses envelope `+0x10`
for its compact selector; after decrementing the value, the `> 8` branch at
`0x800697` takes the default receiver `+0x04` call at `0x8008D3`. Therefore
the values `0x77..0x7A` reach the Character method through that default, with
the original envelope pointer unchanged. The receiver method then reads the
message ID at `message+0x10`. This is distinct from the direct compact
selector table's explicit `0x07/0x08` entries, which also call `+0x04`.

The per-class lookup bytes and targets are:

| Message ID | BaseController map / target | BaseController follow-up | NPCController map / target | NPCController follow-up |
| --- | --- | --- | --- | --- |
| `0x77` | map raw `0x5411C0`=`08`; target raw `0x540446` / VA `0x941046` | optional log, then callback object's vtable `+0x10` | map raw `0x550371`=`0A`; target raw `0x54F58F` / VA `0x95018F` | optional log, then callback object's vtable `+0x14` |
| `0x78` | map raw `0x5411C1`=`09`; target raw `0x54046F` / VA `0x94106F` | optional log, then callback object's vtable `+0x14` | map raw `0x550372`=`0B`; target raw `0x54F5B8` / VA `0x9501B8` | optional log, then callback object's vtable `+0x18` |
| `0x79` | map raw `0x5411C2`=`0A`; target raw `0x540498` / VA `0x941098` | optional log, then callback object's vtable `+0x18` | map raw `0x550373`=`4E`; default raw `0x5501F6` / VA `0x950DF6` | unhandled-ID logger |
| `0x7A` | map raw `0x5411C3`=`4B`; default raw `0x541052` / VA `0x941C52` | unhandled-ID logger | map raw `0x550374`=`4E`; default raw `0x5501F6` / VA `0x950DF6` | unhandled-ID logger |

Both `+0x04` methods first call the indirect helper at `dword_1AC4D24` with
the receiver and store its result at receiver `+0x28`. If receiver `+0x10` is
non-null, they call that nested object's vtable `+0x04` with the receiver,
the original message pointer, and the DWORD at `message+0x24`. Only when
the pointer at receiver `+0x2C` is non-null do they dispatch `message+0x10`; the accepted
range is `0x53..0xC4`. An ID outside that range or a table sentinel (`0x4B`
for BaseController, `0x4E` for NPCController) reaches
`VIBE_LogUnhandledMessageId` with the supplied ID. The constructors at
`0x53F980` and `0x54E7B0` initialize receiver `+0x28/+0x2C/+0x30` to zero;
at the instruction level, both explicitly write zero to `+0x2C` (`0x53F9D2`
and `0x54E802`). Dispatch treats that field as a nullable object pointer, not
as a Boolean state flag: each specific case pushes the original message
pointer, loads `ECX` from `[receiver+0x2C]`, reads that object's vptr, then
calls the listed slot. The selector-`0x02` BaseController binding is resolved
below; the selector-`0x03` NPC runtime binding is not. The separate nested
object at `+0x10` remains optional, with its type and later non-null writer
unresolved.

The five concrete BaseController/NPCController dispatch stubs do not parse
`message+0x28` or other dialog payload fields, update message-driven
application state, or directly dispatch a numeric UI event. They optionally
call `VIBE_LogIfSeverityLe2` using receiver
`+0x30`, with the format string `received %s` and a fixed diagnostic label:
BaseController IDs `0x77/0x78/0x79` log `msg-119`/`msg-120`/`msg-121`;
NPCController IDs `0x77/0x78` log `msg-120`/`msg-121`. These strings are
logger arguments, not event names. The cases then pass the unchanged message
pointer to the object at receiver `+0x2C` through the class/ID-specific
virtual slot shown above.

### Verified selector-`0x02` BaseController binding

The actual object stored in BaseController `+0x2C` on the selector-`0x02`
state-setup path is a separate `tfLocalCharacter::BaseNetController` adapter,
not the `tfGenericCharacter` state object. The receiver pointer returned by
the keyed registry lookup is carried in `EBX` and passed to state creation at
raw `0x800927`; the state factory then passes that same receiver to the
state's `+0x20` setup method at `0x800A7C`. The `tfGenericCharacter` setup at
`0x426840` passes the keyed receiver and its private context to `0x4A17C0`
(`0x4268C2`).

For selector `0x02`, `0x4A17C0` allocates `0x228` bytes at raw `0x4A182C`,
retains the allocation in `EBX`, and calls constructor `0x4C66D0` at
`0x4A1853` with that object in `ECX`, the private context, and the keyed
BaseController receiver as its first two stack arguments; the call also
pushes the pre-call `ECX` value as a third stack argument whose role is not
needed for the traced field stores. The constructor installs vtable VA `0x1C64648`
(raw `.rdata` offset `0x1863248`, RTTI
`.?AVBaseNetController@tfLocalCharacter@@`) at object offset `0`; it stores
the private context at adapter `+0x170` and the keyed receiver at `+0x174`.
The context retains this adapter at `+0x18`.

The setup update at `0x4A18D6` and subsequent context update at `0x4A2EE5`
call `0x4C7360`. That method loads the keyed receiver from adapter `+0x174`
and writes the adapter's unadjusted `this` pointer to
`[BaseController+0x2C]` at `0x4C7393`. It also refreshes BaseController
`+0x24` from the pointer at private-context `+0x170/+0x04`; this is a
separate field from the `+0x2C` callback object.

The installed BaseNetController vtable entries resolve directly to
`+0x10 -> 0x4C82E0`, `+0x14 -> 0x4C8300`, and `+0x18 -> 0x4C9B80`
(runtime VAs `0x8C8EE0`, `0x8C8F00`, and `0x8CA780`). These are the exact
targets used for BaseController IDs `0x77/0x78/0x79`. The case stubs pass the
original message pointer as one stack argument and use the loaded object as
`ECX`; all three target methods return with `ret 4`. The vtable entries point
directly at these methods and the constructor installs the vptr at object
offset zero, so no secondary-subobject adjustment is observed in this
binding. This matches the dispatch call contract.

### BaseNetController callback implementations for BaseController IDs 0x77..0x79

The selector-`0x02` setup constructs a `0x228`-byte adapter with RTTI
`.?AVBaseNetController@tfLocalCharacter@@` and vtable VA `0x1C64648` (raw
`.rdata` offset `0x1863248`). Its constructor at raw `0x4C66D0` stores the
private context at adapter `+0x170`, installs the vptr at `+0`, clears the
DWORD at `+0x16C`, and stores the keyed BaseController receiver at `+0x174`.
The setup path writes the adapter pointer into private-context `+0x18` through
`0x4DB1E0`; its initial update at `0x4A18D6` and later update at `0x4A2EE5`
call `0x4C7360`. That update writes the unadjusted adapter pointer to
`[BaseController+0x2C]` and copies `[private-context+0x04]` to
`[BaseController+0x24]`. These are separate fields.

The previously recorded dispatch table fixes the message-to-slot mapping:

| BaseController message ID | Case stub (raw) | Adapter vtable slot | Direct callback target (raw) |
| --- | --- | --- | --- |
| `0x77` | `0x540446` | `+0x10` | `0x4C82E0` |
| `0x78` | `0x54046F` | `+0x14` | `0x4C8300` |
| `0x79` | `0x540498` | `+0x18` | `0x4C9B80` |

This mapping follows the BaseController's current selector-map and jump-table
case snapshots, not message RTTI. The vtable points directly to these code
addresses; all consume one stack argument and return with `ret 4`. The raw
address-to-VA mapping for `.text` is `+0x400C00`, giving callback VAs
`0x8C8EE0`, `0x8C8F00`, and `0x8CA780`. The `0x4C82E0` target is a short
direct logger stub not recognized as a function by IDA; its bytes contain a direct call to
`VIBE_LogUnhandledMessageId` (`0x2FC4F0`) and `ret 4`, with no thunk jump or
adjustment.

The `0x4C8300` callback uses the message argument's shared-text reference at
`message+0x28` in diagnostic-object construction, then calls the vtable slot
`+0xAC` of the object pointer loaded from global VA `0x1E002B8` with numeric
event ID `285`,
that local object, and zero. The numeric ID is the observed effect; its event
name or meaning is unresolved. The callback does not directly write a field
in the adapter or private context.

The `0x4C9B80` callback reads the message DWORDs at `+0x30/+0x34` to form a
key, clearing the low byte of the first DWORD (`& 0xFFFFFF00`). It searches
the keyed registry returned by `0x35E700` at `+0x54`, using the QWORD-key
lookup at `0x4093E0`. A found entry's `+0x10` pointer is the next recipient;
byte `+0x08` on that pointed-to recipient must equal `1` to enter the update
path; other values skip it. On the update path the callback calls
`0x466660` with the normalized key, the value at `message+0x38`, flag `1`,
and the address of the key pair at `message+0x30`. If that helper returns
false, it calls `0x439A50` with `ECX=recipient`, first stack argument
`message+0x38`, and second stack argument (opaque) `message+0x28`. The callback
body directly proves these offsets and argument order, but not the meaning
of either message value.

#### Bounded fallback state update

The raw `0x439A50` fallback first passes `message+0x38` to `0x421640`, which
searches a separate table and returns either a record pointer or no match. A
no-match returns from the fallback without these recipient updates. For a
match, byte `record+0x24` gates the first update; when nonzero, the fallback
assembles a six-DWORD input snapshot and calls `0x457D30` with destination
`recipient+0x4CA8`. The input DWORD order is: the two DWORDs returned through
`0x49DD40`; three raw 32-bit values at offsets `+0x04/+0x08/+0x0C` of the
object returned by a virtual call at slot `+0x44`; then the DWORD loaded from
`[0x1E4E2AC+0x2C]`. The middle three and final value are moved as scalar
floats in the native instructions, but `0x457D30` copies their exact 32-bit
patterns. The destination presence byte is at `recipient+0x4CA8`, followed
by six DWORD stores at `+0x4CB0`, `+0x4CB4`, `+0x4CB8`, `+0x4CBC`,
`+0x4CC0`, and `+0x4CC4`; the intervening bytes are not written. If the
destination byte was zero, `0x457D30` sets it to `1` after the copy. A
pre-existing nonzero byte is preserved. If `record+0x24` is zero, this
presence byte and all six DWORDs are left unchanged; this path does not clear
the record.

Next, if the matched record's DWORD at `+0x14` is nonzero, `0x439A50` passes
its low WORD and the opaque `message+0x28` value to `0x439380`. That helper
uses the low WORD to find a descriptor-table entry and calls `0x439410` even
when the lookup misses (with its fallback inputs). On a hit, two descriptor
strings and the descriptor's state/data fields feed `0x439410`. It assigns
the selected text through `0x2FCC90` at `recipient+0x4CFC`, writes the state
DWORD at `+0x4D00`, and three DWORDs at `+0x4D04/+0x4D08/+0x4D0C`. The three DWORDs
can be replaced together by the native default vector when any input matches
its masked-float sentinel check; the C# model below takes that vector after
this choice. The source byte for `+0x4D10` (named `SourceByteAt4D10` in the
model input to distinguish it from the stored recipient byte) is selected
from two context bytes based on the opaque argument's comparison with a
context interval. The helper compares bit `0x02` in the old and incoming
`+0x4D00` values. On clear-to-set, it stores the source byte only if that byte
is nonzero or differs from the current `+0x4D10` value; if both are zero, the
existing zero remains. Set-to-clear and unchanged-bit paths preserve the
existing `+0x4D10` byte. A transition calls `0x438D10`: set-to-clear passes
the source byte unless it is zero, in which case it passes the prior
`+0x4D10`; clear-to-set passes zero. With no transition, that call is skipped.
Separately, state bit `0x08` clears recipient byte
`+0x4C70`; otherwise bit `0x10` sets it to `1`; if neither bit is set that
byte is preserved (when both are set, the clear branch wins). These are
offset-level effects only; no semantic names are assigned to the fields or
descriptor ID.

Finally, if the matched record's DWORD at `+0x10` is nonzero, its DWORD at
`+0x08` gates an auxiliary path: when zero, `0x369660` receives the value
loaded from `recipient+0x58A0`, the matched record, literal `7`, and two
zeroes. Regardless of that gate, the fallback then loads an object pointer
from `recipient+0x46A4` and calls `0x111BB20` with the original
`message+0x38` value. These downstream calls can have other effects and are
not simulated by the bounded state model. The keyed lookup/update path has
no removal operation in the direct `0x4C9B80` body, and the callback does
not write adapter `+0x170/+0x174`.

The model in `CharacterKeyedRecipientFallbackModel.cs` applies only these
verified field copies and flag-byte rules from already-resolved input
snapshots; it does not imitate the native heap, discover the registry entry,
recreate descriptor-string ownership, perform the descriptor lookup or
sentinel-vector selection, or execute downstream calls. `Startup.Checks`
tests its no-op, copy, presence, state-bit transition, and clear/set behavior,
while binary checks fingerprint the gates, call sites, and field stores in
the original sample.
The keyed map is heterogeneous and lookup-key-dependent: the `tfGenericCharacter`
producer traced below proves one concrete entry path, not the type of every
recipient. This BaseController callback ID `0x79` is a separate dispatch
namespace from Matrix nested selector `0x79`; it does not establish
`PrivateDialog` message semantics for a keyed object. The MandMController
code below remains conditional; the `tfGameProtocolHandler` findings elsewhere
in this document concern a different ReplayReader path.

### Concrete keyed-registry recipient

The Character-state producer at raw `0x943360` calls factory `0x425C90`
(`0x94377C`) and receives its returned pointer in EAX, copied unchanged to
EDI at `0x943781`. The factory requests `0x5AE0` bytes through allocator
`0x12B7FB0` (size at `0x425DD7`, call at `0x425DE2`), calls
`Engine_GenerateCounterId` at `0x425DF7`, and passes its `EDX:EAX` pair to
constructor `0x422E80` at `0x425E08`. The first DWORD is changed to
`(EAX & 0xFFFFFF01) | 1`; the constructor stores it at object `+0x08`, stores
EDX at `+0x0C`, and therefore sets the gate byte `+0x08` to `1`.

The constructor's final primary vptr write is at raw `0x422FEA`, object
offset `0`, with vtable VA `0x1C63998` (raw `.rdata` offset `0x1862598`).
The original binary's RTTI name is `.?AVtfGenericCharacter@@`; its Complete
Object Locator offset is zero. At raw `0x94378B..0x943793`, the producer
pushes the unadjusted EDI pointer, calls the same getter `0x35E700` used by
the callback, moves that exact EAX to ECX, and calls insertion setter
`0x407F00`. The setter uses its `this+0x54` map, reads the object's key at
`+0x08/+0x0C`, and clears the low byte of the first DWORD. Thus this
constructor path inserts a complete `tfGenericCharacter` pointer into the
exact getter-returned registry used by `0x4C9B80`, not merely a same-shaped
map or a type inferred from the fallback offsets.

The insertion path indexes this object by
`(EAX & 0xFFFFFF00, EDX)`. The callback independently looks up
`(message+0x30 & 0xFFFFFF00, message+0x34)` in that same map. The trace proves
the key comparison and both normalizations; it does not prove that the
message bytes are directly copied from `Engine_GenerateCounterId`.

Setter `0x407F00` reaches node allocator helper `0x40C470`; `0x40BBC0`
requests an 0x18-byte node, and `0x40E6C0` stores its key pair and recipient
pointer at node `+0x08/+0x0C/+0x10`. The callback reads that same value slot
at `+0x10`; no pointer adjustment appears between allocation, construction,
insertion, and lookup. Removal helper `0x4088F0` unlinks and passes the node
to `0x12C8D60`, but does not visibly release the recipient pointer stored at
node `+0x10`; pointee ownership/lifetime remains unresolved.

The allocation covers the callback's highest observed recipient offset,
`+0x58A0` (a DWORD extent through `+0x58A4`), and the factory itself writes a
value at `+0x58A0`. This is layout corroboration only; `+0x4CA8`,
`+0x4CB0..+0x4CC4`, `+0x4CFC`, `+0x4D00..+0x4D10`, `+0x46A4`, and `+0x58A0`
remain semantically opaque.

The registry is key-driven and can contain other insertions: a separate
direct path at `0x96D3E2` also calls `0x35E700` and inserts through
`0x407660`; its caller allocates `0x460` bytes at `0x9711D8`. Consequently,
the traced `tfGenericCharacter` producer establishes the concrete recipient
for entries under its generated key, but does not imply that every possible
message key in the shared registry resolves to that class. The
`tfGenericCharacter` state remains separate from the BaseNetController
callback adapter at receiver `+0x2C`; its primary vtable also has setup slot
`+0x20 -> 0x4263C0`. The old `0x420720/0x420780` `ret 8` callback-candidate
assignment remains withdrawn: the actual BaseController `+0x18` callback is
`0x4C9B80`, which returns with `ret 4`.

### Conditional byte-`0x04` adapter code, not an NPC runtime binding

`0x4A17C0` also contains code that allocates `0xB0` bytes at
`0x4A190F` and constructs a `tfLocalCharacter::MandMController` at
`0x4C6360`. Its vtable VA is `0x1C64640` (raw `.rdata` `0x1863240`, RTTI
`.?AVMandMController@tfLocalCharacter@@`); its constructor stores context at
adapter `+0x10` and the keyed receiver at `+0x14`. When the private context
later updates `+0x1C`, it calls `0x4C6490`, which writes that adapter's
unadjusted `this` pointer to the receiver's `+0x2C` at `0x4C64A1`. If
installed, the adapter's vtable slots `+0x14/+0x18` point to
`0x4C7C50/0x4C82E0`.

The switch at `0x4A17F0–0x4A1805` uses the low byte of its argument's
`+0x18` field, subtracts 2, and bounds the result at 5. The table at VA
`0x8A2774` (raw `0x4A1B74`) sends byte `0x04` to `0x4A18EF`, which
leads to that allocation; byte `0x03` instead targets `0x4A1B43`. This
corrects the earlier `0x03` label for this local switch. A nonzero
context `+0x1C` invokes a diagnostic before allocation; if it returns,
allocation still proceeds. A null allocation skips the constructor and passes
zero to `0x4DB2A0` (`0x4A18EF–0x4A1942`).

This is conditional code, not evidence that an NPCController receives this
adapter through the traced registration path. `0x4A17C0` has only the direct
caller `0x426840`; the keyed state factory at `0xAC9350` creates
`tfGenericCharacter` for selector `0x02` and takes its selector `0x03` to
an unsupported-ID path. The relationship between that factory's selector
and this switch's byte is not established. The available path establishes
the BaseController binding but not an NPCController `+0x2C` writer or runtime
adapter identity.

The separate indirect store at raw `0x4A2F07` is still not a controller
binding: it loads a pointer from private-context `+0x20`, follows its `+0x9C`
pointer, and writes the original pointer to that child object's `+0x2C`.
Private-context constructor `0x49EB30` initializes `+0x20` to null at
`0x49EBE9`; no alias from that child destination to either keyed controller
is established.

The optional nested receiver at controller `+0x10` is independent of the
callback adapter at `+0x2C`. Shared constructor helper `0xBCAD70` initializes
nested `+0x10` to null at `0xBCAD91`. Both dispatchers load that field and,
when non-null, call its vtable `+0x04` with `ECX` set to the nested object and
stack arguments `(controller, original message, DWORD at message+0x24)`.
The nested receiver's type and any later non-null writer remain unresolved.
The keyed Character cases themselves do not parse `message+0x28` or other
dialog payload fields, update message-driven application state, or directly
dispatch a numeric UI event.

This keyed path is separate from the conditional zero-low-byte branch in
`0x7FDC60`, which can call the `tfGameProtocolHandler` via callback-context
`+0x08`. The present trace does not show the keyed callback object at receiver
`+0x2C` to be that protocol handler. Parser-object consumers and numeric UI
codes documented elsewhere likewise do not establish reuse by these keyed
receiver cases.

## Parser result path and dialog-message primary vftables

The large dispatcher/parser at raw file offset `0x81CC50` has two direct
callers in the current IDA database. `0x821BA0` calls it at `0x821D87` on its
secondary-dispatch path and returns EAX through its own epilog. The separate
wrapper at `0x821DE0` calls it at `0x821E1E` and likewise returns EAX without
post-call transformation. These are parser-result pass-throughs, not observed
application handlers.

The raw function `0x821BA0` has runtime VA `0xC227A0` under the documented
`.text` mapping (`raw + 0x400C00`). The ReplayReader setup now distinguishes
allocation from callback registration:

- `ReplayReader_Initialize` (`0x65D880`) writes the callback VA into a local
  record at `0x65DAEA` (record `+4`; the selector is `0x4C5F`). The preceding
  `push 0xCC` and call at `0x65DAF2` pass only the allocation size to
  `0x12B7FB0`. That helper delegates to allocator backend `0x12C8A20` and
  returns the allocation or logs failure; it is not the callback registrar.
- The initializer constructs the allocation with `0x7FD670` at `0x65DB3F`.
  The constructor stores `0xC227A0` at object `+0x10` (`0x7FD820`) and
  `0xC1BDB0` at `+0x14`.
- The actual static registration call is `0x65DBD3` to `0xBD6260`, with the
  local record and the object at `[edi+0x54]`. `0xBD6260` copies the record's
  first DWORD to registration-state `+0x18`, its parser pointer from record
  `+4` to state `+0x1C`, and the object pointer to state `+0x20`.
- `0x7FE9F0` separately copies `0xC227A0` into `qword_1EDD1EC` and calls
  `0x7FEB50`; this is another observed state update, not proof of a parser
  invocation.

The registered callback is invoked indirectly in `0xBD6B40`. At raw offset
`0xBD6D29`, the function loads `[this+0x1C]`; the call at `0xBD6D3C` is made
only when that pointer is non-null and the compact type read earlier in the
function is outside the built-in values `1..6` and `9`. The pushes establish
the cdecl arguments `(a4, 0, *(uint16_t *)(a3+4), 0)`: `a4` is the caller's
stream/reader object, the second argument is offset zero, the third is the
message length from the header, and the fourth is a null secondary stream.
This matches `0x821BA0`'s four-argument stream parser shape. The separately
registered context at `this+0x20` is not passed to this parser call.

On a non-null EAX return, `0xBD6B40` constructs a 12-byte record from the
first two DWORDs at `a3` and the returned pointer, then appends it to the
queue at `this+0xB4` via `0xBD8B80`. The queue helper copies the three DWORDs;
no retain/add-reference operation is visible in that insertion. The native
consumer at `0xBD62F0` drains that same `this+0xB4` queue and stages records
in a second queue at `this+0xC8`; the staging call at `0xBD661B` and callback
dispatch at `0xBD66F2–0xBD6710` are later instructions within the worker,
not separate consumer entry points. It reads the stored context from `this+0x20`
at `0xBD66B3`; a null context branches directly to `0xBD6736`, bypassing
both callback dispatch and the following reference-count decrement. With
a non-null context it dispatches through its vtable slots `+4` or `+8`,
selected by the record's byte at `+6`. The observed numeric routing is: byte `1` calls slot `+4`;
byte `2` calls slot `+8` with argument `1`; byte `3` calls slot `+8` with
argument `0`; other values skip these virtual calls. The message-pointer slot
is passed by reference on the callback paths, and the consumer reloads the
possibly updated pointer after dispatch. If the pointer is non-null, it
atomically decrements that pointer's DWORD at `+8`; when the old count is one,
it calls that object's vtable slot `+8` with argument `1`. The null-context
path does not establish how the object is eventually owned or released.
These are numeric routing facts only; no message semantics are inferred from
the tag byte.
For the file-image `tfGameSocketHandler` context vtable at VA `0x1C6D624`,
slot `+4` selects raw `0x7FDBE0`. That function calls an indirect diagnostic
with fixed arguments and returns without explicitly reading or writing its
message-pointer-reference argument. This is a bounded direct-code observation;
the diagnostic's effects and runtime vtable selection are not established.

On the conditional ReplayReader active-callback and fan-out path, these
numeric tags can be carried into a new recipient header: tag 2 supplies
callback argument 1 and tag 3 supplies 0; `0x7FDD75–0x7FDD81` maps those
arguments back to selectors 2 and 3, respectively. `0xBD7460` writes that
selector to the new header byte `+6`, separately from its length WORD at
`+4` and the message discriminator encoded in the payload. This requires
the selected callback, active-mode and fan-out gates; it does not establish
network echo, recipient behavior or runtime execution.

For one concrete secondary route, selector `0x53` in route 2 reaches
`0x81EF1C`, which requests `0x40` bytes and, on non-null allocation, calls
constructor `0xADBAA0`. Its base helper writes 1 to object `+8` at
`0xB0767A`; the derived constructor returns the object pointer. After body
reader `0x83AD90` returns, the case restores that pointer to EAX at
`0x81EF58`. On the registered ReplayReader path, the parser's normal return
preserves EAX and the non-null pointer enters the queued record. This proves
an initial value on this selected path, not its value after all callees or a
general transfer/ownership policy for other message types.
The constructor installs vtable VA `0x1C723C0` at raw `0xADBABD`; its
file-image slot `+8` points to raw `0xADBAF0`, which resets the vptr and calls
allocator-release helper `0x12C8D60` when argument bit 0 is set. Thus if the
worker's reloaded pointer is still this object and its atomic decrement sees
old count 1, the worker's argument 1 selects that release path. The
`0xADBAF0` body does not explicitly read or separately free a serialized
buffer or another owned field; indirect allocator effects and separate
buffer ownership remain unknown. Callback
replacement, other aliases, intervening changes and other message classes'
vtable targets remain unverified.

For this route-2 object, if the keyed callback path is selected, the
discriminator snapshot is `0x53`, and `0x800070` returns a recipient,
`0x800420` takes its default branch and passes the message pointer by value
to that recipient's slot `+4` (`0x800450–0x80046E`,
`0x8005F3–0x80061D`, `0x800697–0x80069B`, `0x8008D3–0x8008D8`).
After the enclosing callback returns, the worker reloads its local pointer
before the decrement (`0xBD6713–0xBD6733`). For the registered
`tfGameSocketHandler` slot-`+8` path, raw `0x7FDC60` saves the pointer-reference
argument and loads its current value into EBX (`0x7FDC69–0x7FDC6E`). Its
dispatch branches pass EBX by value to `0x800420` or `0x81BB90`
(`0x7FDD56–0x7FDD59`, `0x7FDD47–0x7FDD4F`); the function does not write
through the pointer-reference argument. On the route-key-`0x18`, selector-`0x53`
candidate path, handler `0xAEE3F0` also receives the message by value. It
calls an optional observer at receiver `+0x10` through slot `+4` with the
message and its `+0x24` field, then, when receiver `+0x2C` is non-null and
message ID `+0x10` is `0x53`, calls that object's slot `+4` with the message
by value (`0xAEE3FD–0xAEE411`, `0xAEE414–0xAEE45B`). These inspected bodies
have no direct write to the callback's pointer slot or the message
reference-count field `+8`. This bounds the direct candidate path; indirect
callees could still retain aliases or change the count, and other callback
implementations may use the generic by-reference interface differently.
Recipient identity, indirect effects, and runtime delivery remain unknown.

The parser selects route 2 using the low byte of the key supplied to its
constructor: table entries `0x13–0x19` reach `0x81EE63`, and the selected
case passes that key to the base helper that stores it at message
`+0x18/+0x1C` (`0x81CC80–0x81CCA6`, `0x81EF36–0x81EF3D`,
`0xADBAA5–0xADBAB8`, `0xB07688–0xB07691`). For an unchanged key with low
byte `0x18`, the keyed factory's `0x18` case constructs an
`AreaVisualData::LootObjectView` candidate, whose file-image slot `+4`
is raw `0xAEE3F0`. That body can pass the message to an optional observer
at receiver `+0x10`, then, if `+0x2C` is non-null and the current message
ID is `0x53`, to another slot `+4` (`0xAEE3FD–0xAEE45B`).
On the valid-ID path, nonzero receiver `+0x30` additionally calls
`0x322820`, which checks its argument's signed `+0x10` against 2 before
conditionally calling `0x12C2030` (`0xAEE43B–0xAEE452`,
`0x32282D–0x32283D`). The recipient pointer is reloaded afterward;
intervening effects and its live value remain unknown.
The candidate constructor calls base helper `0xBCAD70`, which writes zero
at receiver `+0x10`, then writes zero at `+0x2C` itself
(`0xBCAD91`, `0xAEE274–0xAEE2A2`). Later calls and writes can change
either field. The inspected slot body does not directly retain or copy the
message; neither indirect target nor its ownership effects are established.
The separate `0x35` factory case is not the ordinary unchanged-key
candidate for this route: the parser maps `0x35` to route 6. Existing
registry contents, key changes, creation gates and live identity remain
unknown.

On the inspected framing paths ending at `0xBDA63F` and `0xBDFF61`, the
input to `0xBD6B40` includes an eight-byte header. The little-endian WORD at
header `+4` supplies the payload length, while header byte `+6` is a distinct
byte copied into the queue record and later used for callback routing. The
former path reads the length at `0xBDA5F4` and accesses payload at `+8`; the
latter copies the header at `0xBDFE88–0xBDFE8F` and reads its length at
`0xBDFEBF`. The parsed object's discriminator at `+0x10`, including `0x75`,
is a different field. These observations do not exclude an upstream
convention correlating them, and do not establish all callers' header sources.
Another caller, `0xBD7B00`, requests eight bytes into a stack buffer from the
reader at `this+0x10` (`0xBD7B10–0xBD7B19`) and proceeds only when eight are
returned. If a header read returns any other count, including zero, it
branches directly to the shared epilogue at `0xBD7C07`, sets `AL=1`, and
skips the current header's length read, payload read and dispatch. Earlier
loop iterations may already have dispatched; the caller's interpretation of
`AL` and runtime reasons for a short read remain unknown. A complete header
with a zero payload length is a different case: if the intervening virtual
calls return and the reader passes `0x129FD10`'s validation, the zero-size
read returns zero without entering its copy/refill loop. The comparison at
`0xBD7B5C` accepts it and control reaches `0xBD6B40`; its own callback and
queue gates still apply. If the compact-type gate reaches the registered
ReplayReader parser at raw `0x821BA0` with length zero and the supplied null
fourth argument, `0x821BCB–0x821BD8` returns null before that parser's view
checks or reads. The dispatcher then skips queue insertion
(`0xBD6D4A–0xBD6D6B`). The dispatcher has already read its compact type;
this is not a claim that the entire path reads no bytes. In fact, a zero
length view reaches `0x356F80`'s eight-byte availability check first; its
slot `+8` resolves in the file image to raw `0x3570F0`, which calls the
`MSVCR120!_CxxThrowException` import through thunk `0x159E27A` and has an
`INT3` after it. Thus the zero-length parser result is conditional on
getting past that earlier short-read path and the compact-type gate. Static
C++ metadata for `0xBD6B40` places the read call in try state 2; its single
typed handler covers states 2–5 and matches the thrown type descriptor
`sl::serialize::unpack_exception` at VA `0x1E033E4`. The catch funclet at
raw `0xBD6D9C` returns the continuation VA for raw `0xBD6D6B`, after queue
insertion. This supports a catch-and-cleanup path for that throw, not observed
exception delivery or behavior for other exceptions. The continuation
decrements `[this+0x88]` and calls the `LeaveCriticalSection` import on
`this+0x58`. If it returns normally to `0xBD7B00`, the caller ignores the
dispatcher return, loops only when bit 31 of the wrapped subtraction
`headerDWORD - callerArgument` is set, and otherwise returns with `AL=1`.
On an eight-byte read, the caller
reads a payload using the WORD at buffer `+4`, then passes that same header
buffer to `0xBD6B40` at `0xBD7BE6–0xBD7BF0`.
If the payload read returns a count unequal to that WORD, it also branches
to the `AL=1` epilogue without dispatching that record
(`0xBD7B44–0xBD7B5E`, `0xBD7C07–0xBD7C0F`). On the buffered
reader branch, `0x129FD93–0x129FDB2` copies available bytes to the supplied
destination from the cursor at reader `+4`, then advances that cursor and
decrements the count at `+0`; the read can loop for remaining bytes.
After a complete payload read, `0xBD7B00` forms a 64-bit sum from underlying
reader `+8/+0xC`, adding `+0x50/+0x54` only when `+0x58` is nonzero.
Null or unsupported readers use all ones. It stores the low DWORD at owner
`+0x74` only when the high DWORD equals its sign extension; otherwise it
stores `-1` (`0xBD7B64–0xBD7BCA`). A subsequent null-worker diagnostic may
clobber registers before the dispatcher call; the `+0x74` store precedes it.
The owner's constructor initializes its reader pointer at `+0x10` to zero;
this trace does not identify its later source or the buffer producer. Header
byte `+6` is supplied by the read, not assembled by a visible direct store
in this caller; its ultimate source and any indirect effects remain unknown.
The file-image `DefaultReplayReader` vtable slot `+8` at raw `0x18726C4`
contains VA `0xFD8700`, selecting `0xBD7B00`. A separate wrapper invokes
slot `+4` at `0xBD6130–0xBD6135`; that is not evidence of a slot `+8`
caller.
Constructor `0xBD74E0` stores vtable VA `0x1C73ABC` at object `+0`
(`0xBD751D`). In the `0x3823F0` switch, selector values 1 and 2 reach
`0x382433`; when its string check permits construction and allocation
succeeds, `0x382477` calls that constructor. Its returned pointer is passed
to `0x382970` for storage at the enclosing object's `+0x190`
(`0x382480–0x38248E`, `0x382999–0x38299B`). The same branch loads that
field into `EDI`, jumps to the shared worker construction, and passes `EDI`
as the first argument to `0xBD6060` (`0x382493–0x382499`,
`0x38268C–0x3826B5`); the worker stores it at `+0x24`
(`0xBD6099–0xBD609C`). Thus, if this path constructs a reader and its
pointer and vptr remain unchanged until the conditional call at `0xBD64E5`,
the file-image slot selects `0xBD7B00`. Runtime reachability and intervening
indirect effects remain unknown.
Another worker invokes slot `+8` at `0xBD64E5` when its `+0xB0` byte is zero,
passing the low DWORD returned by unsigned division of
`[worker+0x44]:[worker+0x40]` by 1000 (`0xBD64BC–0xBD64E5`).
On one construction path the worker is supplied a `0xBDFBC0` wrapper whose
file-image vtable slot `+8` selects `0xBDFDA0`, not `0xBD7B00`
(`0x382662–0x3826B5`, `0xBD6099–0xBD609C`). This conditional path does
not supply the `+0x190` reader directly. The wrapper's own slot `+8` eventually
loads its `+8` pointer and calls that object's slot `+8` at
`0xBE0087–0xBE008F`; the particular wrapper construction passes the enclosing
object's `+0x1A4`, not `+0x190` (`0x382662–0x38266A`). This does not
establish that those fields hold distinct objects at runtime, or prove any
forwarded target. No explicit argument push immediately precedes this indirect
call. In the empty-list branch (`0xBDFDD0–0xBDFDD6`) it goes directly there
after the prologue: assuming ordinary entry and no intervening stack mutation,
the top stack DWORD is the value pushed at `0xBDFDBE`, not the wrapper's
incoming stack argument. One separately documented interface target,
`0xBE1600`, takes no explicit stack argument and returns with plain `ret`;
`0xBD7B00` instead reads `[EBP+8]` and returns with `ret 4`. These are
different call shapes, not evidence that the wrapper calls `0xBD7B00`.
Live vptr selection and other callers remain unknown.

The `DefaultReplayReader` vtable's slot `+4` selects `0xBD7710`, which
assigns its `+0x10` reader from `0x129EF10`: first using the stored path and
`"rb"`, then, on a null result, a `"%s.nsr"` fallback. The opener's selected
branch calls the import slot for `MSVCR120!_open` and stores its result in
the underlying reader's `+0x14`; refill helper `0x129F800` calls the `MSVCR120!_read` import
slot with that value. These are static import identities, not observed live
targets or filesystem results. A non-null primary open skips the `.nsr`
open; later validation failure does not retry it. A separate conditional
path may instead open formatted `"%s.index"` and then `"%si"` names into
outer `DefaultReplayReader+0x14` (`0xBD798A–0xBD7A46`); those opens do not change the
failed validation status. After a successful open, `0xBD7710` requires
two 24-byte reads, the first beginning with `NSRD` and a DWORD value 5 at
object `+0x34`; additional conditional reads and a seek-result check also
affect the returned `AL` (`0xBD7837–0xBD790C`). On the validation-failure
path it calls a type-selected cleanup helper, clears `+0x10`, and returns
false; two null open results likewise return false (`0xBD7933–0xBD7986`,
`0xBD7ADE`). If worker constructor `0xBD6060` receives false from its
reader's slot `+4`, it sets worker byte `+0x8D` under a critical section
and still returns the worker pointer (`0xBD6130–0xBD6173`).
Failed initial reads or header comparisons clear the status, but do not
immediately skip all later operations: when reader `+0x3C` is nonzero,
two embedded-object virtual calls precede the status test, and the seek
using reader `+0x44` is attempted even when the status is already false
(`0xBD7871–0xBD7894`, `0xBD78E3–0xBD790E`). Their inputs after a short
read are not established. After cleanup or both failed opens, control can
still enter the separately gated auxiliary-open path before passing the
status to `0xBD6A80` (`0xBD7933–0xBD798E`, `0xBD7A82–0xBD7A8D`).
Constructor `0xBD74E0` installs vtable VA `0x1C80CC4` at embedded object
`+0x60` (`0xBD753C`). If retained at those calls, file-image slots `+0x14`
and `+0x1C` select `0x12CBA00` and `0x12CBAC0`, respectively. They call
`0x12CBCB0` with `(0, 0)` and `(reader+0x3C, 1)` respectively
(`0x12CBA00–0x12CBA09`, `0x12CBAC0–0x12CBACE`, raw table
`0x187F8C4`). This is conditional static dispatch; allocation outcome,
live vptr and values after a partial read remain unknown.
The first 24-byte block is stored at reader `+0x30`: its DWORDs at
relative `+0` and `+4` are compared to `NSRD` and 5, respectively. If
relative `+0xC` is nonzero, the code passes relative `+8` to a seek helper
and uses `+0xC` as a read length; it later passes relative `+0x14` to
that helper (`0xBD7873–0xBD7908`). Both inputs are sign-extended; the
subsequent checks require the returned high DWORD to equal the low DWORD's
sign extension and reject `-1`, not equality to the requested position.
The helper has a conditional branch calling the `_lseeki64` import with
origin 1 (`0x129F39F–0x129F3BD`); other helper paths do not establish an
OS seek. The second 24-byte block is stored at
reader `+0x18` and passed to the worker helper below. Apart from these
uses, the fields' format meanings and actual data remain unknown.
Reader teardown `0xBD75C0` independently tests outer `+0x10` then `+0x14`,
calling `0x12A0100` for a child marker `+0x10 == 0x1C4F` and `0x12A0A60`
otherwise (`0xBD75FA–0xBD762D`). It does not compare the two outer pointers
or clear them in that sequence. If they alias, effects of the first call
may affect the second; actual aliasing, lifetime and helper effects remain
unproved, so this is not evidence of a repeated-close defect.
Helper `0xBD7E10` selects outer `+0x14` if non-null; otherwise it selects
outer `+0x10` only when outer `+0x40` is nonzero
(`0xBD7E1C–0xBD7E2D`). It requests a seek to zero for a distinct auxiliary
reader, or to the sign-extended outer `+0x40` for the primary reader,
then checks for a sign-extended result other than `-1`, a 24-byte read into
outer `+0x48`, `NSRI`, and DWORD 5 (`0xBD7E2F–0xBD7E7B`). Failure goes
through a logging call, and on normal return the helper still returns the
selected pointer, not a validation boolean (`0xBD7E7D–0xBD7E97`). This
does not establish a successful runtime read or additional format semantics.
The requested block spans outer `+0x48` through `+0x5F`, including the
DWORDs at `+0x58` and `+0x5C`; a failed seek skips the read entirely, while
a short read does not establish complete new values for those DWORDs
(`0xBD7E4D–0xBD7E6C`). The subsequent caller can nevertheless use them
after the helper returns its selected pointer.
Caller `0xBD7C20` requires outer `+0x10` and a non-null selected pointer,
but does not receive a separate validation status. It derives a bounded
index using its argument and outer `+0x28` and `+0x58`, then requests a
seek to the sign-extended DWORD `outer+0x5C + index*4` and reads four bytes
from the selected reader (`0xBD7C2E–0xBD7CD1`). It passes that DWORD in
`EDX` with outer `+0x10` in `ECX` to `0x129F4C0`, which sign-extends the
DWORD and calls the seek helper. If the returned low DWORD is not `-1`,
the caller invokes `0xBD5F50` and returns true
(`0xBD7CD3–0xBD7D1E`, `0x129F4C0–0x129F4F0`). The field meanings,
indirect effects, data contents and actual seek outcomes remain unknown.
More precisely, treat the argument `X`, outer `+0x28` as `D`, and outer
`+0x58` as `N` as unsigned DWORDs. If `D` or `N` is zero, the index is
zero. Otherwise it is the smaller of `N-1` and `(X-min(X,D))/D` using
unsigned integer division (`0xBD7C65–0xBD7C8C`). Thus `N=1` gives zero;
for `N>1`, the index reaches its cap when `X` reaches `N*D`, provided
that mathematical threshold fits in a DWORD. The later multiplication
and address arithmetic retain their low 32 bits. These calculations do not
establish field units, table validity or successful reads.
If the initial seek result fails its sign-extension/sentinel checks, or
the four-byte read returns anything other than four, the caller logs and
returns false without invoking `0x129F4C0` or `0xBD5F50`
(`0xBD7CA3–0xBD7CD1`, `0xBD7D21–0xBD7D40`). A later `-1` from
`0x129F4C0` also logs and returns false before `0xBD5F50`
(`0xBD7CE3–0xBD7D06`), assuming the logging call returns normally.
In this method a null primary reader returns false directly; a null
selection, a failed index lookup, or a failed primary seek each have
separate diagnostic paths before returning false
(`0xBD7C2E–0xBD7C62`, `0xBD7CAD–0xBD7D40`). File-image diagnostic strings
label the supplied argument as `playback time` and the computed index as
`keyframe`; these labels do not establish units, file semantics or live
outcomes.
The 24-byte read into outer `+0x48` spans outer `+0x58` and `+0x5C`
(relative offsets `+0x10` and `+0x14`); a full read supplies their bytes.
Likewise, the earlier 24-byte read into outer `+0x18` spans `+0x28`.
Short reads can leave only part of a destination updated; file contents
and field meanings are unobserved.
At `0xBD7D09–0xBD7D11` the caller passes the product of the bounded index
and outer `+0x28`, and the original argument, to `0xBD5F50`. That helper
loads outer `+4`, enters its `+0x58` critical section, stores those two
values at inner `+0xA8` and `+0xAC`, clears `+0xB1`, and sets `+0xB0`
(`0xBD5F75–0xBD5FB4`). The preceding pushed `ECX` value is not read by
this helper; live object identity, state effects in callees and meanings
of these fields remain unknown.
Another reader method, `0xBD7D50`, calls `0xBD7E10`; on a non-null
selection it invokes its own vtable slot `+0xC` with `(outer+0x58 - 1) *
outer+0x28` when `+0x58` is nonzero, or zero otherwise
(`0xBD7D53–0xBD7D86`). The `DefaultReplayReader` file-image vtable VA
`0x1C73ABC` selects `0xBD7C20` at that slot (raw table `0x18726BC`).
The multiplication retains only the low 32 bits; after either slot call,
`0xBD7D50` returns without replacing its result. Live vptr selection and
file-derived values remain unknown.
Separately, constructor `0xBD7EA0` initializes another object's 24-byte
block at `+0x44` with `NSRI`, DWORD 5, and four zero DWORDs
(`0xBD7FF0–0xBD8013`). In `0xBD8480`, if its `+0x10` handle is non-null
and byte `+0x60` is zero, it copies object `+0x5C` into block `+0x54`,
calls an imported positioning routine with zero offset and origin, and
passes the block and lengths 1 and 24 to an imported write routine
(`0xBD848F–0xBD84C7`). It logs a non-24 result under a conditional log
gate, proceeds to another positioning call and flush, sets `+0x60`, and
returns true (`0xBD84C9–0xBD8509`). The block's initial signature, version
and size match the reader's checked shape, but no live file, successful
write, producer-to-reader pairing or other field semantics are established.
The positioning calls' return values and `fflush` result are not checked;
assuming calls return normally, even a short header write reaches the second
seek, flush and `+0x60 = 1`. If `+0x60` was already nonzero, the header
write and seeks are skipped but the flush and assignment still occur. A null
`+0x10` skips those operations and returns true without setting the byte
(`0xBD8492–0xBD8509`). The preceding call on writer `+0xC`, when non-null,
also has its return ignored (`0xBD8483–0xBD848F`).
Writer method `0xBD8260` sets the `NSRD` block's relative `+8` to `0x30`,
relative `+0xC` to the return of its embedded object's slot `+0xC`, and
relative `+0x14` to that return plus `0x30`. With writer `+0xC` non-null,
it attempts 24-byte writes of the block and the supplied argument, followed
by a conditional write whose length is the slot result
(`0xBD826E–0xBD82DD`). The reader checks the same `NSRD`/5 prefix and
uses the corresponding relative `+8`, `+0xC` and `+0x14` fields as seek
or read inputs, but actual writer-to-reader pairing, indirect effects and
successful I/O are unobserved.
If any primary `0x12A0660` write returns a count unequal to its requested
length, the writer calls a type-selected cleanup helper, clears `+0xC`,
logs and clears its success flag; a null `+0xC` also clears the flag. In
either case it still prepares the `NSRI` block and, if `+0x10` is non-null,
attempts its 24-byte `fwrite`. A short result closes and clears `+0x10`
and returns false; a full result returns the earlier primary success flag
(`0xBD8288–0xBD837D`). These paths assume helpers and diagnostics return.
Writer constructor `0xBD7EA0` installs embedded-object vtable VA
`0x1C80CC4` at writer `+0x14` (`0xBD7F50`). Its file-image slot `+0xC`
selects raw `0x12CB9C0`, which returns zero if `[ECX+4]` is null, otherwise
the DWORD at `[[ECX+4]+0xC]` (`0x12CB9C0–0x12CB9CD`, raw table
`0x187F8C4`). If that vptr remains selected, the `0xBD8260` call therefore
uses writer `+0x18` and its pointed-to `+0xC`. Live vptr, pointer and
returned value are unknown.
Before that call, the constructor zeroes writer `+0x18/+0x1C` and passes
the second constructor argument's `+4/+8` pair to `0x12CC430`, which
copies it into those fields and atomically increments the second member's
`+4` count when non-null (`0xBD7F44–0xBD7F68`,
`0x12CC430–0x12CC49A`). The helper also has a conditional old-control
release path; the constructor's directly zeroed old control bypasses it
if the immediately preceding operations complete normally. Pointer
identity, lifetime and runtime contents remain unresolved.
The same method sets writer `+0x58` to 24 and `+0x54`
to `-1`, then, if its `+0x10` stream is non-null, passes the 24-byte
block at `+0x44` to `fwrite` (`0xBD8319–0xBD8343`). The later
`0xBD8480` path does not itself assign `+0x58`; prior calls or intervening
effects determine its value at that point. The writer constructor stores
file-image vtable VA `0x1C73ADC`, whose slot `+4` selects `0xBD8260`
(`0xBD7ECD–0xBD7EE6`, raw vtable `0x18726DC`); a live indirect caller is
not established.
Writer method `0xBD8380` obtains a 64-bit helper result from object `+0xC`,
places its low DWORD in a local if its high DWORD is the low DWORD's sign
extension, otherwise stores `-1`, and passes that four-byte local to
`fwrite` as one item. On an item-count return of 1 it increments writer
`+0x5C` and clears `+0x60` (`0xBD8396–0xBD83DD`). A failed write logs,
calls a separate imported routine, clears writer `+0x10`, and returns 1;
a null initial handle returns 0 (`0xBD8387–0xBD8393`,
`0xBD83E0–0xBD840B`). This is static control flow, not proof of completed
I/O or a writer-to-reader pairing.
The called helper `0x129F500` returns all ones for a null object or a
`+0x10` value other than `0x1C4F` or `0x79B1`. Otherwise it returns the
64-bit pair at object `+8/+0xC`, adding object `+0x50/+0x54` only when
object `+0x58` is nonzero (`0x129F500–0x129F55C`). The writer can pass
the resulting `-1` DWORD to `fwrite`; it does not reject that sentinel
before the call (`0xBD839A–0xBD83C1`). If that write reports one item, the
counter increment and `+0x60` clear still occur even for the sentinel; the
four-byte local is written in the x86 little-endian memory representation.
In `0xBD62F0`, after the earlier state gates, worker `+0xB0` nonzero
enters a loop that locks worker `+0x58`, copies `+0xA8` and `+0xAC`,
captures and clears `+0xB0`, and unlocks (`0xBD645A–0xBD649C`). If the
captured byte is nonzero it calls `0xBD69C0` with the copied `+0xA8` and
`+0xAC` values, then clears its local incoming argument; it rechecks
`+0xB0` for another iteration (`0xBD64A2–0xBD64C9`). The initial and
loop rechecks are outside that lock, and indirect effects, concurrent
updates and runtime scheduling are not established by this static trace.
In `0xBD69C0`, the first copied value is conditionally passed to context
slot `+8`; the routine then calls `0xBD6910`, combines the unsigned product
of that value and 1000 with worker `+8/+0xC`, and stores the result at
worker `+0x38/+0x3C` and `+0x40/+0x44` (`0xBD69DB–0xBD6A1E`). From two
division-helper results and the second copied value it forms a wrapping
32-bit difference; if its sign bit is clear, it calls `0xBD62F0` with
that difference multiplied by 1000 and a null second argument
(`0xBD6A21–0xBD6A4B`). It subsequently conditionally calls context slot
`+0xC` (`0xBD6A61–0xBD6A70`). These are conditional static operations;
reentrant callback targets, intervening state and runtime results are
unresolved.
For the LookingGlass subobject's file-image vtable VA `0x1C6786C`, slots
`+8` and `+0xC` select raw `0x65E940` and `0x65EB80`, respectively.
Candidate `0x65E940` checks subobject `+0x1330` and its source's `+0x18C`,
then loads that worker pointer after diagnostic paths
(`0x65E94C–0x65E9B0`). Those checks do not prove the diagnostic call
returns or prevents subsequent access. Live vptr selection and callback
effects remain unobserved.
Candidate slot `+0xC`, raw `0x65EB80`, tests subobject byte `+0x1352`:
nonzero branches directly to the return without clearing it; zero sets it
to 1, follows conditional indirect and direct calls, and clears it on the
normal path (`0x65EB92–0x65EB9F`, `0x65ECA0–0x65ECAD`). In one conditional
loop it calls owner vtable slots `+8` and `+0xC` with a value derived from
a global DWORD multiplied by 1000 (`0x65EBA6–0x65EC21`). The candidate
does not directly read its incoming stack argument in this routine; live
dispatch, global values, indirect effects and loop termination are unknown.
The LookingGlass primary file-image vtable VA `0x1C6781C` selects
`0x65C1F0` and `0x65C360` for owner slots `+8` and `+0xC`, respectively
(raw vtable `0x186641C`). If both candidate vtables are selected and the
loop reaches slot `+8`, it can reenter the direct worker call described
above. Worker identity, intervening state, actual recursion and runtime
termination are not established.
The worker's `+0xB0` is cleared before `0xBD69C0` and rechecked after it
returns, while candidate `0x65EB80` sets subobject `+0x1352` before the
owner-slot calls and skips its body on a nonzero entry. These distinct
checks do not establish mutual exclusion or rule out reentry via other
paths (`0xBD645A–0xBD64C9`, `0x65EB92–0x65EBFE`).
Before returning, `0xBD7710` passes its validation-status byte and
`reader+0x18` to worker helper `0xBD6A80` (`0xBD7877`, `0xBD7A82–0xBD7A8D`).
After the header-pointer push, the status DWORD is read from the shifted
stack position; the helper tests only its low byte. Under its lock, nonzero
copies 24 bytes to worker `+0x90` and sets `+0x8E`; zero sets `+0x8D`
without that copy (`0xBD6A80–0xBD6AEC`).
When worker `+0x8E` is nonzero, `0xBD62F0` copies 24 staged bytes from
`+0x90..+0xA7` to `+0..+0x17`, sets `+0x8C` to 1 and clears `+0x8E`
(`0xBD631E–0xBD6366`), subject to intervening calls returning. After the
earlier callback and `+0x8D` checks, zero `+0x8C` calls the object at
worker `+0x24` slot `+0x18`, writes zero to the optional output pointer
and returns `AL=1`, assuming the call returns (`0xBD6401–0xBD6423`,
`0xBD6844–0xBD6858`). Nonzero passes this gate, not necessarily later queue
conditions. The byte's semantics, other writers and live callback effects
remain unknown.
If the previously traced reader or wrapper construction path still supplies
worker `+0x24` with its original vptr at that call, their file-image slot
`+0x18` entries select different targets: `DefaultReplayReader` table raw
`0x18726D4` contains VA `0xFD89C0` (raw `0xBD7DC0`), and the wrapper
table raw `0x18728D8` contains VA `0xFE0D00` (raw `0xBE0100`). The latter
forwards to slot `+8` of wrapper `+8` without explicit null checks; its
nested target is unresolved. The former returns `AL=0` when reader `+0x0C`
is zero. Otherwise it calls the `timeGetTime` import and tests the sign bit
of the wrapping DWORD expression `reader+0x70 - tick + 0x1F4`. If set, it
stores the tick at `+0x70` and calls `0x129F6C0` for each nonnull pointer
at `+0x10` and `+0x14`, then returns `AL=1` if calls return
(`0xBD7DC0–0xBD7E04`). These are conditional file-image candidates, not
proof of the live receiver or any runtime timing or cleanup effects.
When the sign bit is clear, that reader also returns `AL=1` without the
tick store or cleanup calls; the worker does not test the slot return.
Helper `0x129F6C0` returns without its later stores unless child `+0x10`
is `0x1C4F` or `0x79B1`. The former clears `+0x40/+0x44`. Both accepted
values clear `+0x5C`; for nonnull `+0x60`, they call the file-image `free`
import unless `+0x5C` equals `-4`, then clear `+0x60` on normal continuation
(`0x129F6C7–0x129F712`). Child identity, aliasing and runtime effects remain
unknown.
If a later `0xBD62F0` invocation reaches the `+0x8D` check with that byte
nonzero, it conditionally calls context slot `+4` with zero, sets worker
`+0x54`, and returns `AL=0` before the reader slot `+8` call
(`0xBD63C5–0xBD63FE`). An earlier `+0x8E` path can invoke a different
callback and return before this check; intervening state changes and live
execution remain unknown.
On the `+0x8E` path, the slot `+4` call with argument 1 requires nonnull
worker `+0x28` and zero worker byte `+0x2C`; the worker sets that byte to 1
before the indirect call. A zero `AL` returns through the `+0x54`-setting
tail without reaching the `+0x8D` check. A skipped call or nonzero `AL`
reaches that check (`0xBD6395–0xBD63E6`). The byte's meaning, its other
writers and the runtime callback target remain unresolved.
One direct caller, `0x65C1F0`, checks owner `+0x1334`, loads source
`+0x18C`, and if both are non-null invokes `0xBD62F0` with that worker,
the caller's stack argument and its address (`0x65C21F–0x65C245`).
When the call returns false it branches past the immediate worker-field
reads (`0x65C24A–0x65C25F`). This static callsite does not establish that
the callback or cleanup paths execute or return at runtime.
On that false branch the subsequent instructions call owner vtable slot
`+0x24` and use its returned pointer, then may use owner `+0x54` before
returning (`0x65C2AC–0x65C35B`). They do not directly reload the saved
worker or source fields, but indirect and other callee effects are unknown.
Both paths use slot `+4` of worker `+0x28`: the earlier path supplies 1
and tests `AL`, while the failure path supplies 0 and does not test the
result (`0xBD6395–0xBD63E3`). The source constructor stores its first
argument at source `+4` before calling `0x3823F0`
(`0x381A41–0x381A4B`, `0x381AD7–0x381AE0`); the worker construction
passes that field to worker `+0x28`. One caller supplies its LookingGlass
object's `+4` GameInterface subobject (`0x65D7B6–0x65D7BF`), whose
file-image vtable VA `0x1C6786C` selects `0x65E870` at slot `+4`.
This is a conditional static route, not proof of live vptr selection.
The separate `tfGameSocketHandler` candidate at `0x7FDBE0` has no proven
connection to this worker context.
For the LookingGlass file-image candidate, `0x65E870` interprets `ECX`
as the `+4` subobject, clears byte `[ECX+0x1351]`, and, for a nonzero
argument, calls `0x65D880` with `ECX-4`; a nonzero `AL` returns 1.
Argument zero or an initialization failure reaches `0x65E4B0` with `ECX-4`
and then returns 0 (`0x65E896–0x65E92E`). That helper clears the owner
field `+0x1334` and, if its prior value was non-null, calls `0x381C80`
and `0x12C8D60` (`0x65E4B9–0x65E4D7`). Intervening cleanup effects and
live callback selection remain unresolved.
After construction, the source stores the returned worker at `+0x18C`
before the LookingGlass caller publishes that source at owner `+0x1334`
(`0x3826B5–0x3826F0`, `0x65D7BF–0x65D7FA`). Source cleanup `0x381C80`
first calls `0x382760`, which clears source `+0x18C` and, if non-null,
calls worker teardown `0xBD6180` and release helper `0x12C8D60`
(`0x381CB3`, `0x382764–0x382781`). Therefore, if the callback candidate
is selected and owner `+0x1334` and source `+0x18C` still identify the
source and executing worker, cleanup can reach that worker before the
callback returns to `0xBD62F0`; if the calls return normally, it then
writes worker `+0x54`.
Actual aliasing, intervening calls, reclamation and runtime reachability
are unobserved; this is not a demonstrated runtime defect.
Worker teardown first calls `0xBD6910`, which traverses a range associated
with worker `+0xB4`, decrements selected reference counts atomically, and
conditionally calls an indirect slot `+8` before clearing queue storage
(`0xBD61B1`, `0xBD6922–0xBD6990`). If those calls return, teardown clears
`[worker+0x24]+4`, cleans storage at worker `+0xC8` and `+0xB4`, and calls
the `DeleteCriticalSection` import for worker `+0x58`
(`0xBD61B6–0xBD6247`). The release helper used along this route can
conditionally call `EnterCriticalSection` (`0x12C8D66–0x12C8D82`).
Blocking or other effects of indirect calls and release operations remain
unknown; the static route does not establish that cleanup returns.
When at least two buffered input bytes begin
`1F 8B`, `0x129FA0F–0x129FA2B` selects reader mode 2. That mode calls the
internal processor `0x129D090` through `0x129FA90`, which publishes its
output count and cursor at `0x129FB06–0x129FB13`. This supports a
gzip-aware decoding path, but its full format and runtime success are not
established; the header need not equal raw resource bytes.
In that decoder, a matched `0x8B1F` header enters a path that rejects
compression method other than 8 and reserved flag bits
(`0x129D2ED–0x129D30E`). Later comparisons at `0x129E5BC` and `0x129E62A`
set error state on mismatches labelled `incorrect data check` and `incorrect
length check`. These checks are consistent with a gzip trailer, but do not
establish complete format conformance or a successful decode.

The ReplayReader context type and primary vtable are now identified from the
registration path. At `0x65DB3F`, `ReplayReader_Initialize` calls constructor
`0x7FD670`; the return in EAX is copied to ESI and stored directly at
`[edi+0x54]` (`0x65DB44`, `0x65DB75`). The later registration call at
`0x65DBD3` passes that same field, and `0xBD6260` copies its third argument
to registration-state `+0x20`. The context therefore points to the
constructor-returned object start, not an adjusted secondary-interface
pointer: its vptr is written at object `+0`, and the vtable's RTTI Complete
Object Locator has object offset `0`. The constructor initializes the mode
byte at `+0x18` to zero and stores the parser callback address at `+0x10`; `ReplayReader_Initialize`
sets that mode byte to `1` at `0x65DBC5`, before registering the context.

The vptr is VA `0x1C6D624` (file offset `0x186C224` via the `.rdata` section
mapping, raw-to-VA delta `0x401400`). Its Complete Object Locator is VA
`0x1CBF794` (raw `0x18BE394`); its type descriptor pointer at `+0x0C` is VA
`0x1E239BC` (raw `0x1A21DBC`) and resolves to `.?AVtfGameSocketHandler@@`.
The primary table's slot `+4` is VA `0xBFE7E0`
(raw `0x7FDBE0` under the `.text` delta `0x400C00`): this method logs through
`dword_1C15EA0` and returns with `ret 4`; it does not read or replace the
message-pointer argument. Slot `+8` is VA `0xBFE800` (raw `0x7FDC00`).
That method tests context byte `+0x18`: while zero, it passes the parsed
message's byte at `+0x18` to `0x809D20` and logs the resulting label along
with message fields `+0x0C` and `+0x10`; when nonzero, it calls
`0x7FDC60` with the message-pointer reference and selector argument.

For registered mode, raw `0x7FDC60` first tests message byte `+0x18`. If it is
nonzero, it calls `0x800420`; if zero, it compares message DWORD `+0x10` with
`dword_1DFC030`. Equality takes the existing nested-message path: it iterates
the 16-bit range at message `+0x38` with count at `+0x3A`, parses children
through `0xBCA850`, recurses through `0x7FDC60`, and releases a returned child
through its vtable slot `+8` if the reference count reaches zero. For a
nonmatching discriminator, `0x81BB90` is called only when callback-context
field `+8` is non-null; this remains conditional on the earlier `+0x18`
low-byte test being zero.
The nested endpoint is the 16-bit sum of fields `+0x38` and `+0x3A`,
and the loop tests cursor equality with that endpoint (`0x7FDC9D–0x7FDCB6`,
`0x7FDD24–0x7FDD2E`). The slot `+8` entry supplies initial depth 0;
after a non-null child is parsed, signed depth below 10 recurses with depth
plus one, while depth 10 or higher logs instead and still decrements the
child's count (`0x7FDCD1–0x7FDD21`). These checks do not prove termination
for malformed records or establish the indirect reader's bounds behavior.
When the initial cursor equals the endpoint, or the loop later reaches that
equality, `0x7FDD30–0x7FDD44` copies the DWORD reached through global slot
VA `0x1E608FC` at `+0x3C` into context `+0xC8` and returns; this path does
not rejoin the later fan-out gate at `0x7FDD5E`. The parser receives the
address of the cursor local, so its value after the call is not necessarily
the initial cursor, even when the child result is null.
At `0x7FDCC0–0x7FDCCC`, the nested caller passes the address of context
`+0x0C` to `0xBCA850`. When header bit `0x20` is clear, the parser's optional
callback branch reads the function pointer at that address `+4`
(`0xBCAB9B–0xBCABB4`). The context constructor stores VA `0xC227A0`
(raw `0x821BA0`) at context `+0x10` (`0x7FD820`), making it a file-image
target candidate if the field is unchanged. This is a direct function-pointer
field, not a dereferenced vtable; actual branch and target are unobserved.
On the non-null callback-context branch, the indirect call's EAX is copied
to EBX and the unconditional jump at `0xBCABB9` bypasses the separate
reader-adaptation path. After normal cleanup, `0xBCAD2B` returns EBX in
EAX; the caller tests that returned value before the depth gate and possible
recursion (`0x7FDCD1–0x7FDCFF`). Cleanup calls, exceptional paths, returned
object validity and ownership remain unresolved.
The setter at `0x7FE9F0` returns immediately when the requested selector
equals context WORD `+0x0C`; if different, it accepts `0x4C5F` and copies
a configured pair over context `+0x0C/+0x10`, with parser VA `0xC227A0`
(`0x7FEA17–0x7FEA4B`). This conditional write does not exclude other
indirect changes.
On the candidate `0x821BA0` route, the previously documented compact-code
dispatch can reach factories `0xBC9B80` and `0xBC9DB0`. Their base helpers
write 1 at object `+8` (`0xBCB0CE`, `0xBCB18D`), before subsequent
factory operations. This is an initial value on those paths, not proof of
the count at the nested walker's later decrement.

The child parser reloads the full parent `+0x3A` extent for each call and
writes the next cursor as a WORD using the initial cursor, decoded length,
and reader-consumed byte count (`0xBCA88B–0xBCA8B5`,
`0xBCA9AD–0xBCA9BE`). The outer equality test does not itself enforce the
remaining extent. Indirect reads and failure paths may affect actual behavior,
so no runtime overshoot or termination outcome is asserted.
Static C++ exception metadata for `0xBCA850` associates states 0–9 with a
typed `sl::serialize::unpack_exception` handler at raw `0xBCACE7`, not a
catch-all. If this handler runs, it writes the wrapped endpoint to the cursor
only when the cursor pointer is non-null and its WORD still equals the initial
cursor; otherwise it leaves the cursor unchanged (`0xBCAD04–0xBCAD1F`).
The handler returns continuation raw `0xBCAD28`. Matching throws, indirect
effects and actual exception delivery are unobserved.
The local header view is initialized with vtable VA `0x1C62124`; its file-image
slot `+8` selects raw `0x3570F0`. The first header-byte shortfall calls that
slot at `0xBCA905` in EH state 3, and the second-byte shortfall calls
the view's slot `+8` at `0xBCA958`. If that vptr remains unchanged, the
target invokes `_CxxThrowException` with the same `unpack_exception` type
described above. State 3 falls within this handler's try range, but actual
shortfalls, vptr changes and exception delivery are unobserved.
Both header shortfall sites precede the normal cursor store at `0xBCA9BE`.
If a matching throw reaches this handler and the cursor remains equal to its
initial value, the handler sets it to the outer endpoint; on return the
outer equality test exits that walk. Indirect effects and actual catch
delivery remain unknown.
If child header bit `0x40` is set, `0xBCA850` calls `0x800C40`; on a
nonzero return it selects that helper's output reader, and on zero it retains
the original reader (`0xBCA9CC–0xBCAA48`). The helper reaches `0x129D090`,
which includes conditional `0x8B1F` signature checks; this establishes a
gzip-related code path, not successful decoding or the encoding of every
flagged child. The cursor update precedes this helper.
The writer at `0xBC9E90` emits the same bounded header shape: lengths up
to `0x1F` use one byte; lengths through `0x1FFF` use a first byte with
bit `0x80` and high length bits followed by the low byte. With a non-null
optional callback and nonzero input length, a nonzero callback result selects
its output blob and sets bit `0x40` (`0xBC9F69–0xBC9FA8`); otherwise the
original input is used. Values above `0x1FFF` enter a diagnostic path that
continues if it returns. Matching encoding is static evidence, not proof
that a particular child was produced by this writer or that callback output
is valid gzip data.
Writer `0xBC9E90` derives bit `0x20` from the low byte of its sixth
argument (`0xBC9F59–0xBC9F66`); call sites `0xBCA2D4` and `0xBCA4C0`
pass zero, while `0xBCA5DE` passes one. In the reader, set bit `0x20`
selects the branch that conditionally calls `0xBC9DB0`
(`0xBCAB61–0xBCAB96`); it is distinct from the clear-bit callback path.
These call-site values and matching grammar do not establish runtime pairing.
Caller `0xBCA0F0` builds a temporary input for `0xBC9E90`. With its separate
callback absent, it writes an eight-byte value and compact code; a nonzero
callback result skips those explicit writes. A zero result calls
`_CxxThrowException`, rather than taking an ordinary fallback
(`0xBCA1B3–0xBCA1F9`). On either normal path, a non-null source at
`[EBP+0x10]` is appended with length `[EBP+0x14]`
(`0xBCA201–0xBCA20D`, helper `0x336CA0`). Callback output, source ownership
and exception delivery remain unknown.
The throw uses TypeDescriptor VA `0x1E033B8`
(`sl::serialize::pack_exception`); static C++ EH metadata covers this call
in state 3 with a matching typed handler at `0xBCA2F9`. Its continuation
`0xBCA31C` destroys the temporary writer and returns `AL=0`, rather than
resuming the explicit prefix writes. This is a static exception path, not
observed delivery or a catch-all.
Before invoking its optional transform, `0xBC9E90` compares the 32-bit sum
of a virtual-call result, 2, and the original input length against its limit,
returning `AL=0` when the unsigned comparison exceeds it
(`0xBC9EC0–0xBC9EEB`). The additions have no visible overflow check and
the selected callback output length is loaded later. This preliminary
comparison alone therefore does not establish a bound on transformed output
or rule out wraparound; downstream writer checks remain separate.
The later writer constructed by `0x12ED760` stores the supplied limit at
`+0x18`. Its file-image growth slot selects `0x12ED9B0`, which, for a
nonzero limit, compares the 32-bit sum of writer `+0x14` and requested
growth against that limit and throws `pack_exception` if greater
(`0x12ED9D5–0x12ED9EC`, `0x12EDA7D–0x12EDA8A`). Finalizer `0x12ED900`
also compares cursor-minus-base against a nonzero limit, throwing if greater,
after calling the underlying object's slot `+0x1C`
(`0x12ED91A–0x12ED94C`). These checks are distinct from the preliminary
comparison; indirect effects, overflow and actual exception delivery remain
unresolved. The header writes, body append and finalizer call occur in EH
state 2 (`0xBC9F55`, `0xBCA033–0xBCA054`). The writer's try record covers
states 0–3 and has a typed `sl::serialize::pack_exception` handler:
FuncInfo VA `0x1D57B68`, try record raw `0x19567B4`, handler record raw
`0x19567C8`, and TypeDescriptor VA `0x1E033B8`. The downstream limit throw
sites use the same type. The handler at raw `0xBCA0C4` returns continuation
VA `0xFCAC98` (raw `0xBCA098`), where the outer object's slot `+0x0C`
result is stored as a WORD at `+0x3A` before returning `AL=1`
(`0xBCA098–0xBCA0C1`). This is conditional static EH control flow, not
evidence that a throw, catch, completed write, or delivery occurred.
Sibling caller `0xBCA340` changes its EH state from 3 to 2 at `0xBCA44C`
before the writer call at `0xBCA4C0`. Its separate try record at raw
`0x1956894` covers only state 3, with a `pack_exception` handler at raw
`0xBCA4E5` that returns continuation `0xBCA508` and `AL=0`. That caller
handler therefore does not cover the writer call in state 2; a matching
exception caught inside the writer follows the writer's own continuation
instead. The `0xBCA0F0` caller's catch also covers only state 3
(try record raw `0x1956824`), but its writer call at `0xBCA2D4` is in
state 2 after the store at `0xBCA260`. Its earlier callback-zero throw
is in state 3 and can match that catch; an exception escaping the later
writer call cannot match it there. Escaping exceptions and any outer handler
remain unobserved.
On normal return from `0xBC9E90`, callers at `0xBCA2D4` and `0xBCA4C0`
preserve its `AL` across cleanup. The caller at `0xBCA5DE` instead sets
`AL=1` after the call without testing that result
(`0xBCA5DE–0xBCA5EB`). These are distinct return paths; the ultimate
callers and live outcomes are not established.
The enclosing `0xBCA530` bypasses that writer when its callback argument
is null: after obtaining a data pointer, it calls the output object's
slot `+0x18`, adds the input object's WORD `+0x3A` to the output object's
WORD `+0x3A`, and returns `AL=1` (`0xBCA5BE–0xBCA609`). With a non-null
callback, the unconditional `AL=1` follows only a normal writer return;
it does not itself catch an exception. The wrapper's preliminary check adds
the input WORD `+0x3A` to a virtual result; the writer separately adds 2
and its passed length to another virtual result. As a conditional
instruction-level example, if the input and output extents are both 1,
the length-adjustment flag is zero, the callback is non-null, the limit is 2,
and those virtual calls return 1 without altering relevant state, the wrapper
check passes but the writer returns `AL=0`; the wrapper then returns `AL=1`.
Indirect effects, feasible live values and runtime reachability are unknown.

For that non-nested branch, the pointer returned by `0x821BA0` is copied into
the queued record at `0xBD6D41–0xBD6D66`. The consumer loads its `+8` pointer
at `0xBD6699` and passes a local pointer's address through slot `+8` at
`0xBD66F2` or `0xBD6702`. In active mode, `0x7FDC60` loads that pointer at
`0x7FDC6E` and passes it by value at `0x7FDD4E` to `0x81BB90`; the selector
`0x75` case pushes the same value at `0x81C9D5` before calling slot `+0x158`.
For the documented handler table, that slot contains VA `0xECE9E0`
(`0xACDDE0`). No pointer replacement is visible on this direct route before
that receiver. It is conditional on successful registration, record byte
`+6` being `2` or `3`, active mode, the message gates, a non-null receiver,
and that handler table. The record byte's relationship to selector `0x75`,
the nested path and other callback targets remain unresolved. The interface
allows replacement in general: the consumer reloads its local after the
callback.

That `+8` value is not a fixed global target. In `ReplayReader_Initialize`,
the object in EDI invokes its vtable slot `+0x24` at raw `0x65DB10`; the
returned pointer's field `+0x78` is loaded at `0x65DB38` and passed as the
constructor's second stack argument to `0x7FD670`. The constructor stores that
argument at callback-context `+8` (`0x7FD6B2`). Thus the `0x81BB90` receiver
is the value read from `[getter-result+0x78]`. Its construction path and RTTI
are now resolved below.

At `0x81BB90`, ECX is that receiver and the parsed-message pointer is the
stack argument. The function loads the message discriminator from `+0x10`,
subtracts `0x20`, rejects values above `0x5A`, and indexes a 91-entry table at
VA `0xC1D6DC` (raw `0x81CADC`). Each case calls a receiver vtable slot with the
message pointer: discriminator `0x20` reaches raw `0x81BBCD` and slot `+4`,
`0x21` reaches `0x81BBF5` and slot `+8`, and `0x40` reaches `0x81C0D0` and
slot `+0x84`. Static decoding of all 91 cases gives slot offsets
`4 + 4 * (discriminator - 0x20)` through `+0x16C`. The known dialog IDs
`0x78..0x7A` select slots `+0x164..+0x16C`; the concrete type and those three
handlers are documented below. This does not assign names to the remaining
numeric cases.

The other direct call, `0xBD7060`, is separately gated by a zero return from
`0x80A030(message[+0x18])` and non-null context field `+0xB0`. Its selector
argument is `3` when the callback-supplied argument is zero, otherwise `2`.
The helper's file-image byte and target tables at raw `0x80A058` and
`0x80A050` return one for low-byte values `0x02–0x07`, `0x1B–0x1C`, and
`0x27`, and zero for the other byte values. The caller saves the zero-result
predicate before its later route and applies it with the context check at
`0x7FDD5E–0x7FDD6B`; reaching that gate and runtime state remain unobserved.
The preceding split tests that same message field's low byte: nonzero calls
`0x800420`, while zero compares message `+0x10` with the DWORD at VA
`0x1DFC030`. Inequality takes the optional `0x81BB90` route; equality takes
the nested path that returns before the later gate (`0x7FDC70–0x7FDD59`).
These are separate predecessors, not guarantees that fan-out is reached.
`0xBD7460` passes an eight-byte local header to each recipient's vtable slot
`+0x0C`, separately from the output-buffer pointer. The header contains
`owner[+0x20]` as a DWORD, output length as a WORD, the selector byte, and a
zero byte; the length is narrowed to WORD. At `0xBD7463–0xBD7475`, a null
buffer or zero full-width length returns `AL=0`. Otherwise, the helper calls
each computed recipient's slot without testing its return value and returns
`AL=1` after the loop, including when the computed recipient count is zero
(`0xBD749A–0xBD74C7`). The caller at `0xBD7201` returns that value without
testing it. A true return therefore does not establish recipient acceptance
or delivery, and the full-width length check does not imply a nonzero
truncated WORD. The analyzed PE's `.text` header
maps raw offsets to VAs with `+0x400C00` (`ImageBase=0x400000`, section RVA
`0x1000`, raw pointer `0x400`), so raw `0x7FDC60` maps to VA `0xBFE860`; the
binary check validates this mapping and the selector-table entries against the
requested executable. Message-field meanings and producer-side reference
policy/ownership transfer remain unproven.

Two conditional registration paths populate the fan-out owner at callback
context `+0xB0`: `0x7FE1C0` creates that separate owner if absent, appends the
supplied recipient to its vector at owner `+0x2C`, and calls the recipient's
slot `+4` (`0x7FE1EA–0x7FE2BB`). One path constructs `0xBD7EA0`, stores it
at context `+0xB4`, and registers it (`0x7FE4D2–0x7FE56F`); its final
file-image vtable raw `0x18726DC` selects `0xBD8410` at slot `+0x0C`.
Another constructs `0xBE0340`, stores it at context `+0xB8`, and registers
it (`0x7FE851–0x7FE923`); its file-image vtable raw `0x18728E0` selects
`0xBE08A0` at slot `+0x0C`. Actual registration and intervening writes remain
unobserved.

On the latter image-selected method, `0xBE08A0` reads the header's WORD length,
requests length plus eight bytes from buffer helper `0xBDFA90`, extends the
returned buffer, and copies the eight-byte header and that many body bytes
(`0xBE08D8–0xBE0A24`). When the selected buffer is empty it first requests
owner-provided bytes and appends byte 1 (`0xBE0902–0xBE0994`). A missing
buffer or data pointer returns zero; normal completion returns one, but the
fan-out caller ignores the recipient return. The constructor instruction at
`0xBE0384` stores PE VA `0x1C73CE0`; the `.rdata` mapping places it at raw
`0x18728E0`, whose slot `+0x0C` contains VA `0xFE14A0`, mapping to text raw
`0xBE08A0`. This is a buffer handoff, not evidence of socket transmission or
live delivery.

The parser's returned pointer is still passed through EAX by both `0x821BA0`
and the wrapper `0x821DE0`. The registration field is therefore distinct
from the readiness probe at `0xBD68F4`, which calls a vtable slot through an
object at `this+0x24`. Nonzero `this+0x8D` or zero `this+0x8C` returns
AL zero without invoking the probe or locally writing `this+0xB1`
(`0xBD68D3–0xBD68E3`, `0xBD6908–0xBD690B`). Otherwise the routine writes
1 to `+0xB1` before the call and clears it if the call returns zero; a
nonzero return leaves any intervening changes intact (`0xBD68E5–0xBD6907`).
The live state and indirect target remain unknown. The separate
store of `0xC227A0` into `qword_1EDD1EC` at `0x7FE9F0` remains an independent
state update. No code or data xrefs to raw `0x821DE0` or mapped VA `0xC229E0`
were found in the current IDA database; the wrapper's application caller and
role therefore remain unresolved.

The three dialog-message RTTI vtables have a primary three-slot prefix. VAs
are runtime addresses; the mapped `.rdata` file offsets below follow the PE
section table. The function targets are raw file offsets:

| Message RTTI | Vtable VA / `.rdata` raw offset | `+0` | `+4` | `+8` | Stream fields |
| --- | --- | --- | --- | --- | --- |
| `OpenMovieDialog` | `0x1C67028` / `0x1865C28` | `0x5EEC40` write | `0x5EEAE0` read | `0x526770` deleting destructor | `+0x28` |
| `PrivateDialog` | `0x1C67018` / `0x1865C18` | `0x5EEA40` write | `0x5EE930` read | `0x526880` deleting destructor | `+0x28`, `+0x30`, `+0x38` |
| `PublicDialog` | `0x1C66FF8` / `0x1865BF8` | `0x5EE830` write | `0x5EE760` read | `0x526900` deleting destructor | `+0x28`, `+0x2C` |

For `OpenMovieDialog`, slot `+0` obtains the NUL-terminated shared-text
length from `this+0x28`, reserves output space, and copies the field including
its terminator; slot `+4` calls
`Stream_ReadNullTerminatedSharedTextBytes(stream, this+0x28)`. The
`PrivateDialog` writer and reader visit `+0x28`, `+0x30`, and `+0x38` in that
order; the middle field is passed to the raw-QWORD writer/reader. The
`PublicDialog` pair visits DWORD fields `+0x28` and `+0x2C`. Each `+8` method
has destructor/deallocation behavior (including a conditional delete flag),
not message-specific application handling. Thus these vtable entries are
stream read/write and destruction methods; they should not be treated as
application event handlers.

### Concrete ReplayReader message receiver

The virtual getter called at raw `0x65DB10` is `tfLookingGlass` slot `+0x24`:
the owner vtable is VA `0x1C6781C` / raw `0x186641C`, its RTTI name is
`.?AVtfLookingGlass@@`, and the target method is VA `0xA5A370` / raw
`0x659770`. That getter reads the context pointer at `this+0x50`, then returns
the first DWORD of that context. `ReplayReader_Initialize` loads the returned
context's `+0x78` field and passes it to the callback-context constructor,
which stores it at callback-context `+8`.

The `tfLookingGlass` owner context is initialized through raw `0x9B2D00`
(called from `AppMode_LookingGlass_Initialize` at `0x65A903`). That helper
calls factory `0x9B73F0` and stores its result at context `+0`. The factory
constructs an opaque `0xA0`-byte state block through `0x9B82F0`; its
constructor initializes state field `+0x78` to null at `0x9B8411`. The
factory then constructs a `0xD8`-byte receiver through constructor
`0xAC8CA0` and stores the result into state `+0x78` at `0x9B7B56`, replacing
and releasing a prior non-null value through that value's vtable slot `+0`.
The state block's own type is not inferred.

Constructor `0xAC8CA0` installs the receiver's vptr at object offset zero.
Its vtable is VA `0x1C71EC0` / raw `0x1870AC0`; the Complete Object Locator
is VA `0x1CCA404` / raw `0x18C9004`, and its type descriptor is VA `0x1E29DF8`
/ raw `0x1A281F8`, containing RTTI name
`.?AVtfGameProtocolHandler@@`. These addresses and the RTTI chain are mapped
from the requested PE's section table; the binary checks verify the VA/raw
relationships as well as constructor bytes.

The receiver slots below are separate from the dialog-message serialization
vftables above. Case targets are the switch-table destinations, and the slot
call sites follow the dispatcher's `4 + 4 * (ID - 0x20)` formula:
For an unchanged zero-low-byte key, these discriminator values select the
distinct zero-key classes below, not the keyed dialog classes above; see
`MatrixSecondaryGameProtocol.md` for the separate factories.

| Zero-key message | ID | Case target / slot-call raw offset | Receiver slot | Vtable method VA / raw | Target form |
| --- | --- | --- | --- | --- | --- |
| `VendorProductsResponse` | `0x78` | `0x81CA38` / `0x81CA57` | `+0x164` | `0xECEEE0` / `0xACE2E0` | Direct |
| `VendorPurchaseResponse` | `0x79` | `0x81CA63` / `0x81CA82` | `+0x168` | `0xECEF00` / `0xACE300` | Tail-jump thunk to `0xD92110` / `0x991510` |
| `ConductorGlobalAnnouncement` | `0x7A` | `0x81CA8E` / `0x81CAAD` | `+0x16C` | `0xECEF90` / `0xACE390` | Direct |

One selected path is traced farther: receiver `0xACE2E0`
calls `0x991320`, which prepares an application-dispatch record and calls
`dword_1E002B8` through vtable slot `+0xAC` with numeric event code `228`
(`0xE4`; immediate at raw `0x99147C`). The `0x79` thunk reaches
`0x991510`, which similarly dispatches numeric code `229` (`0xE5`; raw
`0x99165B`). Receiver `0xACE390` calls `0x49DCC0`, then
`0x4D6C10` with the returned value, the message's `+0x28` address, and a
boolean derived from byte `+0x84`; that helper dispatches numeric code `357`
(`0x165`; raw `0x4D6D43`). These are observed dispatch codes and arguments,
not inferred UI or dialog semantics.

### uiManager dispatch target, registry, and dialog payloads

The `.text` mapping in the requested PE is `VA = raw file offset + 0x400C00`
(`ImageBase=0x400000`, section RVA `0x1000`, raw pointer `0x400`). The receiver
is the process `uiManager` instance at VA `0x1E002B8` (raw `.data` offset
`0x19FE6B8`, initially zero in the image). Its constructor `0xBF7A80` writes
the `uiManager` vtable VA `0x1C73EBC`; the vtable is at raw `.rdata` offset
`0x1872ABC`. Its slot `+0xAC` is at raw `0x1872B68` and contains method VA
`0xFFA980`, which maps back to raw `.text` function `0xBF9D80`. The configured
singleton wrapper at VA `0x1E002A8` and the allocation/initialization path are
described at the start of this document. The slot target is established from
the vtable entry and PE mapping, not by guessing from the dialog RTTI.

`0xBF9D80` gates dispatch on `uiManager+0x672`, then indexes the event registry
at `+0x6F0` by the numeric event ID and visits that bucket through
`0xBF9C40`. This does not resolve an ID to a name. The separate name-to-ID map
is at `+0x6E8`; `0xBF9AB0` returns an existing ID or assigns the current count
of the event-name array at `+0x71C..+0x720`. The component XML parser
`0xC35740` registers each event name before its listener (`0xC358AF` then
`0xC35AD8`); `Component.BindEvent` uses the named-subscription helper
`0xC35BB0`. The first-insertion order also depends on component load order and
script registration, so the static binary does not bind numeric IDs `228`,
`229`, or `357` to exact event-name strings.

One downstream route is statically visible but not a specific listener
instance: `0xBF9C40` visits the dynamically registered listener bucket and
optionally compares a listener name at `+0x70`; it calls `0xC38400` for a
match. That routine looks up the listener's per-event callback map at `+0x168`,
updates its pending-dispatch structure at `+0x4C4`, and adds a record to the
manager-side delivery structure at `+0x5EC`. The November 4 active-sample
trace resolves later consumption: manager `0xC02730` snapshots/clears scheduled
listeners and calls `0xC38CA0` at `0xC0357B`. Drain reads the borrowed
registration record and invokes `0xC3B3C0`, then releases queued payload
ownership and removes the entry. Invocation enters the protected VM path;
the concrete runtime native target at `0xCD728C` remains unresolved.
This is deferred delivery, not inline execution by `0xC38400`.

The registration record is `{+0 event text, +4 event ID, +8 callback text}`
(`0xC53E50`). Queue entries retain payload ownership, not a callback-text
snapshot; replacement updates record `+8` in place, so queued deliveries
read replacement text if it changes before draining. Script
`Component.UnbindEvent` reaches immediate record removal through
`0xC4DC80 -> 0xC32680 -> 0xC35D10`. That inspected removal path does
not invalidate pending queue entries; concrete script/queue reachability
and runtime consequences remain unresolved, not established vulnerabilities.

Null payload selects the zero pair at PE VA `0x1E68660`, in the virtual-only
tail of `.data`, not bytes at that raw offset. Conversion makes a fresh VM
table per callback and inserts `"event"` with registration event text
(`0xC25E89 -> 0xCD4550`, `0xC25F43..0xC25F95`); this default is
neither nil nor a shared mutable payload object. Exact callsites and ownership
boundaries are recorded in `Handoff.md`. Runtime listeners and names for
these numeric event codes, including logout event 83, remain unresolved.

Nonnull payload conversion `0xC25E30` reads begin/end pointers and
eight-byte `{name,value}` entries, rather than a virtual interface.
Named fields use shared-text lengths; unnamed fields receive consecutive
integer keys starting at one. Value tags 0 through 8 select strings,
raw DWORD VM values, widened floats, booleans, object-registry wrappers,
two QWORD userdata subtypes, nested payloads, and a permissive JSON-like
text parser (`0xC25790`). The latter parses one value without requiring
trailing-input exhaustion, accepts single quotes and comma skipping, and
has optional extensions. Failure returns zero and the caller pushes nil;
some malformed/extension inputs instead successfully produce nil, so these
outcomes must not be conflated. Exact grammar, numeric threshold, offsets,
and internal VM tags are tabulated in `Handoff.md`;
these are in-memory layouts, not reconstructed wire framing.
Payload entries precede the reserved `"event"` insertion, so nonnull
event text overrides a payload field with that key.
Extension mode recognizes `0x` handles and `sdb` table/ID lookups;
`sdb` scans `%127[^:]:%u` from its next lexeme. The `mat` extension
pushes its next lexeme as text, not an established material wrapper.
These format strings require PE-VA mapping before raw inspection.
`LocalizedString` SDB references instead reach `tfGlobalizationManager`,
whose unsigned-ID lookup selects one of six text pointers and falls back
to English for missing/empty selected text. Missing ID returns false/null;
existing records return true even if fallback text is empty. The parser
ultimately pushes NUL-terminated text rather than userdata; its encoding
is not established. Exact service/provider and language-field mapping is
in `Handoff.md`.

Parser failure does not locally restore VM top. A traced malformed Unicode
escape inside a partial array leaves extra slots and can redirect the next
relative-index insertion into that partial array. The actual event path
then writes reserved event text into the partial array and can select the
stranded key as callable rather than the intended handler. Returned protected
calls restore entry top, so this is not evidence of unbounded live-stack
growth. Exact static stack ledgers and guards are in `Handoff.md`; runtime
occurrence and concrete eventual callable remain unobserved.

The application-dispatch records built immediately before the virtual call
have these verified fields (offsets are from the receiver method's input
pointer):

| Receiver route | Numeric code | Prepared record |
| --- | ---: | --- |
| `VendorProductsResponse` (`0x991320`) | `228` | `vendor_id` = DWORD at `+0x28`; the structure at `+0x30` enters a helper/cache path through the object referenced by global `dword_1E0031C`, but is not placed in the dispatched record. The virtual call receives the record and trailing zero. |
| `VendorPurchaseResponse` (`0x991510`) | `229` | `success` = byte at `+0x28`; `product_id` = DWORD pair at `+0x30/+0x34`; `price_id` = DWORD pair at `+0x38/+0x3C`; `vendor_id` = DWORD at `+0x40`; `code` = NUL-terminated text at `+0x44`. If the success byte is nonzero and the text is absent/empty, the code field is filled with the literal `PURCHASE_SUCCESSFUL`. The virtual call receives this record and trailing zero. |
| `ConductorGlobalAnnouncement` (`0x4D6C10`) | `357` | Prepares `action_id` = DWORD at `+0x30` and `activated` = byte at `+0x84`, but the actual `uiManager+0xAC` call passes null for both payload arguments. Do not treat those prepared values as dispatched payload fields. |

These are dictionary keys and a fallback **value**, not event subscription
names. Reader `0x83B9F0` for zero-key `VendorPurchaseResponse` populates
fields through `+0x44`; the smaller keyed `PrivateDialog` is a different
class. The local UI assets contain
`ON_VENDOR_PURCHASE_RESPONSE` bound to `OnVendorPurchaseResponse`
(`system/gui/components/MainUI/Panels/Vendor/Vendor.xml:24`); its Lua handler
uses `product_id`, `success`, and `code` (`Vendor.lua:258-275`). This is a
plausible content-level candidate for the purchase record only. Because the
name-to-ID insertion order is not reconstructed, it is **not verified** as
subscriber to numeric code `229`, and no name is assigned to any of the three
numeric codes.

A focused read-only verification of the installed UI source at
`D:\SteamLibrary\steamapps\common\Firefall\system\gui\` confirms
`components\MainUI\Panels\Vendor\Vendor.xml:24` binds
`ON_VENDOR_PURCHASE_RESPONSE` to `OnVendorPurchaseResponse`. Its handler at
`components\MainUI\Panels\Vendor\Vendor.lua:258-282` finds the product by
`product_id`; success creates a loot event, plays the purchase-confirmation
sound, and refreshes product highlights (`270-273`), while failure clears the
pending product and chooses an error voice line (`275-280`). This is a
verified handler effect for that named subscription, but not proof that the
subscription's runtime ID is `229`.

The analyzed executable also contains native event-like string literals
`ON_VENDOR_PURCHASE_RESPONSE` at raw file offset `0x1749050` (VA
`0x1B4A450`) and `ON_PLAY_MOVIE` at raw `0x1749578` (VA `0x1B4A978`). IDA
reports no xrefs to either literal. The latter was not found in the focused
installed `system\gui` source search. These literals are candidates, not
registration evidence; no subscriber callback was proven for codes `228`,
`229`, or `357`. The public-dialog helper prepares `action_id` and `activated`
but passes null payload arguments, so those fields cannot identify a callback
or its effect.

None of these three selected entries is a null or empty stub: two target
direct functions and the `PrivateDialog` entry is a five-byte no-adjustment
tail-jump thunk. The 91 receiver-table entries have distinct function-pointer
values in the analyzed database, but the other slots have not been semantically
classified as inherited, default, or message-specific methods.

`MatrixMessageParserFlowNativeLayout.cs` records the parser and concrete
recipient path; `DialogApplicationDispatchNativeLayout.cs` records this
separate uiManager dispatch target, dynamic registry path, and observed dialog
payload fields. Startup checks fingerprint the vtable/slot mapping, registry
edges and first-seen ID allocator, payload construction, string keys, native
event-like literals, numeric call arguments, and PE section translations from
the requested binary. The model stores null name/callback bindings for
`228/229/357` rather than guessing. These models do not emulate parsing,
assign event-name semantics to numeric IDs, identify a concrete runtime
listener, or claim a complete ownership policy.

The nested table at VA `0xC22444` (raw `0x821844`) is now traced from selector
`0x53` through `0x7A`, inclusive:

| Selector | RTTI | Selector | RTTI |
| --- | --- | --- | --- |
| `0x53` | `MarketRequestComplete` | `0x54` | `ReceiveWeaponTweaks` |
| `0x55` | `TookDebugWeaponHitPublic` | `0x56` | `TookDebugWeaponHit` |
| `0x57` | `DebugWeaponStats` | `0x58` | `RewardInfo` |
| `0x59` | `ProgressionXpRefresh` | `0x5A` | `ReceivedDeferredXP` |
| `0x5B` | `PublicCombatLog` | `0x5C` | `PrivateCombatLog` |
| `0x5D` | `AnimationUpdated` | `0x5E` | `RaiaNPCDebugging` |
| `0x5F` | `WeaponProjectileFired` | `0x60` | `AbilityProjectileFired` |
| `0x61` | `ProjectileHitReported` | `0x62` | `Stumble` |
| `0x63` | `QuickChat` | `0x64` | `ProximityTextChat` |
| `0x65` | `JumpActioned` | `0x66` | `JumpRolled` |
| `0x67` | `Respawned` | `0x68` | `CalledForHelp` |
| `0x69` | `TookHit` | `0x6A` | `AlmostHit` |
| `0x6B` | `DealtHit` | `0x6C` | `Killed` |
| `0x6D` | `WarnLockTargeted` | `0x6E` | `CurrentPoseUpdate` |
| `0x6F` | `ConfirmedPoseUpdate` | `0x70` | `PublicDebugMovementUpdate` |
| `0x71` | `ForcedMovement` | `0x72` | `ForcedMovementCancelled` |
| `0x73` | `GrappleClimbPermission` | `0x74` | `AbilityActivated` |
| `0x75` | `AbilityFailed` | `0x76` | `AbilityCooldowns` |
| `0x77` | `NPCInteraction` | `0x78` | `OpenMovieDialog` |
| `0x79` | `PrivateDialog` | `0x7A` | `PublicDialog` |

This closes the nested selector mapping, not the overall Matrix analysis.
All 17 primary-route subcases have native layouts. Parser-level field
semantics and allocation-failure consequences remain open for many; the
receiver paths for `0x74`–`0x77` are now traced above, but `0x75`/`0x76`
embedded-state meaning and `0x77`'s out-of-extent transfer remain unresolved.
Selector `0x55`'s 12-byte temporary prefix and selector `0x6D` body
consumption also remain open. The immediate `0x81CC50` pass-throughs, dialog
primary-vftable roles, ReplayReader registration, and conditional recipient
dispatch through `0x81BB90` are recorded above. The indirect parser invocation
and queue-to-consumer pointer path are now byte-traced: insertion copies the
returned pointer without a visible retain, and the worker decrements the
current pointer only on the non-null-context path after callback dispatch.
For route-2 selector `0x53`, the object starts with reference count 1. Its
candidate key-`0x18` handler receives the message by value and has no direct
pointer/refcount update; indirect callees may still retain aliases or change
the count. The null-context path skips the worker decrement. Generic
ownership transfer, indirect effects, aliases, and runtime final release
remain unresolved; numeric application codes are not assigned event names.
