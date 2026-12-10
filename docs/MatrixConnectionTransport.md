# Matrix connection: transport and oracle ticket

## Oracle-ticket request

Connection entry `0x494CA0` sets connection state `+0x0C` to 2 on the
Login-reachable path and calls `0x494E30` at raw callsite `0x494D0B`. The
ticket-queue routine `0x494E30` checks state `+0x0C`: when it is not 2, the
routine calls an opaque diagnostic and, if that call returns, continues to the
in-flight check at `+0x1C`. This window shows no local early return on a state
mismatch. It returns without another request when byte `+0x1C` is already set.
It checks a locked account/service context before constructing a request;
the complete meaning of that service's flags is untraced.

For an empty input, `0x494CA0` calls empty-text predicate `0x2FCD00` at
`0x494CF4` and skips replacing the preferred destination at `+0xBA0`.
`0x494E30` calls the same predicate at `0x495257` and appends JSON key
`matrix` only when that stored destination is nonempty. The `SetupCharacter`
reuse path resets the existing connection through `0x490090`, which destroys
the socket and resets connection state but has no observed direct store to
`+0xBA0`; its following metadata setter `0x490390` writes other fields. A nil
`StartInstanceConnection` argument therefore becomes empty text, but can leave
and send an older preferred URL on a reused object. The initial preference on
a freshly allocated connection is zeroed by constructor `0x48ED50` at raw
`0x48F0F9`.

The request is `0x78` bytes, initialized through `0x3233B0`, and formats
`%s/api/v1/oracle/ticket` from `clientapi_host`. It sets type 2 (POST),
attaches the connection's weak callback pair at `+0xB98/+0xB9C` to request
`+0x50/+0x54` through `0x498680`, sets content type `application/json`,
and serializes `ver`, `build`, and optional `matrix` from the retained
preferred destination at connection `+0xBA0`. Other platform-dependent
body fields and exact escaping/serialization are not reconstructed.
Headers include `Connection: Keep-Alive` and `Accept-Language`; further
header values remain opaque.

It prepares through shared `0x636550` and submits through `0x49AEF0`
to the same manager `0xBC43C0` used by Login requests. Success sets
connection byte `+0x1C` to 1. Parse/scheme failures store an error text at
`+0x10`, set state 1, and destroy the request rather than pretending success.

## A different callback-wrapper layout

The connection constructor `0x48ED50` allocates a **16-byte** callback
wrapper, not Login's 32-byte wrapper:

| Offset | Observed role |
| ---: | --- |
| `+0` | Vtable VA `0x1C641D8` (raw `0x1862DD8`) |
| `+4` | Connection owner pointer |
| `+8` | Target VA `0x896060` (raw response handler `0x495460`) |
| `+0x0C` | Zero owner adjustment |

Its vtable slot `+4` points to VA `0x8979F0` (raw `0x496DF0`), which
tail-calls target `+8` using owner `+4` plus adjustment `+0x0C`. The common
request worker's weak-to-strong callback acquisition and virtual slot `+4`
delivery therefore reach this handler too, without merging the two wrapper
layouts.

## Response and retry behavior

Handler `0x495460` clears the in-flight byte at `+0x1C` and calls parser
`0x4956C0`. That parser's accepted branch requires response result kind
`+8 == 1` and signed response status DWORD `+0x0C / 100 == 2`. It reads
response text `+0x1C` as JSON; literal-backed keys are `matrix_url`,
`ticket`, `datacenter`, `operator_override`, `session_id`, and `hostname`.
Some are optional. Complete validation and every failure branch are not
reconstructed; the raw-loaded decompiler fails on this parser.

The parsed matrix destination and ticket lead to `0x495F20`, which validates
host/port, allocates a `0xDF8` transport object with constructor `0xBD00B0`,
registers it with a service, and calls transport open `0xBD0960`. On failure
it cleans up the transport and records an error; on success it sets connection
state to 3 and invokes packet-building/sending helpers. This is a transport
opening boundary, not proof of a server handshake or World-mode transition.
The branch at `0x4961B2` tests the open call's `AL`: nonzero leads to the
state-3 store at `0x4962C3`; zero leads to the state-1 store at `0x49627E`,
provided their respective intervening calls return normally. These stores
are on owner `+0x0C`, not socket state `+0x108`.

When the response parser fails while connection state is still 2, the handler
updates the retry-delay DWORD at `+0x18` using
`next = min(300, current + 2 + (current + 1) / 2)`, logs
`Failed response from oracle. Will try again in %d sec`, emits message 383
through the shared runtime message endpoint, and requests another oracle
ticket. After that endpoint call, a second state-2 check only gates a
diagnostic; if the diagnostic returns, both branches call the ticket-queue
routine (`0x495523–0x49554B`). Runtime state changes and diagnostic effects
are unknown. The request builder uses that positive delay with `_time64` to set
request due time `+0x48/+0x4C`; this is a scheduled retry, not an immediate
sleep. The reconstructed helper covers the observed nonnegative 0..300
range and explicitly rejects other inputs.

If parsing succeeds, the handler clears the preferred matrix text and resets
the retry-delay DWORD to zero. The full retry termination policy, ticket
handshake serialization, transport ownership, and complete mode transition
remain unresolved. `src\Startup\MatrixConnectionNativeLayout.cs` preserves
the known layout and bounded retry calculation without sending network traffic.

## Transport opening is UDP, not a TCP connection

`0xBD0960` opens a game socket. Its factory `0xBE3510` calls the named
`WS2_32.dll!WSASocketA` import at VA `0x1AC4D68` with socket type 2
(`SOCK_DGRAM`), protocol 17 (`IPPROTO_UDP`), and flags 1
(`WSA_FLAG_OVERLAPPED`). Global family mode 1 selects family 2 (`AF_INET`);
mode 2 selects family 23 (`AF_INET6`). Other modes assert. The following
`WSAIoctl` command is `0x9800000C` with a zero DWORD input; the broader
configuration/dual-stack policy is not reconstructed.

The destination must be a specific, nonzero address and have a nonzero port.
The routine retains the remote address/port at socket `+0x230..+0x248`,
creates a handle at `+0x118`, and calls `ioctlsocket` before **binding locally**.
Setup helper `0x48CB80` separately looks up `game_client_port`
(`0x48CB86–0x48CB9A`) and stores its converted low WORD, or a fallback
global WORD if the key is absent, in its options object
(`0x48CBA1–0x48CBCB`). This is the local bind preference, not the parsed
remote port passed by value at `0x496188–0x49618F`. Actual configuration
values and bind outcomes remain unobserved.
It does not call Winsock `connect` on this path. Names such as “connecting”
in its logs refer to higher-level game-socket operations.

Local binding at `0xBD0D05` tries seven times when a preferred local port
is nonzero: up to five successive ports, then two port-zero attempts. With
no preferred port it tries port zero twice. Execution stops immediately
on success. Port increment is observed through the low 16 bits; if it wraps
to zero it remains zero, rather than moving on to port one.
`getsockname` at `0xBD0E6E` retrieves the actual OS-assigned address. The
caller invokes sockaddr decoder `0xBE3A00` at `0xBD0EDF`, which writes the
decoded port to its output structure `+0x18`; the caller copies that word to
socket `+0x28` at `0xBD0F1E`.
Address encoder `0xBE3B50` writes family 2/length16 or family23/length28 and
converts the port to network byte order. Complete mapped-address handling
is not reconstructed.

The game socket uses its own state DWORD `+0x108`: opening is 1,
the later failure cleanup path assigns 7. These are **not** connection
owner state `+0x0C` values. A pump object at socket `+8` receives a virtual
slot `+4` registration call. The first overlapped receive at `0xBD1211`
uses named `WS2_32.dll!WSARecvFrom` (IAT VA `0x1AC4D54`), a 1400-byte
buffer at socket `+0x278`, and a retained asynchronous-operation record.
An immediate zero result or error 997 (`WSA_IO_PENDING`) is accepted;
other errors log, close the socket, and fail the open routine.
Completion-pump routing, retransmission, and the game protocol remain
untraced at this boundary. A successful open does not establish a completed
server handshake.

The legacy `WSOCK32.dll` imports are ordinal-based: 2=`bind`,
6=`getsockname`, 12=`ioctlsocket`, 111=`WSAGetLastError`,
22=`shutdown`, and 3=`closesocket`. These are symbol translations of
the observed import ordinals, not names provided by the raw IDA database.
`MatrixTransportNativeLayout.cs` saves the offsets and pure local-port
candidate calculation; it creates no sockets.

## Initial application packet

The success tail of `0x495F20` constructs an object through `0x338250`,
emits it through `0x4980A0`, then destroys it through **`0x338120`**.
The latter is a destructor, not an encoder. The encoder is `0x349E60`,
called by serialization helper `0x498A00` at `0x498A7D`. The application
header is supplied before that encoder. Its observed buffer is:

| Order | Native object field | Encoded value |
| ---: | --- | --- |
| 1 | Base `+0x10` / emitted header | One byte `0x11` |
| 2 | `+0x28` from connection `+0x83C` | One mode byte (observed selection 0/1/0x11) |
| 3 | `+0x2C` | DWORD literal 1962 (`AA 07 00 00`); semantic identity unproven |
| 4 | `+0x30` | NUL-terminated byte string, empty on this callsite |
| 5 | `+0x38` from connection `+0x848` | Eight raw bytes, opaque |
| 6 | `+0x40` from connection `+0x968` | DWORD, opaque |
| 7 | `+0x44` from connection `+0x96C` | DWORD, opaque |
| 8 | `+0x48` from connection `+0x970` | WORD, opaque |
| 9 | `+0x4A` from connection `+0x972` | Byte, opaque |
| 10 | `+0x4C` | Zero byte |
| 11 | `+0x4D` | Byte from runtime global VA `0x1E00100` pointee `+4`, opaque |
| 12 | `+0x50` | NUL-terminated byte string returned through `0x30F660`, contents unknown |
| 13 | `+0x58` | Optional-present byte; zero on this callsite |
| 14 | `+0x70` wrapper | Raw backing blob, no length prefix |

The numeric primitives write native x86 little-endian values without byte
swaps: byte `0x3273D0`, DWORD `0x327310`, WORD `0x327210`, eight-byte pair
`0x325BE0`. String writes reserve stored length+1 and copy the terminator;
reservation helpers do **not** encode a length. The trailing wrapper's
size virtual `+0x0C` resolves through vtable VA `0x1C80CC4` to raw
`0x12CB9C0`. It determines how many backing bytes to copy but emits no
size itself. Its contents and semantic association with response fields
remain opaque.

The constructor copies 12 bytes from connection `+0x968..+0x973`;
the final byte at object `+0x4B` is not encoded. The general encoder can
write an optional-present marker of 1 followed by an eight-byte pair and
another NUL-terminated string through `0x349CE0`; that variant is not
used by the traced success callsite and is not implemented in the bounded
C# encoder.

For this success variant, total application size is **30 + generated-text
byte length + trailing-blob byte length**, excluding the generated text's
terminator from that length. Native `0x1D` reservation is a capacity hint,
not a fixed wire length. `MatrixInitialPacket.cs` encodes this bounded
variant with injected raw text/blob bytes so no encoding or token meaning
is guessed.

`0x4980A0` submits the encoded buffer to transport method `0xBD3B20`
with explicit first argument 1 and the buffer pointer. Remaining reserved
stack bytes and the flag's meaning are unresolved. The returned encoded
byte count is ignored by the connection-open success tail. No final UDP
framing, reliability behavior, ticket interpretation, or completed handshake
is inferred from this application packet alone.

## Transport submission and queued fragmentation

`0xBD3B20` asserts socket state `+0x108 != 0` and handler `+0x10C != 0`,
then skips suppressed submissions (`+0xD95`) and empty buffers. Its four-way
switch table is VA `0xFD4A3C`, translated to raw `0xBD3E3C`. The raw-loaded
decompiler cannot follow it; the actual targets are raw `0xBD3C19`,
`0xBD3C3C`, `0xBD3C3C`, and `0xBD3DC6` for channels 0..3.

Channel 0 asserts “User code may not send to this channel.” Channels 1 and
2 share the split path but choose separate queue pointers at socket
`+0xD6C` and `+0xD70`. Channel 3 uses a separate queue at `+0xD74`.
If a channel-3 message exceeds the socket's maximum segment size WORD
`+0x104`, native code logs “Message too long for unreliable channel,
forcing reliable fragmentation” and changes the channel to 2. This
establishes that channel 3 is an unreliable path and channel 2 supplies
the promoted reliable-fragment path; channel 1's complete delivery policy
is still unknown. The buffer's virtual slot `+0x0C` is called twice: the
first result is checked for zero, and the second is checked for zero and
compared unsigned with the current `+0x104` WORD. Equality does not take
the oversized branch (`0xBD3B83–0xBD3BB5`). Only on that branch for
channel 3 is the second result also compared with `0x56C` (1388); values
above it call a diagnostic. If it returns, the path continues to the same
channel-2 promotion (`0xBD3BB7–0xBD3C04`). The virtual target, stability
of its two results, current limit, diagnostic behavior, and later queueing
remain unverified.

On the receive side, channel 3 uses its own sequenced queue rather than the
channel-1/2 reassembly path. Activation sets its last-seen WORD to seed
minus one (`0xBE58DD–0xBE58E9`). On the inspected client handshake, the
seed is the first HUGG WORD, at datagram bytes 8–9 in big-endian order;
zero is permitted (`0xBD3A82–0xBD3AB7`, `0xBD1D1B–0xBD1D30`). An
alternative local listener path supplies the low WORD of an MT19937 output
to its socket and conditionally builds HUGG with the same WORD
(`0xBEA043–0xBEA085`, `0xBD1401–0xBD140F`,
`0xBEA113–0xBEA151`); this does not establish the original server's
implementation. At `0xBE5A6E–0xBE5AF4`, let
`d = (incoming - last_seen) & 0xFFFF`: values 1 through 32768 are
accepted and immediately replace last-seen; zero or 32769 through 65535
are dropped. Forward gaps increment a counter by `d - 1`; they do not
wait for the missing fragments. The accepted fragment's payload is
conditionally XOR-transformed by its marker and passed to an indirect
decoder (`0xBE5AF8–0xBE5B6D`). Decoder identity and successful delivery
remain conditional. Marker 0 skips the transform; markers 1, 2 and 3
XOR every payload byte with `FF`, `AA` and `CC`, respectively. The
helper writes through the supplied payload pointer; applying the same
mask again reverses it (`0xBD58E0–0xBD5953`, mask table raw `0x17B6090`).

The outer chunk parser validates total length against 2–1392 and remaining
datagram bytes, and rejects channel-3 continuation flags, but does not
separately require a four-byte channel-3 header before reading the sequence
WORD (`0xBD322F–0xBD3303`). Lengths 2–3 are not established as valid
messages: the subsequent 16-bit payload-length subtraction wraps and
backing-buffer behavior is unresolved.

For channels 1/2, each fragment retains a reference to the **original**
application buffer at fragment `+8` and stores its payload slice offset
at fragment `+4`; splitting does not duplicate the entire buffer.
Each nonfinal fragment covers exactly `maximumSegmentSize` bytes and the
last covers the remainder, including a full final fragment for exact
multiples. Initial sequence WORD `+2` is zero.

The initial header WORD `+0` packs `(channel << 14)`, size including four
header bytes in bits0..10, and continuation bit `0x0800` for nonfinal
fragments. Bits12..13 are zero in this submission path. General header
constructor `0xBCFE30` supports those extra two bits, but their semantics
are not established. Queue insertion helper `0xBE47C0` asserts the header's
size does not exceed `0x570` (1392 bytes). This yields a bounded reconstructed
maximum segment size of 1388 bytes; zero or larger sizes are explicitly
rejected by the offline planner.

`MatrixTransportFragmentPlan.cs` returns only channel-1/channel-2 queued
fragment descriptors, not final datagrams or a complete reliability engine.
Later sequence assignment, acknowledgments, batching, outer headers,
compression/encryption, and socket send completion remain outside this
model. The Login open-success packet enters channel 1. Its initial queued
header for an unsplit empty-input 30-byte application packet is `0x4022`;
that is **not** a claim that the final wire datagram starts with those bytes.

## Queue promotion and retry preparation

The socket constructor creates two `0x5A8` objects through `0xBE3CE0`,
with channel IDs 1 and 2, and stores them at `+0xD6C/+0xD70`. Both use
the same pending-queue, outstanding-tree, sequence-window and retry logic.
It initializes maximum segment size to `0x56C` (1388) through the packed
DWORD store at raw `0xBD012C`; the 1400-byte receive buffer is a separate
limit, not the fragment queue's 1392-byte bound.

Queue method `0xBE49E0` checks active byte `+0x0C`: zero calls a
diagnostic-shaped indirect target, but if that returns, control continues
to the separate `+0x1C` failed-queue check (`0xBE49EB–0xBE4A0F`). A
nonzero `+0x1C` returns false; otherwise the method samples `timeGetTime`
in milliseconds. The diagnostic's runtime effect is unknown. While the
outstanding-tree count `+0x54` is below 512, it pops pending fragments from
queue `+0x38`, assigns fragment sequence WORD `+2` from queue WORD
`+0x28`, increments that WORD (wrapping at 16 bits), and inserts records
into tree `+0x50`. This is queue promotion, not itself a Winsock send.
Before assigning the sequence, a nonzero existing fragment WORD `+2` calls
another diagnostic-shaped target; if it returns, the same overwrite and
counter increment follow as for a zero WORD (`0xBE4A3D–0xBE4A69`).

It considers records only while unsigned 16-bit
`fragmentSequence - peerWindowSequence(+0x2C) < 256`. Records whose
pending-selection field is zero and elapsed time reaches retry interval
`+0x18` can be prepared again through `0xBE4DE0`. That helper increases
the interval to `clamp(current + (current >> 1), 250, 2500)` milliseconds,
increments the record's byte-sized attempt counter, and rewrites header
bits12..13 using `attempt % 3 + 1`, preserving channel, length, and
continuation. It updates statistics and marks the record selected. Exact
send/clear semantics of this selected field remain incomplete.
The helper itself skips its body when record `+0x0C` is nonzero, and on
the normal body path stores its second argument there
(`0xBE4DEA–0xBE4DEE`, `0xBE4E8D–0xBE4E90`); it does not force that argument
nonzero. Its virtual-call failure reaches a diagnostic but continues if
the diagnostic returns. The interval addition above is 32-bit arithmetic.

If a due record's attempt counter is at least 16, and socket flag `+0x100`
is clear, the queue sets failure byte `+0x1C` and writes code 1 to `+0x20`
only if that DWORD was zero; a nonzero existing value is retained at this
site (`0xBE4AF2–0xBE4B2E`). When the unsigned 16-bit difference between
queue `+0x28` and `+0x2C` is at least 256, and unsigned 32-bit elapsed
time from `+0x34` is at least 15000 milliseconds, the same socket-flag
condition sets `+0x1C` and writes code 2 only if `+0x20` was zero
(`0xBE4B61–0xBE4B99`). A smaller sequence difference refreshes `+0x34`
with the current time sample. Activation also initializes that timestamp
and clears both failure fields (`0xBE3FCD–0xBE3FED`); intervening writes
remain possible. The flag's formal purpose is unproven; it suppresses these two
failure transitions in the observed code. These are not oracle-ticket
retry delays, which are measured in seconds and capped at 300.

Acknowledgment handler `0xBE43B0` reads network-byte-order WORDs, advances
modular sequence frontiers, and removes acknowledged outstanding entries.
At `0xBE4447–0xBE4457`, if `(current +0x2E - incoming second WORD) & 0xFFFF`
is below `0x8000`, it skips the `+0x2E` store and cumulative-entry traversal.
The exact half-range takes the update path. The skip reaches `0xBE4567`, not
a return: if the low WORD of the second stack argument exceeds 2, the code
continues reading WORDs starting at input `+4`. This does not establish
runtime receipt or complete selective-ack semantics.
The opcode-2 and opcode-3 callers derive that count by masking the header
WORD with `0x7FF`, subtracting 3 in 16 bits, rejecting results below 4 or
odd, then shifting right once (`0xBD38E1–0xBD3920`,
`0xBD3940–0xBD397F`). The handler initializes its optional-WORD loop count
to the low WORD of `N-2` and advances the input by two on each completed
iteration (`0xBE456B–0xBE4594`, `0xBE46ED–0xBE46F6`). Notably, masked
value 1 wraps to `0xFFFE` before the unsigned checks and locally yields
`N=32767`; masked values 0 and 2 fail the odd check. This arithmetic alone
does not establish that an outer parser admits these values, that the input
buffer is long enough, or that the loop completes at runtime.
On the documented `0xBD3140` parser-to-queue path, the unsigned 16-bit
`length-2` check at `0xBD322F–0xBD3235` admits lengths 2 through 1392 and
rejects 1 before the normalized header is stored at `0xBD338D–0xBD33AE`.
If that header is retained, parser-originated lengths passing the ACK
arithmetic are odd values 7 through 1391, with `N` at most 694. Other
producers, pointer validity and runtime behavior remain unresolved; the
handler's own shorter-than-3 diagnostic falls through if it returns
(`0xBD37AD–0xBD37D8`).
The later retry scan initializes a marker from `+0x2E`, conditionally
updates it while processing the optional WORD list, and enters the tree scan
only when `(frontier - marker) & 0xFFFF` is at least `0x8000`
(`0xBE4567–0xBE470F`). Each entry must also pass
`(marker - sequence) & 0xFFFF < 0x8000` and the unsigned WORD test
`(sequence - [queue+0x2C]) & 0xFFFF < 0x100`; a failure exits the scan
rather than merely skipping that entry. A passing entry reaches retry
preparation only when the unsigned 32-bit time difference is at least 250
(`0xBE4728–0xBE475C`). A smaller difference skips that call but continues
into the pointer walk; `0xBE47AA` can return to the entry scan instead of
exiting it. Pointer validity, helper effects, runtime ordering, timestamps,
and delivery remain unobserved.
On the below-250 path, nonzero node byte `+0x0D` skips the pointer-walk
updates and compares the same node pointer to `[queue+0x50]`
(`0xBE4761–0xBE4765`, `0xBE47A7–0xBE47AA`). Equality exits; inequality
returns to the entry checks without a local pointer advance on that branch.
This does not establish node type, pointer validity or eventual termination.
It also feeds elapsed time back into the capped retry interval. Its
peer frontiers, optional exact-sequence list, and matching outbound builder
are described below; the remaining receive-window and reliability behavior
is partial.
`GameSocketReliableQueueNativeLayout.cs`
preserves bounded retry growth and the exact modular send-window test,
without implementing a timer or reliability engine.

## Datagram assembly and byte order

Data assembler `0xBD4340` runs its main loop only in **game-socket states5
or8**, not the opening state1. Thus the initial application packet is first
queued; connection-open success does not mean that this data packet has
already gone to Winsock. The context-driven handshake progression is
described below; the complete transport state machine remains partial.
Other initial states branch to a shared tail rather than an immediate return.
That tail rereads socket `+0x108` and calls `0xBD2430` only if the reread
is 8 (`0xBD4360–0xBD436E`, `0xBD475A–0xBD4765`). Whether the state changes
between reads and the helper's effects remain unknown.

The working buffer is socket `+0x7F1`. The assembler writes a four-byte
network-order prefix from socket DWORD `+0x114` (semantic identity unknown),
then offers acknowledgment/control blocks from queues1/2, followed by
selected data fragments (queue1 before queue2, then queue3). Capacity begins
as WORD `maximumSegmentSize + 12`, default1400 bytes. Other optional control
objects can append data; the complete datagram layout is not reconstructed.

Fragment copy `0xBD4240` refuses a fragment that cannot fit. It writes the
header WORD and sequence WORD in **network byte order**, then copies the
application slice selected by the retained buffer reference and payload
offset. This differs from the application's little-endian numeric fields.
For a nonzero header marker (bits12..13), `0xBD58E0` transforms the copied
payload **only**, using a uniform XOR byte: marker1=`FF`, marker2=`AA`,
marker3=`CC`. The translated literal table is VA `0x1BB7490`, raw
`0x17B6090`; each eight-byte optimized mask repeats that same byte, so
alignment does not change the result. Marker0 skips the transform. This
is simple per-byte obfuscation, not a demonstrated cryptographic protocol.

`0xBD4780` is not a general encryption/compression pass. It can append a
time-gated extra block containing a network-order size, type byte6, and
repeated `rand()`-derived filler while adjusting a second size-bound WORD
at socket `+0x106`. Its role is consistent with probing a larger packet
size, but the full probing/feedback algorithm is not proven.

On the inspected path, raw `0xBD47EA–0xBD480A` derives a candidate `N` by
truncating a difference to 16 bits and capping it at `0x5D4`; `N <= 3` skips
the append. After a separate end-versus-baseline check, `0xBD4822–0xBD4840`
subtracts socket DWORD `+0xD84` from the indirect call's returned DWORD with
32-bit wraparound. It skips the append unless that unsigned difference is
strictly greater than `10 * N`. Counter units, the indirect target's live
identity, and actual elapsed time remain unobserved. The file-image IAT slot
VA `0x1AC4D24` names `WINMM.dll!timeGetTime`, whose documented units are
milliseconds; on the append path the sampled DWORD is stored at `+0xD84`
at `0xBD4887`. If the live slot retains that import and the stored value is
a comparable earlier sample, the threshold is `10 * N` milliseconds; the
live binding and provenance of the stored value are not established.

Socket send `0xBD2980` uses `sendto` (legacy ordinal20) or `send`
(ordinal19) according to byte `+0x259`, with the handle at `+0x118`.
It returns false for invalid handles, negative results (with an explicit
Winsock error log), or zero bytes; a positive short write asserts rather
than being silently accepted. It updates byte/packet statistics on success.
Connected tick helper `0xBD4A20` sets the connected-send flag after its
peer-socket connection helper succeeds; failure returns false to the tick.

`MatrixDatagramFragmentEncoder.cs` encodes only the known **fragment**
portion and its payload transform, with injected sequence and original
application buffer. It does not claim a complete datagram or omit unknown
prefix/ACK/padding fields behind a success-shaped full-wire API.

## IOCP receive dispatch

Original-file RTTI establishes `nl::GameSocket` (vtable VA `0x1C73A5C`,
type descriptor VA `0x1E2C770`), `nl::Network` (vtable `0x1C734B4`,
descriptor `0x1E2C45C`), and `nl::Network::PumpThread` (vtable
`0x1C734D4`, descriptor `0x1E2C438`). These names are not inferred from
logs alone.

Connection setup obtains the Network service from global VA `0x1DFFF70`
and registers the socket through `0xBBD730`. It appends to service
container `+0xA4` and invokes GameSocket slot `+8` (`0xBCFDF0`), which
stores Network at socket `+8`. The connection handler is separately at
socket `+0x10C`.

Registration holds the critical section at Network `+0x6C` while appending,
but releases it at `0xBBD7FB` before the slot `+8` call at `0xBBD807`.
Separately, `0xBBDDB0` acquires that same critical section and, on its
nonzero-argument path, walks nonempty container `+0xA4` and calls each
entry's slot `+0x10` (`0xBBDDDD–0xBBDE6C`). File-image GameSocket slots
`+8` and `+0x10` select raw `0xBCFDF0` and `0xBD4BC0`, respectively.
This ordering permits a potential observation between lock release and the
backpointer call if the paths can interleave and no outer serialization
prevents it. Live vtables, interleaving, and whether maintenance needs
socket `+8` are not established; no runtime defect is demonstrated.

For the newly constructed socket in the inspected Matrix setup, the
constructor writes zero to `+8` and `+0x108` (`0xBD00FA`, `0xBD0146`)
before registration, and the setup's open call follows registration
(`0x4960D2–0x4961AD`). If state `+0x108` is still zero when the file-image
slot `+0x10` target runs, its state check exits before the queue consumer
and later state dispatch (`0xBD4C32–0xBD4C4B`). State 9 also takes that
exit. This does not rule out intervening or indirect state changes.
On the later socket-open path, `0xBD1023` writes state 1 before the network
association call at `0xBD1054` and before the first receive submission.
The `+8` backpointer check immediately before the store only gates a
diagnostic; if that returns, the pointer is reloaded and dereferenced
(`0xBD100F–0xBD1054`). This ordering does not establish that a maintenance
thread observes state 1 or a missing backpointer.
On an active path reaching `0xBD2430`, that helper checks socket `+8`,
but a zero value leads to a diagnostic, not a local return; if the
diagnostic returns, it reloads `+8` and calls through its vtable
(`0xBD24EF–0xBD2523`). These conditional paths do not establish that the
publication interval reaches the helper.

Network initialization `0xBBD110` creates a completion port at call
`0xBBD2E1`, stores its handle at Network `+0xDC`, and starts the embedded
PumpThread at `+0x48` through `_beginthreadex`. Network slot `+4`,
`0xBBD820`, associates the socket handle with that port through
`CreateIoCompletionPort`, using **GameSocket* as the completion key**.
It does not require a socket backpointer in the operation record.

On the first-reference path, `0xBBD110` sets Network `+8` to 1 before
calling `WSOCK32.dll!WSAStartup` with version `0x202` at `0xBBD20A`.
A nonzero result takes the reporting and cleanup path, calls `0xBBD570`
with `0xBB8`, and returns AL zero on normal continuation
(`0xBBD210–0xBBD229`, `0xBBD3BD–0xBBD453`). The import at VA
`0x1AC4DA0` on that path is `WSAGetLastError`. At the separate client
initializer call `0x307208`, AL zero reports `Unable to init networking`
and reaches its false-return cleanup (`0x30720D–0x30721F`,
`0x3079A0–0x307A11`). This does not establish a live failure or a
universal policy for other callers.

The second inspected caller of network initialization, raw `0xE9BE03`, does
not test its initializer result before continuing. On the completion-port
creation failure path, `0xBBD110` calls cleanup `0xBBD570`; for its
final-reference branch, if cleanup returns normally, it sets Network `+8`
to zero and `+0xDC` to `-1`, and the initializer returns false. A fresh
initialization sets `+8` to one before that failure, but intervening changes
are not ruled out. Separately, Matrix setup passes the Network cell's
value to `0xBBD730` at `0x4960F6`. That routine diagnoses a zero `+8` but
continues on normal diagnostic return, appends the socket and calls its
slot `+8`, which stores the Network backpointer. Back in the setup caller,
nonzero socket `+0x108` reaches a diagnostic-shaped indirect call, while
zero skips it; both paths store the handler at socket `+0x10C` if the call
returns (`0x496101–0x496121`). This check alone does not skip the later
socket-open call at `0x4961AD`. The socket-open path calls
Network slot `+4` at `0xBD1054`; `0xBBD820` diagnoses a `-1` port but
still calls `CreateIoCompletionPort` at `0xBBD8B7` and tests its result.
Thus no local state gate prevents that association call under those stated
conditions; an execution path from the ignored failure to the later Matrix
setup, intervening state changes, and the API's actual result are unverified.

The association helper maps a zero API result to `AL=0` after its error
handling returns, and a nonzero result to `AL=1` (`0xBBD8BD–0xBBD91E`).
Socket open tests that byte at `0xBD1056`; on zero, its error path sets
socket `+0x108` to 7, then returns `AL=0` (`0xBD1134–0xBD113E`,
`0xBD12FA`). The setup caller tests `AL` at `0x4961B2` and follows its
failure-side path on zero. A nonzero association result only advances to
receive setup; it does not establish a successful connection.

At the second caller, `0xE9BDF5–0xE9BE0F` skips initialization when
Network `+8` is any nonzero unsigned DWORD; otherwise it calls
`0xBBD110` and, on return, writes 1 to byte VA `0x1E49B7D` without testing
the result. Both paths then request a `0x28` allocation. The earlier test of
byte VA `0x1E49A5B` invokes a diagnostic on nonzero but falls through if
it returns; the later store to that byte is distinct from the `0x1E49B7D`
store. IDA and pinned bytes establish these local gates, not their meanings,
successful initialization, or a path to subsequent Matrix registration.

PumpThread method `0xBBC860` calls `GetQueuedCompletionStatus` at
`0xBBC911`. Its `EDI` limit at `0xBBC9C1..0xBBC9C5` bounds counted dequeue
iterations, not completion callbacks: an empty failure that selects the
fallback also increments the counter, while a later terminal empty failure
after fallback is consumed exits before incrementing. The counter therefore
does not represent completion callbacks, and the terminal empty dequeue is
not counted. Reaching 100 counted attempts exits the inner loop to reread the
stop byte at `0xBBC9CE`.

The static path initializes timeout `EAX` to zero and sets fallback state
`EBX` to 500 at `0xBBC8B6`. When the elapsed-time branch is taken, it calls
helper `0xBBDDB0` at `0xBBC8D6` before entering the dequeue loop. The helper
saves EBX at `0xBBDDC4` and restores it at `0xBBDEC3` on its shared normal
return path. For an empty
dequeue (`OVERLAPPED == 0`), error 258 skips the diagnostic; another error
takes the diagnostic call at `0xBBC940` and, on normal return, reaches the
same fallback test at `0xBBC949` as error 258. If `EBX` is nonzero there, it
supplies the next timeout and is cleared; if zero, the pass exits. The common
post-result continuation at `0xBBC9BB` loads zero as the next timeout. These
are static routes, not evidence that a 500-ms wait occurred at runtime. The
intervening indirect calls at `0xBBC911` and `0xBBC916`, and the conditional
diagnostic at `0xBBC940`, have not been independently shown to preserve EBX.
The earlier November 4 pass trace remains a separate recorded observation. The
outer stop byte is reread at `0xBBC9CE`; a quiet worker can reach that read
through the empty-dequeue path if the relevant calls return normally, but the
exact wait depends on `EBX` at the fallback test. Callbacks and maintenance
may delay progress.
At entry, `0xBBC878–0xBBC87C` sends a nonzero worker byte `+4` directly to
the exit call through VA `0x1DF9760`; otherwise the batch runs. After the
batch, zero at `0xBBC9CE` repeats the outer loop, while nonzero falls through
to that exit call and return (`0xBBC9D5–0xBBC9E7`). These gates do not
establish that sockets close or network teardown completes.

On a successful dequeue, the native path tests the completion key; if it is
null, it calls a diagnostic and reloads the key, then dereferences it at
`0xBBC9AF` without another null check. With a nonnull key at dispatch, the
OVERLAPPED test selects slot `+0x18` for nonnull and `+0x1C` for null (close
notification). The failed-dequeue error path likewise reloads the completion
key and dereferences it at `0xBBC981` without an additional null check. For a
usable key, error995 skips that callback, while other errors statically route
through slot `+0x20`. `NetworkIoCompletionPassProjection` stops safely when a
reloaded key is null; that is a projection boundary, not a guard present in
these native paths. The join hook is a bare return, not a stop post. Detailed
shutdown/lifetime guarantees remain untraced. A second standalone drain at
`0xBBDA20` has equivalent dispatch, but its caller is unresolved.

GameSocket's slots map to raw receive `0xBD2E30`, close `0xBD2D10`, and
error `0xBD2D70`. The callback prefix `[0xBD2E30,0xBD2ED1)` is now checked
byte-for-byte against the pinned sample, including the call and branch
destinations. It passes socket `+0xD98` to a helper at `0x12CD1A0`; that
helper's identity and lock effect are not established by this window, so
"locks" remains an interpretation rather than a directly established effect.
The code tests byte `+0xD95` and branches to `0xBD3001`, consistent with the
documented suppression path. It reads the operation pointer at `+0xDF4`,
zeros two local DWORDs, and may make a diagnostic call before preparing the
`WSAGetOverlappedResult` arguments. The two locals occupy the output-pointer
positions expected for the byte-count and flags outputs. The operation pointer
is reread after the optional diagnostic call. These are static instruction
and argument-shape observations, not evidence of runtime execution or a
successful API return. The IAT at `0x1AC4D64` identifies the call beginning at
`0xBD2ED1` as `WSAGetOverlappedResult`, rather than a byte-count callback
argument from the pump. The retained `0xA0`-byte operation record at socket
`+0xDF4` contains:

| Offset | Observation |
| ---: | --- |
| `+0..+0x13` | Zero-initialized 32-bit OVERLAPPED |
| `+0x14` | Unresolved |
| `+0x18` | Sender sockaddr storage |
| `+0x98` | Sender sockaddr length DWORD, reset to128 for each post |
| `+0x9C` | Unresolved |

On the success path, the caller invokes `0xBE3A00` with data derived from the
operation record, pushes that helper's EAX and a stack-relative value, sets
ECX to the socket, and calls packet entry `0xBD3030` at `0xBD2F25`; the call
uses socket buffer `+0x278` downstream. Both normal epilogues of `0xBE3A00`
use `ret 4` (`0xBE3AFB`, `0xBE3B49`), removing its one stack argument.
Consequently, after the push of its return value, the operand at `0xBD2F1F`
addresses the same local passed as the API's bytes-out pointer at
`0xBD2EC0–0xBD2EC4`. The value is the reported transferred count if the
API writes it and intervening calls do not alter it; live API binding and
runtime behavior remain unknown. After the packet-entry call returns, the callback
reposts
`WSARecvFrom` at `0xBD2FE2` with the same retained OVERLAPPED, sender
storage, and 1400-byte buffer; the completion-routine argument is null.
Immediate success or error997 is accepted; other repost failures invoke
the error slot. Failed `WSAGetOverlappedResult` exits without repost:
error996 suppresses the error callback, others invoke it. Consequently
reposting is established for normal success, not every failure/suppression
branch.

`NetworkIoCompletionNativeLayout.cs` preserves the native classes, routing
slots, and operation layout. This establishes a concrete OS-to-socket
receive chain, separate from WinHTTP's callback mechanism. Queued delivery
to the connection handler is described below; application packet dispatch
and the complete World transition remain partial.

## Shutdown and handle ownership

The original PE's `nl::Network` vtable (VA `0x1C734B4`) has slot `+8` at
VA `0xFBE540`, raw `0xBBD940`. That method receives a pointer to a socket
handle, calls the optional callback at Network `+0xD8`, then calls
`WSOCK32.dll` ordinals 22 and 3 with the handle (shutdown mode `2`, then
close) and writes `-1` through the handle pointer. Network `+0xDC == -1`
takes a diagnostic path, but if that call returns the method still
attempts to post a zero-byte/null-overlapped completion using the first
argument as completion key (`0xBBD9DF–0xBBDA10`). Posting, dequeue and
live callback delivery are not established by this static path.

At `0xBD2D13–0xBD2D68`, handle `+0x118` unequal to `-1` and an already
nonzero byte `+0xD94` each select a diagnostic, not a local early return.
If those diagnostics return, execution stores 1 to `+0xD94` and calls
`0x12CE310` with receiver `this+0x260` and argument 1 in either case.
Diagnostic side effects and runtime queue behavior remain unknown.

GameSocket vtable slot `+0x1C` is raw `0xBD2D10`; it marks byte `+0xD94`
and drains the queue, but does not close the socket. The GameSocket deleting
destructor (`0xBD03D0` -> `0xBD0410`) checks socket handle `+0x118` and, when
valid, calls `0xBE36B0` with its address. `0xBE36B0` performs the same
shutdown-mode-2/close sequence and stores `-1`. Within that helper,
`0xBE36B3–0xBE36CF` routes an initially `-1` handle through a diagnostic,
then rejoins the same sequence if it returns normally; it does not itself
skip either call. The handle is reloaded after intervening calls, so its
value at each call is not established by the initial comparison. Thus the
GameSocket owns the socket field; Network's close path also closes a socket
supplied by pointer.
The Network destructor vtable slot `0` (`0xBBCD00` -> `0xBBCD30`) tears down
its embedded pump thread and owned buffers, but the eventual close of its
IOCP handle at `+0xDC` was not established by that destructor trace.
The later active-sample final-release trace resolves a separate path:
`0xBBD570` destroys HTTP manager first, pumps its independently owned
socket vector for the supplied timeout, joins the worker with INFINITE
timeout, deletes residual socket entries, closes IOCP at `0xBBD6CA`,
then calls WSACleanup at `0xBBD6DA`. It runs only for the last network
reference on the normal nonzero-count path; nonfinal release decrements the
owner-thread-affine count. An initially zero count exits immediately
(`0xBBD578–0xBBD57C`). After a thread-ID check and possible diagnostic, the
routine reloads the count: greater than one decrements and returns, one
enters cleanup, and zero enters a diagnostic before cleanup if it returns
(`0xBBD5AA–0xBBD5D9`). The zero-on-reload case is a static path, not an
observed concurrent change or runtime outcome.

For concrete ManagedUDP, vtable VA `0x1C73D78` slot `+0x1C`
resolves to `0xBED590`, which queues sentinel 1; `0xBEDAA0` consumes
it to finish state 4 to 5 and permit vector-owned deletion. The close key
is a borrowed socket pointer, not an added socket reference. Network close's
post BOOL is ignored by `0xBED0F0`; no local failed-post retry/rollback
was found, and close-request byte `+0x81` suppresses another attempt.
Inspected maintenance either skips work for argument one or processes only
states 1/2 for argument zero; empty-queue state 4 remains retained. Sentinel
2 calls the already-suppressed close helper, while sentinel 1 completes
4 to 5. Other sentinel producers remain under investigation. Exact state,
ownership, and shutdown callsites are in `Handoff.md`.

ManagedUDP's receive path is distinct from GameSocket's. It owns a persistent
`0xA0`-byte operation at socket `+0x98` and receive buffer `+0x50`
(capacity `+0x4C`, default `0x4000`). Only successful result retrieval
reposts at `0xBED8F5`; nonempty results first enqueue a separate packet.
At the IOCP layer, error 995 skips callbacks, while other nonnull-operation
failures reach slot `+0x20`. Inside ManagedUDP result retrieval, error 996
instead suppresses callback/repost and 995/10038 become zero. At
`0xBED75E–0xBED763`, the transformed value is pushed and the original
receiver is placed in ECX before the call through slot `+0x20`. The
file-image slot selects `0xBED5F0`, which passes token 2 to the queue
helper after any argument-dependent calls return; zero skips those calls.
Live vptr selection and token publication are not established.
Persistent receive storage is freed by destruction, not those error paths.
Queued `0x38`-byte packets contain independent blob byte snapshots before
receive-buffer reuse. States 1/2 synchronously lend packet blob/endpoint and
timestamp through owner slot `+4`; the SimpleSocketReplayReader interface
target is `0xBE1450`, forwarding matching endpoints to `0xBE0110`.
Packet/blob ownership is released immediately afterward or without delivery
in closing states. Downstream retention is not implied by that borrowed
pointer. Owner presence is assertion-checked, not a null-safe delivery guard.
The discriminator-1 branch inside `0xBE0110` appends remaining bytes into
reader-owned blob storage with an explicit copy, not retained packet backing.
That branch's lifetime is independent of the immediate packet release;
other discriminators remain separate scope.
Outer framing at `0xBE0110` recognizes one-byte discriminators 0 and 1.
Case 0 copies 24 bytes, then reads an LE16 length and supplies that many
bytes to its embedded destination; it consumes `27+L` bytes and ignores
trailing input here. Case 1 appends remaining input. Unknown discriminators
log after consuming one byte. Shortages throw through the borrowed cursor
handler; case 0's fixed-field write precedes its later length checks and
is not transactional. Zero length leaves the embedded destination unchanged.
The embedded destination at reader `+0xC8` is slBlob initialized by
`0xBDFBC0`; its slot `+0x10` replaces bytes, not appends. Request entry
`0xBDFD80` arms propagation flag `+0xD8`, cleared by successful case 0.
The fixed record remains opaque. The concrete forwarded slot `+8` target
`0xBE1600` is diagnostic-only and receives no request arguments/bytes;
the arming entry is not established as a wire request operation. Owner
record/ready-byte consumers remain follow-on scope.
ReplayReader `+4` remains an unresolved publication-owner field. Constructor
`0xBDFBC0` initializes it to null, stores its second argument at reader `+8`,
and writes the reader pointer to that argument's `+4`; destructor `0xBDFCB0`
clears that reciprocal link. Helper `0xBDF9E0` receives reader `+0xC`, so its
`[this+4]=0` store initializes reader `+0x10`, not reader `+4`. No nonnull
writer to reader `+4` was established by the bounded search; do not infer its
owner from offset coincidences or treat broad unrelated matches as evidence.
Endpoint matching at `0xBE1450` uses common family bits rather than full
flag equality, preferring IPv4 over IPv6 when both are common; address bytes
and port are compared directly without swapping there. No common family
succeeds only for zero packet flags, still subject to the port comparison.
Mismatch logs without forwarding to `0xBE0110`; initialization of the fixed
configured endpoint remains separate from the known endpoint-list insertion.
The fixed fields are ManagedUDP's remote peer, copied by `0xBECF50`
after successful connect. Bind with port zero instead obtains its assigned
local port through getsockname and stores it at state `+0x58`, not peer
port `+0x78`. Constructor zero inputs therefore do not establish persistent
zero-peer matching. Exact setup calls and family-mode mapping are in
`Handoff.md`.

The concrete SimpleSocketReplayReader constructor returns allocation even
when connect fails; its peer-based readiness slot is separate. Its wrapping
`nl::SocketReplayReader` exposes inverted readiness at slot `+0x14`,
raw `0xBE00E0`. Worker `0xBD62F0` consumes it with another guard byte
to update status/timing fields `+0x54/+0x55`, not a demonstrated error
return. Constructor-pointer checks alone do not prove connection success.
One status consumer sets app `+0xB78` under additional worker/count
conditions. The run loop clears that byte and zeroes one iteration's timing
scale; it is not the loop-exit flag. Worker EOF/error meanings remain
unestablished. The timing callback is
the app `+0xB98` object's primary-vtable `+8` target: vtable VA
`0x1C6781C`, entry VA `0xA5CDF0` (raw `0x65C1F0`).
App dispatch raw `0x30A009` invokes it when `+0xB98` is nonnull
and app `+0xB94` is clear. The later handoff closes its invocation chain:
PE startup -> wrapper raw `0x2E9630` -> bootstrap `0x2EAE70` ->
runloop `0x3098C0` -> renderer service vtable index 8 (byte offset
`+0x20`, raw `0xE55990`) -> retained callback raw `0x302A30`.
The callback runs synchronously on that startup thread. Renderer service
byte `+0x12C` is a distinct shutdown-request latch; app `+0xB78`
only clears the iteration-local multiplier, not persistent app `+0xB70`.
The bounded pass did not establish the latch's setter or consumer callers;
do not infer shutdown-request routing from the separate timing override.

The requested helpers `0xBC3970` and `0xBC3990` have no direct `E8`/`E9`
caller or `.rdata` VA/vtable pointer in the original-file scans. Their code calls the imported
`WinHttpCloseHandle` at VA `0x1AC4CF8`, then clears `this+0x20` and `this`,
respectively; no evidence ties those WinHTTP handles to Network or GameSocket.
The standalone drain `0xBBDA20` likewise has no direct `E8`/`E9` caller or
actual VA pointer/vtable slot found. Its raw value occurs at unaligned `.rdata`
offset `0x183CCFD` among `+0x20`-stride values, and its RVA occurs at
`0x183CE7D` in another such sequence; neither sequence is established as a
vtable, so its owner remains unresolved.
