# `tfLogin` app mode (partial)

`Client_ApplyPendingAppModes` maps mode 1 to a `0xA58`-byte `tfLogin` object.
Its primary vtable is VA `0x1C676C0` (raw `0x18662C0`), and the constructor is
raw `0x6365B0`. The RTTI name is `.?AVtfLogin@@`; the class derives from
`tfAppMode`. Addresses are raw file offsets unless marked VA; see
`BinaryLayout.md`.

## Lifecycle and object layout

The dispatcher invokes virtual slot `+4` as Initialize, slot `+20` as
Shutdown, and slot `0` as the deleting destructor. The concrete methods are
raw `0x636FF0`, `0x63B360`, and `0x636AD0`, respectively. Failed initialization
logs `Failed to initialize AppMode_Login` (raw `0x173FF34`) before shutdown
and deletion. On success, the application records an initialized flag and
`timeGetTime()` timestamp.

The constructor installs a base `tfAppMode` vtable first (VA `0x1C67710`,
raw `0x1866310`), initializes the callbackable subobject, and then installs
the `tfLogin` vtable. Selected verified members:

| Offset | Observed value or role |
| ---: | --- |
| `+0x10` | Allocated zone/scene object (size `0x338`) |
| `+0x14/+0x18` | Initially zero; later used as a reference-counted pair |
| `+0x20` | Owner/context argument; constructor asserts non-null and `*owner == 0` |
| `+0x24` | Another owner/context argument; constructor asserts non-null |
| `+0x50` | Input context object, constructed with ID 9 |
| `+0x9A0` | Allocated object (size `0x2E8`), associated with login shader parameters |
| `+0x9A8/+0x9AC` | `KernelSize` and `ScaleTex` parameter names |
| `+0x9B0` | Shader chain `shaders/loginblur.oShdChain` |
| `+0x9BC` | Cvar name `rd.loadingScreenOpacity` |

Other constructor arguments and fields are preserved only where their roles
were established; this is not a complete native struct definition.

## Initialization behavior

Initialize passes `LoginUI.xml` to UI initialization/loading helper raw
`0x30AF50`; if the helper returns zero, it logs `Couldn't load Login GUI`
and returns false. This does not identify a unique failure cause. It registers 15 named input
actions on the context at `+0x50`: `LeftClick`, `RightClick`, `ArrowUp`,
`ArrowDown`, `ArrowLeft`, `ArrowRight`, `ScrollUp`, `ScrollDown`, `ToStart`,
`ToEnd`, `Delete`, `Tab`, `Submit`, `Escape`, and `RunConsoleMacro`.
At raw `0x6382AA`, Initialize passes that context to the global layer-stack
add helper; its constructor sets context index 9, which the helper uses to
select a slot. Shutdown requests removal; the removal helper checks that the
indexed global entry is the same pointer before calling the removal routine
(`0x63B37A–0x63B384`, `0xBEEFBD–0xBEEFC5`). Its unsigned index check
against 10 instead gates a diagnostic: if that diagnostic returns, the
indexed comparison still runs (`0xBEEF98–0xBEEFBD`). A null context also
reaches a diagnostic and is dereferenced if it returns
(`0xBEEF7B–0xBEEF98`). The nested routine repeats the diagnostic-only index
check before loading the indexed slot (`0xBEED5F–0xBEED84`). Neither the
diagnostic's runtime disposition nor the live table extent is established.

A pinned-image trace also found that a failed background-picker call reaches
the same `Couldn't load Login GUI` log and false-return path. The initializer
does not branch on the results of the 15 action-binding calls in that trace.

The initializer reads `Development/ConsoleMacro` and may set it through a
configuration callback. In the demo path, if both `Demo/DemoMode` and
`Demo/DefaultSettings` are true, it deletes `<base>/ui_savedsettings`
recursively if that directory exists and removes `<base>/keybinds.json`.
These are observed client behaviors only; the reconstruction performs no file
deletion.

The login zone object is loaded from `this+0x10`; inability to load the login
screen zone logs `Unable to load Login screen Zone` but is not fatal. A later
scene-picker call at raw `0x639840` returning false takes the initializer's
failure path.
The picker gathers candidates using `Development/InstallDir` plus fallbacks,
seeds `rand()` once, selects a background entry from a 0x68-stride table at
VA `0x1DFAEF0`, and references
`gui/components/LoginUI/LoginBackground/title%02i.dds` and `fade`. The table
entry semantics and exact candidate-key behavior remain unresolved.
At raw `0x6398A5..0x639912`, the picker first calls `0x6395F0` with the
DWORD at `[global_1E5CA34+0x3C]` and a zero-initialized vector. If the
vector's end-minus-begin has no bits set under mask `0xFFFFFFFC`, it calls
the helper again with `0x1C0`; the same test then gates a third call with
`0x494`. Thus these are sequential fallbacks based on the observed vector
extent, not necessarily proof of a particular configuration key's value.
In the pinned file's initial writable table (raw `0x19F92F0`, stride `0x68`),
the first DWORD matches `0x1C0` at indices 0–9 and `0x494` at indices 10–11.
If the path predicate passes and those table entries and loop state remain
unchanged, each matching index is submitted to the vector helper. Live table
contents, helper side effects, and successful appends remain unknown.
The helper passes its selector into a path-related call and tests AL from
`0x12B78F0`; zero skips its table loop. Otherwise, raw
`0x639700..0x639720` compares the selector against the first DWORD of each
of 33 table entries and calls `0x440020` with the matching index. That
helper advances the vector end by four and, when its destination is nonnull,
stores the index there; allocation and other helper effects remain separate
unknowns. These static gates do not establish which entries exist at runtime.
If the candidate count is zero, the picker calls a diagnostic and then, if it
returns normally, reaches `div esi` with a zero divisor at raw `0x63996B`;
it does not explicitly return false for that condition. Whether the diagnostic
returns and how an exception is handled remain unknown.
The indirect cell at VA `0x1C15EA0` initially points to raw `0x12C2BC0`,
which forwards to formatted-assert helper `0x12C38E0`; both have normal
return paths. Runtime replacement and non-normal outcomes remain unknown.

If a global flag is set, initialization assigns 30 to a global `+0x168` value;
shutdown clears it. The initializer also ensures a cvar at VA `0x1E742C0` is
100. The exact cvar names and full semantics of these globals are not known.

## Response handlers and automatic login

Three server-response routines have been identified by their parsed fields and
behavior:

| Raw function | Observed purpose | JSON keys / errors |
| ---: | --- | --- |
| `0x63B7C0` | Login response | Keys: `can_login`, `is_dev`, `steam_auth_prompt`, `skip_precursor`, `cais_status`, `state`, `duration`, `expires_at`, `character_limit`, `is_vip`, `vip_expiration`. Errors: `login_failed`, `ERR_INVALID_LOGIN`. |
| `0x63C5F0` | Character refresh response | Keys: `characters`, `character_guid`, `name`, `visuals`. Error: `characterlist_failed`. |
| `0x63D270` | Zone-list response | Logs `AutoLogin: failed to pick zone by "%s"` on the observed failure path. |

The constructor creates three `0x20`-byte callback wrapper objects. Each stores
the Login owner at wrapper `+4` and a target function pointer at wrapper
`+0x10`. Those pointers exactly match the three handlers above after
translating their PE VAs through `BinaryLayout.md`:

| Login member | Target VA | Target raw offset | Observed handler |
| ---: | ---: | ---: | --- |
| `+0x9D8` | `0xA3C3C0` | `0x63B7C0` | Login response |
| `+0x9E8` | `0xA3D1F0` | `0x63C5F0` | Character refresh response |
| `+0xA00` | `0xA3DE70` | `0x63D270` | Zone-list response |

The target immediates are initialized at constructor raw offsets `0x636743`,
`0x6367C2`, and `0x63684C`; the helper creates a new control block for each
zeroed Login member pair, initializing its strong and weak counts to one.
This statically ties
the callback objects to their handlers. `Login_QueueLoginRequest` at raw
`0x63B550` copies the first callback/member pair at `+0x9D8/+0x9DC` into
offsets `+0x50/+0x54` of a newly allocated `0x78`-byte request object, sets
that object's type field at `+8` to 2, and submits it through the global
request manager. The Login object uses `+0x9E0` as an in-flight guard and
records the caller's option byte at `+0x9E2` after successful submission.
The builder returns false if the guard is nonzero, the `clientapi_host`
lookup is null or empty, or submission is rejected. Pending and missing-host
diagnostics are conditional; rejected submission calls the request's first
virtual slot before logging. The guard is an ordinary byte check, not by
itself evidence of a concurrency-safe single-flight guarantee. The
allocation-failure contract is unresolved.
The response handler clears `+0x9E0` at raw `0x63C20D`, after its event
dispatch. A bounded static control-flow traversal, including its jump-table
targets, found that ordinary paths reaching the normal return pass through
that clear; exceptions and reentrant behavior are not established.
Thus the login request carries the Login-response callback. The static
handler-dispatch path is traced through the shared request worker below.
The other two wrappers' request attachment sites are also identified.

All three request paths allocate `0x78` bytes, initialize the object through
raw `0x3843F0`, attach the callback pair at request `+0x50/+0x54`, prepare
through `0x636550`, and submit through `0x6499F0` to manager `0xBC43C0`.
The request-type DWORD at `+8` selects the WinHTTP verb in worker `0xBC2B30`:

| Purpose | Builder raw | Callback attachment raw | Login pair | Type / verb | Endpoint format |
| --- | ---: | ---: | ---: | --- | --- |
| Login | `0x63B550` | `0x63B653 / 0x63B659` | `+0x9D8/+0x9DC` | 2 / POST | `%s/api/v2/accounts/login` |
| Character refresh | `0x63ECE0` | `0x63EDBC / 0x63EDC2` | `+0x9E8/+0x9EC` | 1 / GET | `%s/api/v2/characters/list` |
| Zone list | `0x63E390` state-2 branch | `0x63E56C` (pair-copy helper) | `+0xA00/+0xA04` | 2 / POST | `%s/api/v1/server/list` |

Character refresh returns without submitting when Login `+0x9F0` is
nonzero. It sets that byte to 1 only when submission succeeds. Failure
destroys the request and logs `Unable to queue refresh characters request
to %s`. The pair copy increments the source control block's weak count and
releases the previous destination weak reference.

The observed constructor call at `0x30DC1F` passes `&App+0xBE4` as its
third stack argument and `&App+0x9E8` as its first. At
`0x636A2A–0x636A6A`, the constructor reads the third argument's pointee,
checks its stored length, and conditionally replaces Login `+0xA20` and
increments the new pointee's reference count. A null or zero-length pointee
branches directly to `0x636AAE`, skipping the subsequent argument-4 and
argument-5 handling at `0x636A6E–0x636AA8`. That handling is reached on
the nonempty branch even if the `+0xA20` copy itself is skipped for
identity. The referenced contents, helper effects and runtime path remain
unknown; this does not identify a producer for the pending-message cell.

The zone-list construction lies in the state dispatcher at `0x63E390`,
which reads the DWORD at Login `+0xA48`. Its indirect jump table VA
`0xA3F574` translates to raw `0x63E974` in **.text**, not .rdata.
An unsigned comparison at `0x63E3C4–0x63E3C7` sends values above 7 directly
to the epilogue, so they do not index the table. The state-7 case stores
`0xFFFFFFFF`; if unchanged before another dispatch, it takes that
out-of-range path. Runtime states and other writers are not established. State 2
enters raw `0x63E454`; if the text at Login `+0xA1C` is nonempty, it calls
the character-refresh builder, then conditionally constructs the zone-list
request based on additional text/parse checks. This is not an unconditional
request on every state-2 visit. After the refresh call, construction requires
that the `0xBCCA60` result and the local WORD tested at `0x63E4A3` are not
both nonzero, and that text `+0xA20` is nonempty and differs from `normal`
and `default` (`0x63E49F–0x63E4EC`). The latter comparisons use the
file-image `MSVCR120!_stricmp` import, so their normal interpretation is
case-insensitive. The parse result and local WORD's meanings, live import
binding and submission outcome remain unknown. The zone request copies the `+0xA00` callback
pair via helper `0x6448E0`, stores `application/json` at request `+0x28`,
and adds a `build` field through a serializer. The exact field value and
complete request-body representation are not reconstructed. No separate
zone-request in-flight byte has been established; the null flag in the C#
catalog means **unidentified**, not absence of native gating.

The callback wrapper's vtable is at VA `0x1C674A8` (raw `0x18660A8`). Its
slot `+4` points to VA `0xA43F80` (raw `0x643380`). That trampoline loads the
target from wrapper `+0x10` and tail-calls it with `this` set to the owner at
wrapper `+4` plus the adjustment at `+0x14`. The constructor zeroes this
adjustment, so invoking this slot forwards the Login object as `this` to the
stored response-handler address. The response pointer already on the stack
is preserved across the tail call.

For response kind 4, the first dispatch table selects the `WinHTTP Error`
literal and marks the non-kind-1 path (`0x63B864–0x63B8B3`, table entry
raw `0x63C5D0`). If the marker is retained and the re-read response kind is
still 4, the later dispatch selects the same literal and calls the global
receiver's slot `+0xAC` with message ID `0x145` and a local buffer
(`0x63BF4D`, `0x63C134–0x63C168`, `0x63C1E2–0x63C1F5`). The following
code tests Login byte `+0x9E1`, clears `+0x9E0`, and reaches the retry gate
on the zero branch (`0x63C206–0x63C214`). Live state, receiver identity and
intervening call effects remain unknown.

The login-response handler has a bounded retry branch: after clearing the
response-in-progress byte at `+0x9E0`, it retries only when the Login
member `+0x9E2`, which records the submission option, is nonzero and the
response contains nonempty text.
It decrements the counter at `+0x9E4`, initialized to 3 by the constructor.
If the decremented value remains positive, it waits 500 ms and calls
`Login_StartAutoLogin` again; otherwise it routes the response text through
the shared error/display path. The interactive request path at `0x6411A0`
passes option 0, while the auto-login path passes option 1. This describes the
observed retry gate, not the meaning or completeness of the server error
classification. If the auto-login helper successfully submits a request,
the builder stores option 1 at `+0x9E2`, but the original response handler
clears that byte at raw `0x63C4C6` after the helper returns. Therefore the
counter alone does not establish a repeated retry loop: absent an intervening
writer, a later response sees the option cleared. A separate Login Update
path can call the auto-login helper at raw `0x638C12` under additional gates;
if it runs after the clear and its request is accepted, the builder can set
the option again. The helper also has paths that bypass submission, and it
sets its own success byte after the builder call without checking that call's
result. Timing, other writers, concurrency and reentrancy remain unresolved.

On the inspected Update path, the call at raw `0x638C12` requires Login
`+0x1C` to be zero, Login byte `+0xA4C` nonzero, byte `+0x34` of the
object at Login `+0x24` zero, global byte VA `0x1E4B0B0` zero, and a
nonzero result from raw `0x63DDC0`. After the call, a zero return and a
second zero check of the global byte are both required to reach the
`0x63E1E0` call path (`0x638C17–0x638C35`). Helper `0x63DDC0` accepts
either a nonzero slot `+0x0C` return followed by a nonzero `EDX:EAX` pair from slot `+0x1C`
on the object at VA `0x1E46774`, nonempty shared text at VA `0x1E4B2DC`, or nonzero
byte at VA `0x1E4B2E1`; their meanings remain unknown. The Login
constructor clears its `+0xA4C` byte, and raw `0x63DE10` can set it to 1
under application-object gates, then tail-call auto-login if the nested
`+0x34` byte is zero. The application DWORD at `+0xA4C` is a distinct
field. The bounded writer search does not exclude other or indirect writes.
At raw `0x63DE10`, the gate returns unless Login byte `+0xA4C` is zero,
App byte `+0xA45` is nonzero and App DWORD `+0xA4C` is nonzero. After
setting the Login byte, it reads the `+0x34` byte of the object at Login
`+0x24` under its critical section; a nonzero byte returns, while zero
tail-jumps to raw `0x63DE80`. Neither local exit clears the Login byte.
The object pointer has no local null check. The constructor calls this
gate at raw `0x636AB0`; raw `0x63B537` is another direct tail jump, after
logging branches which all continue to the gate. Indirect callers and
runtime ordering remain unknown.

The virtual arm at `0x63DDC0–0x63DDE0` reads the global object and its
vtable without a local null check. After a nonzero `AL` from slot `+0x0C`,
it reloads the global before calling slot `+0x1C`; the two calls need not
use the same object if the global changes. Two locally constructed candidate
vtables have the following **file-image** entries, not established live
dispatch targets:

| Vtable VA | Entry raw offsets (`+0x0C`, `+0x1C`) | Target raw offsets | Observed target behavior |
| --- | --- | --- | --- |
| `0x1C60524` | `0x185F130`, `0x185F140` | `0x2FA6C0`, `0x2FA700` | Return zero in `AL`, or zero in `EDX:EAX`, respectively. |
| `0x1C60560` | `0x185F16C`, `0x185F17C` | `0x2FAD00`, `0x2FB020` | The first tests a registry lookup and then an indirect call; the second reads object `+0x68/+0x6C` into `EAX/EDX`. |

Raw `0x2FB4FD–0x2FB503` initializes and publishes an object using the first
vtable; `0x2FA7BB` installs the second during construction, and
`0x2FB4B2–0x2FB4BF` publishes that constructor's return on its allocation
path. Calls and intervening writers can change state; vtable identity at
either dispatch, indirect call effects and runtime ordering remain unknown.
Helper `0x63DE80` is also called directly by Update at `0x638C12` and by
the response-retry path at `0x63C480`; it does not itself retest the App
gates. It selects among ticket, Youxi, 369 and cached/reboot inputs. A
selected provider's setup failure does not fall through to a later provider.
On successful credential setup it calls request builder `0x63B550` and
returns true without testing that builder's result. The return therefore
does not prove request acceptance or successful login; the response-retry
caller ignores it. Provider and request-manager side effects and runtime
selection remain unknown.
Provider errors can reach raw `0x63E1E0`, which may select replacement text
and calls App raw `0x30BEF0` with a nonnull selected-or-empty pointer and
zero as its second argument. On normal return, that path forwards the text
to the conditional logger and App `+4` string helper, skips the `App+8`
store, then invokes raw `0x30BFE0` with `"login"`. When the global guard is
clear, the latter calls raw `0x48E8B0` with `"shutdown"`, `"login"`, and
App `+4` text, then sets global byte VA `0x1E4B0B0`. Indirect calls,
non-returning assertions, runtime values and external effects are unknown.
Under additional precheck, host, URL and request-manager gates, raw
`0x48E8B0` builds a ClientApi request for
`%s/api/v1/client_event`: the observed inputs select event `"Event"`,
action `"shutdown"`, message from App `+4`, and source `"login"`. It
attempts to submit the request through raw `0x49AEF0`; a rejected request
is destroyed on the inspected normal path. This is a conditional submission
attempt, not proof of network transmission or server receipt.
An earlier alternate path tests a context's `+0x820` pointer and `+0xC == 7`
at raw `0x48FB40`. If both pass and its helpers return normally, raw
`0x498230` returns a nonzero local-buffer length; the caller then skips the
normal request construction. That return does not test the downstream
`0xBD3B20` call's result or prove delivery. Assertions and indirect effects
remain unresolved.
In raw `0x498230`, the serializer's `+0x1C` points to a local wrapper.
The reserve path at raw `0x12ED9B0` sets the serializer's cursor and base
to the wrapper's backing data, and the parser writes into that allocation.
Finalizer raw `0x12ED900` computes cursor minus base and resizes the wrapper.
On the selector-1 fragment path, raw `0xBD3D7B` calls `0x12CB8C0` to
assign the backing reference to a fragment wrapper; raw `0x12CC447–0x12CC453`
increments a nonnull owner's reference count. Fragments are queued through
raw `0xBE47C0`; this is shared-reference retention, not proof of a payload
copy or socket send. The indirect switch at `0xBD3C12` uses absolute VA
entries; selector 1 targets raw `0xBD3C3C`. Later processing and delivery
remain unknown.
On the inspected App constructor path, a WORD zero store clears App `+0xA45`
and an array initializer clears App DWORD `+0xA4C`. A later App-shaped
routine at raw `0x3087E0` sets `+0xA45` to 1 after an optional call gated by
both fields being zero. App initialization can pass `App+0xA48` to an
insertion path at raw `0x307F51`; through `0x310410` and `0x31D720`, the
empty-container insertion branch reaches `0x31E930`, which increments the
element's `+4` at `0x31E962–0x31E963`. Thus that conditional path can make
App DWORD `+0xA4C` nonzero. Its use as a container count is inferred;
whether insertion occurs before Login initialization, other writers and
runtime ordering remain unknown.
In the traced initialization path, conditional registry enumeration opens
the `Operator` subkey under a parent selected from App `+0xC54`, then queries
enumerated values. Successful type-1 (`REG_SZ`) results feed the map insertion
path. An exact key match reuses the existing payload and assigns the new
value without incrementing the count. The loop is bounded at 1,000 indices;
`ERROR_MORE_DATA` skips an index rather than retrying with a larger buffer.
The configuration predicate, registry contents and actual insertions remain
unobserved.
The predicate looks up `[Operator] ReadRegistryCache` through App `+0xA6C`,
not the map at `+0xA48`. A null lookup takes the caller's default of
proceeding toward registry enumeration. A nonnull value is converted with
a false fallback; empty or unrecognized text therefore skips enumeration.
The lookup consults a linked configuration object when the local section is
absent, not when the section exists but the key is missing. Runtime contents
remain unknown.

The shared submission routine at raw `0xBC43C0` validates a request, extracts
its route text, looks up or creates a per-route manager entry, and links the
request to that entry. Its creation helper copies the manager pointer, a
shared-text field from request `+0x10`, and a DWORD from request `+0x14` into
a `0x38`-byte tracker. This submission path does not inspect callback pair
`+0x50/+0x54`; delivery happens in the worker pump, not inline during
submission.

## Shared request worker and callback delivery

The manager pump `0xBC4550` visits its per-route entries and calls route
pump `0xBC3F80`. That pump visits workers and calls `0xBC2B30`. The worker
is WinHTTP-backed: the PE import descriptors identify IAT VA `0x1AC4CFC`
as `WINHTTP.dll!WinHttpOpenRequest`, called at raw `0xBC2DB7`, and
`0x1AC4D24` as `WINMM.dll!timeGetTime`.

At `0xBC2C81`, the worker reads request `+8`, subtracts 2, and uses an
unsigned bound check against 3. Its four-case table VA `0xFC44C0`
(raw `.text` `0xBC38C0`) contains absolute VAs of code blocks, which load
UTF-16 verb literals POST, PUT, DELETE, HEAD for types 2, 3, 4, 5.
All other values take GET, including type 1.
The chosen literal is pushed as `WinHttpOpenRequest`'s verb argument.
`ClientApiRequestNativeLayout.ResolveHttpMethod` reconstructs this mapping,
including the native default, without sending any request.

The bounded completion path is directly visible in instructions:

1. Worker `+0x1C` must hold a callback-context pointer. At `0xBC32B5` its
   request-handle DWORD at `+0` must be zero; otherwise the worker returns without delivery.
   The context is detached from worker `+0x1C` at `0xBC32BE` before later
   response handling; this path can also precede retry handling.
2. Completion `+0x18` holds a `0x20`-byte response object; response `+4`
   holds the associated request. The response reset at `0xBC11D0` clears
   `+4`, initializes result kind `+8` to 1 and status DWORD `+0x0C` to zero,
   clears its metadata tree at `+0x10/+0x14`, and resets text fields
   `+0x18/+0x1C`. Their complete semantic meanings remain unresolved.
3. After status handling, raw `0xBC37DF` adds `0x50` to the request pointer.
   `0xBC37E2` calls `0xBC4A80` to acquire a strong callback pair from the
   stored weak pair. Helper `0x327730` refuses a zero strong count at
   control block `+4` and uses compare-exchange to increment a live count.
   The request pair's control block retention at `+8` is therefore weak
   ownership, not a strong guarantee that the callback still exists.
4. If the acquired callback object is non-null, raw `0xBC37FC` invokes
   its virtual slot `+4`, pushing the response pointer as the argument.
   For Login's three wrappers, that slot is the already-verified
   `0x643380` owner/target trampoline. If acquisition fails, invocation is
   skipped; result/request cleanup still follows.
5. After invocation, the response's request is destroyed, response `+4`
   is zeroed, the response is returned to a worker-owned collection,
   the completion allocation is freed, and the acquired strong callback
   reference is released.

This establishes manager-to-wrapper-to-handler delivery for the attached
callbacks, with a live-owner gate. Completion signaling is now established
below; remaining untraced retry/error branches, thread affinity, and full wire representations
remain incomplete.

### WinHTTP completion signaling

The completion record is `0x1C` bytes. Its `+0` is a **live WinHTTP request
handle**, not a boolean state; `+0x14` is an internal result/error field
written by callback dispatch and worker-side error handling,
and `+0x18` is the response pointer. The worker allocates it at `0xBC2D10`,
associates the response at `0xBC2D47`, stores the `WinHttpOpenRequest`
handle at `0xBC2DEC`, and stores the completion in worker `+0x1C` at
`0xBC3280`.

Raw `0xBC31E9` calls imported `WinHttpSetStatusCallback` (IAT VA
`0x1AC4D0C`), passing callback VA `0xFC32E0`, notification mask
`0xFFFFFFFF`, and reserved zero. The actual OS callback is raw
`0xBC26E0`, a five-argument stdcall ending in `ret 0x14`; `0xBC1DA0`
is its internal status dispatcher, **not** the registered callback.
The completion pointer itself is pushed at `0xBC31F8` as the final
`dwContext` argument to `WinHttpSendRequest` (`0xBC3213`).
The worker stores the pointer in `+0x1C` afterward at `0xBC3280`, without
a visible check of the send call's return on that path. Callback timing and
the outcome of a synchronous send failure remain unobserved.

The callback loads that context and compares context `+0` to the incoming
handle. Status `0x800` (`WINHTTP_CALLBACK_STATUS_HANDLE_CLOSING`) sets
response result kind `+8` to 3 only when it was zero, then unconditionally
clears context `+0` at `0xBC2728`. This is the asynchronous zero writer
that makes the completion eligible for the previously traced worker gate.
When context byte `+0x11` is zero, the response/context remain for the worker;
when it is nonzero, the callback destroys the response and frees the context.
The flag transfers cleanup ownership during worker teardown as described below.

Other notifications are passed to dispatcher `0xBC1DA0` only while
context `+0x14` is zero. A zero dispatcher return leaves the handle open.
A nonzero return is retained at `+0x14`, assigns result kind 4 only if no
result was already assigned, and calls `WinHttpCloseHandle` at `0xBC2785`.
For `READ_COMPLETE` (`0x80000`) with zero data length, the dispatcher
assigns result kind 1 if still zero and returns 1. A `REQUEST_ERROR`
(`0x200000`) checks the status-info length against eight bytes and passes its
second DWORD through the error formatter returning a negative HRESULT. A
mismatched length invokes a diagnostic but continues reading that DWORD if
the diagnostic returns normally. Both terminal paths reach a handle-close
call; subsequent HANDLE_CLOSING and worker delivery depend on runtime
notifications and ownership. The numeric result kinds are not labeled as a full
success/error enum without tracing every producer.

A separate synchronous failure path closes an existing request handle and
explicitly clears context `+0` at `0xBC322E`; an open failure leaves the
initial zero untouched. Do not attribute every zero handle to an OS callback.

### Worker teardown and detached cleanup

Worker teardown `0xBC2890` loads its active completion at `+0x1C` and,
when nonnull, sets completion byte `+0x11` to 1 at `0xBC28CB`. Route
destructor `0xBC3B80` calls this teardown for each worker before freeing it.
The flag therefore hands active response/context destruction to the
HANDLE_CLOSING callback rather than a surviving worker delivery owner.

The route pump's idle-removal path also tears down workers, but it first
checks worker `+0x1C` and bypasses pruning when a completion is active.
Thus that observed pruning path does not detach an active context.

Teardown closes the separate handle at worker `+0x20` via
`WinHttpCloseHandle` at `0xBC28D7`, clears it, drains queued requests, and
destroys pooled responses. It does **not** visibly close the request handle
at completion `+0`. The native connection/session relationship of the
separate handle and OS child-handle closure behavior remain unproven here.
This establishes deferred memory cleanup ownership, not a complete
cancellation guarantee or proof that every detached request will close.

The optional binary-backed Startup checks compare the saved findings against
the executable's actual instructions, code-section jump tables, and translated
UTF-16 verb literals:

```powershell
dotnet run --project src\Startup\Checks\Startup.Checks.csproj -- --binary "D:\SteamLibrary\steamapps\common\Firefall\system\bin\FirefallClient.exe"
```

The executable is opened read-only and is not included in the reconstruction.
These checks target this analyzed build, not arbitrary client versions.

## Character refresh and outgoing message boundary

The character-refresh handler at `0x63C5F0` walks the record range described
by begin/end pointers at `this+0x9F4/+0x9F8`, using `0xD0`-byte records.
On the inspected cleanup path it calls `0x63DC70` per record, then resets
the end to the begin at `0x63C747–0x63C74F`. A later search selects a
record when its first two DWORDs match a parsed pair, or otherwise when
selected text matches record `+8` via `_stricmp`. It copies the selected
record's first two DWORDs to `this+0xA40/+0xA44`. This is a selected 64-bit pair; calling it
a character GUID is plausible from context but not proven by the copy alone.
The handler then makes an indirect call through an object vtable at `+0xAC`,
passing message ID `0x89` and a local message buffer, before callback cleanup.
At raw `0x63CEF2`, the receiver is loaded from global VA `0x1E002B8`
(translated .data raw `0x19FE6B8`, initially zero in the file). The call
pushes zero, the local buffer address, and `0x89`, then dispatches through
receiver vtable `+0xAC`. Other callers submit different message IDs through
the same global/slot. This identifies a shared runtime message endpoint,
not its concrete class. This is an indirect dispatch boundary, not proof of
asynchronous execution; the caller does not directly enqueue an app mode in
the traced body, but the unknown target's effects remain unresolved.

## Zone-list decoding and selection

The handler `0x63D270` returns immediately when signed Login `+0xA48` is
less than 3. Otherwise it parses response text `+0x1C`, selects JSON member
`zone_list`, and decodes a vector of 24-byte records via `0x646500` and
record decoder `0x635BE0`. Correctly translated literals establish:

| Record offset | JSON field | Native value |
| ---: | --- | --- |
| `+0` | `zone_id` | Low 32 bits of `strtoull` conversion |
| `+4` | `zone_name` | Shared text |
| `+8` | `protocol_version` | Low 16 bits of `strtoull` conversion |
| `+0x0C` | `build` | Shared text |
| `+0x10` | `matrix_url` | Shared text |
| `+0x14` | `players` | Low 16 bits of `strtoull` conversion |

The numeric decoder passes base zero and maps tokens whose first byte is `-`
to zero; leading whitespace instead enters `strtoull`. This records native
behavior, not a recommended JSON validation policy;
the C# selector accepts already-decoded values and does not reproduce parsing.

Only records with `protocol_version == 0x4C5F` and `players != 0` survive.
Rejected records are replaced by the last record, the tail is cleaned, and a
local end pointer is lowered; surviving order is **not** a stable filter. This order matters because
selection uses `rand() % candidateCount`. The count's JSON name is proven,
but the filter does not establish whether it counts current players, capacity,
or something else.

Login text member `+0xA20` serves as the selection filter before the handler
and is overwritten with the selected record's **matrix_url** (`+0x10`),
not the zone name or zone ID. If `_stricmp(filter, "random") == 0`, selection
uses all surviving records; otherwise it randomly selects among records
whose zone ID passes `0x63D160`. That helper performs a zone-ID lookup;
a missing lookup returns false before the text checks. Otherwise it checks
table-derived text, localized text, then a category-derived fallback. Exact
table types and category meanings remain unresolved.

For that fallback, raw `0x63D227–0x63D253` reads byte `+0x2A` and uses
the pointer table at VA `0x1DFF754` for values 0–4; higher values select
literal `invalid`. The file-image table entries, in order, point to
`TestZone`, `OpenWorld`, `Adventure`, `Holmgang`, and `OpenWorldPvP` (table
raw `0x19FDB54`). The selected text is passed to the matcher, not returned
as the result. The table is writable; its live contents and the categories'
semantics are not established by these initial bytes.

The string matcher searches case-insensitively through native helper
`0x12B9D60`, using CRT `tolower`, then requires the **first** occurrence to
start at the filter's beginning or after `;`, and end at string end or
before `;`. It does not retry a later occurrence if the first occurrence
fails these boundaries. A generic `Split(';').Contains(...)` reconstruction
would therefore change native behavior.

If no candidate matches, the handler logs the failure, clears Login
`+0xA20`, and still increments `+0xA48`. Selection also increments that
state. `LoginZoneListSelection.cs` reconstructs signed-state deferral,
swap-removal, candidate sampling, destination assignment, and explicit
failure outcomes. It accepts a caller-supplied zone matcher and random sample
because SDB/localization lookup, CRT locale, and global PRNG state are not
reconstructed. Its matcher should be a pure decision; it does not reproduce
the native helper's two-pass invocation count or reference-counted ownership.

## Selected-character connection preparation

Auto-login state 5 in `0x63E390` targets raw `0x63E890`. It validates the
selected pair at Login `+0xA40/+0xA44`, searches the `0xD0`-stride character
records for a matching first two DWORDs, then calls `0x63EB50` on the record
and `0x63EE30` on its property map at `record+0xC8`. This is a concrete
post-selection path, not proof of a completed World-mode transition. A
rejected selected pair returns without changing `+0xA48`; the store of
`-1` at `0x63E954` belongs to the separate state-7 case.

The preparation routine `0x63EE30` reads property keys `name`, `is_dev`,
`race`, and `gender`. An empty name logs `SetupCharacter : empty name` and
returns false. The observed `is_dev` conversion tests only the first
character for `1`, `t`, or `T`. Race/gender go through separate converters
and logging/default paths; their enum meanings remain untraced. The method
resets the existing Login `+0x1C` connection object or allocates a
`0xBB0`-byte object through constructor `0x48ED50`, then copies a packed
configuration containing context, shared name, race/gender codes, and the
development byte into it via `0x490390`.

When preparation succeeds, the state-5 branch calls `0x63F230`. That routine
uses `Development/MatrixOverride` and the selected `matrix_url` at Login
`+0xA20` as observed override sources for the connection destination.
It validates nonempty destinations with shared host/port helpers and refuses
when connection-object unsigned state DWORD `+0x0C` is at least 2, logging
`Matrix is already connected / connecting`. On the permitted path it calls
`0x494CA0` on the Login-owned connection object with the retained destination
text and returns success.
The state-5 caller does not test that result: it increments `+0xA48` after
the call regardless, so the increment does not prove a connection started.
Its argument is data VA `0x1E66BEC`, whose runtime meaning remains unknown.

Although `0x494CA0` has a preexisting message-24-oriented name in the IDB,
this call must not be described as an immediate message-24 send:
the preceding state gate allows only state <2, and on that branch
`0x494CA0` resets connection state, sets it to 2, retains the supplied text
when nonempty, and calls `0x494E30`. Empty text does not clear an older
preference. Its message-24 descriptor branch is instead for states
6/7. The oracle-ticket request and its callback/transport-open boundary are now
documented in [`MatrixConnection.md`](MatrixConnection.md). The app-mode
transition remains unresolved.

## UI preload route into the Matrix connection

The installed UI has a second, script-driven route into the same native
connection path. `ZoneSelection.lua::JoinWorld` emits `MY_PRELOAD_EVENT` with
`dev_matrix_url=zone.matrix_url` and the selected character's `guid`, `name`,
`is_dev`, `race`, and `gender`. The matrix URL can be `nil` in the PvE
matchmaking branch, which constructs `zone` with `matrix_url=nil`.
`LoginPreloadScreen.xml` binds the event to `OnPreload`. After its configured
timer, `LoginPreloadScreen.lua::OnPreload` checks
`System.GetCredentialsInfo()` and, when credentials remain available, calls
`System.SetupCharacter(arg)` followed by
`System.StartInstanceConnection(arg.dev_matrix_url)`. Source paths, hashes,
and sizes are recorded in [`MatrixConnection.md`](MatrixConnection.md).

The native System API registration routine at `0x6429E0` registers
`SetupCharacter` at raw `0x642DF7` and `StartInstanceConnection` at raw
`0x642E47`. Their name VAs are `0x1B63184` and `0x1B63194`; the registered
thunks at VAs `0xA46A60` and `0xA46A70` map to raw `0x645E60` and `0x645E70`.
Those thunks tail-jump to `0x641950` and `0x641C50`, respectively.
`0x641950` parses the character table and calls
`Login_PrepareSelectedCharacterConnection` (`0x63EE30`); the observed keys
are `name`, `is_dev`, `race`, and `gender`. `0x641C50` converts a nil or empty
Lua argument to empty shared text through `0x2FCC90`, then passes it to
`Login_ValidateMatrixDestinationAndBegin` (`0x63F230`). Destination selection
prefers a nonempty Login `+0xA20` URL over `Development/MatrixOverride`; either
nonempty value replaces the Lua argument. `LoginMatrixDestinationSelection.cs`
models that source precedence. If all three are empty, the validator allows
the empty-destination branch when the connection object exists and its state
is below 2, and calls
`MatrixConnection_BeginConnection` (`0x494CA0`) on the Login-owned object at
`Login+0x1C`, without host/port validation for an absent URL. This reaches the
state-2 oracle-ticket path described in
[`MatrixConnection.md`](MatrixConnectionTransport.md#oracle-ticket-request).

An empty argument does not necessarily clear an older preference: the begin
routine updates connection `+0xBA0` only for nonempty input, and the oracle
request includes `matrix` only when `+0xBA0` is nonempty. When `SetupCharacter`
reuses the existing connection, reset routine `0x490090` resets connection
state and destroys its socket but has no observed direct store to `+0xBA0`;
the following character-metadata setter `0x490390` writes fields around
`+0x848..+0x85C`.
Therefore an earlier preferred matrix URL can survive this reset and still be
sent on the nil-input path. On the new-object path, callsite `0x63F0EE`
invokes constructor `0x48ED50`, which initializes `+0xBA0` to zero at raw
`0x48F0F9`. Thus a fresh connection with no Lua URL, Login selection, or
development override begins without a stored Matrix preference.

This confirms the UI-to-Matrix connection initiation path, not a completed
server handshake or a transition to `tfWorld`. It also does not resolve which
dynamic UI event name, if any, corresponds to native message ID `0x145`.

## Pending app-mode queue

The application queue helper at raw `0x30DEB0` (`AppMode_EnqueuePendingModeRequest`)
copies a two-DWORD request: mode ID at pair offset `+0` and payload at `+4`.
Its queue storage is at application object `+0xB84`, with queue head/index at
`+0xB90` and count at `+0xB94`. The dispatcher at `0x30D850` confirms this
mapping. A special branch handles mode 1 when an object flag is set instead
of following the ordinary pending-queue insertion path. The branch requires
App byte `+0x0C` nonzero and the request's first DWORD
equal to 1 (`0x30DEDA–0x30DEEA`); otherwise the ordinary path calls
`0x315060` at `0x30E045`. The special path calls `0x30BFE0` and may call
`0x2FD860` before returning, rather than joining that insertion.

| Mode ID | Constructed mode |
|---:|---|
| `1` | `tfLogin` (`0x6365B0`) |
| `2` | `tfWorld` (`0x64AE40`) |
| `3` | `tfLookingGlass` (`0x65A190`) |

The helper at raw `0x30D590` (`AppMode_QueueLookingGlassMode`) can attempt
to enqueue `{3,0}` and copy the caller's `0x34`-byte request-context region
to application `+0x9F0`. The `tfLookingGlass` constructor copies that region to mode `+0x18`,
preserving shared-text references at context `+0x14` and `+0x1C`; the other
context fields are opaque. `tfLogin` Update (`0x6385C0`, vtable slot `+0x0C`)
also has a direct World-mode request path in its switch default branch
(`0x638AB3`), reached when the unsigned selector is greater than 4. When
the DWORD stored at VA `0x1E5CAA4` points to an object whose byte `+0x40` is
zero, branch `0x638AC6` reaches `0x638B89`, which builds `{2,0}` and calls the
pending-mode queue at `0x638BAF`; mode ID 2 constructs `tfWorld`. If that guard
byte is nonzero, this default-branch path can instead request LookingGlass
mode 3 through `0x30D590`. Before that call, two object bytes independently
skip their respective indirect slot `+0x88` calls when equal to 1
(`0x638AD1–0x638B14`); both paths rejoin before the mode-3 helper, assuming
intervening calls return normally. A zero helper result selects the
diagnostic at `0x638B64`, and both paths then proceed to cleanup.
`Login_StartAutoLogin` is on a separate Update
control-flow path at `0x638BCD`/`0x638C12`, not an outcome of the guard-set
default branch. The guard's writer and the producer of selector values greater
than 4 remain unresolved.

The mode-3 helper itself has seven observed direct caller functions, including
the Login state routine at `0x63E390` (call at `0x63E853`), replay-reader
request paths at `0x65D400`, `0x6AE3E0`, and `0x6AF120`, plus the text-and-pair
request utility at `0x306050`. The helper attempts to queue only when App
`+0xB80` is not 3; its return does not prove queue acceptance. Some callers
invoke the reader setup directly when LookingGlass is already active and
request mode 3 otherwise. This confirms
that the disabled `GoLookingGlass` UI binding is not the only native route
that can request LookingGlass; it does not identify all external entry
conditions or establish a Login-response-to-queue transition.

The `0x63E853` call is in auto-login state 2. It requires `Login+0xA1C`
empty, byte `+0xA38` nonzero, a nonempty local value, and App mode
`+0xB80` different from 3. It passes the App pointer and an initialized
local context; the caller does not test the helper's return. The meanings of
the byte and local value, runtime reachability, and queue acceptance remain
unresolved.
In the adjacent nonzero-AL branch at `0x63E6AC`, the DWORD at VA
`0x1E4B210` is compared signed with 4: values greater than 4 skip
`0x12C2030`, while other values call it before rejoining cleanup
(`0x63E6B0–0x63E6D1`). This is not a gate on the `0x63E853` call, which
lies on the zero-AL branch. The DWORD's meaning and runtime value are unknown.

Neither `Login_HandleLoginResponse` nor `Login_HandleCharacterRefreshResponse`
has a direct call edge to this queue path. The default-update mode-2 request is
therefore a verified `tfWorld` request mechanism, not proof that successful
login or message `0x145` caused it. Response callback registration/dispatch is
known, but the branch that completes character selection remains unresolved.

Auto-login settings are read from `autologin-*` command-line entries, with
`AutoLogin/*` configuration fallbacks. Observed setting names are `MaxTimes`,
`Account`, `SavedPassword`, `CharacterName`, `DevMatrixAddress`,
`SpectatorMode`, `SpectatorDirectorControl`, `SpectatorTargetGuid`, and
`RandomReplay`. A queued request builds `%s/api/v2/accounts/login` using
`clientapi_host`; it reports an already-pending request or queue failure.
Steam, Youxi, and 369 ticket branches are present, but their wire formats are
not reconstructed.

Shutdown requests input removal, releases the owner/reference objects, destroys
the zone object, restores two cvars through a virtual setter, and performs
application cleanup calls. The C# snapshot in
`src\Startup\LoginModeNativeLayout.cs` records addresses, object offsets,
action names, response-handler keys, and auto-login setting names; it does not
send login requests or parse network responses.

## Unknowns

- The behavior of the other 16 `tfLogin` vtable slots.
- Remaining untraced worker retry/error branches, thread affinity, guarantees that detached
  request handles close on teardown, and the ticket protocols.
- The background-zone table layout and the `Development/InstallDir` key
  semantics.
- The exact names of cvars at VA `0x1E742C0` and `0x1E7E9D0`.
- Whether raw `0x159D3C8` is `_purecall` and raw `0x159DC30` is `_allmul`.
- The full transition from Login to World mode; the callback-to-queue connection
  and the meaning of the optional mode-3 text are not established.
