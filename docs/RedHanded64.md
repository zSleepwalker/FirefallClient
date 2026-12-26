# RedHanded.exe, 64-bit companion

Static, read-only analysis of the supplied `64/RedHanded.exe`: 3,288,280
bytes, SHA-256
`1b88503d5b06a5428ab9dc4effcf12d3c7be9b0d11fb034b875e56dbd248f2df`.
REA/Ghidra reports image base `0x140000000`; addresses below are preferred
PE VAs. This is a separate image from the 32-bit `RedHanded.exe` in
`RedHanded.md`; findings are not automatically interchangeable. No target was
executed. Overview Evidence:
`ev_af86353407654f43a653eebb9ad215a357c495447454a2a5ed12860a5b100d91`.

## Crash-dumper handoff

The routine at `0x140005FD0` creates an inheritable anonymous pipe with
requested size `0x4000`. It attempts to duplicate the write handle as
non-inheritable; on success it closes the original write handle, while on
failure it keeps using that original. It prepares a command with the
configured `dumper` value or the default `r5dumper.exe`, then calls
`CreateProcessA` with handle inheritance and `0x08000000`.

The command builder receives decimal strings for its second function
argument, fourth function argument, and the pipe read handle, followed by
the supplied path. The read handle is loaded from the low 32 bits of its
64-bit slot before `%u` formatting; no conclusion about actual Windows
handle values or cross-bitness inheritance follows from that instruction.
The supplied top-level `r5dumper.exe` receiver's positional argument
interpretation is documented separately in `CompanionBinaryConnections.md`;
which child is actually selected and whether a live handoff succeeds remain
unobserved.

After launch the routine makes one metadata `WriteFile` call. A failed or
short write terminates the child with `0xBADC0DE`. An exact write leads to an
indefinite process wait and a success low return byte only if
`GetExitCodeProcess` succeeds and reports zero. The normal cleanup closes
the child process and thread handles, read pipe handle and selected write
handle. This does not establish the metadata contents or runtime outcomes.
Evidence:
`ev_e4a7b8e3c1aabdfc2b421c3293356e27a9480bcde1711529b5330742c0a1c313`,
`ev_4810776a162b3a0ba647e1e08cc648593e866c9d9de8aa1c510b9c3e07ed4334`,
`ev_36a238e33be50ec80bfd83d9bd39d9af393a1a3a29c05d8f1241ef6a391a218f`,
`ev_7bede369c934cdf5f0e7c36fcbfb79aa33807b531036aef5898a5028e2aebbae`,
`ev_15e1f6c63d5e23429ebbc8ac074c91fc8f97e0c1418cf8765c127a1d28400485`.
Session exports are `files/redhanded64-overview.json`,
`files/redhanded64-dumper-handoff.json`, and
`files/redhanded64-command-format.json`.

## Metadata framing

The caller at `0x140006690` builds a buffer from CRLF-terminated formatted
records, then appends another CRLF before passing it to the handoff routine.
The record templates use decimal stream IDs and the forms
`%d|str|%s\r\n`, `%d|i32|%u\r\n` and `%d|i64|%llu\r\n`. In order, the
observed IDs and kinds are `0x10000` str, `0x10002`–`0x10003` str,
`0x10004`–`0x10005` i32, `0x10006`–`0x10007` str,
`0x10008`–`0x10009` i64, `0x1000A` i32 and `0x1000B` str. Formatted
records are appended only when their resulting string is nonempty.

The same buffer is supplied on the optional second dumper call, whose
fourth argument is 2. This is a static framing comparison with the
32-bit companion, not proof of identical field sources or successful
cross-bitness delivery. Evidence:
`ev_7bede369c934cdf5f0e7c36fcbfb79aa33807b531036aef5898a5028e2aebbae`.
Session export: `files/redhanded64-caller.json`.

The configuration copy at `0x140004E90` connects stream `0x1000B` to
option `app`, `0x10002` to `envmnemonic`, `0x10003` to `envname`,
`0x10004` to `sourcerev`, and `0x10005` to `buildnumber`. Absent string
options default to `Firefall`, `prod`, and `Firefall`, respectively;
present empty values are distinct from absent options. The numeric inputs
pass through `atoi`; a zero result is replaced by 117123 for the revision
or 1962 for the build. The records format both numeric fields with `%u`.
This traces construction and copying, not later writes or live values.
Evidence:
`ev_23564d3fa024ef6972dcfbf9e6ce1913e0f0adaffe09f56161a481d66dc5c7d1`,
`ev_55558e29108fbe5fdc199826cd4e4e6e5e4b408920d9f1ae4689fef961971660`,
`ev_34d912dbd3771c8c9c7a31a8da00bc969194d0fc978a852a7f206a2ea66c54f1`,
and the caller Evidence above. Session exports:
`files/redhanded64-command-config.json` and
`files/redhanded64-metadata-config-copy.json`.

For `0x10008`, the caller first queries a process-specific PDH `Virtual
Bytes` counter via `0x140005440`. If that helper returns zero, the caller
uses the `PagefileUsage` member of a zero-initialized 64-bit
`PROCESS_MEMORY_COUNTERS` structure after calling `GetProcessMemoryInfo`;
that API's return is not checked. `0x10009` is zero unless
`GlobalMemoryStatusEx` succeeds, when it is the smaller of
`ullTotalPageFile` and `ullTotalVirtual`. These are conditional source
descriptions, not observed measurements.

`0x1000A` receives the crash handler's second argument. The event loop
passes the same event field as that argument and as the thread-ID argument
to `ContinueDebugEvent`; it also constructs a synthetic event using
`GetCurrentThreadId` on one path. Actual event provenance is unobserved.
Evidence:
`ev_64d0375a1fe51d117945857a4dd85e937e5cb1119f14afce99f63d99f79f3af7`,
`ev_0b985c878d8bfb1b6f95a99d025d13ac788529eebcc4f18014553edf5bc475f5`,
and the caller Evidence above.

For `0x10006`, the source text starts as `<<UNSPECIFIED>>`. A non-null
exception record with a code other than `0x012ED500` or `0x012ED501`
replaces it with `EXCEPTION`; code `0x012ED501` also selects dump flags 2.
For either private code, a parameter count of at least two enables a
64-bit length at record offset `+0x20` and a source pointer at `+0x28`.
Lengths through 1024 are passed to `ReadProcessMemory`; failure substitutes
`<<BADMEM>>`, while a larger length substitutes `<<TOOLONG>>`. A null
record or insufficient parameter count leaves the initial marker. The
formatted string uses `%s`, so embedded NUL bytes limit the emitted text.
These are static branches, not captured exception data. Evidence:
`ev_7bede369c934cdf5f0e7c36fcbfb79aa33807b531036aef5898a5028e2aebbae`.

The event loop supplies `0x10007` as the crash handler's third argument.
On the exception path, helper `0x140007B80` formats it from the exception
record; on the RIP-event path, the loop formats `RIP error=%u type=%u`
and passes a null exception record. For private exception codes
`0x012ED500`–`0x012ED502`, the helper requires at least four parameters,
then reads the 64-bit length at `+0x30` and source pointer at `+0x38`.
Lengths through 1024 go to `ReadProcessMemory`; failure yields
`RED5_HALT <<BADMEM>>`, lengths above 1024 yield
`RED5_HALT <<MSGTOOLONG>>`, and fewer than four parameters yields
`RED5_HALT <<NOMSG>>`. Other exception codes have separate descriptions.
Unlike this message branch, the `0x10006` private-source branch above does
not include `0x012ED502`. Event delivery and actual text remain unobserved.
Evidence:
`ev_b3c8037f5ec5d08cbccdf009b3489f00792eaf5556f5f3f82fd5483fb39fb315`,
`ev_0b985c878d8bfb1b6f95a99d025d13ac788529eebcc4f18014553edf5bc475f5`,
and the caller Evidence above. Session export:
`files/redhanded64-exception-message.json`.

## Private exception dispatch

In the event loop, codes `0x012ED500` and `0x012ED501` take the branch
that sets state 3; if it is still 3 afterward, the loop calls
`TerminateProcess` on the monitored process handle. The branch invokes the
crash handler if the prior state was zero or more than 2000 milliseconds
have elapsed since the stored
tick; otherwise it skips that invocation. Its continuation value is
`0x80010001`.

Code `0x012ED502` instead calls the crash handler only when the prior
state is 0 or 2, sets state 1 and stores the current tick. Its continuation
value is `0x10002`; this branch does not itself set the terminating state.
Other state transitions or concurrent effects are outside this bounded
trace, and neither branch establishes that any event was delivered.
Evidence:
`ev_cd00cb78369a2599a86d54a4a67d205209d704ca95b56942125a8afb629f4c0f`
and `ev_0b985c878d8bfb1b6f95a99d025d13ac788529eebcc4f18014553edf5bc475f5`.
Session export: `files/redhanded64-event-loop-assembly.json`.

## Event waiting

When the loop's global active flag is nonzero, helper `0x140085EC0` calls
`WaitForDebugEvent` with a 10,000 ms timeout. Events for the monitored
process go through an internal helper: result 0 continues the event with
`0x10002`, result 1 returns it to the outer loop, and result 2 continues
it with `0x80010001`. An event for another process is returned directly to
the outer loop. Other helper results remain unresolved. Its direct callee
`0x1400FE900` opens the event thread; if
`OpenThread` fails, it returns true. Otherwise it calls `GetThreadContext`
without checking the return, dispatches selected events, and calls
`SetThreadContext` if the resulting context differs from its saved copy.
The dispatched helpers and actual context changes remain unverified.

If waiting returns zero, the outer loop checks `GetExitCodeProcess`; it
keeps looping when that call fails or reports `0x103`, otherwise it stores
the exit code and exits. A zero wait result is not necessarily a timeout.
When the active flag is zero, the loop instead constructs a synthetic
wide debug-string event; if construction proceeds, it skips the ANSI
remote-read branch and calls `ContinueDebugEvent`. Actual effects and flag changes are
unobserved. Evidence:
`ev_a3a7d2fb663a5f3d018b0cc9bae4c9928120ac8b477e2ee2894f5a552694f2b9`,
`ev_845a9eaff2b9f6197e1a78f6e5c608959137fc00d10df372c52f8faeac84abe6`,
and `ev_0b985c878d8bfb1b6f95a99d025d13ac788529eebcc4f18014553edf5bc475f5`.
Session exports: `files/redhanded64-event-wait.json` and
`files/redhanded64-event-filter.json`.

## Debugger command metadata

The loop's caller `0x140004F70` requires a nonempty directory argument and
at least one command-list element. It constructs owner field `+0x30` from
the first element, or a separately supplied alternate when a predicate
accepts it, then appends subsequent elements using ` "%s"`. The crash
handler formats that field as stream `0x10000`; the actual command, any
intervening changes, and the alternate-selection predicate are not
established by this trace.

The caller stores the directory at owner `+0x28`, sets
`_NO_DEBUG_HEAP=1` and `OMP_WAIT_POLICY=PASSIVE`, converts the directory
and command to wide characters with code page 65001, and calls
`0x140083F40` before entering the event loop on a nonzero result. The
conversion returns are not checked here. Evidence:
`ev_25dc370fa71c96451a9ec3ce94e3bd29779c9b1c893963bc4ddf7342ead29ddf`,
`ev_54f10d7117f1f380f11f2949f887ac9fff0b1d73232736d83b9fa692730febd8`,
and `ev_7bede369c934cdf5f0e7c36fcbfb79aa33807b531036aef5898a5028e2aebbae`.
Session export: `files/redhanded64-event-loop-owner.json`.

The wrapper returns `0x1C3B7FF2` on its success path and assigns the
process-information pointer to the caller's output only on that path.
Its launch helper eventually calls `CreateProcessW` with inherited handles
and creation flags `0xB`. When that call fails, it returns
`0xE6020000 | (GetLastError() & 0xFFFF)`; the wrapper returns that nonzero
value after conditional cleanup without assigning its output. Thus, if this path is
reached, the caller's nonzero test also enters the event loop after this
reported launch failure. This is a static control-flow observation, not an
observed launch or a claim about the output slot's prior contents. Other
initialization and launch outcomes are not fully traced. Evidence:
`ev_e698e3b97e3c7e03c8350237f0c231c1758d9da0e5a5978f8022b2088dfff06c`,
`ev_35d5d82a6feefb9173e93e6ab15a9d53175b4d153eaff02880ddb4990d0875bb`,
`ev_ed3d7a32426c2d2ec3800ea2b7f7aad907156ef621d658af81a563a43a9d3e83`,
and `ev_6ef68d80920148657252b7b4cba7bb5e0adbfd85cfe27aae4bafef0ac3e81b0e`.
Session exports: `files/redhanded64-process-start.json`,
`files/redhanded64-process-start-internal.json`, and
`files/redhanded64-create-process.json`; the caller assembly is in
`files/redhanded64-event-loop-owner-assembly.json`.
