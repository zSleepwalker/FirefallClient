# Client main loop (App object `dword_1DFFD98`)

Static, read-only IDA analysis of `FirefallClient.exe`. Constants: `src\Startup\ClientMainLoopNativeLayout.cs`; fingerprints: `StartupBinaryEvidence.cs` ("Binary client main loop"). Related: `MatrixConnection.md` (App/login/oEngineSystem). Offsets below are IDA/file offsets (.text VA = +0x400C00).

## Observed
- Bootstrap `0x2EAE70`: `ClientApplicationInitialize(App,"",&v)` at `0x2EB18F`; on success `ClientApplicationRunLoop(App)`. On zero AL, the failure diagnostic is called only if the signed DWORD at VA `0x1E80818` is at most 5 (`0x2EB1A5–0x2EB1BD`). Both branches reach common cleanup, including `ClientApplicationShutdown` at `0x2EB1F9`, if intervening calls return. The threshold and diagnostic effects at runtime are unknown.
- `RunLoop 0x3098C0` (`__thiscall(App*)`): `while(!byte_1E4B0B0)` (quit flag, checked at `0x3098F1` and `0x309F79`). All per-frame work is inline; there is no separate per-frame function. Per-iteration order:
  1. `0x323E00(App+0xA88)` frame timer (reads `dword_1AC43B8`, 11-sample ring).
  2. `0xBBDB60(dword_1DFFF70)` pump: calls slot +0x14 on each object in a vector, records entries whose calls return false, then calls slot +0xC and compacts those entries in a deferred removal pass. If `[obj+0xA0]` is non-null, it calls `0xBC4550` on that object (`ClientApi_PumpRoutes` is an analysis label).
     A pinned-image trace shows `0xBC4550` traversing a sentinel-based node structure, directly calling `0xBC3F80` for each visited `node+0x14` object and summing the returns. The exact container and downstream callback behavior remain unresolved in that pass.
  3. Step delta from App+0xB48 (u64), +0xB70 (float, must be >=0, assert line 2112 otherwise), +0xB74 (float), +0xB78 (one-shot byte). Then slot `+0x20` of `**dword_1E60EA4` is called with an int delta (`0x3099CD..0x3099DE`). A true return logs two strings and skips mode apply; otherwise `Client_ApplyPendingAppModes (0x30D850)` is called.
  4. Mode timeout: if `App+0xA30 != 0` and `GetTick - App+0xA2C > App+0xA30`, it logs.
  5. If `App+0xB80 == 1`, `0x30BFE0(App,str)`. Else if the byte at `App+0xC` is set, it logs and calls `0x30BFE0`. Otherwise it sets `App+0xC=1`, copies the shared state at `App+0xA28` into `App+0x10/0x14` and calls `0x30D790(App,..,0,0)`.
  6. `0x3289D0()`, then slot +8 of `dword_1E46774` (`0x309B0D`), then `0x30E1D0(App)` (status/log text builder).
  7. `0x386430(.., App+0xC64, ..)` on the non-null load-state object `[App+0xC64]` (assert line 91).
  8. Profiler-sampled section (`dword_1E0004C`, `0x481430` samples). It calls slot `+0x24` of `[App+0xB98]` at `0x309C9B` (guarded by `test ecx,ecx`), then virtual calls on the returned context and the `0x35E700` stack.
- One producer is `0x30BFE0`: when the quit byte is clear it calls
  `0x48E8B0`, then stores 1 at `0x30C123` if that call returns. The Login
  provider-error route can reach this branch; its additional gates and
  unobserved external effects are documented in `LoginMode.md`.
- `[App+0xB98]` is the current mode object. `Client_ApplyPendingAppModes` builds it: `AppMode_Login_Ctor 0x6365B0` (size 0xA58, default case, selector 1), `AppMode_World_Ctor 0x64AE40` (0x2904, selector 2, arg `App+0x9E8`), `AppMode_LookingGlass_Ctor 0x65A190` (0x1368, selector 3, args `App+0x9F0`, `[App+0x9E8]`). `App+0x9E8` is cleared after world/looking-glass construction (`0x30DB8A`). Any other selector hits an assert (line 3045).
- At `0x30976B` (`ClientApplicationShutdown`): `mov eax,[ecx]; push 1; call [eax]` is **vtable slot 0, the deleting destructor** with delete flag 1. After the slot +0x14 call (leave/exit hook) at `0x30975A`, the pointer is reloaded and the destructor is called only if `App+0xB98` is still non-null; the field is then zeroed.
- Shutdown then clears `App+0xB80`, calls the `dword_1DFC82C` slot +0x64 with 0, runs `0xBC4620`/`0xBBD570(0xBB8)` against `dword_1DFFF70`, and tears down `[App+0xC64]` (`0x386290`, `0x12C8D60`).
- Initialize (`0x3063D0`, large) stores `App+0xBDC = (v == 183)` (`0x306441`), and calls `0xBBD110(.., dword_1DFFF70, ..)` near its end.

### Quit-byte literal references

A whole-file search of the pinned image for little-endian VA `0x1E4B0B0`
found 19 occurrences, all in `.text`. Decoding the candidate references
identified 14 reads and five byte stores of 1:

- `0x30C123`, after the clear-byte gate and returning call described above.
- `0xBF1FCD`, in a dispatch case gated by key-state tests and a bit in
  `[ebx+6]`: a null `[edi]` reaches the store; a non-null value is called
  instead. The file-image switch maps selector 115 to this case; selector 13
  maps elsewhere. The preceding `GetAsyncKeyState` calls require the high
  bit for key `0x12` set and that for key `0x11` clear. Actual key states,
  selector meaning and runtime execution remain unobserved.
- `0x12BD0BB`, selected by dispatcher `0x12BD080` for indices 0, 1, 2, 5
  and 6. The comparison at `0x12BD099` gates a diagnostic call, not the
  store; the selected path calls `Sleep(30000)` afterwards.
- `0x12E1702` and `0x12E1730`, unconditional stores at their respective
  entries. The former also stores `ecx`, or 1 when `ecx` is zero, to the
  separate DWORD at VA `0x1E4B0B4`.

For the entries at `0x12E1700` and `0x12E1730`, whole-file searches found no
raw-offset, VA or RVA pointer literals, and a raw-relative `E8`/`E9` scan
found no direct near references. Neither entry appears in the PE export table.
This does not rule out computed references, indirect dispatch or relative
tables; no runtime use or common owner is established.

The literal scan does not cover aliases, computed addresses or indirect
writes. Static dispatch and instruction decoding do not establish that any
of these paths execute or that preceding calls return.

## Proven App fields
`+0xC` byte first-frame flag; `+0x10/+0x14` copied shared-state words; `+0x9E8` pending-mode node; `+0xA28` shared state ptr; `+0xA2C/+0xA30` timeout start/limit; `+0xA88` frame-timer object; `+0xB48` u64 step ticks; `+0xB70/+0xB74` floats; `+0xB78` byte one-shot; `+0xB80` mode selector; `+0xB98` current mode object; `+0xC64` load-state object. Types and roles come from access patterns only.

## Interpreted
- `dword_1DFFF70` is the network/service manager (shares Initialize, pump and shutdown calls); `dword_1E60EA4` slot `+0x20` is likely the engine update/step taking milliseconds.
- `App+0xB80` is the active tf mode (1 = tfLogin, 2 = tfWorld, 3 = tfLookingGlass), and `App+0xB84` is a pending-mode ring queue. Transitions are queued by mode objects via `0x30DEB0` (e.g. `{1,0}` after a failed mode init) and applied at step 3 each frame, so mode changes occur between frames inside RunLoop.
- Slot `+0x24` returns a per-mode context used by the profiler section.

## Unresolved
- A message pump (PeekMessage), render submission and sleep/frame limiter are not in the RunLoop body. They are presumed to live in the slot `+0x20` call, `dword_1E46774` slot 2, `0x3289D0` (its decompile fails; it switches on `dword_1E6819C`) or the mode object's virtual calls. Not confirmed; this negative is scoped to the RunLoop body only.
- Class identities of `dword_1E60EA4`, `dword_1E46774` and `dword_1E002B8`.
- Producers of the `App+0x9E8` node (already indirect per `MatrixConnection.md`); the tfLogin selector cases 0/2/3/4 were not re-derived here.
- Full Initialize field map.


## Round 2: Initialize, engine step, helpers

### Observed
- `dword_1E60EA4` is a copy cell of the oEngineSystem instance slot (existing MatrixConnection.md notes). The vtable at file offset `0x187682C` has slot 8 (+0x20) = VA `0x1256590` = raw `0xE55990`, so the RunLoop engine-step call at `0x3099CD..0x3099DE` (arg = int ms delta) lands in `0xE55990` (`__thiscall(this, ms)`; vtable word checked in Startup checks).
- `0xE55990` per call: returns 1 immediately if `[this+0x12C]` is set; accumulates `ms` into the u64 at `+0x18`, increments frame counter `+0x20`, derives float `+0x24` (seconds, from `u64/50e9` times a float constant), splits ms into `+0x0C` (sec) / `+0x10` (ms remainder). If byte `+0xBC` == 0 it runs a message pump: `while (PeekMessageW(msg,0,0,0,0) && ...)` using imports `PeekMessageW` (`dword_1AC4BA4`), `GetMessageW` (`dword_1AC4BA0`), `TranslateMessage` (`dword_1AC4C38`), `DispatchMessageW` (`dword_1AC4B9C`). When GetMessageW returns zero it calls `dword_1E69348` vtable +0xD4; as corrected below, it does not immediately break. Then calls render-system object (`dword_1DFE970` +0x3C getter) virtuals +0x20 and +0x160, `dword_1E6A4F0` slot +8, `dword_1E69348` slot +0xF8, an optional callback at `this+0x100(ms)`, `0xE4FE10(&unk_1E6A450)`, render virtuals +0xE8(-1), +0x14C when +0x134 returns 0, per-index +0x94 loop when byte `+0xD9`, then `0xE55C80(this)`, `0xE55750(this+0x28, +0x30, +0x2C)` and an import `dword_1DF975C()` when byte `+0xDA`. Returns 0.
- Correction: `0xE55A90–0xE55B0F` tests only whether GetMessageW's return is zero. On zero, after slot `+0xD4` and conditional cleanup return, control falls through to TranslateMessage and DispatchMessageW and loops back to PeekMessageW. A nonzero value, including `-1`, takes that same translation/dispatch path without the slot call. A zero PeekMessageW result exits the pump at `0xE55A80`. IDA and pinned bytes establish this instruction flow, not live API results, callback effects or application-exit behavior.
- The indexed slot `+0x94` loop at `0xE55BC5–0xE55BF1` is skipped if
  `this+0xD9` is zero or signed `this+0xC0` is initially nonpositive. If
  the bound remains a positive N and calls return, indices 0 through N-1
  are passed. The bound is re-read after each call, so the static loop does
  not establish a fixed iteration count or the live indirect target.
- The `+0x100` callback is skipped when null; otherwise its return value is
  not tested before the shared call to `0xE4FE10` (`0xE55B5C–0xE55B73`).
  This continuation assumes a normal callback return and does not exclude
  side effects on later work.
- In `0xE4FE10`, a zero receiver byte `+0` returns immediately. Otherwise,
  a nonzero byte `+0x18`, or an unsigned index `+0x10` at least the
  arithmetic-shifted `(end-begin)/4`, selects mask `0xFF`; the other path
  takes the indexed entry's DWORD `+0x14` as the mask. For each indexed
  entry, a nonzero intersection with its DWORD `+0x14` invokes its slot
  `+8`; the return is not tested, and the loop recomputes its range after
  each iteration (`0xE4FE13–0xE4FE6C`). Entry validity, mutations, mask
  semantics, indirect targets and runtime calls remain unknown.
- So the message pump and render-side per-frame calls are in this slot, not inline in RunLoop. No `Sleep`/`timeBeginPeriod` call was seen in `0xE55990` itself (scope: that function body only, not its callees).
- `0x3289D0`: gated by `byte_1E4677A`; handles `dword_1E68204` (1 -> call imported function pointer `dword_1AC5054`, which resolves to `twitchsdk_32_release.dll`; 2 -> lookup + `dword_1E69348` +0x98 call, clear), then switches on `dword_1E6819C-1` (cases 0..3, jump table VA `0x729CF4`). Decompile fails (alignment-stack prologue `53 8B DC 83 EC 08 83 E4 F0`). Also called from bootstrap shutdown when the gate byte is set.
- `0x30E1D0`: periodic status/log text builder (float compares at `dword_1E7354C+44` / `dword_1E734E4+44`, throttle fields App+0xBD4..0xBE0, `dword_1E60EA4`, `0x2FCC90`, `0xE546A0`).
- `0x386430` (this = `[App+0xC64]`): deferred load-state step. Fields: +8 pending object, +0x10 pending id byte, +0x14 current object (swap with +8), +0x18 object deleted via virtual dtor, +0x1C state (4 -> 5, 6 on failure), +0x60/+0x61 requested id / request flag. Calls `0x3891B0`, `0x3865C0`, `0x386900` (starts a load), asserts at lines 91 and 124 ("id mismatch"), then `dword_1E002B8` vtable +0xAC(136) after the swap.
- Initialize `0x3063D0` ordered calls (from decompile): `App+0xBDC=(v==183)` (0x306441); `0x2FCC90`; `0x304170`; `0x30BE50`; `0x2EA410(0)`; `0xDD89B0`; `0x325350` (0x30695B); `0xBF2760(dword_1DFFDD8, App+0x2E8)`; `0xBEF040(dword_1DFFEF4)`; `0xBF1E70(dword_1DFFE2C)`; `0x31B2F0/0x31B370`; `0x311410(dword_1E00024+8)`; `0x3255E0`, `0x3047E0`, `0x304BB0`; `0xD713E0`, `0xDA3D40`; `0x384D90(dword_1E000D8)`; `0x3860A0`; `0x310B20(App+0xC64)` (constructs the load-state object); `0x38B310(dword_1DFFFD4,0,0,0)`; `0x3248F0/0x324850/0x3247A0`; `0xEB38B0(dword_1E00178)`; `0x38FFD0/0x38FDA0/0x3905D0(dword_1E00100)/0x390550`; `0x39A970(dword_1E00074+4)`; `0xBBD110(.., dword_1DFFF70, .., 1)` (network init); tail jump to `0x307224` (0x7F0 bytes; engine slot +0x24 and `[[1DFC82C]]+0x164`, slot +0x64 at 0x3072B2).

### Interpreted
- `0xE55990` is the oEngineSystem per-frame update (pump + render + callbacks). Name "EngineSystem_Step" is an interpretation.
- `0x386430` is a world/zone load-state manager step (interpretation only).
- `0x3289D0` is a platform/service state pump (interpretation only; Twitch import evidence is for the `dword_1E68204==1` branch only).

### Unresolved
- Writers of `dword_1E60EA4`, `dword_1E002B8`, `dword_1DFFF70` (no direct `mov ds:cell, reg` found by py_eval scan of xrefs; scoped to IDA xrefs).
- Config/cvar loading steps in Initialize are not attributed: helpers `0x304170/0x304BB0/0x3047E0/0x325350` were not decompiled.
- `0x3289D0` switch case bodies and, at this round, the frame limiter (callees of the slot had not yet been searched; see Round 3).


## Round 3: Initialize helpers, tail, engine-step frame limiter

### Observed
- Frame limiter: engine step `0xE55990` calls `0xE55C80(this)` (call at `0xE55C3E`) then `0xE55750(this+0x28, this+0x30, this+0x2C)` (call at `0xE55C4D`). `0xE55C80` (`__thiscall`) measures `QueryPerformanceCounter` (import `dword_1AC43B8`) against static baseline `qword_1EDFE08` and converts to integer microseconds. It selects FPS from `this+0x164`, then a signed override at `[dword_1E6A7BC+0x3C]` replaces it if positive or clears it if negative; zero leaves it unchanged. `[dword_1E6A824+0x3C]` replaces it when render virtual `+0x12C` returns zero and `[dword_1E6AB64+0x40]` is zero. When render virtual `+0x15C` returns nonzero, zero becomes 20 and other values are capped at 20 using unsigned comparison; a nonzero `this+0x168` then caps the result if unsigned-smaller. For nonzero FPS, unsigned division gives a `1000000 / fps` microsecond budget. If the budget strictly exceeds elapsed time it calls `Sleep((budget-elapsed)/1000)` (import `dword_1AC4374`, call site `0xE55DB3..0xE55DD4`), then spins on QPC with `pause` until elapsed reaches the budget. Zero FPS skips the wait. Both paths sample and store a new baseline; the flag at `0x1EDFE00` only gates initial baseline setup, not each wait. Scheduler behavior and field writers remain unresolved.
- `0xE55750` is an FPS counter: QPC delta, min/max frame time and frame count accumulation; once more than 200000 us (`0x30D40`) elapsed it writes average FPS to `*a1` (via a float constant), and min/max-derived FPS to the two out floats, then resets.
- The initial minimum interval is the raw-backed `.data` value `0x05F5E100`
  (100,000,000 microseconds) at VA `0x1DFFBD0`, raw `0x19FDFD0`; its high
  word is zero. Maximum interval, count and prior elapsed fields are in the
  zero-filled virtual tail. The reset at `0xE55949` restores the minimum
  sentinel. A literal-address scan found direct writes only within the FPS
  routine, not excluding computed or alias-based writes.
- On the normal CRT cold-start path, the initializer table passed to
  `_initterm` includes PE VA `0x6E4C40` (raw `0x2E4040`), a tail jump to
  raw `0x12C0F90`. That routine calls `QueryPerformanceFrequency` and stores
  the frequency pair used by the limiter before bootstrap is called. It does
  not check the API return; failure and re-entrant CRT paths remain unknown.
- Engine constructor raw `0xE4E061` initializes `+0x164` to 143 and
  `0xE4E06B` initializes `+0x168` to zero. App initialization later stores
  the `[Engine]maxFpsLimit` option-lookup result at `+0x164`, with default
  143. Login initialization writes either 30 or zero to `+0x168` depending on byte
  `[dword_1E73A94+0x40]`, and Login shutdown clears it. These are bounded
  writers, not an exhaustive inventory; the byte's meaning remains unknown.
- Scope of Sleep search: direct-call BFS from `0xE55990` to depth 3 (21 functions, 73 indirect/virtual calls not followed) found imports `PeekMessageW` (0xE55990), `QueryPerformanceCounter` (0xE55C80, 0xE55750), `Sleep` (0xE55C80), `GetTickCount` (0x12C6B1A at depth 3). No `timeBeginPeriod`/`timeEndPeriod`/`SwitchToThread`/`WaitFor*` hit within that scope (they are imported by the binary, callers elsewhere).
- `0x304170(App)`: text-registry/option setup: runs `0x13178B0(dword_1DFFF5C)`, sets `dword_1DF96F8`, assigns shared-text options into the container at `App+0xA6C` (`this+667` dwords), tries parsing text-registry entries (`FindTextRegistryEntryByExactName`) with `0x12BB660`, merges via `0x12DB5D0`, logs severity 2/5 messages, sets `dword_1E4B0B8=1` and calls `0x12BD5A0` when one named entry exists, then `0x303E50(App)`. Returns 1. Names are plain ASCII at raw = VA - 0x401400 (e.g. `additionalini`, `.wedge`, `console`); the earlier "obfuscated" claim was an addressing error. See docs\StartupConfig.md Round 5.
- `0x3047E0(App, outText)`: path option normalizer: looks up a value in the container at `App+0xA6C` (`0x12DC080`, `this+667`), copies into `outText` (`0x2FCC90`), expands `%...%` environment variables using wide text and an imported expander (`dword_1AC48C4`, likely ExpandEnvironmentStrings; inferred), converts `/` to `\`, validates the path (`0x12B7DE0`, `0x12BA130`), and composes a `write_test.txt` path (`0x12BBEC0`). At raw `0x304AE7` it opens that path through `0x12BA030` with mode `"w"` and closes the returned handle via `dword_1AC49A8`; this mode can create or truncate the file, and no removal is shown in this routine. On open failure it appends a formatted message to the App error list (`0x30BE50`). Returns bool.
- `0x304BB0(App, outText*, outFlag*)`: if the registry-text entry named by `byte_1B40034` is absent it reads/writes a registry key (imports `dword_1AC4074/1AC4070/1AC4068/1AC4064/1AC4060`; HKEY_CURRENT_USER constant `-2147483647` = 0x80000001 appears as the root argument), compares a stored value with a constant string (`strcmp`), writes values on mismatch (install/registration record), and logs; if the entry is present it hands off to `0x304F30`. Key/value names were not individually decoded in this doc (they are plain ASCII at raw = VA - 0x401400; see StartupConfig.md Round 5). Role "registry install/registration record" is Interpreted from the registry-style import calls, not from names.
- `0x325350(map, result*, key*, ...)`: red-black-tree style find-or-insert for a string-keyed map (`strcmp` descent, `0x325180` insert, `0x324A70` iterator step). Container-internal, not config loading by itself.
- Tail `0x307224` (decompile header: "if the pending mode queue is empty ... enqueue Login request {1,0}, then apply pending modes"): `0x2FB6A0`, `0x12DCAD0(App+0xA6C, ...)` stores byte `App+0xBDD` (=3037), `byte_1DDA9E4 = 0x324750(App)`, `0x3BDE00(dword_1E00114)`, `[[1DFC82C]]` slot +0x64 (call `0x3072AE`, arg `dword_1E00128`), a run of subsystem refresh calls on `dword_1E00268/1E0027C/1E00164/1E00290/1E001C8/1E002A4/1E001DC/1E0018C/1DFFFC0/1DFFF1C`, `0x3090F0`, render virtuals +0x80/+0x84, `[[dword_1E60EA4]]` slot +0x54 (`0x307403`), a renderer/graphics-config build (`0x366920(dword_1DFFFE8, ...)`, `0xBF0B80(dword_1DFFE2C, ...)` with a loop over display-mode candidates), and finally the Login-mode enqueue / `Client_ApplyPendingAppModes`.

### Interpreted
- `0xE55C80` = engine frame limiter (QPC + Sleep + spin) and `0xE55750` = FPS statistics. The RunLoop therefore has its pump, render calls and limiter inside engine step slot +0x20.
- `0x3047E0` = install/data path resolver with env expansion; `0x304170` = options/command-text parse stage; `0x325350` = string-map insert helper.

### Unresolved
- Command-line parsing and cvar/config file loading: no helper in the above was identified as a file or command-line reader; option text appears pre-populated in the `App+0xA6C` container before these helpers run (not traced to its filler). Filesystem/asset mounts: not found in these helpers (scope: only 0x304170, 0x3047E0, 0x304BB0, 0x325350 and the tail 0x307224 decompiles).
- Correction (round 5): strings examined are plain ASCII at rest at raw = VA - 0x401400; see docs\StartupConfig.md for decoded config/switch names. Registry key/value names of 0x304BB0 remain not individually decoded.
- Virtual (indirect) callees of the engine step (73 not followed) may contain further waits.

## Round 8: search-path writers and asset-path config loader

**Observed**
- `0x1318080` (add AssetDB path, list head this+16, count this+20) has one caller: wrapper `0x38D2B0`, called 4x from `0x38B310`. `0x1318300` (remove from this+16 list) is called from `0x38B310` (loop at 0x38B3DC). `0x1317F80` (remove from this+8 list) is also called from `0x38B310` (0x38B38C).
- `0x1317D00` (add ordinary, this+8) has one caller, wrapper `0xE56BD0`, called from `0xE52370` and `0x10D8A40`. Strings there: "localassets", "Engine", "system".
- `0x38B310` is an asset-path reconfigure routine. On the initializer path, raw `0x306D6B` loads global VA `0x1DFFFD4` into ECX and raw `0x306D77` calls it; the prologue copies ECX to EDI. It separately uses global VA `0x1DFFF5C` for search-list manager operations. It reads `Preview`, `searchlocalfirst`, `[FilePaths] AssetPath` (default `system/assetdb`), and `InstallDir` / `Development`; the direct path from `AssetPath` reaches AssetDB-list addition.
- `0x1317AD0` normalises a path (length <= 0x200, appends separator, validates), logging on failure.
- `0x3289D0` is the TwitchTV worker (state `dword_1E6819C`, cases 1..4; strings "TTV_Start failed.", "TTV_Chat_Init failed.", etc.), not an app mode switch.
- Hotfix master ini lines are `.include "%u\%s"` with `hotfix.ini`; section `Hotfix`, key `Download-Path` read after fetch (0x386D90 state 1->2->3->4).

**Interpreted**: The direct path from `[FilePaths] AssetPath` (default `system/assetdb`) to AssetDB-list addition is supported. Other configuration and indirect paths to the ordinary list remain unresolved; see `AssetDB.md` Round 8.

**Unresolved**: on-disk AssetDB format; the `.include` parser inside ini object (0x12DAD70); caller(s) of `0x38B310`; the "AssetDB"/"fsAssetDB" strings were not located this round. Negative claims limited to xrefs IDA reported.
## Round 9: ini directives, hotfix path, AssetDB RTTI

**Observed**
- `0x12DD300` (this = ini object) handles lines starting with `.`; after the dot it string-compares (`dword_1AC4894`, inferred strncmp) against `include ` (8), `include? ` (9) and `include-all ` (12). Other text logs "Did not understand INI processor instruction '%s'". `.include-all` logs ".include-all '%s': directory does not exist" if the directory is missing and otherwise loads each listed file via `0x12DCE00`; a failing file aborts it. `.include?` dispatches through gate `0x12B78F0`: a false gate skips the loader and succeeds; a true gate invokes `0x12DCE00` and propagates its result. Since a `_wstat64i32` error (including not-found at check time) yields a false gate, that case skips successfully; this is not a reliable existence guarantee, and loader failure on the true-gate path still fails the directive. See Round 10 for the predicate and CRT return-value source. The only caller of ini constructor `0x12DAD70` seen is hotfix `0x386D90`; other ini users use other paths (scope: IDA xrefs).
- `0x38B310` (the asset-path reconfigure, this = `dword_1DFFFD4`) callers: `ClientApplicationInitialize` (0x306D77), `0x3865C0` and `0x9B2F10` (called from Login_PickBackgroundZone, AppMode_LookingGlass_Initialize, ReplayReader_Initialize).
- `0x3865C0` is called from `0x386430`. It passes two local arrays through
  `0x412FC0`, then calls `0x413960` against `bin\`, `\clientdb.sd2`, and
  `components\`. `0x413960` scans two arrays of 32-byte records using
  `0x12B9D60`; it is not itself a directory enumerator, and the upstream
  record-building/source path is not fully traced. A cvar byte read by
  `mov eax,[0x1E4C2FC]; mov al,[eax+0x40]` at raw `0x38673D..0x386745` gates
  the block containing `0x38B310`, conditional helper `0x309190`, and
  follow-on state/vtable updates through raw `0x38679E`; those later operations
  have their own predicates. When the byte is zero, control branches to the
  skip log at `0x3867A0` and rejoins at `0x3867B2`, bypassing that block, not
  the rest of the routine. Common-path bookkeeping continues to a
  `LastHotfixLevel` registry-write attempt and the applied-level log at raw
  `0x386888`.
- Raw `0x386813..0x386829` formats `"%s-%u/%u"` and passes value name
  `"LastHotfixLevel"` to `0x389760`; `0x30F5F0` calls `RegSetValueExA` with
  type 3 (`REG_BINARY`). The caller does not check the setter result, so
  successful persistence is not established; the subkey is unresolved.
- RTTI strings exist for `tsAssetDB`, `fsAssetDB`, `tfAssetDB` (slSingleton); no xrefs to their type descriptors were found in IDA, so vtables were not located. "AssetDB search paths" is logged by `0x1318400`.
- `0x3289D0` (Twitch worker) is called from `ClientApplicationBootstrap` (0x2EB216) and `ClientApplicationRunLoop` (0x309B08), i.e. it is polled per frame by RunLoop. Config cvars `twitchtv_username/password/authkey/width/height`, console command `twitch_auth`. A hardcoded client-ID-like string exists at 0x1B41BD8 (not reproduced). API endpoints were not recovered (the TTV SDK is imported).

**Interpreted**: The `\clientdb.sd2` literal is matched against prepared
records; this evidence alone does not establish that the file is opened or
reloaded. The cited evidence also does not establish a direct edge from
downloader `0x386D90` to `0x3865C0`.

**Unresolved**: the AssetDB on-disk format and file-open routines; vtables of fs/ts/tfAssetDB; semantic meaning of the tested `0x4000` field bit and runtime outcomes if the file changes between status check and open; the source/meaning of the `0x413960` records; the registry subkey and write success for `LastHotfixLevel`; any downloader-to-reconfiguration sequencing.
## Round 10: directory resolver, `.include?`, engine start

**Observed**
- `0x1319520(this=dword_1DFFF5C, out vector, name)` reads the ordinary list (this+8): converts `/` to `\`, a leading `!` marks the name as already absolute (stripped, returned as-is); otherwise it joins each root with `name`, converts UTF-8 to UTF-16 (code page 65001), calls an inferred GetFileAttributesW and keeps entries that are directories (attr 0x10). Guarded by the lock at this+24. Callers: `0xEE5030`, `0xEE5790` and `0xF07FD6` (with "engine/autodetect" at 0xF07FD0; that site is a data-loading routine with 36-byte records, not a file-open routine).
- `0x12B78F0` (the `.include?` gate): converts the UTF-8 name to UTF-16 (code page 65001) and calls the `_wstat64i32` import at IAT VA `0x1AC4714`. At raw `0x12B793C`, the gate returns true only when that call returns zero and the tested dword has bit `0x4000` clear; any nonzero result or set bit returns false. Microsoft documents `_wstat64i32` as returning `0` when status is obtained and `-1` on error, including `ENOENT` ([CRT return values](https://learn.microsoft.com/en-us/cpp/c-runtime-library/reference/stat-functions?view=msvc-170)). Thus a stat failure, including not-found at check time, takes the false-gate skip-success path in `0x12DD300`; a zero result with bit `0x4000` set does too. This is not a reliable existence test: the bit's meaning is unresolved, and when the gate is true the later loader can still fail to open the path.
- `0xE54BF0` (oEngineSystem vtable slot 0, no direct xrefs because it is virtual) is the engine start routine: it logs "Operating System", "Total usable system memory", "Memory constrained mode", "Cinematic mode", "--- Initialization ---", "Initializing Main Window", populates display and window-related fields at this+312..340, requires a windowing callback ("Required windowing callback not set"), then "--- Finished Initialization (%.2f seconds) ---". Static import and dataflow checks distinguish a display-settings-or-metrics triplet at `this+0x14C..0x154` (copied to `+0x138..0x140`) from global-option-derived values at `+0x144/+0x148` passed to window helper `0xE546F0`. Display enumeration selects the settings call; a separate nonzero `this+0xC0` check gates the window-helper path. No exclusion between those paths is established; the field's meaning and runtime values remain unknown.
- At raw `0xE55043–0xE550D5`, zero `this+0xC0` skips six checks and the
  window-helper call, continuing at `0xE53AC0` rather than returning there.
  With nonzero `+0xC0`, any zero field among `+0xF0/+0xF4/+0xF8/+0xFC/
  +0x104/+0x108` calls virtual slot `+0x1C`, then returns AL=0 if it returns.
  Otherwise a zero AL from `0xE546F0` selects the same return; nonzero AL
  continues to `0xE53AC0`. Indirect effects and actual field values are unknown.

**Interpreted**: the dispatcher skips on any `_wstat64i32` error, including not-found at check time, but the additional bit gate and later open mean this is not a reliable existence guarantee. The meaning of bit `0x4000` remains unresolved.

**Unresolved**: AssetDB on-disk format; vtables of fs/ts/tfAssetDB; the `.pak` handling at `0x1361890` (only one caller inside undefined code at 0xF07FFB; not decompiled). Negative claims are limited to IDA xrefs.
## Round 11: pak/list expander, ini loader, oEngineSystem vtable

**Observed**
- `0x1361890` (`__fastcall`-like: ecx = input string vector, edx = output; stack arg = scratch) iterates a vector of strings, expands each through `0x12B6C60` (the same directory/wildcard enumerator used by `.include-all`) and appends non-duplicate results via `0x12BBEC0`. It is a file-list/glob expander; IDA would not decompile it, so this comes from disassembly. Its only caller is the undefined region at `0xF07FFB` (outputs to object+0xC0/+0xCC; the same function that calls `0x1319520` with `engine/autodetect`). No `.pak` string or file open occurs in it.
- `0x12DCE00` (ini file loader used by `.include`/`.include?`): returns false with a logged message if the name is empty, the open through `0x12BB660` fails, or the parsed content cannot be read (`0x12DB5D0`); otherwise it walks a section map (red-black tree) and merges each key/value into the target ini object (`this`), logging a message per key that cannot be inserted. In `.include?`, a false gate bypasses this loader; a true gate invokes it and propagates failure. A stat failure, including not-found at check time, is skipped successfully; a later open failure on the true-gate path is not.
- oEngineSystem constructor is `0xE4DFA0` (sole code xref `0xE4E6E3` in `0xE4E660`, which has no xrefs). The vtable is at file offset `0x187682C` / VA `0x1C77C2C` (slot 0 = `0xE54BF0`, slot +0x20 = `0xE55990`, slot -1 = `0x1CD439C`, likely RTTI locator); only code reference to the vtable VA is `0xE4DFDE`. Byte search for the slot-0 pointer (`F0 57 25 01`) found exactly one match.
- `dword_1E60EA4` has 424 data xrefs. Among them I scanned for `call [reg]` (slot 0) within 8 instructions: only `0xF54DAF/0xF54DFB`, which act on another object, so no slot-0 call on `[dword_1E60EA4]` was found. RunLoop uses slot +0x20 (0x3099DB); `0x3073F3` uses +0x54.

**Interpreted**: slot 0 is probably invoked through a different register path or a helper (e.g. via `0xE4E660` chain); unproven.

**Unresolved**: AssetDB on-disk format and fs/ts/tfAssetDB vtables (no constructor located; scoped to RTTI string/IDA xref search). The `.pak` open path is not identified.