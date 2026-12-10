# Compressed texture payload decoder

The active-sample decoder at raw `0xE984C0` (VA `0x12990C0`) reads the low
24 bits of the header DWORD at `[ECX+5]` as the declared extent and the high
byte as its mode. It admits extents `0x7801..0x18000` and modes `0`, `1`,
`13`, `15`, and `16`; other values take the failure path. For mode 16, the
three LZMA calls to raw `0x12ABBD0` occur at raw `0xE98AD1`, `0xE98B2F`, and
`0xE98B8D`, with capacities `0x3000`, `0x4800`, and `0x4800`. A nonzero
codec result reaches `0xE98881`, which clears all three outputs and returns
false on normal continuation. That path calls the file-image `memset` thunk
for `0x4000` bytes through each of the three output-slot values without a
local null check (`0xE98881–0xE988B5`); pointer validity, live binding, and
call completion are unobserved. Otherwise, the fixed scatter proceeds
without comparing produced lengths to the expected output extents.
The mode-16 pass counter is initialized to zero at `0xE98A0D` and incremented
after all three zero-result calls; the signed comparison loops only if it is
less than one (`0xE98B9A–0xE98BB6`). If it remains unchanged during those
calls, this produces one pass before reconstruction. Runtime memory and
codec effects remain unknown.

The wrapper saves the DWORD at its input-count pointer, clears that DWORD
and the DWORD pointed to by EDX, then compares the saved value unsigned
against 5 (`0x12ABBFD–0x12ABC19`). Values below 5 return 6 on normal
cookie-check continuation. Each mode-16 caller tests this return and branches
to the shared failure path on nonzero (`0xE98AD1–0xE98AD8`,
`0xE98B2F–0xE98B36`, `0xE98B8D–0xE98B94`). Input-count values and actual
decoding remain unobserved.

On the count-at-least-5 path, helper `0x12ABA30` reads five bytes from
the property pointer, stores a clamped DWORD in its local state, then returns
4 when the first byte is at least `0xE1` (`0x12ABA30–0x12ABA69`). The
wrapper propagates that value through its normal cookie-check return
(`0x12ABC33–0x12ABC51`, `0x12ABCFD–0x12ABD0D`). At the first mode-16
call, that byte was copied from input offset `+9`; the nonzero result
selects the shared failure path. The count check does not establish pointer
validity, and live input or decoding outcomes remain unknown.

For mode 13, `0xE98535–0xE98546` branches directly to the mode dispatch,
skipping the scratch reuse, allocation and null check used by modes 0, 1,
15 and 16. The byte table at raw `0xE98D58` selects jump-table entry 2,
which points to raw `0xE98970`. That branch calls raw thunk `0x159D8F4`
three times with `0x4000` bytes each, using sources `input+9`,
`input+0x4009`, and `input+0x8009` and destinations in output slots 0, 4,
and 8. The thunk targets file-image IAT VA `0x1AC4AD0` (`memcpy`); the
adjacent thunk at `0x159D8FA` instead targets `memset`. Assuming the standard
import and normal calls, the source span ends exclusively at `input+0xC009`.
The branch contains no per-copy extent comparison; valid buffers, live import
binding and runtime reachability remain unknown.

For modes 0, 1, 15 and 16 after the extent gate, `0xE98558–0xE98567`
reuses the supplied scratch pointer only if it is nonnull and the declared
extent is unsigned-less-than-or-equal to the supplied capacity. Otherwise
`0xE98569–0xE9856B` requests the declared extent from `0x12C8A20`; a null
result enters the failure path after the diagnostic if it returns normally.
At cleanup, `0xE988BD–0xE988CB` passes a nonnull selected pointer to
`0x12C8D60` only when it differs from the original supplied pointer. This
pointer comparison does not establish allocation ownership or buffer validity.

The entry sequence subtracts 9 from incoming EDX in 32-bit arithmetic and
saves the result at `0xE984DA–0xE984F3`. On the modes 0 and 1/15 codec
paths, a pointer to a local initialized with that adjusted value is passed
alongside the entry ECX value and its `+9` address (`0xE985D5`, `0xE9861C–
0xE9862E`, `0xE98911–0xE98923`). The observed caller loads EDX from
`[ebp-0x64]` at `0xEA01D8`. This establishes argument dataflow, not the
value's meaning, validity, downstream checks, or runtime feasibility.
In that caller, raw `0xEA01C9–0xEA01D2` calls `0xE97E10` and tests
its low-byte result; zero skips the decoder call at `0xEA01E3` and reaches
`0xEA0404`, which sets `[EDI+0x26]` to one before another helper call and
return. Runtime outcomes are unknown.

On this traced caller path, `0xEA0126` loads the length DWORD from the
selected table entry at `base + 16*index + 0xC`, saves it at `[ebp-0x64]`,
and requests that size from `0x12C8A20` (`0xEA012C–0xEA012F`). If the
allocation returns null, a diagnostic path can continue if its calls return
(`0xEA0137–0xEA017A`). The caller passes the saved length and returned buffer
to `0xE97E10` at `0xEA01BE–0xEA01C9`; if that gate returns nonzero, it
reloads the length into EDX and passes the buffer in ECX to the decoder
(`0xEA01CE–0xEA01E3`). No local length-at-least-9 guard appears on this
traced path, including the gate described below. The retry back edge
`0xEA03A7` returns to `0xEA0194` without reloading the length from the table.
This does not establish that a short length reaches the decoder: the live
length's provenance, allocation and diagnostic returns, gate success, valid
buffers, and runtime execution remain unknown.

In `0xE97E10`, each of up to two `ReadFile` calls uses IAT VA `0x1AC433C`.
On a nonzero return, the helper requires the local byte-count output to equal
the requested count. On a zero return with object `+8` nonzero, it calls
`GetLastError` (IAT VA `0x1AC4378`); error `0x3E5` causes the local count to
be set to the requested count and can reach the success return. A failed
first attempt reaches a setup helper before the second attempt; a zero setup
result reaches failure (`0xE97EC7–0xE98017`). This is static control flow,
not proof that an asynchronous read completed or that decoded bytes are valid.

The table base used by the reader is `[owner+0x1850+4*level]`. The index
loader at `0xE9D960` initializes seven such pointer slots
(`0xE9D9B2–0xE9D9D5`). On its inspected file-loading path, it allocates
each table with size `16*(0x400 >> level)^2` (`0xE9DBD5–0xE9DBE6`),
stores the pointer at `0xE9DC4A`, reads a separate compressed-block length
and bytes, and calls `0x13090D0` to populate the table (`0xE9DC45–0xE9DCFA`).
The block length is not the encoded payload length at an entry's `+0xC`.
The block-byte `fread` result and decoder return are not checked in this
sequence; a short block-length read invokes a diagnostic that may return.
The inspected loading instructions do not establish an entry-length-at-least-9
check. Decoder source/output bounds checks do not themselves validate that
entry field.

On the successful table-allocation branch, `0xE9DC33–0xE9DC37` zeroes
the requested destination before its pointer is stored. The block-length
`fread` result is compared with one at `0xE9DC5C`; a mismatch enters a
diagnostic and continues if it returns. The separate block-byte `fread` at
`0xE9DCE3` requests `block_length` one-byte items, but its result is not
tested before the decode call.

The index decoder `0x13090D0` returns a produced-byte count on its normal
completion path (`0x13091F3–0x13091FE`). Zero input length returns zero
without writing (`0x13090D9–0x13090E3`); certain error paths also return
zero, potentially after earlier writes (`0x1309175–0x130917B`,
`0x1309231–0x1309237`, `0x13092BC–0x13092C4`). When an item exceeds
destination capacity, truncation paths return the capacity
(`0x1309270–0x13092BB`), which alone does not establish a valid complete
stream. After `0xE9DCFA`, the loader does not compare the returned EAX
with the expected table size; it calls a release helper and advances to
the next table (`0xE9DCFF–0xE9DD22`). Later reader code checks the table
pointer and an entry offset before accessing entry `+0xC`, rather than a
saved decoded-byte count (`0xE9E5CF–0xE9E65F`, `0xEA00E3–0xEA0126`).
Thus these inspected instructions do not require a full decode before
entry use. Full valid decompression, pointer validity, intervening helper
or alias effects, and runtime use remain unknown.

A conditional level-0 example is a 17-byte compressed block consisting of
`0F`, twelve zero bytes, then `08 00 00 00`. The first token masked by
`0x1F` selects a 16-byte literal; with valid non-wrapping source and
destination bounds, `0x13090D0` copies it and returns 16
(`0x13090E4–0x13090F8`, `0x1309231–0x1309262`). In the zeroed
table this yields first-entry offset zero and length eight, assuming no
intervening writes. If that entry is selected, the level's offset bound
is positive and the read helper returns success, the consumer requests
eight bytes and supplies that length to the payload decoder. The decoder
subtracts nine and reads a DWORD at buffer `+5`, including byte `+8`
beyond the requested eight bytes (`0xEA0126–0xEA01E3`,
`0xE984DA–0xE984FF`). This is not an observed input, an established
allocation extent, or proof of a fault.

For the file-initialization path selected by nonzero `byte_1E6F3C9`,
`0xEA1330` formats each level's data-file path and invokes the file-opening
helper `0xE97760` (`0xEA1572–0xEA1610`). It then calls the file-image
`KERNEL32.dll!GetFileSizeEx` import on that level's handle. Success stores
the returned low and high DWORDs at owner `+0x19B0/+0x19B4`, indexed by
level; failure stores all ones (`0xEA1698–0xEA16CF`). An invalid-handle
diagnostic precedes the call and can return. Other initialization paths
and later writes are not established by this trace.

The initializer at `0xEA08A0` clears the static owner's flag bytes at
`0xEA08D3–0xEA08DA` and calls the memory-fill helper with a zero byte and
length `0x80` at owner `+0x19B0` (`0xEA0998–0xEA09CA`). The
`0xEA1572` zero-flag branch bypasses the file-size loop, but that alone
does not establish the bounds at a later read: other paths can write
owner-relative size slots, including the seven-entry first-use loop in
`0xE9E200` (`0xE9E2B0–0xE9E2E1`). Whether its receiver aliases the
static owner, indirect writes, and runtime execution remain unresolved.

On a conditional zero-flag setup path, `0xEA2C12–0xEA2C18` installs
file-image vtable VA `0x1C788A4` in a wrapper and stores static owner VA
`0x1E6F3C8` at wrapper `+0x0C`. The wrapper passes through `0x131B380`
and record creation. Its immediate-processing branch can reach a virtual
slot `+4` call at `0x131A8E9`; the file-image slot contains VA
`0x129D860`, raw `0xE9CC60`. Under that routine's relevant conditions,
the embedded owner is passed to `0xEA5DB0` and `0xEA5C20`
(`0xE9CD1C–0xE9CD28`, `0xE9CD81–0xE9CD8D`). The inspected route does
not establish a call to `0xE9E200`. The alternate queue branch, live
vtable, conditions, asynchronous effects, and execution remain unknown.

On the queue branch, this call supplies index 2; `0x131B380` computes
the queue address as the manager's inner pointer plus `0xD8 + 2*0x18`,
or `+0x108` (`0xEA2C69–0xEA2C98`, `0x131B3D2–0x131B3FE`). A
worker called from `0xEA2F1B–0xEA2F23` loads the same global manager
cell, dereferences its inner pointer, and pops fixed queues `+0x178`
and `+0x138` (`0x131B152`, `0x131B210–0x131B230`). If the global
and inner pointer are unchanged, neither is the producer's `+0x108`
queue. This does not identify that queue's consumer or exclude pointer
replacement and other asynchronous paths.

Another candidate consumer, `0x131CB00`, pops from receiver `+0x108`
at `0x131CBF7` and can enqueue the returned record at receiver `+0x120`
(`0x131CC7D–0x131CC83`). The inner-manager constructor installs vtable
VA `0x1C813CC`, whose file-image slot `+0x0C` is VA `0x171D700`, raw
`0x131CB00`; its constructed pointer is stored in the outer manager's
first field (`0x131BDDD`, `0x131B013–0x131B029`). This supports a
same-layout candidate for the producer queue. Setup at
`0x131B030–0x131B055` conditionally passes this same inner pointer to
file-image `MSVCR120.dll!_beginthreadex` with entry VA `0x16C09D0`
(raw `0x12BFDD0`). The entry uses its argument as receiver and calls
slot `+0x0C` (`0x12BFDD9–0x12BFDDE`); the constructed file-image slot
targets `0x131CB00`. This is a conditional static worker route, not proof
of thread creation, execution or queue activity. The producer must use the
same still-live inner instance, and the live vtable and CRT binding remain
unknown.

The inner-manager constructor supplies defaults `+0x1D4 = 0x10` and
`+0x1D8 = 0x3000000` (`0x131BF4D–0x131BF57`); setup overwrites both
after `_beginthreadex` returns (`0x131B06E–0x131B090`). The worker uses
`+0x1D4` in the unsigned admission comparison before popping `+0x108`,
and `+0x1D8` in a separate comparison before processing `+0x160`
(`0x131CBE0–0x131CBF7`, `0x131CDC7–0x131CDFC`). The worker encounters
other synchronization instructions, but the inspected path establishes no
ordering of these two later stores with its reads. If it overtakes them,
constructor defaults or a mixed pair are possible; actual visibility and
queue activity remain unobserved.

If `_beginthreadex` returns zero, setup records a zero handle and success
byte at inner `+0x0C` and `+5`, but continues threshold stores and returns
the inner pointer (`0x131B05E–0x131B0A6`). Its direct caller at
`0x10D8C37` does not test that return before continuing. This is not
proof that queues stall: other workers and indirect consumers remain
unresolved.

Construction stores the result of file-image `CreateEventA(NULL, FALSE,
FALSE, NULL)` at inner `+0x1D0`; a zero result reaches a diagnostic but
construction continues if it returns (`0x131BF0C–0x131BF44`). The worker
waits on that handle and tests the stop byte without checking the wait
result (`0x131CE46–0x131CE52`). Shutdown's `SetEvent` result is also
unchecked before its thread-wait call (`0x10D8E60–0x10D8E76`,
`0x131B0B9–0x131B0CF`). Live handles, diagnostic behavior and worker
progress are unobserved.

If creation returns null, its diagnostic returns, construction succeeds
and the worker thread starts, shutdown can call `SetEvent` on that null
event and then request an infinite wait on the separate thread handle.
The worker checks the stop byte both after pool initialization and after
the event wait (`0x131CB4B`, `0x131CE52`); under normal Windows behavior
waiting on a null event fails and reaches that second check. This does not
establish a hang or successful shutdown: scheduling, visibility, indirect
calls and thread-wait results remain unknown.

Shutdown sets the inner stop byte, signals its event, then calls
`0x12BFF70` with timeout zero (`0x10D8E54–0x10D8E76`). That helper
skips the manager-handle wait if `+5` is zero; otherwise a nonzero handle
is passed to file-image `WaitForSingleObject`, with zero timeout converted
to infinite, then closed and cleared even after a timeout or error
(`0x12BFFA3–0x12C004C`). Destructor cleanup uses the same helper with a
10-second timeout if `+5` remains set. Separate helper-pool waits and live
flag changes remain possible; shutdown is not observed.

The inner destructor releases its helper, event, queues and embedded pool
before its conditional 10-second manager-handle wait; it does not test that
wait helper's return before later freeing storage (`0x131C1DD–0x131C325`,
`0x131C331–0x131C397`). If a live worker genuinely times out and cleanup
returns normally, a deleting-destructor call can release the manager while
that worker still holds its pointer (`0x131C0C6–0x131C0D3`,
`0x131CB17–0x131CB28`). Ordinary shutdown first requests an infinite wait;
reachability of a different ordering and actual thread behavior are unknown.

Another identified slot-zero call at `0x131B0E5` likewise follows the
infinite-wait helper (`0x131B0CF`). A bounded `.text` direct-branch and
whole-file literal-VA search found no direct branch to the deleting
destructor and no other literal of its PE VA. A zero flag or handle skips
the wait, and an unsuccessful wait does not prove termination; neither
establishes a live-worker route into the timed destructor branch. Indirect
and unanalyzed routes remain outside that search.

For a failed wait, `0x12BFFF1–0x12C0033` invokes an indirect diagnostic;
if it returns normally, the helper closes and clears the handle and flag
without confirming termination. Its returned value comes from
`CloseHandle`, not the wait. The two ordinary teardown callers ignore it.
Timeout has a separate conditional log path (`0x12BFFCF–0x12BFFE7`);
the ordinary callers request an infinite wait, whereas the destructor
requests 10 seconds. Diagnostic, exception-handler and runtime wait
behavior remain unknown.

For return values 2 or 3 from `0x131A5C0`, the immediate-processing
loop makes a virtual slot `+0x0C` call using the pointer at receiver
`+0xC0` (`0x131B466–0x131B479`). On the traced construction path,
`0x131BFD3–0x131BFDD` stores at inner-manager `+0xC0` the result of
`0x1327E70`, which allocates a separate `0xA8`-byte helper, installs
vtable VA `0x1C81400` and stores the inner-manager pointer at helper
`+0xA0` (`0x1327E9D–0x1327EF0`). Its file-image slot `+0x0C` contains
VA `0x1728180`, raw `0x1327580`, not `0x131CB00`. Allocation failure
returns null; the inspected call has no intervening null check. This
distinguishes the construction-time candidates, not live dispatch:
replacement, alias writes, allocation outcomes and execution remain unknown.

The candidate helper method `0x1327580` builds a per-entry context with
the helper and its `+0xA0` manager pointer, sets context byte `+0x2C`
to 1, and calls `0x1327A60` (`0x1327675–0x13276BE`). The inspected
allocation path uses that manager pointer to update counters. In completion
helper `0x1327850`, a nonzero context byte `+0x2C` skips the block that
queues the request at manager `+0x178` or `+0x120`; that block's subsequent
indirect call is through context slot zero, not manager slot `+0x0C`
(`0x13279F0–0x1327A3C`). No forwarding to `0x131CB00` was established
in these inspected helpers. Indirect calls, deeper callees, asynchronous
effects and changes to the context remain outside this conclusion.

Another worker path pops inner `+0x178` and passes the item to
`0x131A5C0` (`0x131B210–0x131B223`). Under its result and output gates,
that routine selects queue `+0x160` and records its address at item
`+0x4C`; the item can be enqueued directly or after deferral through
`+0x138` (`0x131AB4F–0x131AC29`, `0x131B2BB–0x131B2BF`). The
`0x131CB00` worker conditionally pops `+0x160` and passes the returned
item to helper `+0xC0` slot `+8`, whose file-image target is raw
`0x1327360` (`0x131CDC7–0x131CDFC`). The inspected queue helpers store
and return the supplied payload pointer; live identity, targets, item
lifetime and actual processing remain unknown.

On the file-image helper path, `0x1327360` creates per-entry contexts
retaining that item and sets context `+0x2C` to zero
(`0x13274A3–0x13274C8`). If scheduled and dispatched to `0x1327A60`
with that byte unchanged, it uses an overlapped handle and file-image
`ReadFileEx`, supplying completion target VA `0x1728450` (raw
`0x1327850`) (`0x1327DB7–0x1327DEF`). On completion, when the item
counter `+0x48` reaches zero, this mode enqueues the item to manager
`+0x178` or `+0x120`, according to item byte `+0x21`; the latter path
signals the manager event (`0x1327990–0x1327A24`). Completion delivery
requires appropriate alertable waiting; scheduling, live bindings,
callbacks and queue activity are unobserved.

Completion `0x1327850` requires clear context/item/global flags, enough
transferred bytes for entry `+0x0C`, a nonnull buffer and zero error to
take its success branch (`0x132788C–0x132793F`). Otherwise it conditionally
releases the entry buffer. Both paths mark entry `+0x1D` and decrement item
`+0x48` before the mode-dependent enqueue
(`0x1327971–0x1327995`). Thus a short read or error does not itself
prevent zero-mode requeue if completion and cleanup return normally.
Callback delivery and later processing remain unknown.

If a returned item reaches `0x131A5C0`, its helper `0x131A490` builds
entries through `0x131A380` before an indirect item callback
(`0x131A88F–0x131A8EF`). For an entry with null buffer at `+4`,
`0x131A380` writes a null pointer and zero length and calls `0x1324A50`
(`0x131A38A`, `0x131A45C–0x131A47E`); it does not dereference that
buffer or test completion byte `+0x1D`. Its callers continue their
loops if it returns. Whether the indirect callback receives this item,
how it handles the null output, and the ultimate outcome remain unknown.

For that nonzero context mode, `0x1327B3A–0x1327B63` passes create
flags without `FILE_FLAG_OVERLAPPED`. The file-image IAT identifies
the call at `0x1327DD5` as `KERNEL32.dll!ReadFile`: it passes the
context handle, entry buffer and length, a bytes-read local, and
context `+0x18` as `OVERLAPPED*`. Under compatible Windows synchronous
handle semantics, this mode supports synchronous completion. A nonzero
return or `GetLastError() == 0x3E5` reaches direct completion with the
local byte count; other errors reach completion with zero bytes and an
error flag (`0x1327DF5–0x1327E6B`, `0x1327BDE–0x1327BED`).
The pending case has no local wait before that completion. Live imports,
handle state, results, context changes and external effects are unknown.

The offset helper selects the first eight bytes of the 16-byte index entry;
if its signed high DWORD is negative, it instead returns the owner's
per-level bound (`0xE9E64F–0xE9E688`). The reader compares the returned
high DWORD against the bound as signed, then the low DWORD as unsigned when
the highs match; offsets greater than or equal to the bound take the
early-return branch (`0xEA00D4–0xEA00FD`). This is an offset comparison,
not an established check of offset plus encoded payload length. The
live file, decoded index contents, intervening writes, and runtime path
remain unknown.

An in-memory writer is also present: `0xEA0560` calls `0xE993B0` at
`0xEA05DF`, and stores the returned local count at entry `+0xC` at
`0xEA0793`. The intervening write helper `0xE97C40` is called at
`0xEA075D`; if it returns zero and the diagnostic at `0xEA0777` returns,
execution still reaches the store. The index-saving path compresses table
data and writes the resulting block length and bytes at
`0xE9E04B–0xE9E078`. No entry-length-at-least-9 check was observed in
these inspected writer and save sequences. Which path supplied a live
entry, successful file operations, runtime execution, and changes through
other paths, aliases or concurrent activity remain unknown.

After the decoder call at `0xEA01E3`, the caller tests AL; zero branches
to `0xEA036B` and skips the three table-based byte-processing loops, while
nonzero reaches them (`0xEA01EB–0xEA01F9`). Each loop has `0x1000`
iterations over four bytes (`0xEA0200–0xEA025C`, `0xEA0270–0xEA02CC`,
`0xEA02E0–0xEA033B`). The zero path has a separate conditional diagnostic;
no runtime result is established.

Mode 0 selects raw `0xE985F2` through the two dispatch tables. After
`0x12ABBD0` returns zero at `0xE9862E–0xE98635`, its separate record and
parsing path calls `0x1308A80` four times per iteration with stack values
`0xC00`, `0xC00`, `0x400`, `0x400` (`0xE9877E–0xE9883D`), interleaved
with calls to `0xE981F0` and `0xE983A0`. Zero parser results set or
accumulate an error byte, tested at the next iteration or after the third
iteration; they do not immediately bypass the remaining calls in the current
iteration. The clean path reaches `0xE988BD`; the error path reaches
`0xE98881`. The helper argument semantics and runtime outputs remain unknown.

For modes 1 and 15, the common decode path calls `0x12ABBD0` and, on a
zero status, calls file-image `memcpy` three times for `0x4000` bytes from
scratch offsets `0`, `0x4000`, and `0x8000` (`0xE98923–0xE9896B`).
The decoder accepts declared extents below `0xC000` and, when allocating
scratch rather than reusing a supplied buffer, requests that declared extent
at `0xE98569–0xE9856B`. The observed call at `0xEA01E3` supplies null
scratch and zero capacity. Thus, if such an extent is allocated and the
decode succeeds, the fixed copies read through scratch offset `0xBFFF`
without a further size or produced-length comparison. This can exceed the
requested extent by up to `0x47FF` bytes; allocation slack, codec success,
buffer validity and runtime outcomes are not established.

The successful mode-16 path reconstructs 1024 records of 16 bytes each.
Scratch ranges are inclusive and relative to `S`:

| Output record field | Width / stride | Output 0 | Output 1 | Output 2 |
|---|---|---|---|---|
| `+0xC` | 4 / 4 | `0000..0FFF` | `1000..1FFF` | `2000..2FFF` |
| `+2` | 4+2 / 6 | `3000..47FF` | `4800..5FFF` | `6000..77FF` |
| `+8` | 4 / 4 | `7800..87FF` | `8800..97FF` | `9800..A7FF` |
| `+0` | 2 / 2 | `A800..AFFF` | `B000..B7FF` | `B800..BFFF` |

DWORD planes load at raw `0xE98C1B`, `0xE98C26`; the six-byte planes use
DWORD loads at `0xE98C78`, `0xE98C9E`, `0xE98CBC` and WORD loads at
`0xE98C85`, `0xE98CAA`, `0xE98CD0`. Two-byte planes use WORD loads at
`0xE98CE8`, `0xE98CFF`, `0xE98D16`. The loop at `0xE98D24..0xE98D32`
advances the destination by `0x10` until `0x4000`; the last record begins at
`0x3FF0`. The combined scratch reads end exclusively at `S+0xC000`.
Raw `0xE98D39` transfers to successful cleanup at `0xE988BD`; the normal
owned-scratch release is at `0xE988BD..0xE988CB`, while the reconstructed
outputs remain attached to the request.

This establishes fixed read extents and normal-path temporary-buffer release,
not that each LZMA call produced every byte later read. The outer wrapper does
not initialize scratch before dispatch and has no produced-length equality
check; bytes beyond a produced prefix, allocation contents, and malformed
runtime input outcomes are not established.

## Residual writer correspondence remains unproved

The inverse bit writer at raw `0x1308970` (VA `0x1709570`) maps signed word
`d` to `m = 2*d` when nonnegative or `m = -1-2*d` when negative, then emits
`U = m+1` as `k` zeroes, one, and `k` most-significant-first suffix bits;
physical bits advance least-significant-first within each byte. Full signed
16-bit inputs permit up to 33 bits per symbol, and no destination-capacity
check was observed. The matching decoder's sign-extend/shift mapping gives
exact arithmetic round-trip only for `d` in `[-16384,16383]`; local
exhaustive arithmetic checks found 32,768 mismatches outside that interval.
This does not prove that texture predictors constrain residuals to that range
or that this writer produces their residuals.

No direct callers or literal pointers to the writer were found in the bounded
pass. The known texture call at raw `0xEA05DF` reaches `0xE993B0`, which
passes callback VA `0x19A27A0` (raw `0x15A1BA0`) through thunk `0x15D2614`
at `0xE9942E`. The PE import table identifies the thunk's IAT slot VA
`0x1AC4CB0` as `VCOMP120.DLL!_vcomp_fork`; its live target and callback
execution are unobserved. The callback has a branch that stages three
`0x4000`-byte planes and calls `0x12A9E30` at `0x15A1D86`. A static chain
continues via `0x12A9D70`, `0x12A9900`, and `0x12A94D0`, which selects
processing calls `0x12AE070` or `0x12AC170`. This does not establish a
link to the residual writer.

On the documented `0x12A9D70` path, VA `0x1DF96F0` is pushed twice and
forwarded through `0x12A9900` and `0x12A94D0` to the later fourth stack
argument consumed by `0x12AE070` or `0x12AC170`. The PE mapping places this
callback object at raw `0x19F7AF0`; its file-image slot `+0` contains VA
`0x16A6610` (raw `0x12A5A10`), a wrapper for imported
`MSVCR120.dll!malloc` (IAT VA `0x1AC49AC`), and slot `+4` contains VA
`0x16A6630` (raw `0x12A5A30`), a wrapper for `MSVCR120.dll!free` (IAT VA
`0x1AC4940`). The other indirect calls in `0x12AC170` also load these
callback-object slots (`0x12AC18D`, `0x12AC2AE`, `0x12AC2CF`,
`0x12AC2F8`, `0x12AC30F`), so the file-image values in this path do not
point to residual writer `0x1308970`.

The bounded `.text` scan for literal references to VA `0x1DF96F0` and slot
VA `0x1DF96F4` found 25 and 13 occurrences, respectively. All 38 decode as
pointer arguments or reads/calls through the slots; none is a direct store
to either absolute address. This does not exclude writes through aliases or
computed pointers, references outside `.text`, or runtime modification.

At `0x12ABDF0`, a nonzero receiver `+0x4C` returns before the callbacks.
Otherwise, zero receiver `+0x30` or a mismatch between `+0x3C` and the
computed size reaches calls through callback-object `+4` and then `+0`;
the file-image pair therefore calls the `free` wrapper before the `malloc`
wrapper on this branch. The second call receives the computed value in EDX
and its EAX is stored at receiver `+0x30` (`0x12ABDFF–0x12ABE4B`). The
callback object is in writable `.data`, so runtime slot values and
transitive effects remain unknown; this static mapping does not prove
runtime reachability or non-reachability of the writer.

On each callback iteration that reaches `0x15A1BF5–0x15A1CB3`, two calls
to `0x12C8A20` supply values stored into indexed output arrays. A zero
result enters a diagnostic; if it returns, control still reaches the
corresponding store. The first store also writes zero to the following
DWORD; the second precedes an unsigned `0x10` selector check. Array
validity, diagnostic effects and actual allocation outcomes remain unknown;
this setup does not establish a connection to the residual writer.

On that path, `0x12A9E30` calls prefix helper `0x12A9CD0` only after its
preceding processing step returns zero, and calls `0x12A9D70` only if the
prefix helper also returns zero. The helper returns 5 without writing when
the supplied capacity is below five; otherwise it writes a property byte and
four bytes derived from its state. After the wrapper returns, nonzero results
reach a diagnostic call; if that call returns, both branches reach
`0x15A1DB2`, which stores `0x0100C000` at output `+5`, and `0x15A1DB9`,
which adds nine to the output count. These are control-flow observations,
not proof that compression succeeded or that the diagnostic returns.

The encoder's candidate selectors are `0`, `15`, and `16`
(`0xE993D1–0xE993DF`); selection compares their counts as signed values
without a local minimum-nine check (`0xE99454–0xE994AD`). For selector
16, the candidate allocation is requested with capacity `0x1C9DB`, but
the first compression starts at allocation `+0x0C` and each of the three
compression calls receives a fresh `0x1C9DB` count
(`0x15A1BF0–0x15A1BF7`, `0x15A215B–0x15A21D2`,
`0x15A2204–0x15A2273`, `0x15A22A5–0x15A2314`). The output callback
clips each copy to its own remaining count (`0x12A9A5A–0x12A9A7A`),
not the remaining candidate allocation. Assuming intact counts, normal
returns, and no pointer wrap, the per-call bounds alone permit an
exclusive stream-end offset up to `0x55D9D`, beyond the requested
allocation; this is not proof that the compressor attains that bound.
Actual allocation size, inputs, failures, diagnostic behavior, memory
effects and runtime reachability remain unknown.

For that request, allocator `0x12C8A20` computes internal size
`(n + 0x0B) & ~7` at `0x12C8C77`, yielding `0x1C9E0`; the worker
does not add `0x0C` to its request before allocation. This internal
size includes allocator bookkeeping and is not an established usable
extent of the returned block. The three nominal input sizes are `0x3000`,
`0x4800` and `0x4800`; they do not alone establish the actual compressed
length or a tighter worst-case output bound.

The encoder wrapper `0x12A9D70` stores its source pointer at context
`+0x1CC` and nominal length at `+0x1EC` (`0x12A9D93–0x12A9D99`).
The subsequent match-finder lookahead path is distinct from the wrapper's
local callback object. On the `!a1[7]` branch, `0x12A94D0` passes context
`+0x19C` as the match-finder object, so its `+0x30` and `+0x50` alias those
source fields. The wrapper sets the flag at context `+0x1E8`, matching
the early-return test at match-finder `+0x4C` in `0x12ABDF0`. A bounded
direct-call scan alone excludes indirect targets. On the file-image
`0x12AD330` default slot selection, VA `0x16AD740` maps to raw
`0x12ACB40`: it checks availability `+0x10 >= 4` before its four initial
byte reads. The file-image initializer target raw `0x12AC380` sets the
cursor from `+0x30` and calls `0x12ABE90`; with flag `+0x4C` set,
that routine limits its position increment to remaining length `+0x50`.
This is conditional evidence for that path, not a proof of all reads,
live targets, invariants, or runtime input bounds.

For that same candidate target, `0x12ACB40` advances the cursor and
position without reading source bytes when availability is below four
(`0x12ACB50–0x12ACB68`). If invoked with zero availability and the
next boundary equal to the old position, the increment misses that
boundary; a subsequent refresh is not established by this branch.
`0x12A6DC0` calls slot `+0x10` after querying availability. The
file-image `+8` target raw `0x12ABE70` returns end position minus current
position; `0x12A8D60` tests it before its direct call to `0x12A6DC0`
and before entering the helper path (`0x12A8DCC–0x12A8DE6`,
`0x12A8E7D–0x12A8E9E`). Positive remainder below four passes that
gate. The availability field also depends on a separate cap; the trace
passes that cap from context `+0x31934`, which configuration clamps to
`5–0x111` (`0x12A612F–0x12A614B`, `0x12A9639–0x12A9648`,
`0x12AC1F5–0x12AC1F8`), conditional on that configuration and
initialization path. The trace does not establish an end-of-input
invocation or all inner-helper invariants. No out-of-bounds read is
shown on the short branch.

When a callback request exceeds its remaining count, `0x12A9A50` clips
the copy and sets a truncation flag; exact exhaustion alone does not set
that flag (`0x12A9A5A–0x12A9A63`). On the inspected normal return,
the wrapper writes the consumed count and substitutes status 7 when
truncation was recorded (`0x12A9E0D–0x12A9E1C`). Selector 16 tests
each compression status, but a returning diagnostic allows the next
compression with a reset count or the final header/count stores
(`0x15A21D7–0x15A2206`, `0x15A2278–0x15A22A7`,
`0x15A2319–0x15A2386`). These paths do not establish an actual truncated
stream, buffer overrun, or diagnostic return.

The candidate worker is passed to the file-image
`VCOMP120.DLL!_vcomp_fork` thunk at `0xE9942E`; worker iteration calls
the file-image `_vcomp_for_dynamic_init` and `_vcomp_for_dynamic_next`
imports (`0x15A1BD2–0x15A1BE9`, `0x15A238F–0x15A23A1`). Selection
follows the fork return without a separate local join or status test
(`0xE99433–0xE99454`). Completion and work distribution depend on the
live runtime binding and contract; an empty iteration in one worker does
not prove that all candidates were skipped.

For the nonzero `[object+0x1C]` branch at `0x12A95FE`, `0x12A9614` calls
`0x12AE070`, followed on zero return by `0x12AE7C0`. The chain passes table
VA `0x1DF96F0`; its on-disk `.data` entries at raw `0x19F7AF0` point to
`0x12A5A10` and `0x12A5A30`, wrappers for the `malloc` and `free` imports.
At `0x12AE083–0x12AE09D`, the function first shifts stack argument
`[ebp+0xC]` left two bits with 32-bit wraparound, stores the incoming EDX to
state `+0x20`, and returns 5 if the shifted value is unsigned `>= 0x4000`.
Otherwise a null state `+0xF8` gates an indirect allocation call with size
`0x440000` at `0x12AE0A0–0x12AE0B6`; a null returned pointer selects return
2. With a nonnull existing or newly returned state pointer, execution reaches
the call to `0x12AC170` at `0x12AE0E1`. The writable table's initial bytes do
not prove live targets. The argument's meaning, runtime outcomes, and any
residual-writer link remain unresolved.

At `0x12A94D0`, the pointer loaded from `[ebp+8]` is used for an earlier
allocation-shaped call at `0x12A94ED–0x12A94F8`. The later calls to
`0x12AE070` and `0x12AC170` instead receive `[ebp+0xC]` as their fourth
stack argument (`0x12A95FE–0x12A9648`); their equality is not established by
this caller. In the `0x12AE070` route, that fourth argument is used for the
conditional `0x440000` call and passed on to `0x12AC170`
(`0x12AE0A8–0x12AE0E1`).

`0x12AE7C0` initializes writable callback fields. When its context `+0x48`
equals 2, it writes VA `0x16AE360` (raw `0x12AD760`) to object `+0x174`.
For selector 3 it instead stores VA `0x16AE3B0` (raw `0x12AD7B0`);
for other values, it selects VA `0x16AE410` (raw `0x12AD810`) when context
`+0x58` is zero or VA `0x16AE470` (raw `0x12AD870`) otherwise
(`0x12AE7E3–0x12AE840`). These are initializer choices, not proof of the
live callback or the alternative targets' semantics.
The corrected target `0x12AD810` returns immediately for zero count;
otherwise it derives a masked table index from input bytes and table values,
writes the current position minus the previous entry, then updates that entry
(`0x12AD81A–0x12AD863`). Its decoded body has no calls. This does not
establish that its output reaches the residual writer.
The separate consumer at `0x12ADA7E–0x12ADA84` calls through an object
`+0x174` field after a count gate. It passes `[esi]` in ECX, `[esi+4]` in
EDX and five stack arguments (`0x12ADA49–0x12ADA84`). If this field holds
the `0x12AD810` target, the callback treats ECX as an input-byte pointer and
EDX as the initial position; its stack arguments are a table base, index
mask, output cursor, count and lookup-table base, respectively. It returns
with `ret 0x14` to discard those five arguments. These instructions support
a register-plus-stack calling convention, not a proven source declaration.
If the field instead holds the selector-2 target `0x12AD760`, that target
combines two input bytes as a table index, writes the
current index minus the stored table value as a DWORD, and updates the table.
The field is writable and object identity at the indirect call is conditional;
this position-difference operation is not evidence that the residual bit
writer receives its output.

For selector 3, candidate `0x12AD7B0` also returns on zero count; otherwise
it derives a masked index from three input bytes and a lookup-table value,
writes current position minus the indexed previous value as a DWORD, then
updates that value (`0x12AD7BA–0x12AD7F8`). Its decoded body has no calls.
This does not exclude a later or indirect path from its output to the writer.

The candidate callback `0x12AD760–0x12AD79F` has no call instructions. If
it returns to the consumer, `0x12ADA86–0x12ADAAE` advances fields and calls
through IAT VA `0x1AC425C`; the return value selects either `0x12AD911`
or a further call through IAT VA `0x1AC4378`. The continuation tests fields
`+0x130` and `+0x134`, exits or loops, and can call `0x12ABE90` on another
branch. IDA and pinned instruction bytes support these bounded observations.
The helper `0x12ABE90` has no direct call to the writer in its decoded body
`0x12ABE90..0x12ABF24`. Its only call, at `0x12ABEF1`, loads a target from
the object at receiver `+0x34` and calls it indirectly; the result is stored
at receiver `+0x6C`. Neither this check nor the consumer trace excludes an
indirect or transitive writer path, or establishes live callback identity or
reachability.

A follow-up scan of `.text` raw `[0x400,0x16C2C00)` found no `E8 rel32`
byte-pattern candidate targeting `0x1308970`; whole-file searches found no
DWORD literal equal to its raw offset or VA. Neither scan rules out indirect
or dynamically computed targets. The writer's destination capacity, broader
serialization contract, and relationship to texture predictors remain
unresolved.
