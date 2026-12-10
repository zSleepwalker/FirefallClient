# FirefallClient.exe crash handler (static, read-only IDA + byte scans)

Addresses: file offsets (IDB addresses) unless marked VA. .text VA=raw+0x400C00, .rdata VA=raw+0x401400. Constants: `src/Startup/CrashHandlerNativeLayout.cs`; byte check in `StartupBinaryEvidence.cs`.

## Observed
- Static audit of install function `0x12C37D0` (`__fastcall(char enable, int filter)`): on enable, unconditionally calls `set_terminate(0x12C3770)`, `set_unexpected(0x12C3780)`, and `_set_abort_behavior(0,1)`. Only when `GetModuleHandleA(0)==0x400000`, it stores the filter, calls `SetUnhandledExceptionFilter(filter)`, and registers `signal(SIGABRT=22, 0x12C3710)`, `_set_purecall_handler(0x12C3790)`, `_set_invalid_parameter_handler(0x12C37A0)`, and `_set_error_mode(1)`. On disable, it conditionally clears those module-gated handlers but unconditionally clears terminate/unexpected; it does not call `_set_abort_behavior`. Startup's call from WinMain-like `0x2EAE70` (at `0x2EAF0C`) passes `(1, 0)`, i.e. enable with a NULL filter. A second installer `0x12BD5A0` (caller `0x304553`) also calls `SetConsoleCtrlHandler` and sets filter 0.
- Handler stubs (tail-jump to fatal `0x12C3550` with name/message): TERMINATE/"std::terminate()", UNEXPECTED/"std::unexpected()", PUREVIRT/"pure virtual function call" (VA 0x1C16000/0x1C1600C), INVALIDP/"invalid parameter" (VA 0x1C16028/0x1C16034). `0x12C3710` SIGABRT handler: `sprintf_s("SIGABRT - signo %d")`, name "ASSERT".
- Fatal `0x12C3550` (noreturn): thread-id compare-exchange re-entry guard; optional hook `dword_1E4B09C(msg)`; if debugger present raises via `0x12C3470`; logs "%s: %s" with "DEATH" (VA 0x1C16070) at level 5; `_flushall`; `_exit(123)`.
- Raise helper `0x12C3470` passes four DWORDs to verified KERNEL32!RaiseException: source length/pointer then message length/pointer. Fatal dispatcher uses noncontinuable code `0x012ED500`; `0x12C3650` uses continuable `0x012ED502` when a debugger is present. Formatter `0x12C38E0` uses continuable502 with source `ASSERT` and formatted `assert(%s) failed at: %s:%d\n` / `assertmsg(%s, %s) failed at: %s:%d\n`. This is not a claim that every called assertion returns.
- In `0x12C3650`, the debugger check is additionally preceded by a
  compare-exchange guard: `0x12C368D` attempts to store the current thread ID
  in VA `0x1E4B0A0` only when it is zero, and a nonzero prior value skips to
  the epilogue. On the admitted path a zero `IsDebuggerPresent` result skips
  this call site's raise. This gate does not apply to every assertion path.
  Normal cleanup at `0x12C36EA` calls `0x12C1B80` for the stack-local object;
  that helper updates a different global at VA `0x1E4B090`, not this guard.
  A full-file literal-address search found no direct guard-clear reference;
  indirect or computed writes and runtime exception behavior remain unknown.
- Dump-writer routines (no direct callers found, no pointer scan hits): ANSI raw `0x12C2F90(name, msg, EXCEPTION_POINTERS*)`, wide raw `0x12C3250`. Both call `SetUnhandledExceptionFilter(0)`, retain the returned prior filter, and immediately pass it back to `SetUnhandledExceptionFilter` before dump setup. They resolve `MiniDumpWriteDump` dynamically from `dbghelp_red5.dll` (ANSI string VA 0x1C16048; the wide routine uses the duplicate ANSI string at VA 0x1C160AC via `LoadLibraryA`). The ANSI routine gets the temp path, formats `"%s%s.dmp"` with `_snprintf` (the format inserts no separator), then calls `MultiByteToWideChar` with CP_UTF8 and passes the output buffer to `CreateFileW` without checking the conversion return value; the wide routine gets the wide temp path and formats `L"%s%s.dmp"` with `_snwprintf` (also inserting no separator). Each prepares a `MiniDumpWriteDump` call with type 2 (`MiniDumpWithFullMemory`), an exception record built from the thread ID and supplied pointers or NULL, and five user streams: 0x1000B=name, 0x10002="prod" (size 5), 0x10005=value 1962, 0x10004=value 117123, 0x10007=message. The wide 0x1000B stream size calculation at raw `0x12C3316–0x12C334E` scans WORDs in two-byte steps to the NUL, computes `(end_cursor - (name + 2)) >> 1`, then adds 2 before storing the size. This is the observed arithmetic, not a bug or intent assessment, and should not be generalized as a UTF-16 byte-span size. These are static call preparations only; they do not establish that either routine is invoked, that a file is created, or that a dump is produced.
- RedHanded launcher `0x2EA990`: picks `64\RedHanded.exe` (AMD64) else `RedHanded.exe` via `0x2EA6B0`, builds command line `"%s"%s--rundir="%s" --app="%s" --sourcerev="%u" --buildnumber="%u" --envmnemonic="%s" --envname="%s" --hotfix-exe="%s" -- %s` (VA 0x1B3F2B8) with optional `--steam-overlay`, `--dumptruck`, `--bigdump`, `--bigdump --debug`, `--dumptruck-autosubmit` strings, app "Firefall", then `CreateProcessW` (0x2EADB2). Failure text: "Unable to execute redhanded wrapper. FirefallClient may not be run without it." (message box). Strings "Firefall (v1.5.1962)", "prod-1962" nearby.

## Interpreted
- The client is meant to run under RedHanded (crash wrapper); in-process, crashes through terminate/purecall/invalid-parameter/SIGABRT end in `_exit(123)` with a "DEATH" log. The writer routines dynamically load `dbghelp_red5.dll` and prepare a type-2 `MiniDumpWriteDump` call; whether either routine is reached, or whether that call creates a file or dump, remains unresolved.
- The interpretation of stream values 1962 and 117123 as build number and source revision, respectively, remains an inference; the companion wrapper's independent option-to-stream trace is the supporting evidence.
- No DumpTruck/r5dumper exe strings exist; `--dumptruck*` are RedHanded arguments (DumpTruck is likely inside RedHanded).

## Unresolved
- Callers/registration of the two dump writers and of hook `dword_1E4B09C`.
- The in-process stream writer's broader lifecycle remains unresolved; companion-side metadata names are independently traced in [CompanionBinaryConnections](CompanionBinaryConnections.md). Import slot VA `0x1AC41B0` is verified as KERNEL32!RaiseException in the immutable original PE, not an assumed function-pointer type.
- Why WinMain installs with filter NULL remains unresolved. Calls through computed pointers or runtime changes to the filter are not ruled out by the static import-reference inventory below.
- Which condition adds each RedHanded argument; downstream ownership and actual use of the `last_crash.log` path remain unresolved.

## Crash-log path setup (static)

Raw `0xE5D04E` pushes VA `0x1BE04A8`, which maps to `.rdata` raw
`0x17DF0A8` and contains `last_crash.log`; `0xE5D04F` is an operand byte,
not the instruction start. The value passes through raw `0x2ED250` and
the shared-text path composer `0x12BBEC0` with `this+8` as its other
input; the composed value can replace the field at `this+0x1C`.
A similar call composes `this+8` with `.console_history` and can replace
`this+0x0C`. The base and resulting runtime paths are not established.
The base comes from `0x12BBD80`, which returns a nonempty cached string at
VA `0x1E66C54` or, when empty, builds a fallback using the current-directory
helper and `localassets`. Another setup path can populate that cache; ordering,
overrides and the effective runtime path remain unknown.
In the same routine, raw `0xE5CEE5–0xE5CF2D` assigns `this+0x10`
from the shared text at VA `0x1E66CBC`, first setting that global to
`console.log` if it is null or empty. It composes that value with `.alive`
for `this+0x14` at `0xE5CF49–0xE5CF96`. At `0xE5D041–0xE5D049`,
it replaces `this+0x18` with `_last_run.log`, the suffix used by the
timestamp formatter. These are conditional static assignments; the actual
global value, receiver identity and resulting paths remain unknown.
Separately, raw `0x12BBC60` returns on null or empty input; otherwise it
sets and normalizes base-path cache VA `0x1E66C54`, composes it with
`console.log`, and conditionally replaces the log-path global at
`0x1E66CBC`. A direct caller at raw `0x1317A9A` supplies a path or empty
fallback. Other writers, call order and effective runtime values remain
unresolved.
Before composing `console.log`, normalizer `0x12BBBF0` replaces `/` with
`\`, appends a trailing `\` if absent, and forwards the result to
`0x12BA130`; the caller does not test its result. An empty input to
`0x12BBC60` returns before modifying the cache or calling this normalizer.
Allocation, directory-creation results and actual paths remain unknown.
In one traced caller chain, raw `0x10D8A40` selects a nonempty descriptor
`+0x18` string or `localassets` and passes it to `0x1317970`. That routine
returns on empty input; otherwise it stores either the input containing
`:/` or `:\`, or a composition with its receiver's base string, then
normalizes slashes and ensures a trailing separator before calling
`0x12BBC60`. A separate call can populate that base from the current
directory; ordering, input values and runtime outcomes are unknown.
A later bounded path in that routine
checks paths at `+0x10` and `+0x14` through `0x12B78F0`. That helper
returns true only on successful `_wstat64i32` with the tested `0x4000`
mode bit clear. If the first check is false, this rotation path skips to
cleanup. If both are true, it calls the `_wunlink` wrapper on the `+0x1C`
and `+0x14` paths, then the `_wrename` wrapper from `+0x10` to `+0x1C`.
If the second check is false, it obtains metadata for `+0x10`, constructs
a timestamped name, and calls the rename wrapper. The caller does not test
the unlink or rename results. These are conditional static operations, not
proof that files are rotated successfully.
On the two-checks-true branch, null fields are substituted with empty text.
The unlink wrapper raw `0x12B76A0` reports success when `_wunlink` returns
zero and calls an assertion helper for nonzero results other than `-1`.
On normal return, the setup caller does not test its result. The rename
wrapper raw `0x12B7610` passes converted `+0x10` and `+0x1C` as source and
destination to `_wrename`, respectively; conversion and caller-side result
checks were not observed.

On the fallback branch, raw `0x12B7730` returns zero if `_wstat64` fails;
the caller passes the resulting 64-bit value to `_localtime64` and dereferences
its result without a visible null check at raw `0xE5D252`. The formatted
suffix is composed with `this+8` before the rename attempt. Conversion,
formatting and rename results are not checked in the inspected path; actual
metadata, time conversion and filesystem outcomes remain unknown.
The fallback formats `%02d%02d%02d%02d%02d%s` using the local-time year
remainder modulo 100, month plus one, day, hour, minute and second, followed
by receiver `+0x18` or empty text. It joins that leaf with receiver `+8`
before the rename. `_vsnprintf`'s return is unchecked; the stat result's
qword comes from buffer `+0x28`. Mapping that qword to `st_mtime` is an
ABI inference, not verified against an MSVCR120 header; runtime values
remain unknown.

The setup routine calls virtual slot `+0xCC` on the same object at raw
`0xE5D2CB`. If its vtable is VA `0x1C77EA8` (raw `0x1876AA8`), that slot
points to raw `0xE5EA00`; the table's slot 0 points to the setup routine.
Raw `0xE587A3` installs this vtable in a global object, but the setup
routine's runtime receiver and vtable remain unknown. At one static callsite,
raw `0xE54C45–0xE54C67` passes global VA `0x1E69348` as receiver and calls
its current slot `+0`; if the candidate vtable remains installed, this
dispatch reaches the setup routine. Other callsites are not excluded.
On the successful fresh-CRT path, `_initterm` at raw `0x136AE63` covers the
initializer entry at VA `0x1AC7880`, which points to wrapper raw `0x2D2140`
and calls the global constructor raw `0xE58770`; application wrapper raw
`0x2E9630` is called later at `0x136AEDA`. This static ordering does not
establish a call to engine-system candidate slot-zero routine raw `0xE54BF0`.
The traced factory walker dispatches slot `+4`, and the inspected application
initialization dispatches slots `+0x64` and `+0x54` instead. A bounded
`.text` scan found no direct relative call or jump to `0xE54BF0`; indirect
calls, runtime vtables, and later execution remain unresolved.
Candidate factory-list setup raw `0xE4F630` links a node into the head at VA
`0x1E4B0A4`, but its invocation is unresolved: a bounded scan found no direct
relative reference, literal VA pointer, or entry in the examined CRT
initializer ranges. A distinct initializer at raw `0x2D2E00`, referenced by
CRT entry VA `0x1AC78D4`, directly links the same candidate node into that
list on the successful initializer path. The bootstrap walker can then call
factory vtable slot `+4`, which points to raw `0xE4E660`; that routine
constructs the candidate instance and stores it in the node's `+0x10` cell.
If allocation returns null on the normal path, the factory instead stores
null, links the node on the active list, and sets its `+4` flag. Its slot
`+8` can later clear the instance cell without clearing that flag. Thus the
factory walk does not guarantee a nonnull receiver at a later dispatch;
exceptions and runtime ordering remain unknown.
If that cell remains null on the later startup helper path, raw `0x10D8C79`
loads it into `ECX` and `0x10D8C7B` dereferences it without a null check.
The preceding `0x10D8C56` check concerns a separate stack-local argument,
not the receiver. Intervening helper effects and runtime exception handling
remain unobserved, so this is a conditional null-dereference path.
The inspected post-initialization run loop and shutdown
dispatch other slots (`+0x20` and `+0x64`) through engine-cell aliases; they
do not establish a receiver-verified slot-zero dispatch.
Another bounded startup trace finds a candidate dispatch: successful CRT
initializers raw `0x2D2D60` and `0x2D2D70` establish an alias chain from
VA `0x1DFC82C` through `0x1E60E3C` to `0x1E60EA4`; the first points to
instance cell VA `0x1E00470`. Application initialization calls raw
`0x10D8A40` at `0x30705A`. On its gated path, raw `0x10D8C79–0x10D8C7F`
loads the receiver through that alias and calls its slot zero. If the
instance cell contains an object with candidate vtable VA `0x1C77C2C`, this
call reaches raw `0xE54BF0`. Actual list traversal, cell contents, vptr
identity and execution remain unobserved; this is a candidate chain, not an
observed dispatch.
The helper's immediate gate at `0x10D8C56` tests its first stack argument;
the inspected caller passes a stack-local address. It tests the dispatched
method's `AL` at `0x10D8C81`, and the application caller tests the helper
result at `0x30705F`. Candidate target `0xE54BF0` has a normal boolean-style
`AL` return: among other paths, a nonzero global byte VA `0x1E81D00` returns
false, while its window setup checks callback fields and can return false or
continue to success. These conditions describe the candidate body, not proof
that it is the runtime dispatch target.
Zero `AL` at `0x10D8C81` branches directly to the shared epilogue at
`0x10D8E12`, skipping the success-path `mov al,1`. The epilogue's cookie
helper `0x136AC96` leaves EAX unchanged on its matching-cookie return path;
in that case the caller's `0x30705F` test selects its failure branch. Cookie
mismatch behavior and actual dispatch remain unobserved.

The candidate routine at raw `0xE5EA00` opens object fields `+0x14` and
`+0x10` for writing and `+0x0C` for reading and later writing. The read path
uses `fgets` with a `0x400`-byte buffer; its null result is not distinguished
as EOF versus error in the examined path. The file wrapper converts UTF-8
and invokes `_wfopen`, without checking conversion results. An association
through the conditional virtual dispatch is established, but the actual
strings in those fields and the runtime vtable are unknown; this does not
establish which file is read or written.
The candidate opens `+0x14` in `"wt"` mode and, on success, writes a
clean-shutdown marker and closes it without checking write or close results.
It opens `+0x10` in `"wt"` and retains the returned stream on success.
For `+0x0C`, it attempts `"rt"` first, then `"wt"`; failed read-open still
reaches the write attempt. Successful writes and closes are unchecked in
the inspected path. This callback does not access `+0x1C`, and its runtime
dispatch, file contents and actual filesystem results remain unknown.
In a bounded scan of the 75 candidate table entries at VA `0x1C77EA8`
(slots `+0` through `+0x128`), no additional direct receiver-relative
consumer of `+0x1C` was proven beyond the setup/rotation routine. This
does not exclude aliases, helper-mediated accesses, or a different runtime
vtable.
The same candidate table's slot `+8` points to raw `0xE5EF20`. Early in that
routine it attempts to unlink receiver `+0x14` (or an empty fallback) without
testing the result; its association with the setup marker requires the same
runtime receiver. It then uses
its receiver's `+0x18` to form a `"*"`-prefixed wildcard and searches under
receiver `+8`. On a later gated path it joins a returned filename to that
base and calls `_wunlink` at raw `0xE5F4EE`. Its length/prefix gate accepts
12 characters from `0–9`, `e`, `E`, `+`, `-` and `.`; six pairs are
converted with `atoi` and passed to `_mktime64` without checking the result.
For ordinary non-overflowing values, the signed 64-bit comparison at raw
`0xE5F47C–0xE5F49A` attempts unlink if parsed time is later than receiver
`+0x20` or more than 172,800 seconds earlier; equality is retained.
The global candidate object's constructor initializes that reference via
`_time64`. Invalid dates, later writes, runtime receiver/vtable identity and
filesystem outcomes remain unknown; setup and this method are not proven to
operate on the same runtime receiver.
The inspected parser writes the first six 32-bit time fields but has no
visible initialization of the remaining three before `_mktime64`. Under the
standard CRT `struct tm` layout these include `tm_isdst`; its input and any
effect on conversion remain unknown. The unchecked 64-bit addition wraps
without a signed-overflow check; reachability of extreme values is unproven.

## `SetUnhandledExceptionFilter` import references (static cross-check)

The pinned PE's standard import table includes `KERNEL32.dll!SetUnhandledExceptionFilter` at IAT RVA `0x16C417C`; the complete import parse examined 31 DLL descriptors and 1,024 imports, with no delay imports (`ev_5596d63a659db70a807f266771a8e272acc32c7843833646079b75aa9e23abfd`). Ghidra reports 14 references to its VA `0x1AC417C` (`ev_9dfe4972ea192ed5a6b1caca93e1f3d19b1cae969a8bda7b9c8db0ab0b918ab9`). IDA MCP `xrefs_to("0x1AC417C")` independently reports the same 14 raw file-offset sites: `0x2EAED7`, `0x2FAA53`, `0xE54953`, `0xE54AC5`, `0xE54AE7`, `0xF05AD0`, `0xF05C83`, `0xF66345`, `0x12BD5C8`, `0x12C2E9B`, `0x12C2FA9`, `0x12C3269`, `0x12C37ED`, and `0x12C385C`. IDA labels these edges `data`; they establish references to the IAT slot, not by themselves executed calls. At raw `0x2FAA53`, Ghidra resolves the instruction as a direct load of that slot (`MOV EDI,[0x1AC417C]`, `ev_527115e0ab5fc3fd670b60966e15153e8d65f770305709c7e0b603744e300571`). The references establish provider-observed static uses, not runtime calls or completeness against computed references.

A separate exact-VA byte scan and instruction decoding found four additional
direct operands at raw `0x2EAE31`, `0x12C2E11`, `0x12C2E41`, and import
thunk `0x15A0C76`. The provider-reported 14 are therefore not exhaustive;
computed references and actual execution remain unknown.

The following Ghidra pseudocode bodies clear the filter, save the returned pointer, restore it, then load a DLL and restore the saved pointer again. Addresses below are raw file offsets derived from the documented `.text` mapping (`VA = raw + 0x400C00`):

- `0x2EAE70` (application bootstrap) loads `user32.dll` before optionally resolving `SetProcessDPIAware` (`ev_8d713491ac39271dc3a762c42f5dd967d2f32851ea0de80553394ed8a4a5e6e6`).
- `0x2FAA30` checks loaded modules for a `GameOverlayRenderer` prefix after loading `Psapi.dll` (`ev_899d83172a82c04ca61c56e7fe7241ba6bc539f181421667762e0c5556d8c79e`).
- `0xE546F0` creates application windows and optionally resolves `ShutdownBlockReasonCreate` from `user32.dll` (`ev_d659af86ad4289e72812013c2bc246e2775449fd37d4ea4c9c11217f364549d4`); `0xE54AB0` optionally resolves `ShutdownBlockReasonDestroy` before destroying windows (`ev_e0e58c6a5210b63865af762382761173bedcb03d70ade13e53eaaf4cf577992d`).
- `0xF05AB0` loads `ddraw.dll` and resolves DirectDraw enumeration/creation exports (`ev_6f011c974c9dfe27d4e3f69be29fa1aefdd8bc4bd6ef1eb1e245227f583160f0`); `0xF05C60` loads `dxgi.dll` and enumerates graphics adapters through `CreateDXGIFactory` (`ev_a2fb74f520d21b92954e12d2489812f6f3ae115d95172a5adda1692e3d01c2e6`).
- `0xF66310` loads `D3DCompiler_43.dll` during shader/application initialization (`ev_f3e227c826388c16bbfe913dccd07856b302f22485cadfe67f634870538797e4`).
- `0x12C2E70` is a `slDLL`-like library wrapper that validates a non-null name, loads it, stores the module handle, and logs on failure (`ev_eb17d89234f99ba6286b888b6778e211fad8da63f1c380fe517c3b4afbcbc49f`).
- Dump writers `0x12C2F90` and `0x12C3250` temporarily clear/restore the filter before loading `dbghelp_red5.dll` and resolving `MiniDumpWriteDump` (`ev_035841f0252949175bffd1d73773de3f9806cda9f0e166bf9c76ea65bb5cb348`, `ev_730dd355c49000619d1d1fffca9c02469fa3e1cb763d6fde6c269140c8f2efac`). This corroborates their static preparation, not that either writer is called.

Two other bodies are actual installer paths, distinct from those temporary load guards. `0x12BD5A0` registers a console-control handler and, only when the main module base matches, sets the unhandled-exception filter to null and installs the signal, purecall, and invalid-parameter handlers (`ev_0a86a4b60def7de003bb2bbfb0423e895da8338af31f3c6a8b0e32808ac0c26d`). `0x12C37D0` conditionally installs its incoming filter for the main module, sets the C++/CRT handlers, and on disable clears the module-gated handlers (`ev_c772a70bc46501b05f41b4a0a8ee1dccd1f05ac6c44491cadc08030d5a8db2f9`). These are static pseudocode observations; they do not establish that the paths execute or the resulting process-wide filter state.

## Hook setter, wrapper and RedHanded trigger (static pass)

Observed: `dword_1E4B09C` is read only by fatal 0x12C3550 (0x12C35AA). Its only writer is the unnamed setter at raw 0x12C38D0 (`89 0D 9C B0 E4 01 C3`). Wrapper 0x12C38B0 loads cells 1E4B098/1E4B094 and jumps to installer 0x12C37D0. Neither has an E8/E9 rel32 caller or absolute-VA reference. Dump writers 0x12C2F90/0x12C3250 likewise have no rel32 caller and no absolute-VA reference (checked in the .original image). RedHanded launcher 0x2EA990 has one rel32 caller: `ClientApplicationBootstrap` 0x2EAE70 at 0x2EAEBF.

Interpreted: the hook is unset on the observed paths, so fatal calls nothing through it. Writers are probably reached by data or run-time paths not found.

Unresolved: any caller of the dump writers, setter or wrapper (scoped to the scans above; computed or register-based calls were not searched).

A separate scan of the active sample (SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`)
found no `E8`/`E9` rel32 byte pattern targeting raw `0x12C2F90` within
`.text` raw `[0x400,0x16C2C00)`, and no whole-file little-endian DWORD
literal equal to that raw offset or PE VA `0x16C3B90`. IDA reported no
xrefs to raw `0x12C2F90`. These bounded results do not exclude indirect,
split, computed or differently encoded references, or calls outside the
scanned range; the `.original` results above are separate observations.

## Client-to-RedHanded exception payload

The original-client helper raw `0x12C3470` substitutes empty C strings for
null source/message pointers (fallback VAs `0x1B73DC3/0x1B73DCF`), scans each
with strlen-style loops, and stores four x86 DWORDs:

| ExceptionInformation index | Width | Value |
|---|---:|---|
| 0 | 4 | Source byte count, excluding NUL |
| 1 | 4 | Source address in the monitored process |
| 2 | 4 | Message byte count, excluding NUL |
| 3 | 4 | Message address in the monitored process |

Stores raw `0x12C34CD/0x12C34D0/0x12C34E1/0x12C34E4` establish that order.
The source pointer arrives in EDX, exception code in ECX, and message pointer
as the first stack argument. A nonzero second stack byte selects flags0
and a local SEH scope around RaiseException (`0x12C34FC`); zero selects
flags1 (`EXCEPTION_NONCONTINUABLE`) at `0x12C3524`. This scope is evidence of
local exception handling, not proof that arbitrary callbacks or exceptions
will safely return.

For the continuable scope, the file-image SEH table at VA `0x1DAE798` / raw
`0x19AD398` identifies filter VA `0x16C410B` / raw `0x12C350B` and handler
VA `0x16C410F` / raw `0x12C350F`. The filter returns -1, the Windows SEH
continue-execution disposition, rather than requesting that handler. The
registered wrapper reaches the file-image `_except_handler4_common` import
at IAT VA `0x1AC4790`. If `RaiseException` returns normally, execution goes
through `0x12C3502` to the helper's epilogue and, in the assertion caller,
the cleanup at `0x12C36E7`. This static evidence does not establish whether a
debugger intercepts the exception, the loaded import target, or where an
exception context actually resumes.

Fatal raw `0x12C3550` checks IsDebuggerPresent before raising code500
at `0x12C35CF` with continuation byte0. Its source is the fatal name and its
message is the fatal message. Assert raw `0x12C3650` checks the same import
before raising code502 at `0x12C36DF` with continuation byte1. Formatted-assert
raw `0x12C38E0` passes source `ASSERT` and its local formatted buffer at
`0x12C3972`, without an immediately preceding debugger-presence gate.
The helper scans the NUL-terminated strings before raising; it does not
cap those computed lengths at1024.

RedHanded's two consumers are not interchangeable. Its source extractor in
PE VA `0x407630` recognizes only codes500/501 and requires at least2
parameters. Its message decoder PE VA `0x4088A0` recognizes500/501/**502**
using an unsigned subtract-and-compare and requires at least4. Message length
is record `+0x1C`, address `+0x20`; source length/address are `+0x14/+0x18`.
Each reader independently accepts byte counts0..1024, attempts ReadProcessMemory
with a null bytes-read pointer, and checks BOOL. Message fallback strings are
`RED5_HALT <<NOMSG>>`, `RED5_HALT <<MSGTOOLONG>>`, and `RED5_HALT <<BADMEM>>`.

The formatted-assert path supplies capacity `0xFFF` to `sprintf_s` at raw
`0x12C3939/0x12C3950` and does not test its return before passing the buffer
to the exception helper. If formatting succeeds with 1,025–4,094 message bytes,
the helper's length excludes the NUL and exceeds RedHanded's 1,024-byte
limit; its message decoder selects `<<MSGTOOLONG>>` if that record reaches
the decoder. Formatting failures, exception delivery and capture are unobserved.

Consequently, a code502 assertion snapshot can carry its formatted message
while source stream `0x10006` contains `EXCEPTION`, not `ASSERT`.
The code502 debug-event path enters snapshot state1 when the previous state
is0 or2 and joins the same metadata handler; the monitored-process
termination check later requires state3. This is a snapshot-vs-fatal
distinction, not a blanket promise that the client continues successfully.
Whether a debugger intercepts and continues the assertion path remains an
unresolved bounded stop; static evidence does not establish successful
continuation.
The originating string buffers remain process-local pointers; the saved
captures never dereference them or execute RaiseException.

Native-byte checks live in `tests\CompanionTools`: client text raw offsets
are translated by `+0x400C00` before the PE-aware reader is used.
The checks hash the original client and all companions first. No direct
code501 immediate was found by a four-byte constant scan of this original
client; this does not exclude computed codes or another binary as a producer.
Next: resolve the snapshot-state writers and timing gates before assigning
broader meanings to state2 or promising repeat-snapshot behavior.

### Snapshot admission and fatal dump throttling

RedHanded helper PE VA `0x409850` tests owner DWORD `+4`: zero admits
immediately; otherwise unsigned32-bit `timeGetTime() - ownerTick+0` must be
**strictly greater than2000**. Exactly2000 is not eligible. The subtraction
wraps at32 bits; this is a modular elapsed-tick test, not a signed elapsed
comparison or a guarantee about arbitrarily long pauses.

Fatal first-chance handling duplicates that comparison at
`0x4099A7..0x4099C0`; the second-chance fatal path calls the helper at
`0x40998B`. Both reach `0x4099C1`, which sets state3, takes another
timeGetTime sample, and replaces the owner tick **before** testing whether
to invoke metadata capture. When throttled, the dump work is skipped but
state3 and its refreshed timestamp remain. The shared state3 check at
`0x409A1C` still calls TerminateProcess with exit code `0xFFFFFFFF`.
Thus suppression of a repeat dump does not suppress fatal termination.
The captures accept separate eligibility/update clock observations rather
than assuming both native calls returned the same tick.

Code502 is different: state0 or state2 admits the snapshot, shows the
snapshot notification (`0x409740`), sets state1, updates the tick, and
joins metadata capture. Other prior states skip those operations and
preserve the existing state/tick. The shared state3 termination check
still applies even on that skipped path. No2000ms test occurs in the
code502 admission branch itself, so elapsed time alone does not readmit
a prior-state1 snapshot.

These are bounded branch captures in `DebugExceptionHandoffNativeLayout`,
not a complete owner state machine. State2's writer and transition lifecycle
remain unresolved; its observed admission role is not enough to name it
"completed" or "ready". Allocation, notification, and metadata-handler
early-return failures can prevent later effects; captured decisions describe
the normal-return control-flow path.

### RIP_EVENT is a separate terminating branch

RedHanded event9 (`RIP_EVENT`) at `0x409A35..0x409AA7` does not use
the elapsed-time throttle. State0 or2 admits metadata capture
(`0x409A47..0x409A54`), formatting `RIP error=%u type=%u` and calling
`0x407630` at `0x409A86` with the debug event's thread ID and a **null**
exception record. Consequently the private source reader's null-record
behavior applies; this is not a fabricated private exception payload.

The branch then calls TerminateProcess with exit code `0xFFFFFFFF`
at `0x409AA1` regardless of that admission decision. It does not write
state3 or refresh the previous tick, unlike the fatal exception path.
`CaptureRipTransition` preserves those distinctions on normal return
from the called routines.

An additional bounded search of the launch monitor, event loop, and dump
capture helper has not identified a writer of owner state2. Existing
state0/2 comparisons establish admission behavior only; state2 is still
not named as completed/ready. The generic direct immediate2 stores
previously found at `0x422625`, `0x4226EB`, and `0x4227AC` have no verified
alias to this debugger owner.

## Client UI script traceback

The uiManager vtable slot `+0xFC` is VA `0x1C73FB8` / raw `0x1872BB8`;
its bytes resolve to VA `0x1006BF0` / raw `0xC05FF0`. That wrapper loads
`state = [manager+0xA00]` and, when nonzero, passes `[state+0x78]` as the
context to raw `0xC294A0`.
This is a VM-context frame walk, not an operating-system stack walk: it
starts from context `+0x10`, checks sentinel `+0x30`, and advances through
node `+8`. For control string `"lnS"`, formatter `0xCCFB20` emits line,
source, and conditionally name data; line lookup uses node PC `+0x14` against
prototype code `+0x30` and line table `+0x38`. Uppercase `L` and `f` are
absent from `"lnS"`, so neither the alternate source path nor generic value
append is established for this traceback.

IDA and pinned bytes `0xC294B3–0xC29544` show that each iteration reloads the
head and follows `+8` from it to the current index, rather than retaining
the previous node. After formatting, the routine skips logging an initial
run of entries whose examined string begins with `C`; after the first
non-`C` entry, later entries take the logging path regardless of that byte.
The body has no direct writes to the head or links, but formatter and log
calls can have indirect effects; chain stability and runtime output are
unobserved.

The decoded state-0 unwind map has no restore action. Frame insertion/removal
and exact frame-field ownership remain unresolved bounded stops; the traversal
does not identify a Lua version or complete frame lifetime. Do not equate
this VM-frame cleanup with callable selection on the earlier partial-parse
path. These are static observations, not runtime traceback behavior.

One separate caller, `0xC29F00`, uses its argument's `+0x10` pointer and
`+8` value in a 32-bit subtraction/alignment test, then checks a selected
value's low-nibble tag for 3 or 4 before reaching `0xC294A0` with that same
argument in EDX and mode 4 in ECX (`0xC29F09–0xC29FEB`). Intervening helper
and diagnostic calls can affect state; the walker rereads `+0x10`, so this
does not establish an unchanged head. This caller does not by itself
identify the frame producer or the link's ownership.

`0xC29F00` conditionally calls `0xCD9E00` on the tag-3 branch at
`0xC29F9D`, and again on its fallback branch at `0xC2A002`; both calls are
gated by the nested object's `+0x0C` value being positive. The helper saves
the context from ECX and directly calls `0xCD93B0` with it at
`0xCD9EA7`. There, `EDI` is the context and `ESI` is `[context+0x0C]`:
on the node-present path, `0xCD93E3–0xCD93F0` transfers a node from the
nested object's `+0x60` head to its `+0x40` head. On a later tag-6 output
path, the helper copies two 16-byte blocks to the current cursor
`[context+8]` and advances that cursor by `0x20` (`0xCD94BF–0xCD94D5`).
Thus the conditional helper may change the
cursor before the tag-3 caller reloads `[context+0x10]`, selects a cursor-
relative slot, calls `0xCD6550` at `0xC29FB9`, and reaches the mode-4 walker
(`0xC29FA2–0xC29FEB`). The observed nested-object list is not established as
the walker's `context+0x10` chain; no explicit store to that context field
appears in the decoded helper/direct-callee bodies, while deeper callee and
runtime effects remain unknown.

Another caller, `0xC293D0`, conditionally writes a tagged value at the
address held in context `+8` and advances that field by `0x10`
(`0xC293D9–0xC29429`). The branch bypasses this update when its aligned
signed comparison permits the tag check and the prior value's low nibble
is 3 or 4. After further processing it calls the walker with the same
context and mode 5 (`0xC29484–0xC2948B`). This slot is not established
as one of the linked frames, and its ownership and removal remain unknown.

At `0xC2942D–0xC29468`, the caller tests the low nibble of the tag at
`context[+8]-0x10`, offset `+8`. Tag 3 optionally calls `0xCD9E00` when
`[[context+0x0C]+0x0C]` is signed-positive, reloads `context+8`, and calls
`0xCD6550`; it then joins tag 4 in deriving a value from the slot's first
DWORD plus `0x10`. Other tags use zero. At `0xC2946B–0xC2947F`, a signed
global threshold greater than 5 skips a call to `0x12C2030`; both paths
reach the mode-5 walker on normal continuation. The `0xCD9E00` call may
advance context `+8` through `0xCD93B0`, as above; the caller reloads `+8`
at `0xC29457` before selecting the slot. Deeper helper effects, slot
identity and live tag or threshold values remain unknown.

The two context fields used here are distinct in the pinned instructions:
the walker reads its linked-list head from `context+0x10` and follows node
`+8`, while this caller reads and updates its cursor at `context+8`. On the
append branch at `0xC2941A–0xC29429`, it writes a value at the cursor, writes
a tag at cursor `+8`, then advances the cursor by `0x10`; it does not
directly change the walker's head or node links. For tag 3,
`0xCD6550` replaces the selected slot's value and tag (`0xCD65B5–0xCD65BF`)
but does not directly remove it. No paired removal is visible in this
caller or the walker. This narrows the observed cursor update but does not
establish that it is a linked-frame insertion, who owns the slot, or whether
other helpers perform cleanup.

IDA `CodeRefsTo(0xC294A0)` filtered to decoded direct `call` instructions
found 18 call sites: 17 are in functions `0xC05FF0`, `0xC293D0`,
`0xC29F00`, `0xC302F0`, `0xC3EFA0`, `0xC5B320`, `0xC5B6C0`,
`0xC8DAC0`, `0xC8F7D0`, `0xC8FC70`, `0xC90510`, `0xCEB6D0`,
`0xCF6E30`, `0xD34500`, `0xD4ABE0`, `0xD4B050`, and `0xD4B5F0`;
the remaining call is at `0xC90B2C`, outside an IDA-defined function.
Across the 17 containing functions, a bounded destination-operand scan for
stores to displacement `+0x10` found only `0xCEB8EE`. That instruction
stores to `[ESP+0x10]` in a temporary log-argument buffer (`ECX=ESP` at
`0xCEB8E2`), not to the walker's context. The orphan call's nearby code
passes `EBX` as context and mode 4, then writes through `EBX` and updates
`EBX+8`; its containing function and wider data flow are unknown. This
caller-bounded search found no explicit context `+0x10` initialization or
unlink; it does not cover indirect aliases, helpers outside the traced
caller bodies, or separate construction paths such as the `0xCD5720` path
traced below.

A separate scan of IDA-defined functions in raw range `0xC00000–0xD60000`
found three `+0x10 = +0x30` reset candidates: `0xCD5359–0xCD535C`,
`0xCD555F–0xCD5564`, and `0xCD56E7–0xCD56EC`. Each is gated by a nonzero
`[self+0x1C]` and then calls `0xCD51E0`. That helper reads `head=[self+0x10]`,
clears `head+0x0C`, follows node `+0x0C`, and passes each node to
`0xD675A0` with size `0x24` and a zero argument. This is a list cleanup/reset
pattern. In the `0xCD5720` path, `0xCD5510` cleans its `allocation+4` object
when `0xCD6C10` returns nonzero; that branch returns zero to its caller. The
owner alias with the wrapper's `state` remains unproved, as do the identities
of the other two reset candidates with the walker context.
`0xCD5720` returns `allocation_base+4` (`EDI`) and initializes a separate
subobject at `allocation_base+0x78` (`ESI`). Its `0xCD6C10` callback invokes
VA `0x10D6060` (raw `0xCD5460`) on the `+4` object (`0xCD6C65`). Before that
callback, `0xCD5720` calls `0xCD54B0` at `0xCD5764`, which zeros context
`+0x1C` and `+0x10` at `0xCD54B3`/`0xCD54BA`. `0xCD5460` calls `0xCD5260`
with that object in ECX and EDX. After a successful `0x280` buffer
allocation, `0xCD5260` stores the buffer pointer at `0xCD52C0`, sets the
context cursor at `+8`, initializes the sentinel at `+0x30`, and stores its
address at `+0x10` (`0xCD52C0–0xCD532D`). The walker’s anchor therefore
starts at the sentinel with zero links, so the initialized list is empty.
`0xCD5460` then calls `0xCD5380`, `0xCD4D40`, `0xCDA0D0`, and `0xD67690`.
Those helpers operate through the nested state pointer at context `+0x0C`;
their decompiled bodies do not directly write the context `+0x10` chain or
its sentinel links. Indirect effects and resulting list contents remain
unknown. `0xCD5510` tests `+0x1C` at `0xCD5559` before calling `0xCD51E0`
at `0xCD5567`. Thus an allocation failure before the buffer store skips
list cleanup; after successful initialization, the list starts empty, though
indirect mutations by later callback helpers are not excluded.
The `+8`/`+0x0C` offset difference is consistent with one doubly-linked
chain, not separate walker and cleanup lists. `0xCD6EB0` reads `this[4]`
(context `+0x10`) and follows node `+8` at `0xCD6EB5–0xCD6EBD`, then calls
`0xCD51E0` or `0xCD5220` at `0xCD6EF5`/`0xCD6EFC`; `0xCD6D20` traverses
the same field through node `+8` at `0xCD6DCD` while adjusting node data
pointers during buffer resizing. `0xCD5220` follows `+0x0C` at
`0xCD5230–0xCD5233` and writes the reciprocal `+8` link at `0xCD524B`;
`0xCD51E0` follows `+0x0C` at `0xCD51E7–0xCD51F7` and frees `0x24`-byte
nodes at `0xCD5200`. These routines strongly support paired `+8`/`+0x0C`
links for the walker’s chain. `0xCD5260` additionally zeros the `+8`
field in each of 40 16-byte buffer records; this alone does not identify
those records as the `0x24`-byte list nodes.

The matching chain-population routine `0xCD7110` loads the current node
from owner `+0x10`, then reads its `+0x0C` successor. If the successor
is zero, it requests a `0x24`-byte allocation from `0xD675A0` and stores
the new pointer at current node `+0x0C`, the current node at new node
`+8`, and zero at new node `+0x0C` (`0xCD7228–0xCD724F` and
`0xCD72C3–0xCD72ED`). Both branches then store the selected successor
at owner `+0x10`; a nonzero existing successor is reused instead
(`0xCD7256–0xCD725A`, `0xCD72F4–0xCD72FE`). This is static code
and does not establish allocation success or runtime owner identity with
the context initialized at `0xCD5260`. In-range direct call sites include
`0xCD7447` and `0xCD7675`; their live context and execution remain unknown.

There is a conditional same-context route from constructor failure cleanup
to the first call site. `0xCD5720` passes its `allocation+4` context to
the `0xCD5460` initialization callback through `0xCD6C10`; on a nonzero
status it passes that same context to `0xCD5510` (`0xCD577F–0xCD578A`,
`0xCD58A4–0xCD58B2`). Cleanup calls `0xCD9870`, which calls `0xCD9580`
with that context (`0xCD5520–0xCD5522`, `0xCD98A5–0xCD98A7`). If the
latter finds a qualifying entry whose selected tag is 6, it passes the
context and callback VA `0x10D9E50` to `0xCD7890`
(`0xCD964F–0xCD96A7`). The callback reaches raw `0xCD9250` via
`0xCD6C10` and calls `0xCD7410`, which passes the context to `0xCD7110`
at `0xCD7447`. This path requires the relevant initialization and
failure status, entry/tag, and insertion-branch conditions; neither
runtime execution nor successful allocation is established.

If `0xCD6C10` returns nonzero,
`0xCD5720` calls `0xCD5510` on
its `+4` object and returns zero; otherwise it returns the initialized `+4`
context. Caller `0xC347E0` stores that return value at `[a1+0x78]`
(`0xC34834–0xC3483C`). The wrapper loads `[manager+0xA00]` and then that
object's `+0x78` field. If this first pointer aliases `a1`, the successful
constructor path supplies the initialized context to the walker; the
nonzero-status cleanup path stores zero in `a1+0x78`. `0xC05FF0` does not
null-check that loaded context. If the alias holds and the wrapper is called
on that path, it passes zero to the walker. On the walker's initial iteration,
`0xC294A0` copies EDX to EDI at `0xC294B8` and reads `[EDI+0x10]` at
`0xC294C6` before checking the sentinel; a zero argument would cause an
attempted null-address read. Whether the alias holds, the failure path and wrapper call
coincide, or this path is reachable at runtime remains unknown.

IDA's current xref results show no direct callers of `0xC05FF0`. A raw-byte
search for its preferred VA pointer finds one occurrence, at `0x1872BB8`,
the documented `uiManager` vtable slot `+0xFC`; this is a possible indirect
dispatch entry, not proof it is invoked. `0xC347E0` has one direct call site,
from `0xC34450` at `0xC346BB`; that caller copies incoming ECX to EDI at
`0xC34478`, passes EDI as ECX, then later reads `[EDI+0x78]` at `0xC346D6`.
This confirms the caller's local `+0x78` use, not identity with the
wrapper's `state`; the alias and runtime reachability remain unresolved.

The allocation's `+0x78` subobject is not itself the context passed to the
walker. IDA shows no direct xrefs to `0xCD5350` or `0xCD56D0`; indirect uses
and other reset paths remain unknown.

The preferred-VA pointer for `0xC02730` occurs at raw `0x1872AFC`, slot
`+0x40` of the same `uiManager` vtable whose `+0xFC` slot points to
`0xC05FF0` at `0x1872BB8`. This supports a shared class layout, not identity
of runtime instances. `0xC02730` copies its incoming ECX to EDI at
`0xC0275D`; at `0xC03571–0xC0357B`, it stores the current item pointer at
`[EDI+0xA00]` and calls `0xC38CA0` with that same pointer, then clears the
slot at `0xC03591`. `0xC38CA0` reads its own `+0x78` field as a context at
`0xC38EA2`. This traces the manager-slot-to-item-context shape, but not the
identity of the manager instance or how the current item was created.

IDA's direct-call xrefs show one caller of `0xC347E0`, `0xC34450`; its caller
`0xC34100` allocates `0x500` bytes and passes the object returned by constructor
`0xC327D0` as ECX to `0xC34450`, which calls `0xC347E0`. This is a plausible
item-side context initialization path, but no transfer from that object into
`0xC02730`'s iterated collection was observed. Whether the wrapper runs while
that item is in `[manager+0xA00]` remains unknown.

### Callback status side channel

`0xCD6C10` initializes its local status at `[ebp-0x1C]` to zero
(`0xCD6C50`), then stores the address of `[ebp-0x24]` at `[context+0x2C]`
(`0xCD6C4D–0xCD6C5B`). The local status is eight bytes into that temporary
record. It calls the callback indirectly at `0xCD6C65`, ignores its EAX, then
restores `[context+0x2C]` and returns the local status at `0xCD6C85–0xCD6CA3`.

The callback `0xCD5460` calls `0xCD5260`; if its `0x280` allocation remains
null after the optional retry, `0xCD5260` calls `0xCD6B70` with EDX equal to
4 (`0xCD5336–0xCD533D`). `0xCD6B70` checks `[context+0x2C]` and, when this
temporary record is present, writes EDX to `[record+8]` (`0xCD6BB7–0xCD6BC5`),
which aliases `0xCD6C10`'s local status. It then calls the thunk at
`0xCD6BCE`; that thunk jumps through the `_CxxThrowException` IAT slot at VA
`0x1AC4770`. IDA marks `0xCD6B70` `__noreturn`, and its final path calls
`dword_1AC4A24`.

The handler operand at `0xCD6C15` is PE VA `0x1A508B0`, which maps through
`BinaryLayout.md` to handler code at raw `0x164FCB0` (not raw `0x1A508B0`).
That handler loads FuncInfo VA `0x1D648CC` and jumps through the
`__CxxFrameHandler3` IAT slot at VA `0x1AC4814`. The mapped FuncInfo at raw
`0x19634CC` has magic `0x19930522` and one try-block entry at raw `0x1963500`;
the entry covers try states 0–0, catch-high 1, and one handler. Its HandlerType
at raw `0x1963514` has a null type pointer and handler VA `0x10D786C` (raw
`0xCD6C6C`), identifying `catch(...)`. The catch preserves a nonzero status,
sets it to -1 if zero, and returns continuation VA `0x10D787F` (raw
`0xCD6C7F`), where `0xCD6C10` restores its saved context/frame fields and
returns the status. Thus, on the traced C++ allocator-failure path, the
status-4 write is caught and `0xCD6C10` returns 4 on normal C++ exception
handling. This is static control flow, not runtime evidence; foreign
exception behavior and runtime reachability remain unknown. A bounded direct
call graph rooted at `0xCD5460` (depth 8; 51 nodes, 377 edges; no graph
truncation) also reaches `0xCD6B70` through `0xD675A0`, `0xCD6600`, and
`0xCD0370`. `0xD675A0` raises status 4 when a nonzero-size allocation remains
null after its optional retry. `0xCD6600` raises status 6 when its capacity
branch sees `[context+0x5C] > 0xF4240` (`0xCD6663–0xCD6668`, call
`0xCD693A`); `0xCD0370` raises status 2 whenever entered (`0xCD03AA–0xCD03B4`).
These paths show additional status values the catch can return, not that any
branch is runtime-reached. The direct call graph does not resolve indirect
targets, and data-dependent reachability remains unknown.
