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
In `0xE97E10`, each of up to two `ReadFile` calls uses IAT VA `0x1AC433C`.
On a nonzero return, the helper requires the local byte-count output to equal
the requested count. On a zero return with object `+8` nonzero, it calls
`GetLastError` (IAT VA `0x1AC4378`); error `0x3E5` causes the local count to
be set to the requested count and can reach the success return. A failed
first attempt reaches a setup helper before the second attempt; a zero setup
result reaches failure (`0xE97EC7–0xE98017`). This is static control flow,
not proof that an asynchronous read completed or that decoded bytes are valid.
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
