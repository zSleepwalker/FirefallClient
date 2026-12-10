# Matrix secondary selectors: game-protocol events

### Selector 0x74: `AbilityActivated`

Entry33 maps selector `0x74` to VA `0xC1E249` / raw case `0x81D649`. The case
allocates `0x40` bytes, stores local DWORD `0x7C` (role unknown), and calls
constructor `0x5263D0`. The constructor passes selector `0x74` to helper
`0x5A12C0` and installs vtable VA `0x1C67068` (RTTI
`firefall::Character::AbilityActivated`). It initializes a 16-byte state at
object `+0x30`: DWORD `0x1C80CC4` followed by three zero DWORDs.

Reader `0x5EF1F0` reads DWORDs at `+0x28` and `+0x2C` through `0x3370A0`.
If the remaining stream length is zero, it skips the blob call and cursor
update (`0x5EF213–0x5EF218`, `0x5EF24B`). Otherwise it invokes virtual slot
`+0x10` on the state at `+0x30`, passing the saved length and input pointer.
The constructor's vtable VA `0x1C80CC4` maps to raw `.rdata` offset
`0x187F8C4`; its `+0x10` entry is VA `0x16CC5D0`, mapping to raw `.text`
offset `0x12CB9D0`. Thus this slot resolves to the shared `slBlob` method in
the pinned file image; whether the object retains this vtable until the reader
call is unknown. The method resizes the blob to that length without preserving
prior contents, then copies the remaining bytes if its storage pointer at `+4`
is non-null. The reader advances the cursor by the saved length and subtracts
it from the current remaining count; a smaller current count takes a diagnostic
before subtraction if the diagnostic returns (`0x5EF223–0x5EF248`). Their
semantic interpretation remains unknown. On allocation failure, ESI is zeroed
before the reader setup; runtime consequences are not inferred.

On the conditional fan-out writer route, `0xBD7060` writes two DWORDs
from the message's `+0x18/+0x1C`, then the compact selector and invokes
the message writer (`0xBD7113–0xBD7145`). With the constructor vtable
unchanged, selector `0x74` is one byte and writer `0x5EF2A0` writes the
two DWORDs at `+0x28/+0x2C`, then reserves the blob length and copies its
bytes only when both pointers are nonnull (`0x5EF2A0–0x5EF2FB`). For an
initially empty buffer and normal successful writes, nominal length is
`17 + N` bytes for blob length `N`. Separately, `0xBD7460` puts the
full-width buffer length's low 16 bits in header `+4`, its caller-supplied
byte in `+6`, and zero in `+7`; it returns success for a nonnull buffer and nonzero
full-width length even with no recipients (`0xBD746C–0xBD74CA`).
On the `0x7FDC60` route, that header byte is 3 when the low byte of
the caller's argument is zero, otherwise 2 (`0x7FDD75–0x7FDD81`);
it is distinct from the compact payload selector `0x74`. Reaching the
fan-out call requires `0x80A030` to return zero and context `+0xB0`
to be nonzero, as well as intervening calls returning.
These little-endian writes are conditional static evidence, not an
observed packet; prefix meanings, live vtables, delivery and behavior of
oversized lengths remain unknown.

On a buffered receive route, `0xBDA3B0` requires eight remaining bytes,
advances the cursor by eight and reads a little-endian WORD at header
`+4`. If the remaining bytes cover that length, it passes the following
bytes and length to a virtual buffer method, advances the cursor, and
calls `0xBD6B40` (`0xBDA5BD–0xBDA63F`). If the payload is short, the
header advance has already occurred. The helper reads an eight-byte
prefix and compact type, then, for type `0x74`, conditionally calls its
registered parser with the buffer and length (`0xBD6BC8–0xBD6C01`,
`0xBD6D26–0xBD6D41`). This header layout matches the writer above,
but their runtime connection, buffer provenance and delivery remain
unproved.
On the short-payload branch, `0xBDA3B0` skips dispatch and tests the
high bit of the wrapping header-DWORD-minus-argument result to decide
whether to loop (`0xBDA5FA`, `0xBDA644–0xBDA64E`). A loop continues
from the advanced cursor, although reaching the end of a ring entry may
clear that entry and reset the cursor (`0xBDA531–0xBDA580`). The direct
non-loop path does not restore the cursor before return; an optional
indirect call can intervene. Runtime effects and later recovery are unknown.
In candidate producer `0xBDA800`, an inactive 48-byte ring entry has
its `+4` reset and its buffer object at `+0x0C` receives virtual slot
`+0x14` (`0xBDAA20–0xBDAA2A`). The source object's virtual slot `+0x10`
then receives a sequence value and the entry; a nonzero result marks
entry `+0x24` active (`0xBDAA90–0xBDAAD6`). Constructor `0xBDA0E0`
stores that source at owner `+0x30` from its `a3` argument
(`0xBDA12C`). Concrete source implementation, buffer writes, byte
limits, and any network origin remain unproved.
One conditional caller, selector 3 of `0x3823F0`, constructs a source
with `0xBDB5A0` and passes it to `0xBDA0E0` (`0x38249E–0x38251E`).
The source constructor installs vtable PE VA `0x1C73B4C`; its file-image
slot `+0x10` points to raw `0xBDBA60`. This depends on the branch and
allocations succeeding and on the source and vtable remaining unchanged;
selector 4 uses a separate source path. On that path `0xBDCE20`
installs vtable PE VA `0x1C73B98`, whose file-image slot `+0x10`
maps to raw `0xBDD470`. That method also formats `%u.nsr`, composes
a path from source `+0x20`, calls `0xBDE140`, and uses inflate
(`0xBDD4CD–0xBDD53A`, `0xBDD60F–0xBDD626`). An associated diagnostic
names `HttpFileChunkReplayReader`; this does not establish a live HTTP
request or a game-server transport.
That file-image target formats the sequence as `%u.nsr`, composes it with
source `+4`, and opens it in `rb` mode (`0xBDBACE–0xBDBB55`; strings at
raw `0x17B68EC/+8`). It requires three 24-byte logical reads, with a
seek between the second and third (`0xBDBBA1–0xBDBBF9`). The stream
reader can take an inflate path, so logical output is not necessarily raw
file bytes. After the header gates, the payload loop stops on a nonpositive
read and returns 1 (`0xBDBDED–0xBDBE5F`); that return alone does not prove
a complete read. This identifies a conditional local-file source, not a
live network transport.
With producer interface base `this`, the candidate sequence starts at
DWORD `this+0x8C`; absent early stop, it tries that value and the next
two modulo 32 bits, up to three virtual calls per value
(`0xBDAA2D–0xBDAA9A`, `0xBDAB68–0xBDAB74`). Success stores the
successful value plus one at `+0x8C`; an unsuccessful search restores
the earlier index and sequence snapshots (`0xBDAB36–0xBDABA6`).
The constructor initializes owner `+0x94` to zero, corresponding to
interface `+0x8C` if the embedded interface at owner `+8` and its
file-image vtable are used. The sequence's wire relationship is unknown.

When `0xBD6B40` obtains a nonnull parsed object, it queues the original
eight-byte header with that object (`0xBD6D4E–0xBD6D66`,
`0xBD8BDF–0xBD8BEA`). Given a nonnull callback context, queue consumer
`0xBD62F0` interprets record byte `+6`: 1 calls virtual slot `+4`,
2 calls slot `+8` with argument 1, and 3 calls slot `+8` with argument 0;
other values skip those calls (`0xBD66DA–0xBD6710`). This byte belongs to
the outer header, not the payload's eight-byte prefix or compact selector.
If slot `+8` resolves to `0x7FDC00`, its mode byte permits forwarding,
and the fan-out gates hold, those arguments select header bytes 2 and 3
respectively. Live callback targets and delivery remain unproved.

If that callback is the statically registered raw `0x821BA0` and its
alternate buffer argument is null, it creates a fresh view at the supplied
offset, reads the eight-byte prefix and compact type again, and dispatches
to a selector case (`0x821C32–0x821CC6`). Under the prefix condition below,
type `0x74` selects `0x81D649–0x81D685`.
For type `0x74`, the body reader then consumes two DWORDs and treats the
remaining bytes as the blob. A normally successful parse therefore needs
at least 17 bytes in this view. The alternate-buffer branch, callback
identity, short-read effects and runtime delivery are not established by
this conditional path.

For prefix first byte `0x01–0x0E`, the file-image map at raw
`0x82180C` selects the route at `0x81CCAD`; selector `0x74` then maps
through raw table entry `0x8218C8` to case `0x81D649`. The inspected
routing decision does not constrain prefix bytes 1–7. This identifies
a conditional route, not observed values or the prefix's meaning.
On successful allocation, the case forwards both prefix DWORDs to
constructor `0x5263D0`; helper `0x5A12C0` stores them at message
`+0x18/+0x1C`, the fields later read by the writer
(`0x81D663–0x81D66A`, `0x5A12EB–0x5A12F1`). Intervening writes
remain unknown.

### Selector 0x75: `AbilityFailed`

Entry34 maps selector `0x75` to VA `0xC1E29A` / raw case `0x81D69A`. It
allocates `0x40` bytes, stores local DWORD `0x7D` (role unknown), and calls
constructor `0x5264C0`. The constructor passes selector `0x75` to helper
`0x5A1330` and installs vtable VA `0x1C67058` (RTTI
`firefall::Character::AbilityFailed`). Its initialized 16-byte state at
`+0x30` matches selector `0x74`: DWORD `0x1C80CC4` followed by three zero
DWORDs.

Reader `0x5EF090` has the same observed field-access pattern as `0x5EF1F0`:
DWORDs at `+0x28` and `+0x2C` through `0x3370A0`, then, if bytes remain,
a virtual slot `+0x10` call on `+0x30` using the entire remaining stream length
and advancing past it. No separate blob-length prefix is read in this reader.
If allocation returns null, `0x81D6C4` clears the message pointer but still
calls this reader. The first DWORD reader attempts its output store through
address `0x28` if its preceding stream operations return; the later blob
vtable load would use address `0x30` only if control reaches it with bytes
remaining. Allocation failure, intervening effects and runtime outcomes are
not observed.
That slot resolves to the
shared `slBlob` reader, which resizes and copies the remaining bytes only if
its storage pointer at `+4` is non-null. Shared layout and reader shape do not
establish matching event semantics. The blob's semantic meaning and
allocation-failure consequences remain unresolved.

For a nonzero remaining length, `0x5EF0B3–0x5EF0E8` saves that length,
calls slot `+0x10`, advances the input pointer by the saved value, and
compares the current remaining length with it. An unsigned smaller value
takes a diagnostic path, but, if the diagnostic returns, execution still
subtracts the saved value. If the remaining length is still smaller at the
subtraction, the 32-bit result wraps. The indirect call's effects, diagnostic
effects, and whether such a mismatch occurs at runtime are unobserved.

### Selector 0x76: `AbilityCooldowns`

Entry35 maps selector `0x76` to VA `0xC1E2EB` / raw case `0x81D6EB`. It
allocates `0x38` bytes, stores local DWORD `0x7E` (role unknown), and calls
constructor `0x5265B0`. The constructor passes selector `0x76` to helper
`0x5A13C0`, installs vtable VA `0x1C67038` (RTTI
`firefall::Character::AbilityCooldowns`), and initializes a 16-byte state at
object `+0x28` with DWORD `0x1C80CC4` followed by three zero DWORDs.

Reader `0x5EEE60` passes the `slBlob` state at `+0x28` to its virtual slot
`+0x10` with the remaining stream length and input pointer. The slot resizes
the blob and copies the remaining bytes only when its storage-object pointer
at `+4` is non-null, after which the reader advances past those bytes. In the
shared `slBlob` reader at raw `0x12CB9D0`, the first DWORD of the blob object
is used as its vtable and the second DWORD (`+4`) is loaded as the
storage-object pointer before copying from that object's `+4` data field. The
zero-key receiver for the same discriminator instead computes
`(message[+0x2C] - message[+0x28]) >> 6` and walks records beginning at
`message+0x28`; those positions are respectively the initialized `slBlob`
vtable and its storage-object pointer in the parser's layout. No intervening
conversion is established by the inspected constructor, reader, and receiver.
This compares a keyed-parser layout with a receiver selected by discriminator;
it does not establish that the keyed-parser result reaches that receiver.
The blob contents' semantics and allocation-failure consequences remain
unresolved.

The dispatch route is now bounded more precisely. Raw `0x81BB90` reads the
message ID at `+0x10`, subtracts `0x20`, and indexes a jump table when the
result is at most `0x5A`. For ID `0x76`, table entry VA `0xC1D834` (raw
`0x81CC34`) contains target VA `0xC1D5E2` (raw case `0x81C9E2`). That case
passes the original message pointer to the dispatch object's vtable slot
`+0x15C`; the documented vtable VA `0x1C71EC0` maps that slot to receiver
`0xACE210`. The dispatch-object `+4` test skips its diagnostic when null and
rejoins before the virtual call. This establishes the conditional static path
from message ID `0x76` to the receiver without a visible message-pointer
conversion; it does not establish that this parser result reaches the
dispatcher at runtime or that the dispatcher has the mapped vtable.

Focused December 4 cross-check evidence: Ghidra constructor address mapping
`ev_e1e8be2be6a4467ccecfac8dc45fc81008ba0687d3acb5d47e770e347fe01f8e`,
receiver function
`ev_460eac9dbbe5e861a533be81cfcde31323d66c4171cb2a7fb504eab0f5582914`,
reader function
`ev_1c2709049fe5b7b805f836d95bcaeb320ac179d8c86e2449fee2e765fd396937`,
and shared `slBlob` reader function
`ev_38ad7808787c0d5b52d19ae17d48f475849cd46a677882b72f6578fc589c7295`.
The Ghidra constructor-function boundary did not match the direct IDA entry,
so its record supports address mapping only, not constructor pseudocode. The
callback-route pointer-preservation assertion is not established by this
audit.

### Selector 0x77: `NPCInteraction`

Entry36 maps selector `0x77` to VA `0xC1E33C` / raw case `0x81D73C`. It
requests `0x30` bytes and writes stack local `[esp+0x20]=0x7F` at raw
`0x81D74A` (role unknown; not the message discriminator), then calls
constructor `0x5266A0` at raw `0x81D761`. The constructor passes selector
`0x77` to base helper `0x5A1430`, installs vtable VA `0x1C67048` (RTTI
`firefall::Character::NPCInteraction`), and zero-initializes DWORDs at
`+0x28` and `+0x2C`. The base helper's last object stores are at `+0x20` and
`+0x24`; together, base plus derived construction writes through exclusive
`+0x30`. This describes observed writes, not allocator capacity.

The success path jumps to shared reader setup at raw `0x81F72E`, which reads
one raw QWORD into `+0x28` via `0x356F80`; it copies eight bytes and advances
the input stream by eight, ending at exclusive `+0x30`. The parser carries
the constructor's EAX pointer in ESI (`0x81D766`), passes `ESI+0x28` to the
reader, then restores EAX from ESI at `0x81F741`; no conversion or write past
the QWORD is visible. The object's vtable writer (`0x5EED50`) and virtual
reader (`0x5EECE0`) likewise serialize/deserialize only the raw QWORD at
`+0x28`; neither populates `+0x30`. The allocation-failure branch reaches
`0x81F72C`, zeroes ESI, and joins the same setup. The resulting failure-path
address calculation is recorded as observed; its runtime consequence and the
QWORD's field meanings remain unknown.

### Conditional `tfGameProtocolHandler` application for selectors 0x74–0x77

**Route distinction:** the keyed factories above and the ordinary zero-key
callback factories are different. At `0x81CC80–0x81CC8C`, prefix low byte
zero selects the latter table; the same table is also selected for bytes
`0xF0–0xFF`, which are still nonzero at the subsequent callback test.
With an unchanged zero-low-byte key, the callback objects for IDs
`0x74–0x7A` are not the keyed classes named above. Their file-image
factories and readers are:

| ID | Zero-key class | Factory / reader (raw) |
| --- | --- | --- |
| `0x74` | `GlobalCounterUpdate` | `0x8214F0` / `0x841730` |
| `0x75` | `GlobalCounterMilestoneInfo` | `0x821558` / `0x841430`, `0x355E50` |
| `0x76` | `ChatMessageList` | `0x8215CC` / `0x83ECF0` |
| `0x77` | `CurrentLoadoutResponse` | `0x821636` / `0x83E000` |
| `0x78` | `VendorProductsResponse` | `0x82169E` / `0x83DF60` |
| `0x79` | `VendorPurchaseResponse` | `0x821706` / `0x83B9F0` |
| `0x7A` | `ConductorGlobalAnnouncement` | `0x82176E` / `0x83B8F0` |

These are static file-image routes; runtime key mutation, alternate producers,
registration and delivery remain unknown.

For messages that take the `0x81BB90` callback branch, the recipient is the
concrete `tfGameProtocolHandler` constructed at raw
`0xAC8CA0`; its constructor writes vtable VA `0x1C71EC0` at raw `.rdata`
`0x1870AC0`. The RTTI-backed table bytes and all four selected method pointers
were checked in the requested original. `.text` code addresses map to raw file
offsets by subtracting `0x400C00`; the receiver vtable resides in `.rdata` and
is translated by the parsed PE section table.

Dispatcher `0x81BB90` subtracts `0x20` and rejects an unsigned adjusted index
above `0x5A`, giving an admitted discriminator range of `0x20..0x7A`.
Its null-message check calls a diagnostic but rejoins the discriminator load
if that diagnostic returns (`0x81BB9A–0x81BBB7`); runtime consequences are
unknown.
Its jump table at VA `0xC1D6DC` / raw `0x81CADC` reaches these methods and
issues the recorded virtual calls:

| Selector | Switch target VA / raw | Receiver slot | Method VA / raw |
| --- | --- | --- | --- |
| `0x74` | `0xC1D58C` / `0x81C98C` | `+0x154` | `0xECE940` / `0xACDD40` |
| `0x75` | `0xC1D5B7` / `0x81C9B7` | `+0x158` | `0xECE9E0` / `0xACDDE0` |
| `0x76` | `0xC1D5E2` / `0x81C9E2` | `+0x15C` | `0xECEE10` / `0xACE210` |
| `0x77` | `0xC1D60D` / `0x81CA0D` | `+0x160` | `0xECEEA0` / `0xACE2A0` |

In each of these four cases, a null receiver `+4` skips a diagnostic helper
but rejoins before the virtual call (`0x81C98C–0x81CA2C`). This is not a
guard that suppresses the call; receiver validity and actual targets remain
unobserved.

The slots agree with `4 + 4*(selector - 0x20)` and with the neighbouring
dialog slots already verified at `0x78`–`0x7A`.

* **`0x74 GlobalCounterUpdate` → `0xACDD40`.** The method calls accessor
  `0x49DCC0`, then uses owner field `+0x43C8`; a zero field reaches diagnostic
  code `0x673` but is not followed by a null-return branch.
  It hashes/compares the key at message `+0x28` in the map at owner-state
  `+0x2C`, inserting a record when absent. The first two DWORDs at message
  `+0x30/+0x34` are copied to the selected record `+0x18/+0x1C`; these remain
  opaque state words. Helper `0x909B40` builds a tag-`1` application payload
  from the record's `+0x18` value and calls the global `uiManager`
  (`0x1E002B8`) dispatch slot `+0xAC` with numeric code `230` and null
  dispatch arguments. This formatter does not read the stored `+0x1C` word.
  No event name is assigned to `230`.

  The map helper `0x90ABA0` treats the DWORD at message `+0x28` as a
  pointer to a NUL-terminated key, using an empty-string fallback for zero
  (`0x90ABAD–0x90ABC7`, `0x90AC18–0x90AC24`). Zero-key reader `0x841730`
  reads NUL-terminated text into `+0x28` and a QWORD into `+0x30`.
  The receiver and inspected key path do not directly read
  message `+0x2C`; indirect effects are not excluded.
  With the alternate buffer null, the candidate view is
  `[8-byte key][0x74][NUL-terminated text][8 raw value bytes]`; its key's
  first byte is zero and the remaining seven are unconstrained. It needs at
  least 18 bytes for an empty text value (`0x821CBA–0x821CC6`,
  `0x841730–0x841752`). The alternate-buffer branch reads the key and
  selector from a different view; this layout does not describe that case.
  The value is copied as two little-endian DWORDs, not established as an
  increment, and no requirement to exhaust the view is shown.

The focused December 4 cross-check confirms the selected vtable entry bytes at
flat IDA file offset `0x1870C14` are `40 E9 EC 00`, yielding receiver VA
`0xECE940`. IDA's flat-segment disassembly at raw `0xACDD40` and Ghidra's
receiver pseudocode agree on the owner field, message offsets, keyed lookup or
insertion, record stores, and call to `0x909B40`. Ghidra maps VA `0xECE940` to
decimal file offset `11328832`, which is `0xACDD40`; the `.text` mapping also
gives `0xECE940 - 0x400C00 = 0xACDD40`. The exact Ghidra records are
`ev_ef36c39a02d7d5f7bd3240b335f7cb06c87343bcd1d55c13e8ebe18a51862572`
(address mapping), `ev_0e692bea472ae1bf108d6535c9050d8ab151e52d8176735fffddf2150f7a7fe1`
(receiver), `ev_7dd4307f3f38af1d70310f9ecd6aea91086b669b1ca05d02d5de30262e7912ff`
(keyed lookup), `ev_2944519f60571199ab2cd77cfa2155b12cd5331d346849f4c88b98bd21c17ce8`
(insertion), and
`ev_fa25df406b98a330182cd45bb9bee064379435c9a2259570e4e79b5537bab003`
(formatter). The key's meaning, both stored words' semantics, and runtime
effects remain unknown.
* **`0x75 GlobalCounterMilestoneInfo` → `0xACDDE0`.** It uses the same accessor and
  `+0x43C8` owner field; a zero value reaches diagnostic code `0x673` but no
  null-return branch is visible. It passes the *addresses* of message fields
  `+0x28` and `+0x30` to `0x909C60`. That helper resets a tree header at
  owner-state `+0x4C` and its count at `+0x50`, then passes
  `**(message+0x28)` and `*(message+0x28)` as the source range to `0x90C580`.
  The range endpoint is used as the source tree sentinel; each source node's
  pair at `+0x10/+0x14` is copied by `0x82C2E0` and inserted into the reset
  `+0x4C` tree through `0x8410B0`. Separately, the helper treats
  `*(message+0x30)` as another tree-header pointer and traverses its nodes.
  Their key at `+0x10` is looked up or inserted into a distinct owner-state
  tree at `+0x2C`, and the value at `+0x14` is copied to the selected record.
  The zero-key constructor and readers initialize and read tree structures
  at those fields (`0x81A720`, `0x841430`, `0x355E50`). The keyed
  `AbilityFailed` object's blob is a different layout, not the ordinary
  callback object.
  The zero-key body contains two successive maps, each using byte-counted
  groups: `0xFF` continues with another count and a smaller count ends the
  map. The first map's entries are a NUL-terminated key and an independently
  chunked list of records `[8 raw bytes][NUL-terminated bytes][LE DWORD]`;
  the second map's entries are `[NUL-terminated key][LE DWORD]`
  (`0x841430`, `0x83F7D0`, `0x355E50`). The minimum body is `00 00`.
  Duplicate first-map keys replace their entire list; duplicate second-map
  keys overwrite the DWORD (`0x841526–0x841530`, `0x83FF20`,
  `0x355F5C–0x355F68`). String encoding and runtime delivery are unknown.
  Source/destination field meanings remain
  unknown. No direct `uiManager` dispatch call is visible in this helper body.

Focused December 4 cross-check evidence: Ghidra address mapping
`ev_45111e0a73497cdd9c933bcd8738b22cf232c12530bb5d656d0acff73fc38bdf`;
receiver dossier `ev_28ac30b521860a1f76328979c99fbf6afd58cf848445055da6ee1c04dae93df1`
and inspected pages
`ev_642ed595e5eca71c193888495d470604d838c8f3c68c55f6117c5ddb6e97c519`,
`ev_15f6c65c7c50d06a00f72329da970525b4a35e8e2fe3499b5c9481b0e771414b`;
parser-reader dossier `ev_010066eea65a383a42a8eb8f276cc67befa27e865a54d7f45a848e87ec920a55`
and view `ev_7df5edb85c9f01dd71eb4d429f0c78e879f63db08041df2e5d2550729bd0a63d`;
helper dossier `ev_6d982f7036ff30e3a0e41309b1655922d216149af1add672371334697ac58b18`
and inspected pages
`ev_cd5a748f09ab780a94dfaa0a203671abdae16a19905042ca0ffe23504de97544`,
`ev_a9561903e9c3d658830a888f18ce80c250a0322bcf7af38b710b5d1a199b809b`,
`ev_3370c3cbacd2cc2466248d2fdf3123432225e67c4363416ac64ebe3ffd2c61a6`.
The Ghidra constructor-function boundary did not match the direct IDA entry,
so its record supports address mapping only, not constructor pseudocode. The
identical-evidence review pair is concurrence, not independent binary
verification. A subsequent bounded callback-route check is documented in
`MatrixServerDispatch.md`; it does not establish runtime reachability.

* **`0x76 ChatMessageList` → `0xACE210`.** The receiver treats state
  `+0x28/+0x2C` as range endpoints, computes `(end-begin)/0x40`, and walks
  `0x40`-byte records. It forwards each record's QWORD `+0`, nullable strings
  `+0x8/+0xC` (empty-string fallback), bytes `+0x10/+0x11/+0x12`, and address
  `+0x14` to `0x6E2590`. For a zero byte at `+0x14`, `0x6E2590` selects a
  native channel label from byte `+0x10`, lowercases it, and passes the
  `+0x0C` string as notification text, `+0x08` as author, the QWORD at `+0`
  as author ID, and byte `+0x11` as display flags to `0x6E3460`. That helper
  applies the channel gates documented in the chat-display section and can
  emit event `335` through `uiManager` and write the chat file log. The
  zero-byte path calls `0x6F4540` and skips `0x6E3460` when it returns null
  (`0x6E265E–0x6E2678`). Its
  byte-keyed payload properties are independently identified there; byte
  `+0x11` contributes the five documented low-byte flags. The `+0x12` byte is
  not used by this zero-byte branch.

  A nonzero byte at `+0x14` instead requires a current chat and calls
  `0x6E3670` with the record, `+0x08` string, byte `+0x10`, byte `+0x12`, and
  the object at `+0x18`. The helper obtains a data pointer and length through
  that object's storage object and virtual `+0x0C` method, then switches on
  byte `+0x12`; the 19 case targets and selected outputs are documented below.
  Both branches use `0x6F4540` and skip their downstream call on a null
  result (`0x6E25BE–0x6E25FD`, `0x6E265E–0x6E2678`). That accessor selects
  mode-object fields `+0x14`, `+0x28E8`, or `+0x68` for app modes 1, 2, or 3,
  respectively, and returns zero for other modes. In recognized modes a
  null mode-object pointer triggers a diagnostic-shaped call, then is
  reloaded and dereferenced if that call returns (`0x6F4540–0x6F4607`);
  null is not guaranteed to produce a safe zero return.
  These traces establish consumer behavior, not runtime delivery. Zero-key
  reader `0x83ECF0` populates a range of `0x40`-byte records.
  Its wire body consists of byte-counted groups: read a count, then that
  many records; a count of `0xFF` requires another group count, while any
  smaller count ends the list. Each record reads eight raw bytes, two
  NUL-terminated byte strings, three bytes, then three independent
  presence-prefixed fields. A nonzero first presence reads a little-endian
  WORD length and that many blob bytes; a nonzero second reads eight raw
  bytes; a nonzero third reads a NUL-terminated byte string
  (`0x83ED57–0x83EDA8`, `0x83EDF2–0x83EF56`,
  `0x83F08A–0x83F09F`, `0x5F19A0`, `0x5FDA00`, `0x5E4C20`,
  `0x12EE170`). A zero count represents an empty list; a record with empty
  strings and all three optional fields absent occupies 16 wire bytes.
  These are parser observations, not proof of live transport or safe
  truncated-input rejection.
  At instruction level the receiver subtracts the DWORDs and uses arithmetic
  right shift by six; only a zero result skips the loop initially. After each
  call it reloads both fields, recomputes the shifted difference, and compares
  the incremented counter against it unsigned (`0xACE225–0xACE286`).
  A negative shifted difference is therefore a large unsigned loop limit,
  not a locally checked invalid range. Whether the callee changes the fields,
  their actual values, and runtime reachability remain unknown.
* **`0x77 CurrentLoadoutResponse` → `0xACE2A0`.** It returns without dispatch if the
  `0x49DDD0` root accessor is null or root `+0x4D20` is null; otherwise
  `0x49DCC0` supplies the owner state. The QWORD at message `+0x28` is passed
  as two DWORD key components to helper `0x4C9250`, which looks up/inserts a
  record in owner-state map `+0x4338`. The helper swaps `0x20` bytes between
  that record `+0x14` and the address message `+0x30`, stores the opaque
  two-DWORD result of indirect helper `0x1AC48D8` at record `+0x38/+0x3C`, then
  builds a tag-`5` payload containing the key and dispatches numeric code `356`
  through `uiManager` slot `+0xAC`. Neither the QWORD's identity nor code
  `356`'s event name is established.
  The zero-key reader `0x83E000` consumes eight raw bytes, two LE DWORDs,
  two NUL-terminated byte strings, one LE DWORD, then a byte-counted list
  (`0x5EA3F0`). A count of `0xFF` is followed by another count after its
  entries; smaller counts end the list. With empty strings and list, the
  body consumes 23 bytes. Each list entry (`0x5EA1B0`) begins with an LE
  DWORD and NUL-terminated text, then three independently chunked lists:
  `(byte, eight raw bytes)` records, `(DWORD, byte, DWORD, DWORD,
  chunked DWORD list)` records, and DWORDs. Three DWORDs and a presence
  byte follow. If that byte is nonzero, readers `0x5E93A0`, `0x601350`,
  `0x5E9A80`, `0x60A530`, and `0x601350` run in that order, followed by
  two DWORDs, a byte and a DWORD. The second of those trailing DWORDs
  overwrites the destination of the third pre-presence DWORD
  (`0x5EA201–0x5EA29C`). Nested readers include the nine-list bundle
  `0x604330` described in the lifecycle section below. The full optional
  entry grammar and live delivery remain unverified here.

When message `+0x18`'s low
byte is zero, `+0x10` does not match the nested sentinel, and callback-context
`+8` is non-null, the message pointer is not replaced on the receiving path:
callback dispatch loads it from `[EDI]` at raw `0x7FDC6E`, pushes that value
into `0x81BB90` at `0x7FDD4F`, and
`0x81BB90` loads its argument into EDI at `0x81BB95`. The selector-`0x77` case
pushes that same EDI value at `0x81CA2B` before the virtual call through
receiver slot `+0x160` (`0x81CA2C`). The receiver's vtable pointer at VA
`0x1C71EC0` / raw `.rdata` `0x1870AC0` has
`0xECEEA0` in that slot, mapping to handler raw `0xACE2A0`. The handler loads
its message argument from `[EBP+8]`, pushes its DWORDs at `+0x2C` and `+0x28`,
and passes the same message address plus `0x30` to `0x4C9250`.

**Conditional extent comparison (unresolved):** the keyed selector `0x77`
factory requests `0x30` bytes and its constructor plus reader write only
through exclusive `+0x30`. The
receiver passes the one-past-requested pointer `message+0x30` to
`0x4C9250`; at `0x4C927E` it loads that first argument into EBX and at
`0x4C92B9` pushes the same EBX while setting ECX to map-record `+0x14`, then
calls `0x51C9D0`. That function swaps `0x20` bytes with map-record state,
covering message offsets `[+0x30,+0x50)`. Those bytes are not populated by
either the selector body reader or the class's virtual stream reader. A
direct-call scan of the requested original's `.text` finds one constructor
call (raw `0x81D761`), one call to `0x4C9250` (raw `0xACE2CC`), and one call to
`0x51C9D0` (raw `0x4C92BD`); IDA xrefs also connect the latter two only through
this handler/helper pair. The generic `NPCInteraction` writer and reader
touch only `+0x28`. This does not establish a producer/consumer contradiction:
the ordinary zero-key selector `0x77` uses a different factory at
`0x821636`, requests `0x50` bytes, and calls reader `0x83E000`. Routing
the keyed object to the zero-key callback would require an unproved change
to its key or another producer. Actual runtime allocation and reachability
remain unknown.

### Selector 0x78: `OpenMovieDialog`

Entry37 maps selector `0x78` to VA `0xC1E36D` / raw case `0x81D76D`. It
allocates `0x30` bytes, stores local DWORD `0x80` (role unknown), and calls
constructor `0x526730`. The constructor passes selector `0x78` to helper
`0x5A14A0`, installs vtable VA `0x1C67028` (RTTI
`firefall::Character::OpenMovieDialog`), and zero-initializes DWORD `+0x28`.

The success path joins shared reader setup at raw `0x81FB27`; allocation
failure first zeroes ESI at `0x81FB25` before joining it. The setup passes
`+0x28` to reader `0x12EE010`, which consumes a NUL-terminated byte sequence
into the shared text state. The meaning of the field and the allocation-failure
consequence remain unresolved.

For the distinct zero-key `VendorProductsResponse`, reader `0x83DF60`
consumes an LE DWORD, eight raw bytes, an LE DWORD, NUL-terminated bytes,
another LE DWORD, and two byte-counted groups. The first group's entries
are pairs of DWORDs (`0x83BEC0`); the second's item reader `0x83D550`
reads eight raw bytes, three DWORDs, a group of
`[8 raw bytes][NUL-terminated bytes][DWORD][DWORD]` entries, a group of
two-string entries, and a byte normalized to zero or one (`0x83C8E0`,
`0x83D290`). Each group repeats after count `0xFF`; otherwise it ends.
With empty strings and groups the body is 23 bytes. Receiver `0xACE2E0`
passes the address of the whole structure at `+0x30`, not a text pointer,
to `0x991320`. On this conditional receiver path the NUL-terminated field
at message `+0x3C` is copied into the cached structure at `+0x0C`
(`0x855307–0x855327`, `0x994C15–0x994C30`). Lookup `0x991220` can return
that cached structure to `0xA17FC0`; projection `0x7C1560` then uses its
`+0x0C` text as the value for key `title` (raw string `0x1786794`,
`0x7C168A–0x7C16F2`). A null text pointer selects an empty-string value.
Other field meanings, text encoding and live delivery remain unknown.

### Selector 0x79: `PrivateDialog`

Entry38 maps selector `0x79` to VA `0xC1E39E` / raw case `0x81D79E`. It
allocates `0x40` bytes and writes stack local `[esp+0x20]=0x81` at raw
`0x81D7AC` (role unknown; not the message discriminator), then calls
constructor `0x526840`. The constructor passes selector `0x79` to helper
`0x5A1510`, installs vtable VA `0x1C67018` (RTTI
`firefall::Character::PrivateDialog`), and zero-initializes DWORDs at `+0x30`
and `+0x34`.

Reader `0x5EE900` reads a DWORD at `+0x28`, a raw QWORD at `+0x30`, and a
DWORD at `+0x38`, using readers `0x3370A0`, `0x356F80`, and `0x3370A0`
respectively; the last read ends at `+0x3C` (exclusive). The allocation-failure
branch zeroes ESI before reaching this reader; its runtime consequence and the
fields' meanings remain unresolved.

The keyed selector case at raw
`0x81D79E` requests
`0x40` bytes from `0x12B7FB0`, constructs `PrivateDialog` with `0x526840`, and
reads the body through `0x5EE900`. It is not established that this keyed
factory's result reaches the zero-key protocol-handler branch. On that
branch, `0x7FDC60` loads the queued
pointer at `0x7FDC6E`, pushes it at `0x7FDD4E`, and calls `0x81BB90` at
`0x7FDD4F`. The `0x79` case at raw
`0x81CA63` pushes the same parser argument and calls receiver slot `+0x168`
at `0x81CA82`. That `tfGameProtocolHandler` vtable slot contains VA
`0xECEF00` (raw `.text` `0xACE300`), whose first instruction tail-jumps to
`0x991510` (VA `0xD92110`). No message-object copy, field expansion, or
adjustment appears on this route. The discriminator switch assigns distinct
slots with `4 + 4*(id - 0x20)`; an exact-pointer scan of the requested original
found the `0xECEF00` vtable target only once, at raw `.rdata` `0x1870C28`
(slot `+0x168`). There is no evidence this thunk is shared by another
discriminator in that receiver route.

At `0x991510`, the handler reads `success` from `+0x28`, `product_id` from
`+0x30/+0x34`, `price_id` from `+0x38/+0x3C`, `vendor_id` from `+0x40`, and a
four-byte code-string pointer from `+0x44`; the pointed-to C string is external
to the message object. Its fixed fields therefore extend through `+0x48`
(exclusive), eight bytes beyond the parser's requested `0x40`. The parser's
reader ends at `+0x3C`; it does not read the second price DWORD or either
receiver field at `+0x40/+0x44`. The concrete constructor zeroes `+0x30` and
`+0x34`; its base helper writes through `+0x24`. No observed constructor or
reader store initializes `+0x3C`, `+0x40`, or `+0x44`. On a successful
response with a null or empty code string, the handler passes the `+0x44` slot
by reference to its fallback-string helper.

The allocation helper forwards the requested size to backend `0x12C8A20`.
For a `0x40` request, that allocator's small-block calculation uses an
eight-byte header and a rounded `0x48` total chunk. When a selected free block
has less than `0x10` bytes remaining, it keeps the whole block rather than
splitting it; a returned payload can consequently have eight bytes of slack.
The specific free block selected is runtime heap state, so this does not prove
that this message has a `0x48`-byte payload area. Even if it does, the
`+0x3C/+0x40/+0x44` contents are not serialized or initialized by the traced
keyed-parser path. Comparing this allocation to the zero-key receiver does
not establish a mismatch on a reachable route: zero-key factory `0x821706`
requests `0x48` bytes, and reader `0x83B9F0` reads the fields through `+0x44`.
Its body is `[byte][8 raw bytes][8 raw bytes][LE DWORD][NUL-terminated
bytes]`, with no intervening length prefix; the minimum is 22 bytes.
The conditional receiver calls these `success`, `product_id`, `price_id`,
`vendor_id`, and `code`, respectively. On nonzero success with empty code,
it supplies `PURCHASE_SUCCESSFUL` (`0x991548–0x991571`). Text encoding and
live delivery remain unknown.

### Selector 0x7A: `PublicDialog`

Entry39 maps selector `0x7A` to VA `0xC1E3EF` / raw case `0x81D7EF`. It
allocates `0x30` bytes, stores local DWORD `0x82` (role unknown), and calls
constructor `0x5268D0`. The constructor passes selector `0x7A` to helper
`0x5A1580` and installs vtable VA `0x1C66FF8` (RTTI
`firefall::Character::PublicDialog`).

Reader `0x5EE730` reads DWORDs at `+0x28` and `+0x2C` through `0x3370A0`.
The allocation-failure branch zeroes ESI before reaching this reader; its
runtime consequence and the fields' meanings remain unresolved.

For distinct zero-key `ConductorGlobalAnnouncement`, `0x83B8F0` calls
`0x83B7A0`, then reads a byte. That nested reader consumes three LE DWORDs,
two NUL-terminated strings, two optional fields, a third string, then two
more optional fields. Each of the first two optional fields is a presence
byte followed, when nonzero, by a DWORD and another presence-prefixed
DWORD (`0x83AF10`, `0x83B150`, `0x5F9E50`). The third optional field is
a presence byte followed, when nonzero, by a string and a chunked DWORD
list (`0x83B3C0`, `0x6095C0`); the fourth contains two DWORDs and a
string when present (`0x83B680`). A zero count ends a chunked list and
`0xFF` requires another count. Empty strings and absent optionals give a
20-byte body. The conditional receiver inserts or updates an entry for
nonzero final byte, or removes it for zero, using the third DWORD as key
(`0x4D6C10`); event `357` receives null payload arguments. Encoding,
runtime routing and delivery are unknown. On the nonzero branch, the optional
text-and-DWORD-list block at message `+0x5C` is copied into the stored record
at `+0x34` (`0x51A7D4`, `0x51A2E0`). The bounded projection at `0x7C5630`
does not directly reference that block; this does not exclude other consumers.

### Selector 0x81: `InventoryUpdate` stat records

The keyed Character factory case `0x81D9E8` constructs selector `0x81`
through `0x526D80` and uses reader `0x5ECBC0`. The reader first consumes a
byte into message `+0x28` and an item collection into `+0x2C`; its next
collection at `+0x38` uses `0x5EC750`. On normal parsing, each record is
`LE32 key, NUL-terminated text, LE32 value, u8 type, LE32 auxiliary`;
counts are byte-chunked, with `0xFF` continuing and a smaller count
terminating. The reader also consumes further fields after this collection;
these bytes alone do not form the complete message (`0x5ECBC0–0x5ECC0A`,
`0x5EC785–0x5ECA76`).

On the conditional BaseController receiver path, slot `+0x24` in the
file-backed vtable at raw `0x1863248` selects `0x4C8800`, which passes the
message to `0x8B5860` using owner `+0x4130` (`0x54052D–0x540533`,
`0x4C8A30–0x4C8A57`). A missing-state diagnostic does not visibly return.
Message byte `+0x28` nonzero invokes `0x1343610` before applying the
records; that helper clears each numeric-key row's text-entry vector while
retaining the rows (`0x8B589F–0x8B58A6`, `0x1343655–0x1343676`).
`0x8B5AC3–0x8B5AEB` applies the `+0x38` records in order through
`0x1341430 → 0x13410D0`: zero keys are ignored; new rows take the record's
type, while existing rows keep theirs. For an existing key and
matching text, the value and auxiliary DWORD are replaced; otherwise an
entry is appended (`0x1341100–0x1341286`). Text comparison is
case-sensitive and bytewise through the first NUL; duplicates update the
first matching child, so repeated key/text records replace value and
auxiliary in input order. Null text uses fallback VA `0x1C5EA68`; its
equivalence to empty text is not established (`0x13411D8–0x134123A`).
Only a missing key takes the row-construction and `0x1345570` path;
reset retains keys, so repopulating a retained key does not take that path
(`0x1341140–0x13411A2`, `0x1343655–0x1343676`). Other collections, indirect
effects, actual receiver binding and delivery remain unproved. This is the
same owner `+0x4130` queried by `GetAchievementPointTotal` in
`MatrixSecondaryCore.md`, not the separate owner `+0x43C4` state.

The selector-to-slot connection is file-backed: controller `+0x2C` must be
nonnull; selector `0x81` indexes byte `0x0B` at raw `0x5411CA`, then the
DWORD at raw `0x541098` resolves to case `0x540513`, which passes the
message pointer through slot `+0x24` (`0x5403A4–0x5403C4`,
`0x54052D–0x540533`). An earlier optional controller hook can affect
contents, and actual receiver selection remains unknown.

The item collection at `+0x2C` is parsed by `0x5EBC10 → 0x5EB240`.
Each byte-chunked record contains, in wire order, `u8 operation`, `LE32 A`,
`LE64 B`, `u8 C`, `LE32 D`, `u8 E`, three `LE16`s, `u8 F`, a
byte-chunked sequence of pairs of LE32 bit patterns, `LE16 G`, and a
byte-chunked sequence of LE32 values. Every operation reads the full record;
the minimum is 30 bytes with both nested collections empty
(`0x5EB240–0x5EB2D3`, `0x5EBE10`, `0x600060`, `0x6002C0`).

After the optional `+0x28` reset, the receiver handles these records in
order. Operations 0 and 1 use the same upsert path, looking up B with its
low byte cleared. An existing item replaces A, D, E, the three words, F,
G and the nested vectors; C is replaced only if its existing value is zero,
and stored B is not overwritten. A miss takes the construction path. For
operation 2, the same masked-B lookup removes a matched item only when A
is zero or equals its existing A; misses and mismatches log instead.
Other operation bytes take no direct item action in this loop
(`0x8B58C0–0x8B58D7`, `0x1340E90–0x1341051`, `0x1342AD0–0x1342B65`).
Invalid or sentinel B values can reach a diagnostic on the upsert miss
path, but no safe early return is established (`0x1340CCF–0x1340CFF`).

For each `+0x38` numeric record, `0x4C8800` lower-bounds a runtime
56-byte catalog by unsigned row DWORD `+0x10`, then requires an exact key.
When row flag `+4 & 4` is clear, event 80 receives `sdb_id` and `quantity`
from the row key and record value. If row byte `+0x30` is 13, it also
receives `resource_type`: `temp_resource` for record type 6, otherwise
the record text. Independently, matching key `0x221A3` dispatches event
141 with `quantity`. The later `+0x2C` item records use their A field for
the same lookup and, if eligible, emit event 80 with `sdb_id`, `quantity`
equal to operation != 2, and `guid` from B (`0x4C8AB4–0x4C8BD4`,
`0x4C8C83–0x4C8D16`, `0x4C8DA2–0x4C8EDF`, `0x321DB0`).

Event 79 fires when either collection has an eligible event-80 record,
but its indirect call passes null even though a `reset` payload was
constructed. Event 78 additionally requires an eligible catalog row
with flag `+4 & 0x40`; event 81 requires an eligible `+0x38` record and
carries `minerals_changed: false` (`0x4C8F6D–0x4C9132`). These are
static dispatch paths; catalog ordering and contents, event consumers and
delivery are unknown.

After the `+0x38` collection, `0x5ECBC0` consumes a further collection
through `0x5EAE50`, a byte at `+0x50`, an item collection at `+0x54`,
and another `0x5EC750` collection at `+0x60`. Its records therefore have
the same wire layout as `+0x38`. When byte `+0x50` is nonzero,
`0x8B5860` clears and rebuilds separate state, and applies `+0x60` records
to a keyed collection at the `+0x4130` state's `+0x74`. It passes each key,
text, value and auxiliary DWORD to `0x13410D0` with type forced to `5`
and limit `0x3FFFFFFF`; the parsed record type is not passed on this path
(`0x8B5C21–0x8B5C2B`, `0x8B5D0D–0x8B5D26`,
`0x8B6058–0x8B60D5`). When `+0x50` is zero, this processing is skipped.

The `+0x54` item collection uses the same wire reader as `+0x2C`, but
when `+0x50` is nonzero it replaces the separate state container at
`+0x4130` state `+0x54`, including clearing it for an empty collection.
Each input record constructs a fresh item; its operation byte is not used
to select upsert or deletion on this path. The container key is B with its
low byte cleared, while the constructed payload retains original B.
Duplicate normalized keys discard the new node, so the first input wins
under normal allocation; iteration order is not established
(`0x8B5C21–0x8B5CDB`, `0x8B5D65–0x8B5E45`,
`0x8BC64E–0x8BC69A`). After processing, nonzero `+0x50` also dispatches
event 83 with null arguments (`0x4C91E9–0x4C91FD`).

The `+0x44` collection read by `0x5EAE50` is a byte-chunked sequence of
`LE32, LE32, text, text, LE32, C(entry)`, where text is NUL-terminated
and `C` has the same `0xFF` continuation rule. Its nested entries use
`0x5EA1B0`, the same entry grammar documented for ordinary `0x77` in
`MatrixSecondaryCore.md`; in particular the gate-set path overwrites the
destination of the third pre-gate DWORD. Records are appended in input
order on normal parsing (`0x5EAF5F–0x5EB062`, `0x5EA430–0x5EA4F6`,
`0x5EA201–0x5EA281`, `0x5EB18C–0x5EB1B2`).

A nonempty `+0x44` vector is copied and processed before replacing the
state vector at `+0x48`; an empty vector skips that replacement. The earlier
`+0x28` reset independently clears the same state vector, so an empty input
with reset is not equivalent to an empty input without it
(`0x8B5AF3–0x8B5B2C`, `0x134367F–0x13436A2`). Replacement skips outer
records with a zero first DWORD and appends the others. Each appended record
is then passed to a helper that searches the first matching first DWORD and
assigns it a transformed copy; duplicates are not simply deduplicated and
the full transformation remains unproved (`0x1341F1D–0x1341F6D`,
`0x13420A5–0x13420AA`, `0x1341BB6–0x1341C03`).

Before that update or reset, `0x4C8800` constructs
`BattleframePurchased` if the old `+0x48` vector has nonzero count N and
the incoming `+0x44` vector has N+1 records, including any zero-key records.
A selected view, nonzero view `+0x820`, and signed view `+0x0C > 3` gate
submission (`0x4C89BD–0x4C8A12`, `0x4F9586–0x4F95DA`). On the normal
serialization path the channel-2 application buffer is exactly nine bytes:
the unchanged QWORD from `[[receiver+0x174]+0x18/+0x1C]`, then byte `6E`.
The key's low byte is not forced to `04`; an out-of-range non-sentinel low
byte reaches a diagnostic, not a demonstrated rejection
(`0x52E7E8–0x52E823`, `0x5A4A78–0x5A4A81`, `0x506064–0x5060AD`,
`0x50B8A1–0x50B8B9`, `0x325C1D–0x325C27`). The count comparison does not
prove a purchase or delivery.

### Selector 0x82: `UnlocksUpdate` dialog-script records

The keyed Character factory case `0x81DA39` constructs selector `0x82`
through `0x526FA0`. On normal parsing, the body starts with a byte followed
by chunked category records. Each record is NUL-terminated category text,
then two chunked lists: the first contains `LE32 key`, two independently
presence-prefixed LE32 values, and presence-prefixed NUL-terminated text;
the second contains `LE32 key` and one presence-prefixed LE32 value.
Each nonzero presence byte includes its value. Every list uses a byte count,
with `0xFF` continuing to another count (`0x81DA65`, `0x5E7270`,
`0x5E5430`, `0x5E5C00`, `0x5F9E50`, `0x5E4C20`). These are wire fields,
not the in-memory 28-byte record stride.

A nonzero initial byte clears the handler's category tree, adds `reset: true`
to its event payload and calls `0x7E4580` to repopulate catalog-derived
defaults; it does not merely leave empty state (`0x7E3C75–0x7E3CBA`).
For each category, the handler operates on a temporary copy of its state.
It processes the second list first: for an existing record key, it removes
inner entries keyed by the optional DWORD, or zero when absent, and removes
the record if empty. It then processes the first list, looking up or
inserting by record key, replacing or clearing associated text according to
its presence, and setting an inner value using the two optional DWORDs,
each defaulting to zero (`0x7E3E75–0x7E3F93`, `0x7E3FA1–0x7E40F0`).
The temporary category is committed only when nonempty: deleting its final
record without adding another does not overwrite the old category
(`0x7E41F4–0x7E4324`). Duplicate categories are processed in order.

On normal completion the handler makes an indirect event-132 call even for
an empty update. Its payload contains a `types` object with each processed
category set true, and `reset: true` only for a nonzero reset byte
(`0x7E3C71–0x7E3CAA`, `0x7E4327–0x7E4338`, `0x7E43CF–0x7E43F5`).
Event delivery and allocation-failure behavior remain unknown.

On the conditional BaseController path, slot `+0x28` selects `0x4C9440`,
which calls `0x7E3B90`. That handler compares category text exactly with
the file-backed `dialog_script` literal at raw `0x178744C` and, for each
first-list record on that branch, passes its first DWORD to `0x937EE0` when
the achievement state is nonnull (`0x7E3D58–0x7E3DA2`,
`0x7E3FA1–0x7E3FB8`, `0x7E413C–0x7E41DD`). The separate
`certificate` literal at raw `0x1787424` gates different handling. The
achievement catalog lookup and bit update are documented in
`MatrixSecondaryCore.md`. For `certificate`, first-list keys and second-list
keys with a matching existing category entry are looked up in the handler's
separate keyed collection at `+0x2C`. A nonempty match range sets a flag
that conditionally invokes `0x7E5440` after processing; the initial reset
path can also set that flag (`0x7E3CBA`, `0x7E3EC3–0x7E3F0E`,
`0x7E40F5–0x7E4138`, `0x7E43CF–0x7E43D9`, `0x7E6980`). `0x7E5440` can
update separate state and pass it to the current chat object, subject to
its own conditions (`0x7E5AF0–0x7E5B1C`); the resulting user-visible
behavior is unknown. Callback selection, state availability and network
delivery are conditional; no runtime behavior was observed.

### Selector 0x83: `WorkbenchUpdate`

The keyed Character factory `0x81DA96` constructs selector `0x83` through
`0x527080` and calls reader `0x5E4180`. Let `C(X)` be byte-chunked
collections, where `0xFF` consumes 255 entries and continues; any smaller
count terminates. The normal body is:

```text
u8 reset
C(LE64 removal_key)
C(workbench_record)

workbench_record:
  LE64 key, LE32, LE32, LE32
  C(LE32, C(LE32, LE32, LE32, NUL-terminated text))
  u8 boolean, LE32
  C(LE32, LE32, LE32, C(LE32))
  LE32, LE32, u8 boolean, LE64
```

The record booleans normalize nonzero to 1. Empty collections produce a
three-byte body; one minimum record is 44 bytes. Readers are `0x5E4180`,
`0x5E3F30 → 0x5E3770`, `0x5E2D60 → 0x5E25E0`, and `0x5E3540`;
wire meanings and malformed-input handling remain unknown.

On the conditional BaseController path, selector `0x83` maps through
byte `0x0D` at raw `0x5411CC` and DWORD raw `0x5410A0` to `0x540565`,
which calls slot `+0x2C`; the inspected vtable resolves that slot to
`0x4C9480`. The receiver sets byte `+0x210`, clears owner vector
`+0x15DC` when reset is nonzero, removes the first matching record for each
removal key, then replaces the first matching record or appends each input
record (`0x4C94C6–0x4C94F1`, `0x4C9632–0x4C967F`,
`0x4C9778–0x4C97B0`). Its event-133 `updated` object contains numbered
removal keys followed by input record keys, including unmatched removals;
the call occurs even when both lists are empty (`0x4C97E9–0x4C97FD`).
The consumer `0xA12750` builds structured output from the vector in
184-byte strides, passes each record to `0xA11F10`, and uses its DWORD
at `+0x10` in a separate lookup (`0xA127AE–0xA127C9`,
`0xA1282D–0xA12852`). It also emits a boolean from a nested object's
`+0x210`, but that object is not yet shown to be the receiver above.
Runtime binding, event consumers and delivery are unproved.

The static registration sequence associates `Player.GetWorkbenches` with
thunk `0xA47920 → 0xA12750` (`0xA328EE–0xA32906`; registration name at
raw `0x17A8E40`). Record serializer `0xA11F10` labels the first QWORD
`workbench_guid` and DWORD `+0x08` `blueprint_id`, attempting to format
nonzero values as decimal text; it labels DWORDs `+0x0C` and `+0x10` as
`repetitions` and `position`, byte `+0x50` as `marked_complete`, and
DWORD `+0x54` as `rb_complete_cost`. It exposes `inputs` from the vector
at `+0x14` and `outputs` from the vector at `+0x58`. Timer fields are
conditionally constructed when record DWORD `+0xA4` is nonzero; the
labels include `elapsed_seconds`, `seconds_remaining`,
`total_seconds_required`, `started_at`, and `ready_at`
(`0xA11F4D–0xA123C7`). These are static output bindings, not proof of
runtime invocation or of the units and origin of every wire value.

### Selector 0x84: reward-shaped update

The keyed Character factory case `0x81DAE7` calls constructor `0x527190`
with selector `0x84` and reader `0x5E1B50`. Its successful-read body is
`LE32, LE16, LE16, LE16, LE32, LE32, u8, u8, u8 presence`, followed by
`LE64` only when presence is nonzero (`0x5E19A0`, `0x5E1B50`,
`0x5FDA00`). The minimum is 21 bytes, or 29 with the optional QWORD.
The first six fields are contiguous on the wire despite padding in the
message object.

The conditional controller mapping uses raw byte `0x5411CD = 0x0E`,
DWORD `0x5410A4`, case `0x5405E0`, and slot `+0x38`, which the inspected
vtable resolves to `0x4CA340`. The handler uses the optional QWORD's
low-byte-cleared key for a lookup or, if absent, a controller-held fallback.
It assembles an intermediate record and passes it to `0x96E2F0` with
the last argument zero (`0x4CA383–0x4CA49B`); that helper conditionally
emits event 116 depending on a catalog lookup and flag
(`0x96E351–0x96E38E`, `0x96E4A8–0x96E4F7`). Another current-chat
branch calls a separate helper. Field meanings, runtime binding, event
delivery and indirect effects remain unproved.

On that event path, `itemTypeId` comes from message DWORD `+0x28`;
`quantity` and `boosted` come from WORDs `+0x2C` and `+0x30`, and are
emitted together only if quantity is nonzero. `quality` is the WORD at
`+0x2E`, emitted if nonzero. The two DWORDs at `+0x34/+0x38` are
considered for `modules`, with zero entries omitted. The byte at `+0x3C`
is read but is not part of this copied DWORD range. Message byte `+0x40`
selects `rewardType: match_reward` for 2, `encounter_reward` for 3, or no
such field otherwise. `lootedBy`, `lootedTo` and `lootedToId` come from
lookup or controller state, not directly from those numeric fields
(`0x4CA410–0x4CA49B`, `0x96E3AB–0x96E4D7`; file-backed literal bytes
at raw `0x17972FC–0x1797420`).

### Selector 0x85: structured event update

Keyed factory case `0x81DB38` constructs selector `0x85` and invokes
reader `0x5E11A0`. With `C` denoting the byte-chunked collection described
above, the successful-read body is:

```text
LE32, LE32, LE32,
C(LE32, u8, LE32, NUL-terminated text),
C(LE32, LE16, LE16, LE16, LE32, LE32, u8),
C(LE32, LE16, LE16, LE16, LE32, LE32, u8),
LE64, u8, LE32, u8, u8, C(u8, LE32)
```

The two middle collection records are 19 wire bytes each; the minimum
empty-collection body is 31 bytes. Reader chain `0x5E0D20` calls
`0x5DFFB0` and twice `0x5E0BA0 → 0x5E19A0`; `0x5E0E90` reads the final
collection. String encoding and field semantics are unknown.

The conditional controller route maps raw byte `0x5411CE = 0x0F` and
DWORD `0x5410A8` to case `0x540609`, slot `+0x3C`, and inspected vtable
handler `0x4C9C10`. The handler builds a temporary structured payload and
calls event 364 (`0x4CA29A–0x4CA2AC`); downstream state effects and
runtime delivery are unknown.

File-backed output labels include `completion_id` for message DWORD
`+0x28`, `screen_type` for byte `+0x424`, `experience` for DWORD
`+0x420`, and conditional `resource_target_id` for QWORD `+0x410`.
`display_quality` is selected using byte `+0x425`, while
`resource_target_type` is selected using byte `+0x418`. The handler
constructs `stats` from collection `+0x38`, `rewards` from `+0xD4`,
and `reputation` from `+0x428`; it also performs lookups for `title`
and `event` (`0x4C9CC4–0x4CA2AC`). Literal strings are file-backed at
raw `0x1758554–0x175862C`; their meanings and downstream consumers are
not established by the labels alone.

For `display_quality`, values 0–5 select `salvage`, `common`, `uncommon`,
`rare`, `epic`, and `legendary`; values at least 6 omit the field.
`resource_target_type` maps 0–3 to `DEFAULT`, `PERMANENT`, `TEMPORARY`,
and `OUTPOST`, respectively, and other values to `UNKNOWN`. Each stat's
type byte maps 0–4 to `NumericValue`, `Percent`, `Time`,
`LocalizedString`, and `String`, with other values `UNKNOWN`
(`0x4C9D56–0x4C9DD0`, `0x4C9F75–0x4C9FB3`; the original
`display_quality` table is raw `0x185B134`).

### Selector 0x86: tracker update

The keyed reader `0x5DF080` consumes `LE64 key, u8 mode, LE32 value,
u8 kind, NUL-terminated text, u8 flags`; the minimum body is 16 bytes.
The conditional controller path uses raw byte `0x5411CF = 0x10`, DWORD
`0x5410AC`, case `0x54058E` and slot `+0x30`, which the inspected vtable
resolves to `0x4C9930 → 0x6A0160`.

The latter looks up the key: mode zero removes an existing entry; a nonzero
mode creates a missing entry or updates an existing one. Creation with mode
2 calls event 247 with `entityId` and `tracking: true`; removal of an
entry whose stored mode is 2 calls it with `tracking: false`
(`0x6A01D0–0x6A0356`, `0x6A039A`, `0x6A06C1–0x6A071C`; literal bytes at
raw `0x1769974`, `0x1769594`, `0x176B0AC`, `0x176B0A0`).
Existing-entry updates do not take the creation-event branch. Mode and
other field meanings, live binding and delivery remain unknown. For a
new entry, an all-zero input key causes the constructed object's base
constructor to generate a replacement ID; insertion and the creation
event use the stored ID, not necessarily the wire key (`0x69F920 →
0x8844B0 → 0xC62D30`, `0xC62D82–0xC62D9E`,
`0x6A0296–0x6A02BD`). The factory case is `0x81DB8C`, whose constructor
`0x5273B0` supplies selector `0x86`; file-backed RTTI text at raw
`0x1A0EFE4` names `TrackerEvent@Character@firefall`.

### Selector 0x87: tracker pulse

The keyed factory case `0x81DBDD` invokes constructor `0x527430` and
reader `0x5DEDB0`. The successful-read body is 56 bytes: an eight-byte
key followed by twelve four-byte fields (`0x5DEDC1–0x5DEE45`). Some
fields use distinct helpers but their semantic types are not established
by their common wire width alone.

The conditional controller mapping uses raw byte `0x5411D0 = 0x11`,
DWORD `0x5410B0`, case `0x5405B7`, and slot `+0x34`; the inspected
vtable selects `0x4C9940`. This compares the seventh four-byte field
(body `+0x20`, message `+0x48`) with owner `+0x15D4`. A mismatch passes
a synthetic mode-zero update with the incoming key to the tracker handler.
On a match, `0x6A0450` looks up and updates a matching tracker; if absent,
the caller constructs `RequestTrackerUpdate` and passes it to a selected
view when one exists. If an update succeeds, a current-chat check can
instead dispatch event 262 with null arguments
(`0x4C9976–0x4C99E4`, `0x4C9A1B–0x4C9A9C`, `0x6A0450`).
Runtime binding, transport delivery and the fields' meanings remain
unproved.

On the matching-context, missing-key branch, the request is handed off
only if a selected view exists, its `+0x820` is nonzero and its signed
`+0x0C` exceeds 3 (`0x4C9A6A–0x4C9A9C`, `0x4F9646–0x4F9653`). The
normal application buffer is 17 bytes: unchanged QWORD from
`[[receiver+0x174]+0x18]`, byte `D9`, then the unchanged incoming key.
The first QWORD's low byte is not forcibly replaced. The write sequence
is `0x50B981–0x50B99E`; the send path supplies channel 2 at `0x5061DC`.
This is not proof of actual network delivery.

### Selector 0x88: priority target update

The keyed Character factory table entry raw `0x821918` targets case
`0x81DC2E`, which constructs selector `0x88` with `0x5274C0` and invokes
reader `0x5DEBF0`. The successful-read body is 20 bytes: an eight-byte
value followed by three four-byte values (`0x5DEBFA–0x5DEC1F`). Their
semantics are unknown.

On the inspected BaseController path, if an earlier optional hook leaves
the selector unchanged and controller `+0x2C` is nonnull, raw dispatch
byte `0x5411D1 = 0x4B` and DWORD `0x541198` select `0x541052`, the
unhandled-message logging path, rather than a receiver callback. The
earlier hook at controller `+0x10`, other controller routes, live binding
and delivery remain unresolved (`0x540387–0x5403BD`, `0x541052–0x541068`).

### Selector 0x89: resource node completion

The keyed Character factory case `0x81DC7F` invokes constructor
`0x527550` and reader `0x5DE700`. Successful-read body:

```text
LE64, LE64, LE64, NUL-terminated text,
LE32, LE32, u8, LE32, u8, LE32, C(LE32, LE16, 4 bytes)
```

`C` is the byte-chunked collection described above; the minimum body is
44 bytes (`0x5DE700`, `0x5DE550`). The handler uses a scalar floating
load for the second LE32, but the remaining wire meanings and string
encoding are not established.

The conditional controller mapping uses raw byte `0x5411D2 = 0x12`,
DWORD `0x5410B4`, case `0x540632`, and slot `+0x40`, resolved in the
inspected vtable to `0x4CA690`. If receiver owner `+0x43C0` is nonnull,
the handler builds a temporary record and passes it to `0x95C390`, which
copies it into that object's state at `+0x18` and dispatches event 255.
That payload includes `destroyed` from the first byte, `completion` from
the second LE32, `scanId` from the following LE32, and `quantity` from
the final LE32 (`0x4CA6C3–0x4CA767`, `0x95C3BC–0x95C46B`;
file-backed literals at raw `0x17963D0–0x1796404`). The first byte is
normalized to boolean. Runtime binding and delivery remain unknown.

### Selector 0x8A: found resource areas

The keyed Character factory case `0x81DCD0` invokes constructor `0x5276E0`
and reader `0x5DD9A0` on message `+0x28`. The body is a byte-chunked
collection of five four-byte values per record; an empty collection is
one zero byte. The first three fields are loaded using scalar floating
instructions, but their semantics are unknown.

Conditional controller dispatch maps raw byte `0x5411D3 = 0x13` and
DWORD `0x5410B8` to case `0x54065B`, then slot `+0x44` and inspected
handler `0x4CA7C0`. When the indirectly resolved object's `+0x10` equals
1, the handler copies the message vector into its `+0x88` vector and
sets `+0x10` to 2; an empty input clears it
(`0x4CA817–0x4CA835`). Allocation and diagnostic behavior, other routes,
runtime binding and downstream consumers remain unknown.

### Selector 0x8B: geographical report response

The keyed Character factory case `0x81DD23` invokes constructor
`0x5277D0` and reader `0x5DCF10`. Its successful-read body is
`LE32 scanId, 3 × 4 bytes, u8, C(LE32, LE16, 4 bytes)` with a minimum
length of 18 bytes. `C` is byte-chunked as described above; scalar
floating loads are used for the three top-level values and the last
four-byte field of each record (`0x5DCF10–0x5DCF54`, `0x5DE550`).

Conditional controller dispatch maps raw byte `0x5411D4 = 0x14` and
DWORD `0x5410BC` to case `0x540684`, slot `+0x48` and inspected handler
`0x4CA850`. A null owner `+0x43C0` skips processing. For a zero body
byte, event 251 includes `empty: true` and floating fields `x`, `y`,
`z`. Otherwise the handler passes a copied record to `0x95BCD0`: a
nonzero scan ID matching an existing record returns before notification;
a nonzero new ID is inserted. Zero IDs bypass insertion. Event 252 then
includes `ownerId` and either `scanId` or, for zero ID, `empty: true`
(`0x4CA891–0x4CA9CF`, `0x95BD00–0x95BD94`,
`0x95BE86–0x95BECD`). Runtime delivery and downstream effects remain
unproved.

Static game API registrations include `GetResourceScanIds`,
`GetResourceScanInfo`, and `AcceptResourceScan`
(`0xA30DCD–0xA30E17`). The info consumer looks up the first matching ID
and exposes `ownerId`, `locked`, `x`, `y`, `z`, and a `composition`
collection; its entry labels identify the record fields as `itemTypeId`,
`resource_quality`, and floating `percent`
(`0xA248D4–0xA24B4C`).

A separate `GeographicalReportRequest` path constructs selector `0xB8`
with a locally selected byte, then conditionally hands it to a selected
view (`0x4BD8AF–0x4BD941`). The normal channel-2 application buffer is
the eight-byte target key with low byte replaced by `02`, byte `B8`,
and the status byte (`0x3264C0`, `0x505CC7–0x505D1C`,
`0x50B5E1–0x50B5FE`). The selected view must have nonzero `+0x820`
and signed `+0x0C > 3` (`0x4F9430`). The names suggest a request/response
relationship, but correlation and delivery are unproved.

### Selector 0x8C: resource location infos response

The keyed Character factory case `0x81DD74` invokes constructor
`0x5278C0`, reader `0x5DC750` and then byte reader `0x337180`.
Successful-read body: `C(3 × 4 bytes, LE32, C(LE32, u8)), u8`. The two
collections are independently byte-chunked; the minimum body is
`00 00`. The first three fields are loaded using scalar floating
instructions, but their semantics remain unknown.

Conditional controller dispatch maps raw byte `0x5411D5 = 0x15` and
DWORD `0x5410C0` to case `0x5406AD`, slot `+0x4C` and inspected handler
`0x4CAA70`. If owner `+0x43C0` exists and its byte `+0x64` is nonzero,
the handler appends incoming records to its `+0x58` vector. A nonzero
trailing byte then sets `+0x64` to 1 and dispatches event 258 with
`type: "resources"`, including when the input collection is empty
(`0x4CAA70–0x4CAA95`, `0x95C63B–0x95C697`). Gate activation,
allocation behavior, runtime binding and delivery remain unknown.

### Selector 0x8D: UI named-variable update

The keyed Character factory case `0x81DDD1` invokes constructor
`0x5279E0` and reader `0x5DB390`. The successful-read body is exactly
eight bytes: an LE32 lookup key and four bytes subsequently loaded as a
single-precision float (`0x5DB39E–0x5DB3A9`).

Conditional controller dispatch maps raw byte `0x5411D6 = 0x16` and
DWORD `0x5410C4` to case `0x5406D6`, slot `+0x50` and inspected handler
`0x4CAAA0`. It searches the owner tree at `+0x4C4`; if found, it replaces
node `+0x20` and calls event 316 with `type`, existing-node `key`, and
floating `value`. A missing tree entry skips the update and event; a
type lookup can use the literal `unknown`
(`0x4CAACE–0x4CAB95`; literals at raw `0x1758674`, `0x1758678`,
`0x1758698`, `0x17586A0`). Node creation, event consumption, binding and
delivery remain unproved.

### Selector 0x8E: duel notification

The keyed Character factory case `0x81DE22` invokes constructor
`0x527A70` and reader `0x5DAEA0`. Successful-read body:

```text
u8 state, NUL text reason, LE64, NUL text initiator,
LE64, NUL text recipient, C(LE64), C(LE64),
LE16, LE16, LE32, u8 result, LE64, LE64
```

`C` is byte-chunked as described above; the minimum body is 47 bytes.
The reader chain is `0x5DAEA0 → 0x5DAD30`, with `0x34F7D0` for each
team list. Unnamed field meanings and text encoding are unknown.

Conditional controller dispatch maps raw byte `0x5411D7 = 0x17` and
DWORD `0x5410C8` to case `0x5406FF`, slot `+0x54` and inspected handler
`0x4CABE0`. A current chat object and nonempty initiator are required
for `0x8FBC70` to update a chat-owned entry and call event 127. Its
payload includes `state`, `reason`, `initiator`, `recipient`,
`myTeamSize`, `theirTeamSize`, and `myResult`; state 2 adds
`duelDelaySecs`, otherwise it adds `timeUntilStart`. The team lists are
compared with a local QWORD, with a second-list match overriding the
first; if no local object exists the comparison QWORD is zero. Only
side 1 assigns the first list to `myTeamSize`; side 0 or 2 assigns it
to `theirTeamSize`. Result byte `FF` produces `incomplete`, zero produces `draw`,
and other values select `victory` if equal to that selected side or
`defeat` otherwise (`0x8FBCB6–0x8FBFEE`). The final message QWORD is not
passed to this handler. State bytes 0–7 map respectively to
`UNINITIALIZED`, `ERROR`, `DELAY`, `CANCELLED`, `PROPOSED`,
`CONFIRMED`, `ACTIVE`, and `COMPLETED`; other values map to `UNKNOWN`.
These literals and `myResult` are confirmed from original file bytes.
Runtime binding and delivery remain unproved.

### Selectors 0x8F and 0x90: UI query and cancellation

The keyed Character factory case `0x81DE76` constructs selector `0x8F`
with `0x527C80`. Reader `0x5DA900` consumes this successful-read body:

```text
LE64 queryId, LE32 query-type key, LE32 prompt override,
C(LE32 input key, LE32 value)
```

The minimum body is 17 bytes. Reader `0x5DA630` clears the input map
first and assigns each parsed value by key, so later duplicate keys
replace earlier values under normal allocation.

Conditional controller byte `0x5411D8 = 0x18` selects DWORD
`0x5410CC → 0x540728`, slot `+0x58 → 0x4CAC10`. Handler `0x976C50`
ignores a query already in its container. Otherwise `0x976520` looks
up the query type: on success it calls event 366, after which the
handler stores a copy; a missing type does not take this insertion
path. Event fields include `queryId`, `queryType`, `options` and
`inputs`, with `prompt` and `title` conditional on available IDs;
catalog data supplies additional content and input-key names
(`0x97655C–0x976B8D`). Original file bytes confirm these literals.

The neighboring keyed selector `0x90`, RTTI `UiQueryCancelled`, is
constructed via case `0x81DEC7 → 0x527DB0`; its inspected reader
consumes exactly eight body bytes (`0x81F72E–0x81F741`). Conditional
controller byte `0x5411D9 = 0x19` selects DWORD
`0x5410D0 → 0x540751`, slot `+0x5C → 0x4CAC30`. That handler searches
the container with both DWORDs of the body value. A match calls event
367 with the matched node's separate `queryId` QWORD and then removes
the node; a miss does neither (`0x4CAC3D–0x4CAC65`, `0x976D30`).
Equality of the stored `queryId` and wire key, runtime binding and
delivery are not established.

The statically registered `Game.RespondToServerQuery` wrapper
`0xA46690 → 0x9E1290 → 0x976E80` looks up the query in this manager.
An absent query returns without sending; an empty option selects code
zero, while a nonempty option must resolve to a nonzero catalog code.
Supplied named outputs are checked against the applicable catalog list.
The query is removed before the selected-view/send gate is evaluated,
and is not restored when that gate fails (`0x976EB4–0x97709A`).

On the normal channel-2 path, the application buffer is:

```text
LE64 target key with low byte replaced by 02, u8 3B,
LE64 queryId, LE32 option code, C(LE32 output key, 4-byte float)
```

The empty-map minimum is 22 bytes; writer `0x982BC0` calls map writer
`0x5B39F0`. Outgoing selector `0x3B` is distinct from incoming
cancellation `0x90`; runtime API binding, delivery and transport
framing beyond this buffer remain unproved.

### Selector 0x91: queue information response

The keyed Character factory `0x81DEF8 → 0x527E40` constructs the
RTTI-named `FetchQueueInfo_Response`. Its successful-read body is:

```text
u8 status, C(queue)
queue:
  LE32 id, u8 qualifies, u8 challengeEnabled,
  NUL gametype, NUL displayKeyName, NUL displayKeyDesc,
  LE32 zoneId, LE32 missionId, C(LE32 id, u8 passed),
  C(LE32, NUL text, u8, u8, u8, NUL text, 5 × LE16),
  C(LE32, LE32), C(LE32, NUL text),
  C(LE32, LE32), C(LE32, NUL text)
```

The minimum body is two bytes. Reader chain `0x81DF24–0x81DF3B →
0x5D9540 → 0x5D6B10` calls nested readers `0x5D4E40`, `0x5D5650`,
`0x5D5E60` and `0x5D68A0`; the two top-level queue booleans normalize
nonzero bytes. Remaining field semantics and text encoding are not
fully established.

Conditional controller byte `0x5411DA = 0x1A` selects DWORD
`0x5410D4 → 0x5407F5`, slot `+0x6C → 0x4CBD20`. The handler calls
event 174 even with no queues, and derives its `success` boolean from
whether status equals 1 (`0x4CBDA7–0x4CBDC4`, `0x4CC610–0x4CC623`).
Runtime binding, delivery and malformed-input behavior are unknown.

### Selector 0x92: match queue response

The keyed Character factory `0x81DF55 → 0x527F20` constructs
`MatchQueueResponse`; reader `0x5D4790` consumes:

```text
u8 status, u8, C(LE64), LE32, LE64, LE64, LE32
```

The minimum body is 27 bytes. Conditional controller byte
`0x5411DB = 0x1B` selects DWORD `0x5410D8 → 0x5407CC`, slot
`+0x68 → 0x4CC6B0`. That handler forwards the first QWORD but not the
second to `0x85D980`. The latter accepts the final DWORD only when it
equals 9 or receiver `+0x78`. For zero status it calls event 173 with
a localized `text` field selected through `0x85ABE0` using the second
byte, QWORD list and following LE32;
for nonzero status, a nonzero first QWORD and a current-chat identity
match lead to `0x6E4D60` (`0x85D980–0x85DAD1`). The event label was
checked in original file bytes. Downstream effects, field meanings,
runtime binding, delivery and malformed-input behavior remain unknown.

### Selector 0x93: challenge creation response

The keyed Character factory `0x81DFA6 → 0x528010` constructs RTTI-named
`ChallengeCreateResponse`; its inspected reader copies eight body bytes
unchanged. Conditional controller byte `0x5411DC = 0x1C` selects DWORD
`0x5410DC → 0x54081E`, slot `+0x70 → 0x4CC7B0`. A current chat object
gates `0x8FD520`.

The handler uses a pending object's QWORD as a match, with zero and
values whose upper 56 bits are all ones treated as special invalid
values. If the pending value is invalid or matches the incoming value,
an invalid incoming value clears the pending object and calls event 269
with `successful: false`; a valid incoming value takes a logging path.
If there is no pending object or the values mismatch, it calls
`0x901A00` (`0x8FD558–0x8FD67F`). The label was checked in original
file bytes. Pending-object setup, runtime binding and delivery remain
unknown.

For an unexpected valid incoming value, `0x901A00` constructs
`ChallengeLeave` and conditionally submits it when a selected view has
nonzero `+0x820` and signed `+0x0C > 3`. The normal channel-2
application buffer is `LE64 target key with low byte replaced by 02`,
`u8 5F`, then the eight incoming body bytes unchanged. The selector
and write order are supported by `0x904FE5–0x90501E` and
`0x906341–0x90635E`; delivery and outer transport framing are unknown.

### Selector 0x94: character loaded

The keyed Character factory `0x81DFD7 → 0x5280A0` constructs
RTTI-named `CharacterLoaded`; reader `0x5D4460` copies two body bytes.
Conditional controller byte `0x5411DD = 0x1D` selects DWORD
`0x5410E0 → 0x540870`, slot `+0x78 → 0x4CCB30`. A nonzero first byte
causes event 216 with `receivedNewbieBonus` supplied from the second
byte; zero skips the event. The type descriptor and field literal
were checked in original bytes. Runtime binding, delivery and event
subscriber effects remain unknown.

### Selector 0x96: salvage response

The keyed Character factory `0x81E079 → 0x528210` constructs the
RTTI-named `SalvageResponse`. The successful-read body is
`u8 gate, C(LE64, LE32, LE32)`, with a minimum of two bytes. Reader
`0x5D3260` consumes 16 bytes per record.

Conditional controller byte `0x5411DF = 0x1F` selects DWORD
`0x5410E8 → 0x5408C2`, slot `+0x80 → 0x4CCE20`. A zero gate skips
the event; otherwise event 376 is called even for an empty collection.
Each record contributes `item_sdb_id` from its second field and
`quantity` from its third; the inspected handler does not use its
first QWORD (`0x4CCE5D–0x4CCEDB`). Field labels were checked in
original file bytes. Runtime binding, delivery, subscriber effects and
malformed-input behavior remain unknown.

### Selectors 0x97 and 0x98: repair and module responses

The keyed Character factory `0x81E0D6 → 0x528300` constructs
RTTI-named `RepairResponse`; its successful-read body is one byte.
Conditional controller byte `0x5411E0 = 0x20` selects DWORD
`0x5410EC → 0x5408EE`, slot `+0x84 → 0x4CCF70`, which calls event
377 with `success` from that byte.

The keyed factory `0x81E107 → 0x528380` constructs RTTI-named
`SlotModuleResponse`; reader `0x5D2BD0` consumes
`LE64 itemId, C(LE32 moduleSdbId, u8 slot), u8 success` (minimum
10 bytes). Conditional controller byte `0x5411E1 = 0x21` selects
DWORD `0x5410F0 → 0x54091A`, slot `+0x88 → 0x4CD050`. The handler
calls event 378 with `itemId`, `success`, and `slotted` entries
containing `moduleSdbId` and `slotIndex` equal to the unsigned slot
byte minus 3 (`0x4CD0E7–0x4CD19E`). The labels were checked in
original file bytes. Runtime binding, delivery, subscriber effects,
and any response pairing with outgoing requests remain unknown.

### Selectors 0x99 and 0x9A: unslot and gear responses

The keyed Character factory `0x81E158 → 0x528480` constructs
RTTI-named `UnslotAllModulesResponse`. Reader `0x5D29D0` consumes
`LE64 itemId, u8 success` (nine bytes). Conditional controller byte
`0x5411E2 = 0x22` selects DWORD `0x5410F4 → 0x540946`, slot
`+0x8C → 0x4CD230`. That handler calls event 379 with `itemId` and
`success` from the message; its labels were checked in original bytes.

The keyed factory `0x81E1A9 → 0x528510` constructs RTTI-named
`SlotGearResponse`. Reader `0x5D2750` consumes exactly
`LE32, LE64, u8, LE32, u8` (18 bytes). Conditional controller byte
`0x5411E3 = 0x23` selects DWORD `0x5410F8 → 0x540972`, slot
`+0x90 → 0x4CD350`. This inspected file-image receiver reads 18
DWORDs and returns without an observed write or event call
(`0x4CD350–0x4CD360`). Other hooks or receiver implementations,
runtime binding, delivery and field meanings remain unknown.

### Selector 0x9B: visual slot response

The keyed Character factory `0x81E1FA → 0x5285A0` constructs
RTTI-named `SlotVisualResponse`; reader `0x5D2470` consumes
`LE32, LE32, u8, LE32, u8` (14 bytes). Conditional controller byte
`0x5411E4 = 0x24` selects DWORD `0x5410FC → 0x54099E`, slot
`+0x94 → 0x4CD370`.

If the body byte at offset 8 equals `0x0E`, that receiver copies the
second DWORD to `[[receiver+0x170]+4]+0x238`; if it equals `0x0D`, it
copies it to the same object's `+0x23C`. Either branch calls
`0x4AD730`; other values skip these operations (`0x4CD370–0x4CD3C0`).
Indirect effects, field meanings, runtime binding and delivery remain
unknown.

### Selectors 0x9C and 0x9D: multi-visual and tinkering responses

The keyed Character factory `0x81E24B → 0x528620` constructs
RTTI-named `SlotVisualMultiResponse`. Reader `0x5D21E0` consumes:

```text
LE32, LE32, C(LE32, u8, LE32, LE32, C(4 bytes)), u8 result
```

The minimum body is 10 bytes. Nested readers are `0x5D1EB0` and
`0x5FEF50`; inner four-byte values are loaded as scalar floats.
Conditional controller byte `0x5411E5 = 0x25` selects DWORD
`0x541100 → 0x5409CA`, slot `+0x98 → 0x4CD3D0`. That handler calls
event 399 with the trailing byte as `result`; it does not inspect the
other parsed fields in this handler.

The keyed factory `0x81E29F → 0x528700` constructs RTTI-named
`TinkeringPlanResponse`. Reader `0x5D19F0` consumes all fields:

```text
NUL text error_key, LE32 sdb_id, u8 success,
LE64 original_gear_item, LE64 new_gear_item, u8 is_critical
```

Minimum body length is 23 bytes. Conditional controller byte
`0x5411E6 = 0x26` selects DWORD `0x541104 → 0x5409F6`, slot
`+0x9C → 0x4CD4B0`. Event 380 always contains `success`: zero adds
`error_key` and `sdb_id`, while nonzero adds the two gear values and
`is_critical` (`0x4CD542–0x4CD5F8`). Event labels were verified in
original file bytes. Runtime binding, delivery, string encoding and
subscriber effects remain unknown.

### Selectors 0x9E and 0x9F: unlock and behavior messages

The keyed Character factory `0x81E2F0 → 0x528820` constructs
RTTI-named `UnlockContentSuccess`; reader `0x5D17E0` consumes
`NUL text, LE32, LE64` (minimum 13 bytes). Conditional controller byte
`0x5411E7 = 0x27` selects DWORD `0x541108 → 0x540A22`, slot
`+0xA0 → 0x4CD650`. Event 130 contains `contentType` from the text,
`contentId` from the DWORD, and `duration` from only the low DWORD
of the QWORD (`0x4CD6C5–0x4CD70D`). Labels were checked in original
file bytes; duration units and runtime delivery are unknown. This is
distinct from the separately documented ordinary-selector route.

The keyed factory `0x81E341 → 0x528930` constructs RTTI-named
`PushBehavior`; reader `0x5D1590` consumes one NUL-terminated byte
string, minimum one byte. Conditional BaseController byte
`0x5411E8 = 0x4B` selects its unhandled-message logging branch
`0x541052`, not a receiver callback. Earlier hook effects, other
controller routes, encoding and runtime delivery are unknown.

### Selectors 0xA0 and 0xA1: behavior and self-revive

The keyed Character factory `0x81E372 → 0x528A40` constructs
RTTI-named `PopBehavior` without reading a message-specific body;
its reader `0x5D14D0` returns immediately. Conditional BaseController
byte `0x5411E9 = 0x4B` selects unhandled-message logging branch
`0x541052`, not a receiver callback. Earlier hook effects and other
controller routes are unknown.

The keyed factory `0x81E3AF → 0x528AC0` constructs RTTI-named
`SelfReviveResponse`. Reader `0x5D1320` consumes `u8, LE32, LE32`
(nine bytes). Conditional controller byte `0x5411EA = 0x28` selects
DWORD `0x54110C → 0x540A4E`, slot `+0xA4 → 0x4CD750`. A nonzero
first byte copies DWORD `[receiver+0x170]+0x3E8` to `+0x3EC` and calls
event 55 with null arguments; zero skips both. The inspected handler
does not use the parsed DWORDs. Runtime binding, delivery and field
meanings remain unknown.

### Selectors 0xA2 and 0xA3: camera and attachment

The keyed Character factory `0x81E400 → 0x528B40` constructs
RTTI-named `ApplyCameraShake`. Reader `0x5D1080` consumes 28 bytes:
`LE64, LE32, 4 bytes, 4 bytes, LE32, LE32`; the middle two fields are
used as floats. Conditional controller byte `0x5411EB = 0x29` selects
DWORD `0x541110 → 0x540A7A`, slot `+0xA8 → 0x4CD790`. The handler
passes a copied record to the owner vector at `+0x14BC` via `0x4DCB40`;
its exact field semantics and timing units remain unknown.

The keyed factory `0x81E451 → 0x528BC0` constructs RTTI-named
`ReceivedWebUIMessage`; reader `0x5D0D80` consumes one NUL-terminated
byte string. Conditional controller byte `0x5411EC = 0x2A` selects
DWORD `0x541114 → 0x540AA6`, slot `+0xAC → 0x4CD810`. The handler
calls event 284 with the string under `json`; the inspected handler
does not validate a JSON schema. The literal was checked in original
file bytes. Encoding, runtime binding, delivery and subscriber effects
remain unknown.

### Selectors 0xA4 and 0xA5: attachment and loot distribution

The keyed Character factory `0x81E482 → 0x528CD0` constructs
RTTI-named `ExitingAttachment`; reader `0x5D0BD0` consumes three LE16
values. Conditional controller byte `0x5411ED = 0x2B` selects DWORD
`0x541118 → 0x540AD2`, slot `+0xB0 → 0x4CDCF0`. That handler indexes
a float table with each value and passes the resulting three floats to
`0x433A20`. Coordinate meanings, downstream effects, runtime binding
and delivery remain unknown.

The keyed factory `0x81E4D3 → 0x528D50` constructs RTTI-named
`LootDistributionStartEvt`. Reader `0x5D07C0` consumes:

```text
LE32 id, C(LE64, NUL text, u8, LE16, u8, u8),
LE32, LE32, LE32, LE32, C(LE32), u8, u8
```

The minimum body is 24 bytes. Conditional controller byte
`0x5411EE = 0x2C` selects DWORD `0x54111C → 0x540AFE`, slot
`+0xB4 → 0x4CDD50`. The handler finds or creates an owner record
keyed by the first DWORD, copies both collections and the four DWORDs,
and stores the last byte. If the last byte equals 1, it builds
`LootDistributionSetState` with the ID and a locally selected byte;
otherwise it calls event 384 with a formatted ID and
`need_response: true` (`0x4CDD97–0x4CE043`). The penultimate byte is
not used by this handler. Field meanings, allocation behavior, runtime
binding and delivery remain unknown.

On the state-1 branch, the normal gated channel-2 application buffer is
`LE64 local key with low byte replaced by 02, u8 DA, LE32 id, u8 state`
(14 bytes). The selected byte starts at 2 and can become 1; the view
gate requires nonzero `+0x820` and signed `+0x0C > 3`.
`0x50BAE0` writes the fields in this order; submission is at
`0x5064CC–0x5064CE`. Event 384's `id` and `need_response` literals
were checked in the original file.

### Selectors 0xA6 and 0xA7: loot updates and completion

The keyed Character factory `0x81E527 → 0x528EF0` constructs
RTTI-named `LootDistributionUpdateEvt`; reader `0x5CFBF0` consumes
`LE32 id, C(LE64 key, NUL text, u8, LE16, u8, u8), LE32` (minimum
nine bytes). Conditional controller byte `0x5411EF = 0x2D` selects
DWORD `0x541120 → 0x540B2A`, slot `+0xB8 → 0x4CE0C0`. A missing
tracked ID logs and exits. Otherwise the receiver updates the first
existing participant matching each full QWORD key; unmatched incoming
participants are ignored (`0x4CE1C0–0x4CE2DA`). It can call event
385; runtime binding and subscriber effects remain unknown.

The keyed factory `0x81E578 → 0x529010` constructs RTTI-named
`LootDistributionCompletionEvt`; reader `0x5CF9D0` consumes
`LE32 id, u8, C(LE64 key, NUL text, u8, LE16, u8, u8), LE64 winnerKey`
(minimum 14 bytes). Conditional controller byte `0x5411F0 = 0x2E`
selects DWORD `0x541124 → 0x540B56`, slot `+0xBC → 0x4CE5C0`.
For a tracked ID the handler searches incoming participants for the
winner key, with the last match winning. A match calls event 386 and
then removes matching tracked entries; no match skips both
(`0x4CE8EB–0x4CE9DD`). Field meanings, encoding, malformed-input
behavior and delivery remain unknown.

### Selector 0xA8: forced weapon swap

The keyed Character factory `0x81E5C9 → 0x529130` constructs
RTTI-named `ForcedWeaponSwap`; reader `0x5CF7A0` consumes `u8, LE16`
(three bytes). Conditional BaseController byte `0x5411F1 = 0x4B`
selects unhandled-message logging branch `0x541052`, not a receiver
callback. Earlier hook effects, other controllers, runtime binding and
delivery remain unknown.

### Selector 0xA9: `ChatPartyUpdate`

The secondary factory table entry at raw `0x82199C` targets `0x81E61A`,
which allocates a descriptor, calls constructor `0x5291B0`, and invokes
reader `0x5CF3F0`. The constructor passes ID `0xA9` and installs vtable
VA `0x1C66D28`, associated with `firefall::Character::ChatPartyUpdate`.
This selector is not a proven top-level Matrix message ID.

Reader offsets below are relative to its body cursor, excluding any envelope.
S1 and S2 include each string's NUL terminator. Eight-byte fields are copied
unchanged; x86 DWORD interpretation is little-endian.

| Body offset | Read | Descriptor offset |
| --- | --- | --- |
| 0 | eight bytes | `+0x28` |
| 8 | NUL-terminated bytes, S1 | `+0x30` |
| `8 + S1` | eight bytes | `+0x38` |
| `16 + S1` | NUL-terminated bytes, S2 | `+0x40` |
| `16 + S1 + S2` | byte | `+0x44` |
| `17 + S1 + S2` | grouped entries | vector at `+0x48` |
| after entries | eight bytes | `+0x58` |

Each group has a byte count and that many entries of eight raw bytes,
NUL-terminated bytes, and one byte. A count of `0xFF` requires another
group; any smaller count ends the sequence (`0x5CF210–0x5CF3A6`).
Memory entries have size 16, holding the pair at `+0`, a text reference
at `+8`, and byte at `+0x0C` (`0x5CF15F–0x5CF19C`). Reader and allocation
failures, string encoding, field meanings, and runtime delivery are unknown.
When the matching keyed controller and callback are present, slot `+0xC0`
can invoke `0x4CF800`; its conditional effect on the Oracle group array is
described in `LoginNetwork.md`. This is not proof of server acceptance.
The conditional route passes the message to keyed dispatcher `0x800420`
(`0x7FDD56–0x7FDD59`). Lookup `0x800070` uses its full QWORD key; for
selector `0xA9` with key class `0x02` or `0x03`, a missing active entry
does not create or promote one (`0x8000CD–0x8000FD`, `0x800BF0–0x800C22`).
With an appropriate entry, dispatch may invoke its slot `+4`
(`0x8008D3–0x8008D8`). The BaseController case calls its callback object's
slot `+0xC0` (`0x540B9C–0x540BA2`); the file-image BaseNetController slot
at raw `0x1863308` points to raw `0x4CF800`. This depends on the live
entry and callback retaining the expected identity; NPC callback identity,
registration timing, and delivery remain unknown.
On an active-tree miss, selectors 3 and 4 can request creation for key
class `0x02`: with the installed factory unchanged, `0x81B1B0` allocates
and constructs a BaseController, and `0x800070` inserts it using both
DWORDs of the key (`0x800BF0–0x800C0F`, `0x81B1D9–0x81B21B`,
`0x800148–0x800194`). A later `0xA9` needs the same full key and a still
active entry; creation alone does not establish that the callback adapter
has been installed. Live lifecycle order and successful allocation remain
unobserved.

The lifecycle selectors have distinct parser routes: `0xBD6B40` reads an
eight-byte key, compact selector and DWORD body length on its inspected
replay-source path (`0xBD6BDD–0xBD6CE9`); `0x821BA0` instead supplies the
remaining body to its factory without that local length read
(`0x821C97–0x821D2A`). Do not assume the former is a live UDP envelope.
In keyed dispatch, selector 3 can pass its body to receiver slot `+0x0C`;
selector 4 advances eight bytes and subtracts eight from its length before
the call (`0x8007FC–0x800815`, `0x800839–0x800874`). The latter's short
body check is diagnostic, not a local return if it returns. These facts do
not specify a complete valid lifecycle body or prove callback readiness.

For a receiver whose slot `+0x0C` actually resolves to BaseController reader
`0x5441B0`, the following prefix is relative to the view passed to that
reader, not to a packet. Assuming successful reads and returning callbacks:

| View offset | Read | Receiver destination |
| --- | --- | --- |
| `0x00–0x04` | Five bytes | Local flags |
| `0x05`, `0x09`, `0x0D` | Three LE DWORDs | `+0x34`, `+0x38`, `+0x3C` |
| `0x11` | Byte | `+0x40` |
| `0x12` | LE DWORD | `+0x44` |
| `0x16` | Eight raw bytes | `+0x48` |
| `0x1E` | LE DWORD | `+0x50` |
| `0x22` | Variable nested read `0x6043E0` | `+0x54` |

The reads and their alternate observer paths are at `0x544270–0x544911`;
the DWORD helper copies four bytes on this little-endian target
(`0x353310–0x353362`, `0x3370A0–0x3370F2`). The initial flag bytes do
not gate this prefix. Later mandatory variable-size reads prevent assigning a
fixed offset to the first flag-controlled section.

For this reader, the stack stream's file-image vtable is PE VA
`0x1C62124`; its slot `+8` points to raw `0x3570F0`
(`0x544246–0x544256`, vtable raw `0x1860D24`). That target calls the
`MSVCR120.dll` `_CxxThrowException` import with metadata naming
`sl::serialize::unpack_exception` (`0x3570F0–0x357106`,
`0x159E27A`). With unchanged vtable/imports, valid storage and earlier
callbacks returning, view lengths 0–4 encounter this call during the five
flag reads; lengths 5–8 encounter it at the next DWORD read. Later reads
may also encounter it. Caller exception handling is unknown, so this is not
proof of clean rejection. The selector-4 short-body diagnostic can return
before an eight-byte subtraction wraps, so these bounds do not establish
behavior for that underflow path.

The nested `0x6043E0` reader starts with two NUL-terminated byte strings.
Let their lengths including terminators be S1 and S2, and let
`B = 34 + S1 + S2` relative to the same reader view. Its next reads are
(`0x6043EF–0x6044A1`):

| View offset | Read |
| --- | --- |
| `B` | Two bytes |
| `B + 2` | Three LE DWORDs |
| `B + 14` | Three bytes |
| `B + 17` | Two LE DWORDs |
| `B + 25` | LE WORD |
| `B + 27` | LE DWORD |
| `B + 31` | Chunked sequence of LE DWORDs |
| After that sequence | Two LE DWORDs, then another nested structure |

Each chunk of that sequence starts with a byte count and contains that
many DWORDs; `FF` requires another count and a smaller value terminates
(`0x6095EC–0x60976E`). The next nested structure begins with another
chunked sequence whose entries each comprise two DWORDs, 24 raw bytes and
one byte, followed by two chunked DWORD sequences
(`0x60433F–0x604353`, `0x60205A–0x6021F6`). Additional fields follow.
The string reader's 256-byte copying chunks are internal, not wire
delimiters (`0x12EE042–0x12EE0A6`); character encoding is unknown.

After those three nested sequences, `0x604330` reads six more in order,
each using the same byte-count and `FF` continuation scheme:

| Reader | Each input entry |
| --- | --- |
| `0x602620` | Byte, LE DWORD |
| `0x602D40` | LE DWORD, four LE WORDs, byte |
| `0x6095C0` | LE DWORD |
| `0x603430` | LE DWORD |
| `0x603980` | LE WORD |
| `0x604030` | LE WORD, three raw bytes, three raw bytes, byte |

The call order is `0x60435D–0x60438F`; representative reads are
`0x60269E–0x60271D`, `0x602DBE–0x602F73`,
`0x6034B7–0x6034E8`, `0x603A07–0x603A3A` and
`0x6040D0–0x6041C7`. Their in-memory element strides are not wire
widths. `0x6043E0` then reads another NUL-terminated byte string
(`0x6044A1–0x6044AE`). This still does not describe the complete outer body.

After `0x6043E0`, the reader consumes the following before the first
flag-controlled section, assuming intervening calls return normally:

| Input in order | Receiver destination | Read site |
| --- | --- | --- |
| LE DWORD | `+0x108` | `0x544A21` |
| Chunked entries of byte, LE DWORD | `+0x10C` | `0x544B34`, `0x60A530` |
| Nested reader `0x6013B0` | `+0x118` | `0x544C51` |
| Four LE DWORDs | `+0x4B0` through `+0x4BC` | `0x544D61–0x544FAE` |
| Nested reader `0x5FFBC0` | `+0x4C0` | `0x5450C4` |
| Two LE WORDs, then byte | `+0x54C` through `+0x550` | `0x5451F1–0x545310` |

These are receiver offsets, not input offsets. `0x6013B0` reads four
records, each beginning with a DWORD and three bytes; bit 1 of the second
byte conditionally selects `0x6004B0`. Each record then reads a chunked
sequence through `0x600CF0` and the nine sequences of `0x604330`; the
last two records each additionally read two DWORDs. One DWORD and byte
follow all four (`0x6013C4–0x601945`). The nested members and variable
lengths must be accounted for before determining where later fields begin.

The conditional `0x6004B0` body consists of eight raw bytes, a chunked
sequence of DWORD pairs, two WORDs, a DWORD, a byte, another DWORD, a
chunked DWORD sequence and a final byte (`0x6004BE–0x600517`). Both
sequences use byte counts with `FF` continuation (`0x600060–0x60026B`,
`0x6002C0–0x60046E`). The `0x600CF0` sequence uses the same chunk rule;
each entry begins with a DWORD and three bytes, and bit 1 of its second
byte selects an equivalent conditional body (`0x600D61–0x6011D8`).

`0x5FFBC0` begins with a DWORD and ten four-byte values, then three
DWORDs, one WORD, two bytes, three WORDs and a presence byte
(`0x5FFBCE–0x5FFC4F`, `0x608370–0x6083D3`). Four of the ten values pass
through floating-point validation (`0x384B40`); a nonzero presence invokes
another nested reader. Their meanings, numeric failure behavior and the
remaining full body are not established.

On that nonzero presence path, `0x5FF970` reads seven records without an
input count. Each has a WORD, the ten four-byte values described above,
another WORD and a presence byte (`0x5FF982–0x5FFAAF`, `0x5FF760`).
When that presence is nonzero, `0x5FF520` reads a WORD, three DWORDs, two
bytes, three WORDs, a second presence, six DWORDs and one byte. When the
second presence is nonzero, two chunked sequences occur before those six
DWORDs (`0x5FF52E–0x5FF5DF`, `0x5FF2D0–0x5FF378`). This is conditional on
successful reads and allocation; it does not establish a valid full body.

At `0x545315`, if bit 0 of the first flag byte is clear, the reader invokes
`0x5FE240` into receiver `+0x558` and points receiver `+0x554` there; if set,
it skips that nested read and clears an existing `+0x554` pointer. An
observer may receive a change callback on either path. The nested reader
starts with five DWORDs and one byte, then three presence-prefixed fields
(`0x5FE240–0x5FE2A2`). A nonzero first presence reads eight bytes; a
nonzero second invokes `0x5FDC20`; a nonzero third reads two DWORDs
(`0x5FDA10–0x5FDAA5`, `0x5FDF0C–0x5FDF8F`,
`0x5FE15D–0x5FE1FB`). Zero clears the corresponding presence state.

Next the reader consumes a byte, DWORD and locally masked record. That
record's mask bits `01`, `02`, `04`, `08`, `10` select respectively a
byte, byte, WORD, WORD and byte (`0x545484–0x5456D6`, `0x60A030`).
At `0x5456DB`, bit 1 of the first flag byte, when set, skips the next
section and clears an existing receiver `+0x5CC` pointer. When clear, it
reads two structures and points `+0x5CC` to the first. Each structure is
an LE WORD n followed by `8 * (floor(n / 64) + 1)` raw bytes
(`0x54571E–0x54585D`, `0x336BD0–0x336C66`). Even n=0 consumes eight
payload bytes. Observer callbacks may occur, with unknown effects; the
complete body and field meanings remain unresolved.

### Selectors 0xAA and 0xAB: bag inventory and level

The keyed Character factory `0x81E66B → 0x529340` constructs
RTTI-named `BagInventoryUpdate` and reads one NUL-terminated byte
string. Conditional controller byte `0x5411F3 = 0x30` selects DWORD
`0x54112C → 0x540BAE`, slot `+0xC4 → 0x4CF840`. If the inventory
object at `[receiver+0x170]+0x4130` exists, the handler passes the
text to `0x8B7BB0`; otherwise it logs the missing inventory. Text
is parsed by a custom JSON-like tokenizer, not a proven standards-compliant
JSON parser. On the version-2 path, the expected ordered fields are
`version`, then `bag_types`, whose entries contain `definitions` and
`slots`. Definition entries contain `name`, `length`, `accept_types`;
slot entries contain `item_guid`, `item_sdb_id`, `quantity`
(`0x8B7C51–0x8B7FEE`; literals checked in the original file). Key lookup
scans forward over unmatched values (`0x3846A0`). Only two bag groups
are processed: encountered definitions and slots are cleared and
rebuilt; absent later groups are not cleared.

The handler resets inventory byte `+0xCC` first. Version 1 calls the
legacy parser `0x8B7740` and, if it returns normally, reaches
`_CxxThrowException`; missing or unsupported versions reach the same
throw (`0x8B7BEC–0x8B7C51`). Thus failure need not be atomic. Token
escaping, numeric error behavior, catalog-dependent `accept_types`
expansion, malformed-input handling and runtime delivery remain unknown.

The keyed factory `0x81E69C → 0x529450` constructs RTTI-named
`LevelUpEvent`. Reader `0x5CE7B0` consumes
`LE32 frameId, u8 level, u8 eventCount, C(u8)` (minimum seven bytes).
Conditional controller byte `0x5411F4 = 0x31` selects DWORD
`0x541130 → 0x540BDA`, slot `+0xC8 → 0x4CF970`. If `frameId`
matches the current frame, the handler stores `level`, calls event 74
`eventCount` times with `frameId` and ascending `newLevel` values from
`level - eventCount + 1` through `level`, and passes the collection to
`0x4D89B0`. The subtraction is performed as 32-bit arithmetic without
clamping to zero (`0x4CFA30–0x4CFA36`). For each collection byte,
`0x4D89B0` scans 20-byte catalog records and copies two DWORDs from
matching rows into a map keyed by that byte; an empty collection does
not clear the map. Field labels and RTTI were checked in original bytes.
Runtime binding, catalog semantics and delivery remain unknown.

### Selectors 0xAC and 0xAD: faction and tutorial state

The keyed `0x81E6ED → 0x529540` factory constructs RTTI-named
`FactionReputationUpdate`. Its successful-read body is
`C(u8 factionId, LE32 reputation), u8 replace` (minimum two bytes;
`0x81E719–0x81E730`, `0x5E0EA5–0x5E0F77`). Conditional controller
byte `0x5411F5 = 0x32` selects DWORD `0x541134 → 0x540C06`, slot
`+0xCC → 0x4CFB10`. A nonzero `replace` copies the whole vector to
owner `+0x1BB8` and calls event 388 with null arguments, including for
an empty vector. Otherwise entries update the first matching ID or
append; only new IDs or changed values call event 389 with `factionId`
and `reputation`. Duplicate entries are processed in order.

The keyed `0x81E74A → 0x529630` factory constructs RTTI-named
`TutorialStateInitializeEvt`. Reader `0x5DA630` consumes
`C(LE32 key, LE32 value)` (minimum one byte), retaining the last value
for duplicate keys. Conditional controller byte `0x5411F6 = 0x33`
selects DWORD `0x541138 → 0x540C32`, slot `+0xD0 → 0x4CEA80`. The
inspected handler replaces the map at owner `+0x4358`; an empty
collection clears it. It calls no event directly. Runtime callback
binding, field semantics, malformed inputs and downstream effects
remain unknown.

### Selectors 0xAE and 0xAF: tutorial and daily rewards

The keyed `0x81E79D → 0x529740` factory constructs RTTI-named
`TutorialStateUpdateEvt`. Reader `0x5CE2F0` consumes
`LE32 id, LE64 encounter, LE32 value` (16 bytes without wire padding).
Conditional controller byte `0x5411F7 = 0x34` selects DWORD
`0x54113C → 0x540C5E`, slot `+0xD4 → 0x4CEAC0`. The receiver inserts
`id → value` in the tutorial map, leaving an existing value unchanged.
It calls event 397 with decimal-string `id`, and `encounter_id` as a
decimal string only when the QWORD differs from global sentinel
`0x1E68530` (`0x4CEAC0–0x4CEC79`, `0x3F5C90`). The sentinel's runtime
value is unestablished.

The keyed `0x81E7EE → 0x5297D0` factory constructs RTTI-named
`DailyLoginRewardsUpdateEvt`. Its successful-read body is
`C(LE32 key, NUL text, u8, u8),
C(LE32 key, LE32, LE32, LE32, C(LE32, LE32)),
LE32, LE32, LE32` (minimum 14 bytes; `0x5CDA00`, `0x5CBF40`,
`0x5CD670`, `0x5CC630`). Duplicate keys replace earlier values in the
outer maps. Conditional controller byte `0x5411F8 = 0x35` selects DWORD
`0x541140 → 0x540E16`, slot `+0xFC → 0x4CECD0`. The inspected handler
replaces owner maps at `+0x4368` and `+0x4370`, copies the trailing
DWORDs to `+0x4378`, `+0x437C`, `+0x4380`, then calls event 398 with
null arguments. Runtime delivery, field meanings, text encoding,
malformed-input behavior and subscriber effects remain unknown.

### Selectors 0xB0 and 0xB1: fabrication responses

The keyed `0x81E83F → 0x529940` factory constructs RTTI-named
`Fabrication_FetchAllInstances_Response`. On successful reads its body
is `C(record)` (`0x5CB1C0`, `0x9972A0`), with each record laid out as:

```text
17 × LE32, 2 × LE64, LE32, LE32 n,
n × (3 × LE32, C(3 × LE32)),
2 × LE32, C(LE32, LE32), C(LE32), C(LE32, LE32),
LE32 variant_count, variant_count × (NUL key, LE32 type, type-dependent value)
```

An empty collection is one byte; one record with empty nested
collections and no variants takes 108 bytes including the outer count.
The in-memory stride is `0x240` bytes, not wire padding. The nested `n`
loop has no visible local bounds check despite 16 initialized slots
(`0x9967D0`, `0x996A20`). Malformed-input behavior remains unknown.
Conditional byte `0x5411F9 = 0x36` selects DWORD
`0x541144 → 0x540C8A`, slot `+0xD8 → 0x4D7DD0`. For each record the
inspected receiver looks up the second DWORD in a catalog and formats
information; it contains no direct UI event or inventory update.
An empty list only conditionally logs. A missing catalog entry reaches
a null dereference in the inspected path (`0x4D7ED2–0x4D7F5D`).

The keyed `0x81E892 → 0x529A20` factory constructs RTTI-named
`Fabrication_FetchAllRecipes_Response`; reader `0x5CA810 → 0x6095C0`
consumes `C(LE32 key)`. Conditional byte `0x5411FA = 0x37` selects
DWORD `0x541148 → 0x540CB6`, slot `+0xDC → 0x4D7FB0`. An empty list
returns without event 390. Otherwise catalog misses are skipped and
found records contribute `id`, `name`, `description` and
`has_autogen: false` to event 390, which is called even if all lookups
miss. The payload `id` is taken from the catalog rather than directly
from the wire key. Runtime binding, catalog contents and indirect
effects remain unestablished for both responses.

Each variant begins with an LE32 tag followed by its payload
(`0x12F49C0`, file-backed switch table `0x12F4C6C`):
tag 1 reads NUL-terminated bytes; tags 2, 6, 13 read one byte;
3, 7, 10 read two; 4, 8, 11 read four; and 5, 9, 12, 14 read eight.
The raw widths do not establish signedness or semantic types.
Tag 15 reads `LE32 count` repetitions of `NUL key, variant`; duplicate
keys replace prior values (`0x12F5760`). Tag 16 reads `C(variant)`
(`0x12F7850`). Both can recurse. Tag 0 and values above 16 take the
default path without an additional payload read; that does not prove
they are valid or safely handled elsewhere.

### Selector 0xB2: fabrication instance response

The keyed `0x81E8C3 → 0x529B10` factory constructs RTTI-named
`Fabrication_FetchInstance_Response`. Reader `0x5CA680` reads one
`0xB0` record as above, followed by `LE32 result`; empty nested
collections give a minimum 111-byte body. Conditional controller byte
`0x5411FB = 0x38` selects DWORD `0x54114C → 0x540CE2`, slot
`+0xE0 → 0x4D8300`. The inspected handler calls event 391 with
`success: false` when result equals 1; otherwise it sets `success: true`
and builds `recipe_state`. Runtime binding, subscriber effects,
field meanings and malformed-input behavior remain unknown.

### Selector 0xB3: fabrication start response

The keyed `0x81E917 → 0x529C50` factory constructs RTTI-named
`Fabrication_Start_Response`. Reader `0x5CA4C0` reads the same `0xB0`
record followed by `LE32 status` as `0xB2` (minimum 111 bytes).
Conditional controller byte `0x5411FC = 0x39` selects DWORD
`0x541150 → 0x540D0E`, slot `+0xE4 → 0x4D8450`. The inspected handler
calls event 392 with `success: false` when status equals 1; otherwise
it sets `success: true` and builds `recipe_state`. On the latter path
it also invokes `0x4D70A0` with mode 0, whereas the corresponding
`0xB2` path invokes that helper with mode 1. Runtime binding, catalog
dependencies, subscriber effects and malformed-input behavior remain
unknown.

### Selectors 0xB4 and 0xB5: fabrication action and result

The keyed `0x81E96B → 0x529D90` factory constructs RTTI-named
`Fabrication_ApplyAction_Response`. Reader `0x5CA300` reads the `0xB0`
record followed by `LE32 result` (minimum 111 bytes). Conditional
controller byte `0x5411FD = 0x3A` selects DWORD
`0x541154 → 0x540D3A`, slot `+0xE8 → 0x4D85A0`. On normal completion
the inspected handler calls event 393:

- Result 1: `success: false`, `reason: "INSTANCE_NOT_FOUND"`.
- Result 2: `success: false`, `reason: "NO_ACTIONS_LEFT"`.
- Result 3: `success: false`, `reason: "UNKNOWN"`, plus `recipe_state`.
- Other values: `success: true`, plus `recipe_state`.

The latter two paths also call diagnostic helper `0x4D70A0` before
building the state. Catalog lookup failures and indirect effects can
affect completion.

The keyed `0x81E9BF → 0x529ED0` factory constructs RTTI-named
`Fabrication_GenerateResult_Response`. Reader `0x5CA1E0` consumes one
LE32. Conditional byte `0x5411FE = 0x3B` selects DWORD
`0x541158 → 0x540D66`, slot `+0xEC → 0x4D87C0`; the inspected handler
reads 12 DWORDs and returns without an observed state write or event.
Runtime binding, hooks, field meaning and malformed-input behavior
remain unestablished.

### Selector 0xB6: fabrication finalize response

The keyed `0x81E9F0 → 0x529F50` factory constructs RTTI-named
`Fabrication_Finalize_Response`. Reader `0x5CA100` consumes one LE32.
Conditional byte `0x5411FF = 0x3C` selects DWORD
`0x54115C → 0x540D92`, slot `+0xF0 → 0x4D87E0`. The inspected handler
calls event 394 for zero or event 395 for nonzero, both with null
arguments. Optional logs describe those paths as aborted and finalized,
respectively. Runtime binding, hooks and malformed-input behavior
remain unknown.

### Selectors 0xB7 and 0xB8: fabrication claim and stat event

The keyed `0x81EA21 → 0x529FD0` factory constructs RTTI-named
`Fabrication_Claim_Response`. Reader `0x5C9F80` reads the `0xB0` record
and trailing LE32 result (minimum 111 bytes). Conditional controller
byte `0x541200 = 0x3D` selects DWORD `0x541160 → 0x540DBE`, slot
`+0xF4 → 0x4D8890`. Zero result conditionally logs claim failure;
nonzero passes the record to diagnostic helper `0x4D70A0` in mode 0.
The inspected handler directly emits no event or persistent state
update. Catalog lookups and other indirect effects remain unknown.

The keyed `0x81EA75 → 0x52A110` factory constructs RTTI-named
`PostStatEvent`. Its body is `LE32 statId, LE32 count` followed by
`count` repetitions of `NUL key, variant` (minimum eight bytes;
`0x81EAAF–0x81EAB8`, `0x12F5760`); variant types follow the `0xB0`
grammar above. Conditional byte `0x541201 = 0x3E` selects DWORD
`0x541164 → 0x540DEA`, slot `+0xF8 → 0x4D88F0`. The handler looks up
`statId` in the global table at `0x1E5F02C`; a missing or null result
skips the event. Otherwise it converts the map, adds `StatId`, and calls
event 396. Runtime binding, catalog contents, conversion semantics,
malformed inputs and subscriber effects remain unestablished.

### Selector 0xB9: bounty reroll product update

The keyed `0x81EAD2 → 0x52A210` factory constructs RTTI-named
`BountyRerollProductInfoUpdateEvt`. Reader `0x5C97B0` consumes
`C(LE32 key, LE32 value, LE32 version)` (minimum one byte).
Conditional controller byte `0x541202 = 0x3F` selects DWORD
`0x541168 → 0x540E42`, slot `+0x100 → 0x4CEDC0`. The receiver updates
a keyed map, inserting absent keys and replacing existing records only
when the incoming third DWORD is unsigned-greater than the stored
third DWORD (`0x986220–0x9862B7`). Equal or lower values are ignored;
empty input leaves the map unchanged. The version interpretation is
based on this comparison, not a confirmed field name. Runtime binding,
field semantics and malformed-input behavior remain unknown.

### Selectors 0xBA and 0xBB: elite frame initialization

The keyed `0x81EB25 → 0x52A300` factory constructs RTTI-named
`EliteLevels_InitAllFrames`. Reader `0x5C8A90` consumes
`LE32 selectedKey, C(LE32 key, 4 × LE32,
C(3 × LE32, C(LE32), LE32), C(LE32, LE32))` (minimum five bytes;
`0x5C85E0`, `0x5C8220`, `0x6095C0`, `0x5DA630`). Conditional byte
`0x541203 = 0x40` selects DWORD `0x54116C → 0x540E9A`, slot
`+0x108 → 0x4CEE80`. The inspected handler replaces the owner's map,
sets its current-entry pointer only if `selectedKey` is present, sets
controller byte `+0x224` to 1, and calls event 401 with null arguments
(`0x4D6E80`).

The keyed `0x81EB76 → 0x52A410` factory constructs RTTI-named
`EliteLevels_InitFrame`. Reader `0x5C7900` consumes
`LE32 key, 3 × LE32, C(3 × LE32, C(LE32), LE32), C(LE32, LE32)`
(minimum 18 bytes). Conditional byte `0x541204 = 0x41` selects DWORD
`0x541170 → 0x540E6E`, slot `+0x104 → 0x4CEEC0`. The inspected handler
updates the owner's map under the first DWORD, selects the corresponding
entry and calls event 401 with null arguments (`0x4D6F40`). The two
dispatch case addresses are intentionally not in selector order.
Runtime binding, field semantics and malformed-input behavior remain
unestablished.

### Selector 0xBC: elite upgrades changed

The keyed `0x81EBC7 → 0x52A4F0` factory constructs RTTI-named
`EliteLevels_UpgradesChanged`. Reader `0x5C76F0` consumes
`LE32 value, C(LE32 key, LE32 value), u8 outcome` (minimum six bytes).
The reader clears its map first; duplicate keys retain the last value.
Conditional byte `0x541205 = 0x42` selects DWORD
`0x541174 → 0x540F4A`, slot `+0x118 → 0x4CF070`. If the current entry
pointer at `[receiver+0x170]+0x439C` is absent, the handler logs and
returns. Otherwise a nonzero outcome replaces the entry map at `+0x1C`,
stores the first DWORD at `+0x0C`, and calls event 406 with null
arguments; zero calls event 407 without those writes. Runtime binding,
field meanings, malformed-input handling and subscribers remain unknown.

### Selectors 0xBD and 0xBE: elite points and experience

The keyed `0x81EC18 → 0x52A600` factory constructs RTTI-named
`EliteLevels_UnusedPointsChanged`; reader `0x5C75A0` consumes one
LE32. Conditional byte `0x541206 = 0x43` selects DWORD
`0x541178 → 0x540FA2`, slot `+0x120 → 0x4CF130`. If the current elite
entry exists, the inspected handler replaces its DWORD at `+0x0C` and
calls event 402 with null arguments; otherwise it logs and does neither.

The keyed `0x81EC49 → 0x52A680` factory constructs RTTI-named
`EliteLevels_IncreaseXp`; reader `0x5C74C0` consumes one LE32.
Conditional byte `0x541207 = 0x44` selects DWORD
`0x54117C → 0x540EC6`, slot `+0x10C → 0x4CEEF0`. When the current
entry exists, the handler **replaces**, rather than adds to, its DWORD
at `+8`, then calls event 402 with null arguments. A missing entry skips
both. Runtime binding, field semantics and malformed inputs remain
unestablished.

### Selector 0xBF: elite level increase

The keyed `0x81EC7A → 0x52A700` factory constructs RTTI-named
`EliteLevels_IncreaseLevel`. Reader `0x5C72F0` consumes
`LE32 A, LE32 B, C(3 × LE32, C(LE32), LE32), LE32 D` (minimum 13
bytes; nested readers `0x5C8220`, `0x6095C0`). Conditional byte
`0x541208 = 0x45` selects DWORD `0x541180 → 0x540EF2`, slot
`+0x110 → 0x4CEF30`. If the current entry is absent, the handler logs
and returns. Otherwise it writes B to entry `+4`, A to `+8`, replaces
the vector at `+0x10`, writes D to `+0x0C`, and calls event 403 with
null arguments. Runtime binding, field semantics, malformed inputs and
subscriber effects remain unknown.

### Selector 0xC0: elite reroll completion

The keyed `0x81ECCB → 0x52A820` factory constructs
`EliteLevels_RerollCompleted`, identified from vtable `0x1C66B98` and
file-backed RTTI. Reader `0x5C70C0` consumes
`C(LE32, LE32, float32 bits, C(LE32), LE32), u8 outcome`, using nested
readers `0x5C8220` and `0x6095C0`. The minimum body is two bytes; one
record with an empty inner collection takes 19 bytes. The third field is
loaded with `movss`, but its meaning is unknown.

Conditional byte `0x541209 = 0x46` selects DWORD
`0x541184 → 0x540F1E`, slot `+0x114 → 0x4CEFC0`. A missing current
entry logs and returns. Otherwise zero outcome calls event 405 without
replacing the collection; nonzero outcome replaces the entry collection
at `+0x10`, including clearing it for empty input, then calls event 404.
Both calls have null arguments. Runtime binding, field semantics,
malformed-input behavior and subscriber effects remain unknown.

### Selector 0xC1: elite initialization information

The keyed `0x81ED1C → 0x52A940` factory constructs
`EliteLevels_Initialized_Info`, identified from the constructor's
vtable `0x1C66BA8` and its file-backed RTTI. Reader `0x5C6E90` consumes
four consecutive LE32 values (16 bytes), with no wire padding. Conditional
byte `0x54120A = 0x47` selects DWORD `0x541188 → 0x540F76`, slot
`+0x11C → 0x4CEE10`. The inspected handler writes the four values, in
order, at `[receiver+0x170]` offsets `+0x43A0`, `+0x43A4`, `+0x43AC`,
and `+0x43A8`, then calls event 400 with null arguments. The state pointer
is not checked in this handler. Runtime binding, field semantics,
malformed-input behavior and subscriber effects remain unknown.

### Selector 0xC2: friends list change

The keyed `0x81ED6D → 0x52A9C0` factory constructs
`FriendsListChanged`, identified from vtable `0x1C66B88` and file-backed
RTTI. Its reader `0x5C6C70` consumes a NUL-terminated byte string,
one LE32 and three u8 values, without padding (minimum eight bytes).
Writer `0x5C6D10` agrees; string encoding remains unknown.

Conditional byte `0x54120B = 0x48` selects DWORD
`0x54118C → 0x540FCE`, slot `+0x124 → 0x4CF180`. With the third byte
nonzero, nonempty text leads to event 342 if the first byte is nonzero,
otherwise event 343 if the second byte is nonzero, otherwise event 347.
Empty text leads to event 348. With the third byte zero, event 344 is
called, with a payload only when text is nonempty; the LE32 is compared
against 404 while building that payload. After the event, if a current
chat object exists, the handler sets its byte at `+0x1E8` and changes
a zero DWORD at `+0x1E4` to one. Runtime binding, full payload semantics,
malformed-input behavior and subscriber effects remain unknown.
