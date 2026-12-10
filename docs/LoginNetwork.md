# Login / network notes (round 12)

## November 4 continuation pointers

The latest active-sample evidence is indexed in `Handoff.md`. It distinguishes
signing readiness from request-manager admission: one Login caller ignores
signing-preparation failure, while the selected auto-login path reestablishes
readiness before queuing but ignores the queue result. Normal startup already
enabled the manager, so conditional rejection alone is not a demonstrated
startup failure. GUI logout's event 83 is distinct from application shutdown's
HTTP pump/drain and final network release.

The globalization path now resolves `Config.ForceLanguage`, selector
validation/availability, and updates to console variable `SavedLanguage`.
That variable qualifies for `settings.con` export; `eng.autoSaveConfig`
defaults to zero, so export capability is not unconditional persistence.
Shutdown conditionally invokes the exporter; the normal inspected application
initialization explicitly sets descriptor byte `+0x11`, enabling its autosave
command despite the registration default zero. Later variable state and
file-operation success still govern actual persistence.
The writer defaults to `<captured-CWD>\localassets\settings.con` unless
startup overrides its write prefix.
The inspected normal app descriptor leaves that override null;
`Development.InstallDir` populates a distinct field, not the write prefix.
Final open failure logs and returns false; short writes instead invoke a
diagnostic and report success if it returns.
The read path independently resolves the same default physical prefix.
`eng.autoSaveConfigName` defaults to `settings`; initialization attempts
configuration load/console processing twice, around intervening --cmd and
debug-menu initialization. Each pass rereads the basename. A leading `!`
on the already-prefixed path bypasses root-list searching, not prefixing.
`Development.InstallDir` instead expands `%INSTALLDIR%` in virtual-texture
locations; their index files use `_idx` and data files decimal level suffixes.
No actual file writes were performed during this investigation.

The provider global at VA `0x1E00100` is wrapper VA `0x1E000F0 + 0x10`;
assignment raw `0x312799` / VA `0x713399` stores the `0x24`-byte
`tfGlobalizationManager` there. Constructor raw `0x38FC50` (VA `0x790850`)
installs its RTTI-identified vtable. Slot zero targets raw `0x3906F0` and
leads through `0x3909C0` to lookup `0x6A8AB0`.
Primary localization lookup `0x6A6B00` searches records at VA `0x1E55E48`,
count VA `0x1E55E4C`, stride `0x1C`, using the unsigned key at record `+0x18`.
Optional remapping uses pointer/count VAs `0x1E55DD8/0x1E55DDC` only when the
flag low byte is zero; each 8-byte record contains the original ID at `+4`
and replacement ID at `+0`.
In wrapper `0x3909C0`, the flag comes from caller-object byte `+0x13`
(`0x3909C9–0x3909E8`). The helper's nonzero branch bypasses remapping but
still calls the primary lookup with the original ID; the zero branch
substitutes the candidate's `+0` only after its bounded search accepts it
(`0x6A8BEE–0x6A8C23`). Specifically, the returned pointer must differ from
the computed end and the input ID must be unsigned-greater-than-or-equal to
the candidate's `+4`. The search at `0x6A9FC0` acts as a lower-bound search;
only if keys are ascending does that gate imply equality and preserve the
original ID for a missing key. Ordering, the flag's semantic meaning and
runtime values remain unknown.
When the flag is zero and remap count is zero, the computed base and end
are equal. Search `0x6A9FC0` returns the base without examining a row, and
the caller passes the original ID to `0x6A6B00`
(`0x6A8BF3–0x6A8C23`, `0x6A9FC9–0x6A9FD0`, `0x6AA005–0x6AA00A`).
This empty-table case does not depend on key ordering.

At raw `0x390F20`, the result of `0x3914F0` gates the call to wrapper
`0x3909C0`: nonzero is forwarded to the wrapper, while zero instead calls
`0x3915F0` with the destination and returns that destination. The latter
passes immediate VA `0x1B3FDB9` to `0x2ED250` (raw `0x3915F6–0x391605`);
the file byte at that VA is zero. Within `0x3914F0`, a null `0x391680`
result or null first pointer produces zero; otherwise the returned value is
the pointed object's `+4` field (`0x39155B–0x391571`, `0x3915D0`).
Other causes of zero and the helper's effects remain unresolved; this is
static control flow, not an observed lookup.

Manager `+4` supplies the selector at raw `0x3909D9`. The table at VA
`0x1DE0868` maps selectors `0..5` to `en/ko/de/fr/zh/ru`, respectively, and
text-pointer offsets `+0x10/+0xC/+0/+4/+0x14/+8`. Null or empty selected text
falls back to English at raw `0x6A8C6F..0x6A8C84`; out-of-range selectors also
select English. A missing ID sets `*out=0` and returns false; a found record
returns true even when its English fallback is null/empty. The numeric setter
accepts only values `<=5` that pass availability checks (English, German,
French, Chinese; Korean is unavailable, Russian requires
`Globalization.RussianEnabled`, default false). The case-sensitive string
mapper at `0x10DB480` maps unknown strings to English before validation, while
invalid numeric selectors leave state unchanged. `Config.ForceLanguage` is
read at raw `0x307153`; its presence selects the string setter, otherwise the
numeric config value is used only when `<=5`.

Another consumer, raw `0x669090`, iterates `0x2C`-byte candidate records and
compares each candidate's primary-row `+0x10` text with the string at its
input object's `+0`. A missing row uses an empty string; only bytewise
equality reaches the candidate's `+0x24` gate helper `0x777400`
(`0x6690D1–0x66919C`). A text mismatch advances to the next candidate,
but a matching candidate whose helper returns zero immediately returns
`AL=0` instead of trying later candidates (`0x669162–0x66919C`). If that
helper returns nonzero, a separate `0x6A6B00`
lookup uses the other input's `+8` ID, and a found row's `+0x10` text is
copied through the destination at input `+4` (`0x66919E–0x6691FF`); empty
or null text instead takes the helper path at `0x669200`. Both accesses use
the field mapped to English above, with no selector-dependent offset in
this body. Purpose, row ordering, extractor output validity, gate semantics,
and runtime display remain unestablished.
Within `0x777400`, after an earlier call, `0x327890` receives a pointer to
the saved candidate `+0x24` value. A null result, or a zero DWORD at that
result, takes the `AL=0` return (`0x777414–0x777431`,
`0x777779–0x777781`). This identifies two local false paths, not all
possible false causes or the effects of the earlier call.

The active sample identity was rechecked after a prior hash transcription
error; its SHA-256 is
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
Reset routine raw `0x330300` directly zeros
both localization/remap pointer-context-count triples before holder
destruction on inspected normal paths:

| Triple (context/rows/count VAs) | Rows clear | Context clear | Count clear |
|---|---:|---:|---:|
| Remap, VAs `0x1E55DD4/0x1E55DD8/0x1E55DDC` | `0x330346` | `0x330350` | `0x33035A` |
| Primary, VAs `0x1E55E44/0x1E55E48/0x1E55E4C` | `0x330495` | `0x33049F` | `0x3304A9` |

The reset is reached indirectly through table raw `0x186097C`, slot `+8`
(bytes `00 0F 73 00`), which resolves to VA `0x730F00` / raw `0x330300`;
raw `0x1312065` calls that slot. Success callback `0x32C070` later rebinds the
triples. Exception and concurrent-reader behavior remain unestablished.
Helper `0x6AA040` assumes primary rows sorted by unsigned key `+0x18` with
stride `0x1C`; it performs a lower-bound search and neither sorts nor validates
them. Equality at `0x6AA082–0x6AA097` keeps the lower half rather than
returning the midpoint. For a valid range sorted in nondecreasing unsigned
order, this selects the first duplicate when a key repeats; runtime ordering
and duplicate contents are unknown. The caller rejects the end pointer and otherwise accepts only when its
unsigned requested key is at least the candidate key; with sorted rows that
means equality. Binding at `0x32C457–0x32C481` obtains the rows and count via
metadata key `0x97DFAFF9` and helper `0x1310670`, which looks up a holder and
returns its payload pointer and count, not a row ordering check. The ordering
contract remains unresolved.

For table hash `0x97DFAFF9`, the pinned compiled catalog entry at VA
`0x1DDDC5C` (raw `0x19DC05C`) specifies stride `0x1C`, seven field
descriptors, and a type-3 field at `+0x18`. The table-matching path calls
row mapper `0x1311BD0` at `0x1310E9E`. Its identical-layout path retains
source row storage; the conversion path uses the same row index for source
and destination (`0x1311E1B–0x1311E26`). This entry's optional table
postprocessor pointer at `+0x20` is zero. No row-key sort or monotonicity
check was identified in this bounded path; converted field values, loaded
row contents, and any ordering imposed by an upstream producer remain
unverified.

The upstream decoded-block parser compares a table offset against the prior
offset at `0x1310D4E–0x1310D51`; a lower offset calls a helper before control
continues if that call returns. This compares table offsets, not row keys at
`+0x18`, and does not establish a sorted localization table.

On the successful decoded-block load path, `0x131046F` parses using the
loader object and `0x13104B7–0x13104BB` invokes its slot `+4`. The documented
localization object's initial table selects `0x32C070`; the mapper inserts
result holders by table hash into that same object's tree at `+0x34`
(`0x1311CA1–0x1311CC6`), which `0x1310670` searches. Thus, conditional on
the initial callback table and a matching holder, that callback publishes the
mapper's rows/count to the globals consumed by `0x6A6B00`. An alternate
setter at `0x740450` also writes the primary triple. Its body copies its
three stack arguments directly to those globals and returns without sorting
or inspecting rows (`0x740453–0x74046C`). A byte-pattern scan for `E8/E9`
relative targets within `.text` found no candidate targeting the setter,
and a whole-file search found no literal for its PE VA `0xB41050`. These
bounded searches do not exclude indirect or computed callers; its inputs,
callers and actual runtime use remain unresolved. The catalog entry's row initializer at
`0x7403F0` zeros fields through `+0x14`, not the key at `+0x18`; its
postprocessor and teardown slots are zero. None of this establishes runtime
contents or key ordering.

## Observed
- `0x304F30` (thiscall, this=App) is the `firefall://` URI handler. Prefix cached from string `firefall://`. Non-matching URIs go to `0x306050` (looking-glass queue). Matching paths tested in order: `matches/`, `replays/`, `adventure/`, `devspectate/`, `devjoingame/`, `operator/` (remainder validated by `0x2FCD00`; empty -> log `URI missing operator host`; else stored at App+0x2900). Unmatched -> `0x3054F9`. Query `?k=v&k=v` parsed into a map first.
- User agent `firefall/%s (%s)` has one xref: `0xCBCA50` (Awesomium WebCore init), formatted with `prod-1962` (string at VA 0x1C15EAC) and `byte_1E4AC90`. Only the embedded browser is proven to use it.
- Oracle ticket: `0x494E30` (callers `0x494CA0` BeginConnection, `0x495460`) posts `%s/api/v1/oracle/ticket`; response parsed at `0x4956C0` (`matrix_url`, `ticket`). Login zone record JSON decoded at `0x635BE0`. Details: MatrixConnection.md.
- Session-ticket header names and error strings exist (X-*-Session-Ticket; hotfix/vtex/AssetStream dl.firefall.com URLs) but were not xref-traced.
- imports_query for winhttp/wininet/WSAStartup returned no hits (scope: import-name filter only). The raw-image IDB's empty enumeration does not establish dynamic resolution; absolute `dword_1AC*` operands must be mapped as PE VAs before inspecting their IAT slots.

## Interpreted
- Matrix transport is UDP/IOCP per MatrixConnection.md; the HTTP oracle request is the only HTTP step in login.

## Unresolved
- HTTP client implementation behind the oracle POST, hosts/ports/config keys beyond `matrix_url`, the Matrix->World transition beyond EnterZone (MatrixConnection.md), bodies of `0x3054F9` and `0x306050`.

# Round 13: networking layers

## Observed
- `imports`/`imports_query` return zero rows for all modules in this raw-image IDB. This is an IDA enumeration limitation, not evidence that the PE import directory is empty or that application code dynamically resolves these pointers. The November 4 [handoff correction](Handoff-Archive-05.md#cryptoapi-imports-correct-the-raw-address-interpretation) independently verifies ordinary ADVAPI32 imports through the PE descriptors. Strings do exist: `WSAStartup failed.`, `(Windows)WSAStartup failed with error!`, `WinHttpWriteData`, `WinHttpReceiveResponse`, `WinHttpAddRequestHeaders`, `WINHTTP_CALLBACK_STATUS_*`. I did not search for libcurl strings beyond `curl_easy|libcurl` (no hits in the first 20 matches, which were all WinHTTP/WSA; scope: that page only).
- `0xBBD110` (called from ClientApplicationInitialize at 0x307208 and from 0xE9BE03): ref-counted network-subsystem init (this+8 refcount). On first use it calls a resolved `WSAStartup(0x202)`-shaped pointer (dword_1AC4DA8(514,buf); `WSAStartup failed.` string 0x1BB4C70 is its error log), then a resolved call `(−1,0,0,1)` stored at this+0xDC (matches CreateIoCompletionPort; consistent with the IOCP receive dispatch in MatrixConnection.md), builds a 0x28-byte object (`0xBC4190`) at this+0xA0, derives a 32-bit id from a resolved pointer calls, and logs. Failure path runs `0xBBD570` with 3000.
- `ClientApi_DispatchWinHttpStatus` (0xBC1DA0) is the only xref of `WinHttpWriteData` string; its sole caller is `ClientApi_WinHttpStatusCallback` (0xBC26E0), which has no code xref (callback pointer registered indirectly). So WinHTTP is the ClientApi HTTP layer, distinct from the Matrix UDP transport.
- `0x494CA0` MatrixConnection_BeginConnection: if state==2 does nothing; state 6/7 builds a message-24 descriptor and sends via `0x498350`; otherwise runs `0x490050`, sets state=2, stores the text arg at this+2976 unless `0x2FCD00` says it is empty-ish, and calls `0x494E30`.
- `0x306050` AppMode_TryQueueLookingGlassRequest(this, text, int64* ids, flag): wraps text; if registry entry `replay_autoselect` exists text is replaced by `0x3813A0` result; if non-empty it fills a descriptor (id pair, flags 4 or 0x14, |8 when `replay_autocontrol` entry exists) and calls `AppMode_QueueLookingGlassMode` (0x30D590). Returns 0 on empty text.

## Interpreted
- Oracle ticket HTTP rides ClientApi/WinHTTP; Matrix game traffic rides WSA + IOCP UDP.

## Unresolved
- Registration of `0xBC26E0` as the WinHTTP callback; the headers set by `0x494E30` (not re-decompiled; see MatrixConnection.md); body of `0x3054F9`; libcurl absence beyond the scope above.

# Round 14: oracle request, WinHTTP callback registration, URI default branch

## Observed
- Strings in the earlier `asc_*` IDA labels were junk; decoding at VA-0x401400 gives: `clientapi_host` (0x1B520A8; host key looked up via `0x322CB0(App, this, key)`), `Keep-Alive`/`Connection`, `application/json`, `ver`, `%s/api/v1/oracle/ticket`, `Unable to resolve oracle URL %s`, `Oracle URL [%s] not configured for HTTPS (request must be secure)`, `Oracle auth not available (was cleared?)`, `Accept-Language`, `OS-Language`, `?`, `build`, `matrix`, `squad`, `platoon`, `group`, `Querying Oracle at '%s' with character 0x%016llx`.
- `0x494E30` requires state 2 and in-flight flag this+0x1C clear. Needs App+0xA28 (2600) object with a flag at +52 set (else text `Oracle auth not available` into this+16 and state=1). Resolves the oracle host from config key `clientapi_host`, formats `%s/api/v1/oracle/ticket` (a request object of 0x78 bytes from `0x3233B0`; URL accepted by `0xBCE800`, HTTPS required: on failure state=1 with an error text at this+16). It then sets method type 2 (POST), copies this+0xB98 auth blob (`0x498680` from this+2968), adds `Connection: Keep-Alive` style header and `application/json` content-type, a timeout from this+0x18 when >0, writes a JSON body beginning with `ver`, (snprintf at `dword_1AC4870` into a 127-byte buffer) then fields through `0x49B050` (character id/`build`, session text this+2976 when non-empty, and chat `squad`/`platoon`/`group` when a current chat exists), adds Accept-Language/OS-Language headers, then submits via `0x49AEF0`; success sets this+0x1C=1. No Matrix UDP host/port is chosen here: they come from the oracle response (`matrix_url`/`ticket`, `0x4956C0`).
- The suffix is formatted onto the resolved host text **before** URL parsing
  (`0x494EFB–0x494F06`, `0x494FEC–0x495005`). The parser separates the
  path at its first slash, then splits that path at `?`
  (`0xBCE8AB–0xBCE8C0`, `0xBCE95C–0xBCE983`); the request-path helper
  combines nonempty query text using `%s?%s` (`0xBCE150–0xBCE19C`). Thus,
  for example, a hypothetical host value `https://example.test/base?token=a`
  places the appended `/api/v1/oracle/ticket` after the `?`, in the query
  rather than the parsed path. Actual configuration, network submission,
  and final wire encoding remain unobserved.
- The optional chat member is written only if the current object exists,
  its `+0x118` is nonzero, its `+0x10C..+0x110` 104-byte record range has
  more than one entry, and the collected vector is nonempty
  (`0x495271–0x4952CB`, `0x48C2B0–0x48C2DE`). Type 1 selects `squad`,
  type 3 selects `platoon`, and other types select `group`
  (`0x4952CD–0x495306`). Collector `0x6E5360` takes each record's first
  two DWORDs; when a pair matches object `+0x120/+0x124` and the vector is
  nonempty, it appends the previous first pair and replaces that first pair
  with the match (`0x6E53D1–0x6E543A`, `0x34F750`). The JSON writer emits
  the pairs as unsigned decimal 64-bit numbers in an array, with comma-space
  separators (`0x49A27E–0x49A314`, `0x49A351–0x49A35F`).
  One conditional update to this same current-chat collection starts at
  `0x4CF804–0x4CF828`. On the branch where descriptor `+0x40` is empty,
  the pairs at `+0x28/+0x58` match, and `+0x58` matches chat `+0x120/+0x124`,
  `0x6E6A10` traverses 16-byte entries
  from descriptor `+0x48` and places their first two DWORDs into newly
  constructed records (`0x6E7178–0x6E731E`). Entry byte `+0x0C == 0x11`
  also selects its pair for chat `+0x120/+0x124`; the new collection is
  swapped into chat `+0x10C..+0x114` (`0x6E725D–0x6E7271`,
  `0x6E75BA–0x6E75EA`). Intervening updates can change these values.
  Multiple entries with byte `0x11` overwrite that pair in iteration order,
  so the last selects it; if none match, this loop leaves the prior pair
  unchanged (`0x6E725D–0x6E7271`, `0x6E731E`). If the replacement vector
  is empty, the subsequent `0x6F4D40` path clears chat `+0x118` and
  `+0x120/+0x124`, dispatches event 263, and conditionally dispatches
  event 224 when chat byte `+0x1C8` was set
  (`0x6E75EE–0x6E75FE`, `0x6F4DCD–0x6F4E70`).
  The descriptor's conditional secondary selector `0xA9` parser is documented
  in `MatrixSecondaryGameProtocol.md`; live routing, field semantics, actual
  request values, and server acceptance are unknown.
- `ClientApi_PumpRequestWorker` (`0xBC2B30`) registers `ClientApi_WinHttpStatusCallback` (`0xBC26E0`) with `WinHttpSetStatusCallback(session, callback, 0xFFFFFFFF, 0)` at `0xBC31E9`. The original sample's IAT slot `0x1AC4D0C` resolves to `WINHTTP.dll!WinHttpSetStatusCallback`. It then passes the 0x1C-byte worker context as `dwContext` to `WinHttpSendRequest` at `0xBC31F8/0xBC3213`; IAT slot `0x1AC4D10` resolves to `WINHTTP.dll!WinHttpSendRequest`.
- `ClientApi_WinHttpStatusCallback` (`0xBC26E0`) asserts the callback handle matches the handle stored in its context. Status `0x800` (`WINHTTP_CALLBACK_STATUS_HANDLE_CLOSING`) sets response kind at `[context+0x18]+8` to 3 only if it was unset, clears the context handle, and conditionally releases/clears context `+0x18` when context byte `+0x11` is set. Other statuses are dispatched only while context `+0x14` is zero. A nonzero dispatcher result is stored there if still empty, sets that response kind to 4 only if unset, and closes the WinHTTP handle via `WinHttpCloseHandle`. Remaining status handling and response-kind meanings are still incomplete.
- `ClientApi_DispatchWinHttpStatus` (`0xBC1DA0`) handles `WRITE_COMPLETE` (`0x100000`) by advancing its upload count and request progress, then calling `WinHttpReceiveResponse` once the upload is complete. `HEADERS_AVAILABLE` (`0x20000`) queries the numeric HTTP status and raw headers, inserts parsed header pairs into response `+0x10`, then calls `WinHttpQueryDataAvailable`. `DATA_AVAILABLE` (`0x40000`) reserves response-body capacity and starts `WinHttpReadData`; `READ_COMPLETE` (`0x80000`) appends received bytes to response text `+0x1C` and queries for more data, or marks observed response kind 1 and terminates on zero bytes. `REQUEST_ERROR` (`0x200000`) is an eight-byte async result; `SECURE_FAILURE` (`0x10000`) reports the security flags, and `REDIRECT` (`0x4000`) has a separate path. These status values are modeled as callback notifications, not a complete response-kind enum.
- The request URL parser stores scheme, host, port, path, and query at request offsets `+0x0C`, `+0x10`, `+0x14`, `+0x18`, and `+0x1C`; it lowercases the stored host through imported `tolower`. On `REDIRECT` (`0x4000`), the dispatcher cracks the new URL but compares only its host text with the stored host using imported `_stricmp` (IAT slot `0x1AC48A8`). Thus scheme- or port-only changes do not trigger this host-change condition. When the request header count at `+0x24` is nonzero, the callback's one-shot replay flag is clear, and the host comparison is unequal, it traverses the stored headers and calls `WinHttpAddRequestHeaders` with `0x80000000` (`WINHTTP_ADDREQ_FLAG_REPLACE`), then sets context byte `+0x10`.
- `ClientApiResponse_Ctor` (`0x3845D0`) initializes a 0x20-byte response object through `ClientApiResponse_Reset` (`0xBC11D0`). Reset sets `+4=0`, `+8=1`, and `+0xC=0`, initializes the tree sentinel at `+0x10`, clears `+0x14`, and empties shared-text slots at `+0x18/+0x1C`. The destructor `0x3844B0` releases those shared-text slots and destroys the tree through `0x326EF0`; status processing uses the tree at `+0x10` for response headers. `ClientApi_PumpRequestWorker` later sets `+4` to its request pointer and `+8=0`; the callback uses the same `+8` slot for observed values 3 and 4. These state numbers are recorded without assigning broader protocol meaning.
- `ClientApi_PumpRequestWorker` allocates a separate 0x1C-byte WinHTTP callback context, zeroes it, stores the response pointer at `+0x18`, later stores the request handle at `+0`, and passes the context as `dwContext` to `WinHttpSendRequest`. The status callback reads the result/dispatch gate at `+0x14` and tests byte `+0x11` before extra handle-closing cleanup. That flag is initialized to zero; its nonzero source has not been identified.
- `0x3054F9` is the default branch of the URI handler: path `untrusted/<uri>` prompts `'%s' is an untrusted location. Are you sure...` (MessageBox-shaped call, caption `Firefall Launcher`) before continuing; `socket/host?port=N` builds `sock://host[:port]` and queues it through `0x306050` (error `Missing socket address: %s:%u`); anything else logs `Cannot open unknown URI: %s`.

## Interpreted
- The oracle HTTP flow is HTTPS-only, POST JSON, host from `clientapi_host`; the Matrix UDP endpoint is decided only by the oracle reply.

## Unresolved
- Actual `clientapi_host` value (config source) and exact field order/body of the JSON.

# Round 15: oracle reply, ClientApi headers, sock:// consumer

## Observed
- `0x495460 MatrixConnection_HandleOracleResponse(this, resp)`: clears in-flight this+0x1C; if `0x4956C0` (ParseOracleResponse) succeeds it frees the text at this+2976 and zeroes this+0x18 (retry delay). On failure while state==2 it grows the retry delay `d+2+(d+1)/2` capped at 300, logs, sends UI message 383 via `dword_1E002B8` vtable+0xAC and calls `0x494E30` again (retry); otherwise logs an unhandled-message id.
- `0x4956C0` (size 0x804) references these JSON keys: `matrix_url`, `ticket`, `datacenter`, `operator_override`, `session_id`, `hostname`, and error keys `status`, `message`, `invalid_response`. Strings: `Invalid decrypted oracle login ticket`, `Decode: invalid oracle login ticket` (ticket is decoded/decrypted client-side), `Matrix connection initiated to %s (%s)` / `Could not initiate Matrix connection to %s (%s)`, `invalid oracle response (STATUS=%s,HTTP=%d): '%s'`. Decompile of 0x4956C0 failed; keys are from data xrefs only, field order/semantics not read.
- `0x635E90` (ClientApi header builder, this = header map, uses `0x4969A0` find-or-insert + `0x2FCC90` assign): `X-Red5-Session-ID` (App+2616, when non-empty), `X-Red5-Hotfix-Level` (%u from [[App+3172]+8]+56), `X-Steam-Client-UserId` (%llu) and `X-Steam-Session-Ticket` when the Steam object `dword_1E46774` reports ready (vtable +12/+28/+36), else `X-Youxi-Session-Ticket` if `dword_1E4B2DC` text non-empty, else if `byte_1E4B2E1` `X-369-Session-Ticket` + `X-369-Session-Site` (`369 auth was not ready, http request will not support it.` when `byte_1E4B2E0` clear); `X-Red5-Signature2` from `0x30F660(App)`; `Accept-Language` from table `dword_1DE0868[min(dword_1E00100[1],5)]`; `X-Red5-Is-Censored` `1`/`0` from `dword_1E00100+19`; `X-Red5-SiloPoolId` (%u, App+2620). No secrets recorded.
- `sock://` consumer: `0x3820E0` is a URL-source classifier (this+8 type, this+12 stripped path). Prefixes `http://`(/`https://`) -> type 4 (whole URL kept), `live_file://` -> 2, `sock://` -> 5 (7 chars stripped), `file://` -> stripped; no prefix -> type 1, upgraded to 3 when a `.chunk_index` path passes the locale check. It is used by the chunk/file source layer, not by the Matrix UDP path; the `sock://%s` string built by `0x3054F9` (VA 0x1B4036C) is a different, separate string.

## Interpreted
- Oracle reply gives `matrix_url` (host:port) + encrypted `ticket`; the Matrix connect log line is emitted from inside `0x4956C0`. Header builder is the shared ClientApi/hotfix auth header set (Red5/Steam/Youxi/369 ticket variants). Prefix matching assumes `0x325730` is a prefix test.

## Unresolved
- Callers of `0x635E90` and the request queue struct layout; the JSON-to-field mapping in `0x4956C0`; who consumes type 5 from `0x3820E0`; actual host values.

# Round 16: oracle parser internals, header-builder callers, sock:// consumer

## Observed
- `0x4956C0` is chunked (IDA decompile fails; disasm of the first chunk was followed via call targets, jumps into other chunks were not all followed). Calls: JSON accessors for `matrix_url`/`ticket`/`datacenter`/`operator_override`/`session_id`/`hostname`; for the ticket text it builds a stream object (vtable VA 0x1C80CC4) and calls `0x12CEB00` (decompiled): a standard-alphabet **Base64 decoder** (A-Z a-z 0-9 + /, `=` padding) that writes 3-byte groups through stream vtable+0x18. It then checks the decoded buffer: length > 2 and bytes `'R'`(0x52) `'5'`(0x35) at 0x4959CE; on mismatch the `Invalid decrypted oracle login ticket` / `Decode: invalid oracle login ticket` paths are used. After the prefix check it stores two strings into App+0xA34 and a second App field; the first is traced more specifically below. It then calls `0x495F20 MatrixConnection_OpenTransport(...)` (4 args) at 0x495A43; success logs `Matrix connection initiated to %s (%s)`, failure `Could not initiate Matrix connection ...`. Cleanup path sets this+0x0C = 1 (state 1) and clears this+0x820 (`0xFD2C90` release).
- On the inspected success-response path, the `datacenter` lookup at
  `0x49584E–0x495860` conditionally reads and copies a token into the local
  holder at `[ebp-0x5AC]`, retaining it in ESI; the holder and ESI begin at
  zero (`0x495750–0x495752`, `0x495862–0x49588B`). After the decoded ticket
  passes the length and `R5` checks, `0x4959E1–0x4959F5` passes that value
  (or the fallback text pointer if null) to the assignment helper for
  App `+0xA34`, before transport setup. This identifies the first of the
  previously uncertain stores as `datacenter`. The same global pointer slot
  is read at `0x6E63FA–0x6E6413`; a subsequent loop compares that text
  byte-for-byte against enabled entries, treating a nonempty mismatch as
  false (`0x6E6555–0x6E65D8`). Another same-slot read is formatted as
  `datacenter = %s\n` (`0x48C532–0x48C57F`). The pointer could change
  between events; complete downstream meaning, actual values and acceptance
  of a missing field by the full flow remain unknown.
- The same parser conditionally reads `hostname` into `[ebp-0x598]`
  (`0x4958FC–0x495932`) and passes that holder alongside the `matrix_url`
  holder to `0x495F20` after the ticket checks (`0x495A33–0x495A43`).
  Setup parses and validates the `matrix_url` argument first
  (`0x495F95–0x495FDA`). It selects the hostname holder for connection
  `+0x838` if nonempty, otherwise the `matrix_url` holder
  (`0x496017–0x49604E`); the latter is also retained at `+0x834`.
  Setup copies the parsed family flags, present address bytes and port into
  the endpoint passed by value to `0xBD0960` (`0x49613D–0x4961AD`);
  selecting the hostname holder does not replace that endpoint on this path.
  Actual values, resolution and connection success remain unknown.
- One later consumer of `+0x838` is `0x48FE50`: it copies the text,
  truncates at the last colon only if that colon is not first, calls transformation helper
  `0xBBE780`, and consults a key lookup against the receiver's optional
  map at `+0x8C0` (`0x48FE84–0x48FF2A`, `0x48FC86–0x48FD1A`).
  The caller supplies the lookup key separately from the hostname. A
  nonzero WORD result produces `%s:%u` from transformed text and that
  value; zero, whether from an absent map, missing key or stored zero,
  selects shared-text slot PE VA `0x1E66BEC` (`0x48FF32–0x48FFBA`).
  The file-image rewrite table maps `.r5internal.com`, `.r5external.com`
  and `.r5test.com` to their corresponding `.net` suffixes; its fourth
  key is `localhost` with an initially null replacement (table raw
  `0x19FDE84`). On the helper's first call, that replacement is set from
  the network object's `+0x28` text or an empty string. Matching uses
  case-sensitive `strstr`; a first match is replaced only if followed by
  the end of the string or a colon, with no preceding-boundary check
  (`0xBBE784–0xBBE854`). Runtime table and text values may differ.
  Script-facing caller `0xA20611–0xA206B0` obtains its receiver through
  `0x494BF0`. On the documented mode-1 selection this can be the
  Login connection, provided the selected pointer has not changed. The
  effective result, other modes' object identities, and any network use of
  the derived string remain unknown.
- A separate conditional path loads the same global App pointer slot and
  copies `+0xA34` to a local text holder (`0x6E91B3–0x6E91C5`,
  `0x6E92B9–0x6E92DC`). It passes that holder to record constructor
  `0x811E00`, which retains it at record `+0x1C`
  (`0x6E9351–0x6E9399`, `0x811E3C–0x811E5F`). The record-copy helper
  retains that member as well (`0x6E487E–0x6E48A1`).

  Serializer `0x709A90` writes the following record members in order,
  with integer writes in little-endian x86 byte order
  (`0x709A9E–0x709B66`, `0x709A00–0x709A71`):

  | Record offset | Serialized bytes |
  | --- | --- |
  | `+0`, `+4`, `+8`, `+9`, `+0xC` | byte, DWORD, byte, byte, DWORD |
  | `+0x10`, `+0x18` | eight bytes, DWORD |
  | `+0x1C` | text and terminating NUL, no local length prefix |
  | `+0x20` | DWORD |
  | `+0x28` | presence byte; if set, eight bytes at `+0x30`, DWORD at `+0x38`, bytes at `+0x3C` and `+0x3D` |
  | `+0x40`, `+0x41`, `+0x44`, `+0x48` | byte, byte, DWORD, WORD |

  The serializer copies the stored text length plus one using `0x159D8F4`;
  it does not separately check that the final byte is NUL. For a valid
  terminated text of length N, nominal output is `37 + N` bytes, or
  `51 + N` with the optional member. The writer is called from `0x6FD4F9`,
  and that path subsequently passes type 5 to `0x6E4AE0` at `0x6FD590–0x6FD5A8`.
  This is not proof of actual transmission, server acceptance, or the
  semantic meaning of the other record fields.

  On the conditional `0x6E4AE0` route, constructor `0x532D80` creates a
  secondary `0x91` descriptor with type byte 5 and a present blob
  (`0x6E4BB7–0x6E4BE4`, `0x4D9580–0x4D95BD`,
  `0x532DB8–0x532E4F`). If construction and subsequent writes succeed,
  `0x707870` writes the following application buffer
  (`0x7078E1–0x7078F9`, `0x5BE040–0x5BE0E0`):

  | Order | Bytes |
  | --- | --- |
  | 1 | Eight-byte descriptor key; compact selector `0x91` |
  | 2 | Descriptor `+0x28` text, stored length plus one; byte `+0x2C` |
  | 3 | Pair-presence byte, optionally eight bytes from `+0x38` |
  | 4 | Nested-text presence byte, zero on this construction path |
  | 5 | Type byte `05`; blob-presence byte `01` |
  | 6 | Little-endian WORD blob length and the serialized record |

  The blob writer checks one length call against 65535, then calls the
  length slot again for the WORD and copy (`0x12EDFA1–0x12EDFD8`); stable
  length and valid storage are assumptions. For inner text length S and
  outer text length T, normally terminated text, pair presence P (0 or 1)
  and successful writes, nominal size is `54 + S + T + 8P`, plus 14 when
  the inner optional member is present. The inspected path conditionally
  submits on channel 2 (`0x705A94–0x705A9E`); it does not establish actual
  delivery, server acceptance, or equivalence with the separate secondary
  fan-out header.

  On this construction path the outer text pointer comes from the shared-text
  slot at PE VA `0x1E66BEC`, passed by address and retained at descriptor
  `+0x28` (`0x6E4BDF–0x6E4BE4`, `0x532DD3–0x532DF3`), not from the inner
  record's App `+0xA34` text. Its runtime value and indirect writers are
  unknown; the zero-initialized image does not establish an empty value at
  submission. Construction also requires the `0x49DDD0` result and its
  `+0x4D20` member and a valid `0x6E94E0` result; a selected observer is
  required before the later submission helper is called
  (`0x6E4B23–0x6E4BB1`, `0x6E4C0A–0x6E4C2E`).
  One teardown routine releases a non-null shared reference and clears this
  slot (`0x16C15F0–0x16C166B`); a different routine reads it into another
  global (`0x2E88C0–0x2E88E7`). A whole-file scan for the exact encoded VA
  found 127 occurrences, but address escapes and computed aliases mean it
  cannot exclude indirect initialization or establish the runtime value.
- `0x636550` is a thin wrapper around the ClientApi header builder `0x635E90`; callers: `0x3813A0` (replay-related), `0x388BD0` (hotfix downloader), `0x48E8B0`, `MatrixConnection_QueueOracleTicket` (0x495327), `0x4A4A70`, `0x4A4D50`, `Login_QueueLoginRequest` (0x63B65C), `Login_QueueCharacterRefreshRequest` (0x63EDC5), `0x7E3510`. Another wrapper at 0x3E05B0 has no code callers.
- `0x381A10` is a replay/chunk source constructor (this+0 text, +4 arg, +8 type, +12 stripped path, +0x18 sub-object `0x380DF0`; log `unk_1B45258`), then runs the classifier `0x3820E0` and `0x3823F0`. Callers: `LookingGlass_CreateReplayReader` (0x65D7BF), `0x3D60A0`, `0x6AE3E0`, `0x6AF120`. At raw `0x38241F..0x38242C`, `0x3823F0` decrements the type before an unsigned comparison with 4. Its five-entry table at VA `0x783348` / raw `0x382748` maps source types 1 and 2 to `0x382433`, 3 to `0x38249E`, 4 to `0x382545`, and 5 to `0x3825DE`.

## Interpreted
- The oracle ticket is Base64 text whose decoded payload starts with `R5`; `Decode`/`decrypted` wording suggests further decryption, but no cipher call was identified in the chunk read. `sock://` is classified as type 5 and has its own switch arm; its downstream effects remain unverified. It is a replay/LookingGlass stream source, consistent with `0x306050` queueing it as a looking-glass request.

## Unresolved
- Cipher/key for the ticket (if any), exact meaning of the two stored strings, the `0x495F20` argument roles and UDP host:port parse, and downstream type-5 effects; the request struct/queue layout (`0x3233B0` 0x78 bytes) was not decoded.

# Round 17: MatrixConnection_OpenTransport, ClientApi request wrapper, 0x3823F0 default

## Observed
- `0x495F20` `__thiscall(this, a2=&matrix_url text, a3=&alt host text, a4=&shared text/ticket holder, a5)`. Steps: if this+2140 set, computes security flags (this+2108; log `Matrix is using security flags %u`, 1 or 17 by `0x3265A0`); parses a2 with `0xBCBF90` (sscanf formats `[%256[^]]]:%d` for bracketed IPv6 and `%256[^:]:%d` for host:port; else `0xBCD4C0` plain host); needs `0xBCCA60` success and nonzero port, otherwise logs `Invalid matrix (invalid address) for '%s'` and returns 0. Stores text into this+2100 and this+2104 (a3, else a2). Creates a GameSocket (0xDF8 bytes, ctor `0xBD00B0`, registered by `0xBBD730` on `dword_1DFFF70`), stores at this+2080, owner back-pointer at socket+0x10C. Calls `MatrixGameSocket_OpenUdp` (0xBD0960) with the parsed address, optional 2nd (IPv6-sized 16-byte) address, and port. Failure: destroys socket, formats a message into this+16, sets this+12=1, returns 0. Success: this+12=3, clears this+32..0x820 buffers, this+2424=timestamp (`dword_1AC4D24(0)`, import call), then builds `MatrixInitialPacket_Ctor` (0x338250; base ctor `0x33E990` type 17; fields: +40 security flags byte, +44 constant 1962 (a3 arg; likely protocol/build version - interpretation), +48 text (ticket), +56/60 8 bytes from this+2120, +64..72 12 bytes from this+2408, +77 byte, +80 text, +88 optional string, +112 stream holding data copied from stream arg) and `MatrixInitialPacket_EncodeAndSubmit` (0x4980A0), returns 1.
- `0x636550` (this=request): calls header builder `0x635E90(this+8)` then `0xBC1990(this, App+2600)` (App+2600 asserted non-null; it is the ClientApi worker/queue object). `0xBC1990` checks the request (WinHTTP-style handle via import thunks), calls URL lookup `0xBC1460`, passes its adjusted timestamp to builder `0x12E4100`, and stores the result in the map at this+32 under the literal key `"X-Red5-Signature"` (VA `0x1BB5328`); returns 1. In `ClientApi_PumpRequestWorker`, the request's name/value entries are formatted as `"%s: %s\r\n"` and passed to `WinHttpAddRequestHeaders`, tying this map entry to the native request-header path. The worker separately submits a `Content-Type` header. `0xBC1460` first builds the lowercase `host:port` key through local helper `0xBC1040` (format `"%s:%d"` at VA `0x1C73534`) and performs an ordered-tree lookup through `0xBC4D60`/`0xBC61C0`. If that misses, it scans host substrings beginning at each `.` from left to right and retries only for HTTP port 80 or HTTPS port 443; each candidate is ASCII-lowercased, so `www.Example.COM` yields `.example.com`, then `.com`. A matching entry supplies its learned server clock offset at `+0x14`; no match leaves the input timestamp unchanged. The global tree is protected through lock import slots and a reference/count field at global `+0x38`.
- `0xBC1680`, called by `ClientApi_PumpRequestWorker` at `0xBC338D`, learns and updates the same per-host clock-offset tree. The worker looks up the HTTP response header named `"date"` and passes its value to parser `0xBCB5A0`. That parser uses `sscanf` format `"%3s, %d %3s %d %d:%d:%d %3s"`, compares month abbreviations with `_strnicmp`, and converts the parsed UTC fields with `_mkgmtime64`. The worker subtracts current `_time64()` from the parsed server timestamp and supplies that difference to `0xBC1680`. The updater stores/replaces that offset in seconds under lowercase `host:port`; for default HTTP/HTTPS ports it also creates or updates dot-prefixed suffix keys with the same offset. `0xBC4CB0` returns the value slot for an existing key or inserts a new node; `0xBC7A10` performs ordered-tree insertion and balancing. Tree node key/value fields are at `+0x10/+0x14`. Sample-mapped strings, import slots, and call sites confirm the clock-offset path. `CaptureClientApiServerClockOffsetEntries` and `CaptureClientApiAdjustedTimestamp` model these operations; application policy remains unknown.
- Builder `0x12E4100` uses the adjusted timestamp from `0xBC1460` as the `tc` field in an inner query string. The PE-mapped VA `0x1C57568` is `ver=%d&tc=%u&nonce=%04x%04x%04x%04x&uid=%s&host=%s&path=%s&hbody=%s&cid=%llu`: version is constant `2`; `tc` receives the adjusted timestamp; four calls to the imported `rand()` supply 16-bit nonce words rendered as four-digit lowercase hex; the named string fields are inserted in `uid`, `host`, `path`, and `hbody` order; and `cid` receives a 64-bit unsigned value from two adjacent object words. The builder computes two optional HMAC-SHA1 values over this same query using distinct object-held keys; each 20-byte digest is rendered as 40 lowercase hex digits. It places these as the first and third fields of a `"Red5 %s %s %s"` wrapper at VA `0x1C576D0`, with the query in the middle. `CaptureClientApiRequestQuery` and `CaptureClientApiRequestSignature` model query formatting and the byte-level signature operation. The native text encoding and semantic roles of some input fields remain unresolved.
- Auto-login setup `Login_StartAutoLogin` at `0x63DE80` calls `0x12E3960` with a non-empty input string on its accepted branches. `0x12E3960` retains that string in fields at `+0x3C` and `+0x48` and clears `+0x40`; these offsets align with the first HMAC key, `uid`, and optional second HMAC key consumed by `0x12E4100`, although the cross-path object identity is not yet proven. The initializer also hashes two distinct suffixed forms of its input with CryptoAPI SHA-1, imports the second digest's first 16 bytes as a `PLAINTEXTKEYBLOB` AES-128 key (`0x660E`), and sets the first digest as `KP_IV` (parameter 1). The embedded suffix values are not copied into the reconstruction. The downstream encryption operation and the precise lifetime/ownership of this key object remain unresolved.
- On the initializer's nonempty-input path, if allocation helper `0x12B7FB0`
  returns zero, `0x12E3AEE–0x12E3B29` sets the replacement pointer to zero,
  conditionally cleans up the old key, stores zero at `this+0x58`, and calls
  `0x12EF070` with that pointer as receiver. The helper tests its separate
  stack argument, then attempts to read `[receiver+4]` at `0x12EF09D`
  before the file-image `CryptSetKeyParam` call. This is not a clean
  allocation-failure return; a fault or other runtime outcome is not observed.
  If the helper and subsequent call return normally, the caller sets
  `this+0x34` to 1 and stores its third argument at `+0x38`.
- Cipher helper `0x12E4680` uses the key object at `this+0x58` and delegates blob decryption to `0x12EF0D0`, which calls imported `CryptDecrypt`. The November 4 active-sample trace corrects the former block-size interpretation: after successful reference-counted backing assignment, it optionally realigns data by preserve-resizing to the same logical length. `0x12EF1E0` contains a corresponding `CryptEncrypt` wrapper, but no direct code xrefs to it were found. Call-through dispatch and the application consumer remain unresolved; explicit mode/padding setters were not found in the scoped paths. Exact slBlob fields and provider-default caveats are in `Handoff.md`.
- Active-sample instructions at `0x12EF22D–0x12EF318` show that the
  encrypt wrapper first calls the file-image `CryptDuplicateKey` import.
  If that succeeds, the subsequent `CryptEncrypt` call receives the
  original receiver field `+4`, while the duplicate is passed to
  `CryptDestroyKey` afterward. Encryption failure calls output slot `+0x1C`
  with the prior length and, if cleanup returns, returns false; success
  calls it with prior length plus the returned length and returns true even
  if key destruction fails and its diagnostic returns. PE import evidence
  `ev_b8bc84aa2f47b3d934d4c52bdf772548ade743a5b74a34e55d5a7b9183eff681`
  identifies these imports, not loaded targets. Runtime effects and wrapper
  reachability remain unknown.
- Request timing fields use the imported `timeGetTime` at four observed points: reset (`ClientApiRequest_Reset`, `0xBC1280`) stores the tick at request `+0x68` and tick-minus-one at `+0x6C/+0x70/+0x74`; request tracking (`0xBC43C0`) stores a fresh tick at `+0x6C` after linking the request; `ClientApi_PumpRequestWorker` (`0xBC2B30`) stores a tick at `+0x70` after its WinHTTP-open-request branch; and its response-completion path stores a tick at `+0x74` immediately before callback acquisition/dispatch. These are millisecond tick samples, distinct from the `_time64` seconds timestamp used for the `tc` query field. The meanings of the four marks beyond their observed lifecycle positions remain unproven.
- `0x3823F0` default at raw `0x38271A` calls diagnostic cell `dword_1C15EA0` with line `0x15C`, then reaches the return path if the call returns. It applies when unsigned `(type - 1)` exceeds 4, not to type 5.
- The type-5 arm at `0x3825DE` calls `0x2FCD00` on the source text; a nonzero AL skips construction and reaches the `+0x1A0` pointer check at `0x382686`. Otherwise it calls `0xBCBF90`, requests `0x18` and `0xE0` bytes, conditionally invokes `0xBE1040` and `0xBDFBC0`, and passes their results or zero to helpers on `this+0x1A4` and `this+0x1A0`, respectively. A null `+0x1A0` skips the later wrapper construction. Allocation outcomes, other helper effects and runtime behavior remain unknown.
- Those two field-replacement helpers (`0x382CF0` and `0x382C30`) first
  diagnose a nonnull new pointer equal to the existing field; if the
  diagnostic returns, they reload the old field and store the new pointer.
  A nonnull old pointer is then passed in ECX to its virtual slot `+0` via a
  tail jump with argument 1; a null old pointer returns directly. A null new
  pointer is still stored and can still cause dispatch on a nonnull old
  pointer. Diagnostic effects, alias consequences and virtual targets remain
  unknown.

## Interpreted
- Handshake first packet is type 17 `MatrixInitialPacket` carrying ticket text, flags, and client identity blobs, sent over UDP (consistent with docs\MatrixConnection.md).

## Unresolved
- Wire layout of the encoded packet (`0x4980A0`), meanings of this+2120/2408 blobs, 1962 constant, request-struct field map and queue storage inside `0xBC2B30`, and downstream effects of the type-5 switch arm.

# Round 18: UDP open, initial-packet emission, existing-code mapping

## Observed
- `0xBD0960 MatrixGameSocket_OpenUdp(this=GameSocket, a2=two 8-byte addr blocks (remote/second), a3, a4=&port, a5=flags+addr...)`: asserts this+268 (handler) set and this+264 (state) == 0; stores security flags/addr at this+560..584; creates an overlapped UDP socket (`0xBE3510`, WSASocket) and sets a socket option (import thunk `dword_1AC4DDC`). Local port: tries bind candidates starting at the configured port (`*a4`) incrementing for up to 6 attempts (2 ephemeral attempts if port is 0), using the local address from `dword_1DFFF70`+48..; each failure is logged, after all fail the socket is closed and 0 returned. Then `getsockname` (`dword_1AC4D80`) records the bound endpoint at this+16..40; creates an 0x68-byte object (`0xBE8170`) at this+3448; sets state this+264=1, timestamp this+592; dispatches through the Network pointer at this+8 via vtable slot +4 (`0xBBD820`) with the socket to register it with IOCP. The connection-handler pointer at this+0x10C is separate. It then posts the first overlapped recv (WSARecvFrom-style import `dword_1AC4D54`): one buffer, 1400 bytes at this+632, address buffer at `*(this+3572)+24`. Pending (WSA 997) returns 1. Error path sets state 7.
- `0x4980A0` (stdcall, arg = packet): builds a stack stream (vtable VA 0x1C81144 over a `0x1C80CC4` buffer), calls `0x498A00` to serialize, asserts the stream is non-empty, passes it to `0xBD3B20` (channel arg 1) and returns the byte count (v8-v10).
- Existing `src\Startup\MatrixInitialPacket.cs` already records MessageId 0x11, 1962 constant, encoder `0x349E60`, emission `0x4980A0`, submit `0xBD3B20`; my round-17 field offsets agree (this+40 mode, +44 =1962, +56/60 pair, +64..72, +76/77 bytes, +80 text, +88 optional, +112 trailing blob). No mismatch found in the fields compared. Framing, sequence, reliability and datagram assembly are already documented in docs\MatrixConnection.md (lines ~180-320); incoming dispatch (translated table raw `0x33D424`) is in its server-message section.

## Unresolved
- I did not re-derive the per-type incoming handler name table this round (not decompiled; relied on the existing doc). Encryption/signature: no cipher found at this layer; `0xBD4780` is documented as not a general encryption pass (existing doc). Meaning of OpenUdp a3/a4 beyond the port pointer is partial.

# Round 19: serializer orchestrator and submit path

## Observed
- `0x498A00(packet, writerStream)` (stdcall): local header DWORD = 17 (message id); asserts stream flag a2+4 clear (line 82); ensures stream capacity >= 29 bytes (vtable+16 grow); calls `Wire_WriteCompactPositiveUInt16` (`0x320900`) on the stream, then `MatrixInitialPacket_Encode` (`0x349E60`); calls stream vtable+0 (finalize); returns 1.
- For message ID 17 the compact encoding is one byte `0x11`. The encoder writes, in order, object fields `+0x28` (byte), `+0x2C` (DWORD), `+0x30` (text bytes plus one), `+0x38` (two DWORDs), `+0x40/+0x44` (DWORDs), `+0x48` (WORD), `+0x4A/+0x4C/+0x4D` (bytes), and `+0x50` (text bytes plus one). A byte at `+0x58` controls a serialized 0/1 marker; if nonzero, two DWORDs from `+0x60` and text at `+0x68` follow. Finally the dynamic-size bytes at `+0x70` are reserved and conditionally copied without a local length prefix (`0x349E60–0x349FBF`, `0x349CE0`). Numeric stores are little-endian. Null text pointers select a one-byte NUL at PE VA `0x1C5EA68`, mapped to raw `0x185D668`; nonnull text's copied last byte and all field semantics remain data-dependent. This is a static serialization shape, not an observed packet or server acceptance.
- On the inspected Oracle-response path, the `ticket` text is passed to the Base64-style decoder `0x12CEB00`. Success, a nonnull output descriptor with length greater than two, and decoded leading bytes `R5` are required before the output stream is passed to `0x495F20` (`0x495984–0x495A43`). After address validation and successful UDP opening, `0x495F20` copies its reference pair and extra word to a temporary stream, and constructor `0x338250` copies them to packet `+0x70` (`0x496302–0x496391`, `0x338354–0x33837A`). With the constructor-installed vtable, `0x12CB9C0` returns the referenced descriptor's `+0x0C` length, or zero when absent; the writer copies from descriptor `+0x04` only when both pointers are nonnull. The same constructor call passes an empty text reference for packet `+0x30`; the earlier tentative identification of that field as ticket text does not apply to this path. The decoder's append calls are indirect and live packet bytes and server acceptance are unobserved.
- The Oracle response callback is indirect: connection construction sets a wrapper's owner, target PE VA `0x896060` (raw `0x495460`), and zero adjustment before storing its reference pair at connection `+0xB98/+0xB9C` (`0x48F0A7–0x48F0F4`). Request construction copies that pair to request `+0x50/+0x54` (`0x4950FB–0x49510C`). A worker completion path acquires the wrapper and invokes virtual slot `+4` if nonnull (`0xBC37D8–0xBC37FC`). The file-image slot maps to raw `0x496DF0`, which adds the wrapper adjustment to its owner and jumps via its target; if those values remain unchanged, `0x495460` clears connection `+0x1C` and calls the response parser (`0x4954A0–0x4954A4`). Callback delivery and live indirect targets remain unproved.
- The inspected incoming descriptor dispatcher `0x33CE40` admits IDs 34–68, so ID 17 takes its default branch (`0x33CE67–0x33CE76`). No paired reader for this outgoing message was identified in the bounded direct-reference search; alternate routes and the server-side contract remain unknown.
- `0xBD3B20 SubmitApplicationBuffer(channel, stream)` (disasm; decompile fails): asserts this+0x108 and this+0x10C non-zero (lines 0x47E/0x47F); returns early if byte this+0xD95 set; stream vtable+0x0C yields the byte length (0 = return); if length > WORD this+0x104 and channel==3 and length > 0x56C it asserts (line 0x499), logs and promotes channel to 2; channel switch (jump table 0xFD4A3C, channels 0-3, default asserts line 0x4D3).
- No checksum, signature or cipher instruction appears in these two functions.

## Interpreted
- The compact value written before the packet body is the message identifier `17`, not a demonstrated length prefix. Transport framing remains separate.
- Framing/ack/reliability: already in docs\MatrixConnection.md (lines ~180-320); nothing contradicting it was seen.

## Unresolved
- The channel jump-table targets, the IOCP recv completion handler for the 1400-byte buffer, and the type-id to handler-name list were not re-derived (existing doc covers table raw 0x33D424). Scope: only these two functions were inspected this round.

# Round 20: compact UInt16 is the message id; channel table

## Observed
- `0x320900` writes the DWORD at `*this` (asserts non-zero, line 50; asserts <= 0xFFFF, line 57): if <= 0xFF it writes ONE byte, else a 0x?? marker byte (from `0x1B57625`) plus a 16-bit value. In `0x498A00` the value is the local 17 (0x11), so the first byte emitted is 0x11 = `MatrixInitialPacket.MessageId`. It is the message-type id, not a length prefix.
- `0xBD3B20` jump table: VA 0xFD4A3C = raw 0xBD3E3C (IDA's 'invalid jump table' label points at the VA; file offset = VA-0x400C00). Targets: ch0 -> raw 0xBD3C19 (asserts, line 0x4A1: invalid channel for submit); ch1 and ch2 -> 0xBD3C3C (shared path: helper `0x12CDE60`/`0x12CB8C0`, `GameSocketFragment_Enqueue` 0xBE47C0, `0xBD5C30`, `GameSocketFragment_PackHeader` 0xBCFE30, `0xBD5BA0`); ch3 -> 0xBD3DC6 (`PackHeader` then `0xBD5C00` and `0xBE5D10`, no enqueue seen in the listing, i.e. unreliable direct path).

## Interpreted
- Round-19 'possible mismatch' is withdrawn: `MatrixInitialPacket.cs` (first byte 0x11, FixedEncodedSize 30) matches; no src change. Channel 3 = unreliable, 1/2 = fragment/reliable queue is consistent with docs\MatrixConnection.md ~199-202; per-channel names beyond that are not proven.

## Unresolved
- IOCP recv completion handler for the this+632 buffer and the type-id -> handler list were not traced this round (existing doc: IOCP receive dispatch and table raw 0x33D424). Scope: only 0x320900 and 0xBD3B20 targets inspected.

# Round 21: GameSocket receive completion chain (verification)

## Observed
- GameSocket vtable VA 0x1C73A5C slots: +0x18 = raw `0xBD2E30 GameSocket_HandleReceiveCompletion`, +0x1C = `0xBD2D10` close, +0x20 = `0xBD2D70` completion error (matches the PumpThread slot use in docs\MatrixConnection.md).
- The receive-callback prefix `[0xBD2E30,0xBD2ED1)` was independently read from the SHA-pinned sample and is now covered by a full-window binary fingerprint and call/branch-target checks. It passes `this+0xD98` to helper `0x12CD1A0`, tests byte `this+0xD95` and branches to `0xBD3001`, and reads `this+0xDF4`. It zeros two local DWORDs and passes their addresses in the output-pointer positions for the `WSAGetOverlappedResult` call beginning at `0xBD2ED1`; it rereads `this+0xDF4` after a possible diagnostic call. Calling the helper a lock, or treating the tested byte as observed runtime suppression, remains an interpretation. The static window establishes neither helper effects nor a successful API return.
- On the success path, the caller invokes `0xBE3A00` using data derived from the operation record, then pushes EAX and a stack-relative value, sets ECX to `this`, and calls `0xBD3030 GameSocket_AdmitReceivedDatagram` at `0xBD2F25`; the callback later reposts the 1400-byte `WSARecvFrom` into `this+632` (address length 128). These instruction/argument shapes do not by themselves prove the helper's sender-decoding semantics, the count's source, or that either call returned.
- If `WSAGetOverlappedResult` at `0xBD2ED1` fails, the callback obtains an error value, compares it with 996 at `0xBD2EE1`, then jumps to the shared gate at `0xBD2FF7`. That gate suppresses exactly 996 by branching to cleanup `0xBD3001`; other values, including 997, fall through to the slot `+0x20` callback. This is modeled by `GameSocketReceiveResultGateProjection` and anchored by the existing binary check.
- Separately, after the reposted `WSARecvFrom` call at `0xBD2FE2`, a zero return branches directly to cleanup. A nonzero return obtains an error value and compares it with 997; equality branches to the same cleanup, while other values fall through to slot `+0x20`. A focused binary fingerprint and branch-target check now covers this return window. `GameSocketReceiveRepostCallPreparationProjection` stops at the repost call boundary and does not model its return; the binary anchor establishes static bytes and branches, not runtime API results.
- `0xBD3030`: accepts 5..1400 bytes; first 4 bytes (network order, via `dword_1AC4D94`) must equal DWORD this+276 (context); sender must be specific/non-zero port (`0xBCCA60`); failure logs and increments this+236. Body = count-4 bytes at this+636: context 0 -> `0xBD39D0 GameSocket_ParseZeroContextHandshakeReply`; non-zero -> `0xBD3140 GameSocket_ParseNonzeroContextChunks`; tracks max size at this+3464.
- Downstream (already documented, not re-derived): queue consumed by `0xBD3E50` in tick `0xBD4BC0`; channel1 descriptors reach the receiver dispatcher `0x33CE40` (ids 34..68, table raw `0x33D424`).

## Audit qualification
- At `0xBD2F19`, the caller invokes opaque helper `0xBE3A00`; it pushes EAX at `0xBD2F1E` and reads `[ESP+0x14]` at `0xBD2F1F` before calling `0xBD3030`. That stack operand refers to the bytes-out local prepared before `WSAGetOverlappedResult` only if ESP after the helper equals ESP at the original call setup. The relevant projections do not model or establish this stack equality. Thus “count” and “sender” in the historical call description are interpretations of the caller shape, not independently established lineage.
- The full-prefix verifier fingerprint establishes bytes and static control-flow targets in the pinned sample; it does not establish runtime branch selection, helper/API effects, call returns, or packet admission.

## Unresolved
- I did not decompile `0xBD3140`/`0xBD3E50` this round, and did not produce a new id->handler name list; names beyond `docs\MatrixServerMessageBodies.md` / `MatrixServerMessageCatalog.cs` are unproven. Fragment reassembly/ack internals not re-traced (see MatrixConnection.md).

# Round 22: ClientApi automatic redirect limit

## Observed
- `ClientApiRequest_Reset` (`0xBC1280`) writes the word `0x0205` at request `+0x3C` (`0xBC12CD`) and clears the following byte at `+0x3E`. `ClientApi_PumpRequestWorker` (`0xBC2B30`) reads only the low byte at request `+0x3C`, zero-extends it, and passes its address with a four-byte length to `WinHttpSetOption` at `0xBC2F44`, using option `0x59`. The sample's IAT slot `0x1AC4D08` resolves to `WinHttpSetOption`; Microsoft documents option `0x59` as `WINHTTP_OPTION_MAX_HTTP_AUTOMATIC_REDIRECTS`. Thus this request's WinHTTP automatic redirect ceiling is 5. Round 35 establishes that the adjacent byte `+0x3D` is a distinct retry limit of 2 and `+0x3E` is the retry counter.

## Interpreted
- The five-redirect ceiling is copied from each request's initialized byte into a 32-bit WinHTTP option value when the worker configures the request handle.

# Round 23: ClientApi per-URL proxy configuration

## Observed
- In `ClientApi_PumpRequestWorker` (`0xBC2B30`), the proxy path is guarded by a nonzero byte at global-object `+0x10` and a nonzero DWORD at `+0`. It builds a `WINHTTP_AUTOPROXY_OPTIONS` structure with `dwFlags=2` (`WINHTTP_AUTOPROXY_CONFIG_URL`), `lpszAutoConfigUrl` from global-object `+4`, zeroed other reserved/auto-detect fields, and `fAutoLogonIfChallenged=TRUE`. The worker formats the request URL and calls `WinHttpGetProxyForUrl` at `0xBC2E7F` (IAT `0x1AC4D00`).
- On successful PAC lookup, the returned 12-byte `WINHTTP_PROXY_INFO` is applied to the request handle by `WinHttpSetOption(handle, 0x26, &proxyInfo, 12)` at `0xBC2EEB`. If PAC lookup fails, the worker queries the existing `WINHTTP_OPTION_PROXY` value with `WinHttpQueryOption` at `0xBC2EB9`; it applies that value with the same `WinHttpSetOption` only if the query succeeds. If the fallback query also fails, it logs and skips the set. The two optional strings in the proxy-info structure are released with imported `GlobalFree` at `0xBC2F18` and `0xBC2F25`.
- The original PE import table maps `0x1AC4D00/0x1AC4D04/0x1AC4D08` to `WinHttpGetProxyForUrl`/`WinHttpQueryOption`/`WinHttpSetOption`, and `0x1AC4320` to `GlobalFree`. Microsoft's WinHTTP references identify option `0x26` as `WINHTTP_OPTION_PROXY` and flag `2` as `WINHTTP_AUTOPROXY_CONFIG_URL`; see [WinHttpGetProxyForUrl](https://learn.microsoft.com/en-us/windows/win32/api/winhttp/nf-winhttp-winhttpgetproxyforurl), [WINHTTP_AUTOPROXY_OPTIONS](https://learn.microsoft.com/en-us/windows/win32/api/winhttp/ns-winhttp-winhttp_autoproxy_options), and [option flags](https://learn.microsoft.com/en-us/windows/win32/winhttp/option-flags).

## Interpreted
- When the proxy gate is enabled, the client uses a configured PAC URL to resolve a proxy separately for each request URL, then explicitly applies the resulting proxy info to the request handle. On lookup failure it preserves the handle's current proxy configuration when that value can be queried.

## Unresolved
- The global object's field names and initialization source are unknown; the auto-proxy gate and PAC URL are recorded by offsets only.

# Round 24: ClientApi WinHTTP session settings

## Observed
- `0xBC39B0` creates the session with `WinHttpOpen` (IAT `0x1AC4D1C`), passing `0x10000000` (`WINHTTP_FLAG_ASYNC`) as flags. It derives access type as 3 (`WINHTTP_ACCESS_TYPE_NAMED_PROXY`) when the configured proxy-name pointer at global-object `+8` is nonzero, otherwise 0 (`WINHTTP_ACCESS_TYPE_DEFAULT_PROXY`); proxy name and bypass pointers come from `+8/+0x0C`.
- After a session handle is returned, the initializer calls `WinHttpSetOption` on it twice. Option 79 (`WINHTTP_OPTION_ENABLE_FEATURE`) receives value 2 (`WINHTTP_ENABLE_SSL_REVERT_IMPERSONATION`); option 84 (`WINHTTP_OPTION_SECURE_PROTOCOLS`) receives `0x80` (`WINHTTP_FLAG_SECURE_PROTOCOL_TLS1`). Both values and calls use four-byte buffers. If either call fails, the initializer logs that option's failure but continues and still reports successful session creation when the handle is valid.
- The original PE maps IAT slots `0x1AC4D1C` and `0x1AC4D08` to `WinHttpOpen` and `WinHttpSetOption`. CompanionTools checks the imports, asynchronous flag, option IDs, values, and call sequences. The names and values are corroborated by Microsoft's [WinHTTP option reference](https://learn.microsoft.com/en-us/windows/win32/winhttp/option-flags).

## Interpreted
- The initialized session explicitly opts into asynchronous operation, enables SSL impersonation reversion during certificate operations, and supplies only the TLS 1.0 protocol bit to WinHTTP's secure-protocol setting.

## Unresolved
- The source and runtime contents of the proxy name and bypass strings are not established. The effective TLS behavior may also depend on how the operating system handles this legacy protocol option.

# Round 25: ClientApi WinHTTP platform preflight

## Observed
- `0xBC39B0` begins with `WinHttpCheckPlatform` at `0xBC39DA` (original PE IAT `0x1AC4D18`). A false result returns failure immediately; a true result continues to the `WinHttpOpen` and session-option setup described in Round 24. Microsoft's API reference defines the result as whether the current platform is supported by WinHTTP. CompanionTools checks the IAT name and call/branch bytes.

## Interpreted
- ClientApi session initialization refuses to proceed when WinHTTP reports the platform unsupported; this check is synchronous even though the subsequently created session is asynchronous.

## Unresolved
- No runtime behavior is inferred for platforms on which the check returns false.

# Round 26: ClientApi deferred callback-context cleanup

## Observed
- `ClientApi_WorkerDetachCompletionOnTeardown` (`0xBC2890`) reads the worker's
  pointer at `+0x1C`; when non-null it sets byte `+0x11` on that context at
  `0xBC28CB`. It separately closes the worker's handle at `+0x20` through
  `WinHttpCloseHandle` and clears that field. The `0x1C`-byte callback context
  is passed as `WinHttpSendRequest`'s `dwContext` (Round 14), then stored to
  worker `+0x1C` at `0xBC3280`; its `+0x11` byte is initialized to zero by
  `ClientApi_PumpRequestWorker`.
- On `WINHTTP_CALLBACK_STATUS_HANDLE_CLOSING` (`0x800`),
  `ClientApi_WinHttpStatusCallback` tests context byte `+0x11`. When set, it
  releases the response reference at `+0x18` when non-null, clears the pointer,
  then releases the callback context. This connects the teardown flag store to
  the callback's deferred cleanup path. Manager teardown calls the detach
  helper before freeing workers; route-worker pruning also uses it.
- CompanionTools now verifies the worker-context test and flag store, the
  context-to-worker pointer store, separate handle-close/clear sequence,
  callback's matching flag test, and `WinHttpCloseHandle` import against the
  original sample.

## Interpreted
- Worker teardown transfers response/context cleanup to the asynchronous
  `HANDLE_CLOSING` callback by setting the callback-context flag before closing
  its separate worker handle.

## Unresolved
- The observed teardown code does not itself close or cancel the request
  handle stored at callback-context `+0`; cancellation and completion
  guarantees remain unestablished.

# Round 27: ClientApi WinHTTP request-error conversion

## Observed
- `ClientApi_DispatchWinHttpStatus` (`0xBC1DA0`) recognizes
  `WINHTTP_CALLBACK_STATUS_REQUEST_ERROR` (`0x200000`) at `0xBC2580`. It
  checks the status-information length against 8 at `0xBC2599` and emits a
  diagnostic if it differs, but still reads the DWORD at offset `+4`
  (`dwError`) at `0xBC25BB`; `dwResult` at offset `+0` is not used in this
  branch. The value is passed to the shared failure helper `0xBC1C40`.
- `0xBC1C40` preserves negative input values, maps positive values to
  `0x80070000 | (error & 0xFFFF)`, and substitutes `0x80004005` when the
  resulting value is nonnegative. CompanionTools now checks the callback
  status compare, length diagnostic, `dwError` load, conversion instructions,
  the 8-byte layout and `+4` offset, and the modeled conversion cases against
  the original sample.

## Interpreted
- Under the Windows `WINHTTP_ASYNC_RESULT` layout, positive WinHTTP error
  codes become HRESULT-style `0x8007xxxx` values; zero becomes `E_FAIL`, and
  already-negative values are retained. The callback layer then records this
  failure result and closes the request handle as described in Round 28.

## Unresolved
- A malformed status-information length is logged but does not prevent the
  `+4` read. Normal WinHTTP callback data is expected to use the documented
  8-byte structure; behavior for an invalid pointer/length is not established.

# Round 28: ClientApi secure-failure details

## Observed
- `ClientApi_DispatchWinHttpStatus` selects `SECURE_FAILURE` (`0x10000`) at
  `0xBC1E15`. It reads the DWORD status-information mask only when the reported
  length is at least 4; shorter data becomes a zero mask without a diagnostic.
  The message formatter appends separate labels for mask bits `0x01` through
  `0x40` and for bit `0x80000000`; it does not append per-bit labels for
  `0x80` through `0x40000000`. It then reports failure code 12175 through the
  shared helper with its logging flag enabled. CompanionTools checks the
  status/length/load sequence, each tested bit, the helper call, and the
  observed mask model against the original sample.
- Microsoft documents the secure-failure callback payload as a DWORD bitwise
  OR of error values in [`WINHTTP_STATUS_CALLBACK`](https://learn.microsoft.com/en-us/windows/win32/api/winhttp/nc-winhttp-winhttp_status_callback).

## Interpreted
- The callback always terminates this dispatch as a secure-failure result,
  even when the status payload is shorter than one DWORD; in that case its
  additional flag labels are absent. The generic error helper maps code 12175
  to `0x80072F8F`.

## Unresolved
- The client-specific text labels for the recognized bits remain encoded in
  the sample; no names are assigned to individual bits here.

# Round 29: ClientApi pre-send failure gate

## Observed
- In `ClientApi_PumpRequestWorker` (`0xBC2B30`), a failure result is first
  stored at callback-context `+0x14` at `0xBC31C3`. The worker tests that field
  at `0xBC31D8`; a nonzero result branches around both status-callback
  registration (`0xBC31E9`) and `WinHttpSendRequest` (`0xBC3213`).
- On that failure branch, the worker closes the already-open request handle
  through `WinHttpCloseHandle` at `0xBC3222`, clears callback-context handle
  `+0` at `0xBC322E`, and sets response kind 4 at `0xBC3273`. It then stores
  the callback context to worker `+0x1C` at `0xBC3280`, allowing the normal
  completion/result pump to observe the nonzero failure. Sample checks verify
  the result gate, skipped send call path, handle close/clear, and response
  kind store.
- The result at `+0x14` is produced by `ClientApi_WinHttpFailureHelper`
  (`0xBC1C40`) and recorded before the gate. The observed error-capture call
  uses the original PE IAT slot `0x1AC4378`, identified as `GetLastError` by
  the sample import table and the repository's import-slot mapping.

## Interpreted
- This is a synchronous request-setup failure route, distinct from the
  asynchronous `REQUEST_ERROR` callback: it tears down the request handle
  before sending and delivers a response-kind-4 completion through the
  worker's ordinary completion path.

## Unresolved
- The precise WinHTTP setup operation responsible for every stored
  pre-send failure is not established by this branch alone.

# Round 30: ClientApi zero-byte READ_COMPLETE completion

## Observed
- In `ClientApi_DispatchWinHttpStatus` (`0xBC1DA0`), the
  `READ_COMPLETE` branch treats callback argument 2 as the number of bytes
  read. At raw `0xBC2423`, zero skips body processing; if response kind at
  `+8` is still zero, it writes 1, then explicitly returns 1 at `0xBC2439`.
  A nonzero length continues to append the returned bytes and request more
  available data.
- The outer callback (`0xBC26E0`, `0xBC2767` onward) stores that nonzero
  dispatcher result in context `+0x14` if unset, changes response kind to 4
  only if it is still zero, and closes the request handle. Since the
  zero-length branch already set response kind 1, the callback preserves that
  value while signaling completion and closing the handle. CompanionTools
  checks the exact zero-length branch and the callback's result/close sequence.

## Interpreted
- An empty `READ_COMPLETE` notification is treated as end-of-body by this
  client and is a terminal result. The response kind remains 1 through callback
  closure.

## Unresolved
- For `DATA_AVAILABLE` (`0x40000`), the dispatcher instead reads a DWORD count
  from the callback payload and still reaches `WinHttpReadData` when that
  count is zero. The active-sample assembly and return behavior are documented
  in `ClientApiWinHttp.md` Round 45. The status-payload length is not checked
  before this DWORD read; malformed `DATA_AVAILABLE` payload behavior remains
  unknown. `READ_COMPLETE` uses callback argument 2 as its length, while
  buffer validity is not established by this static pass.

# Round 31: ClientApi WinHttpOpenRequest flags

## Observed
- `ClientApi_PumpRequestWorker` (`0xBC2B30`) constructs `dwFlags` for
  `WinHttpOpenRequest` from the request's parsed HTTPS indicator at `+0x0C`
  and byte `+0x60`. It sets `0x00800000` only when the DWORD at `+0x0C` is
  exactly 1, and ORs `0x00000100` when byte `+0x60` is nonzero
  (`0xBC2CCD`–`0xBC2CE9`). The URL parser stores its HTTPS boolean at
  request `+0x0C` (Round 16), so this path selects the secure flag for HTTPS.
- At `0xBC2D92`, the worker supplies the flags, then three null optional
  arguments (HTTP version, referrer, accept types); it passes the worker's
  session handle, selected verb, and request object-name pointer before calling
  `WinHttpOpenRequest` at `0xBC2DB7`. Original PE IAT VA `0x1AC4CFC` resolves
  to `WINHTTP.dll!WinHttpOpenRequest`. CompanionTools checks the imports,
  flag-construction bytes, null argument sequence, callsite, and modeled
  flag truth table against the sample.
- WinHTTP names `0x00800000` as `WINHTTP_FLAG_SECURE`; `0x00000100` is
  `WINHTTP_FLAG_REFRESH` (also named `WINHTTP_FLAG_BYPASS_PROXY_CACHE`) in
  the [`WinHttpOpenRequest` reference](https://learn.microsoft.com/en-us/windows/win32/api/winhttp/nf-winhttp-winhttpopenrequest).
- `ClientApiRequest_Reset` (`0xBC1280`) initializes request byte `+0x60` to
  zero at `0xBC131C`; CompanionTools checks this default store as well.

## Interpreted
- Request byte `+0x60` controls whether the refresh/bypass-cache flag is
  passed to the handle-opening API. Its request-reset default is disabled.
  The retry path can later set it to 1 (Round 35). This establishes only the
  flag argument, not effective cache behavior.
- The null HTTP-version argument delegates version selection to WinHTTP; it
  does not establish an explicit HTTP-version policy in the client.

## Unresolved
- Other writers and the byte's value at a particular later request-opening
  call remain unresolved.

# Round 32: ClientApi route-worker timeout

## Observed
- `ClientApi_PumpRouteWorkers` (`0xBC3F80`) calls
  `ClientApi_PumpRequestWorker` for each route worker. A nonzero worker field
  at `+0x1C` counts as active completion and bypasses timeout evaluation.
- Otherwise it calls the `timeGetTime` import at IAT VA `0x1AC4D24`, converts
  the millisecond tick to microseconds through helper `0x159DC30` with
  multiplier 1000, and subtracts the worker's 64-bit timestamp at `+0x28`.
  The code removes the worker only when elapsed time is strictly greater than
  `0x07270E00` microseconds (120 seconds); equality is retained.
- The timeout path logs, swap-removes the worker from the route-worker array,
  calls `ClientApi_WorkerDetachCompletionOnTeardown` (`0xBC2890`), then
  destroys the worker. The teardown helper marks callback-context byte `+0x11`
  when present, closes the worker's WinHTTP handle at `+0x20`, and clears it.
- Worker constructor `0xBC27A0` seeds `+0x28/+0x2C` with
  `timeGetTime()*1000` at `0xBC2831`. `ClientApi_PumpRequestWorker` also
  overwrites that timestamp on the observed path at `0xBC2C0F`.
  CompanionTools checks the original sample bytes for the active-completion
  gate, 64-bit timeout comparison, constructor seed, and pump-path store.
- On the pinned sample, IDA and bytes `0xBC2B92–0xBC2C12` show that this
  store is not unconditional. A zero owner `+0x10`, nonzero worker `+0x1C`,
  or null `0x12CE400` result bypasses this processing path. For a nonnull
  result, two DWORDs at `+0x48/+0x4C` are compared against the captured
  time: zero or a value not later than the snapshot reaches the clock and
  store, using signed high-word and unsigned low-word comparisons. A later
  value calls `0x12CE310` and skips the store for that iteration; the
  `0xBC3285` loop can revisit another candidate in the same pump. Calls,
  live values and other timestamp writers remain unverified.

## Interpreted
- The route loop's timeout arithmetic is unsigned 64-bit, and the threshold
  comparison is strict. No wrap correction is present between the sampled
  32-bit `timeGetTime` value and the stored 64-bit microsecond timestamp; a
  tick wrap can therefore make the subtraction underflow and satisfy the
  timeout check.

## Unresolved
- Runtime pump cadence and all timestamp writers are not established.
- The teardown helper's completion-context cleanup behavior is observed, but
  cancellation guarantees for an in-flight WinHTTP operation are not proven.

# Round 33: ClientApi route-worker pool growth

## Observed
- `dispatch_control_routine_BC43C0` allocates a `0x38`-byte per-route tracker
  and initializes it through `helper_multicall_BC3AE0`. The constructor
  initializes the worker-array storage beginning at `+0x10`, stores the route
  manager pointer at `+0x28`, and stores route text/value at `+0x2C/+0x30`.
  Its helper call at `0xBC3B2B` invokes `0x12CE210` with tracker `+0x10`;
  that helper zeroes its `+0x10` DWORD at `0x12CE213`, initializing tracker
  `+0x20` to zero.
- After pumping existing workers, `ClientApi_PumpRouteWorkers` considers
  appending one worker when the DWORD at tracker `+0x20` is nonzero, the count
  of workers with nonzero completion field `+0x1C` is at least the current
  array length, and that length is below
  `*(DWORD *)(*(DWORD *)(tracker + 0x28) + 0x24)`.
- The path allocates a `0x30`-byte worker, initializes it through
  `0xBC27A0`, appends its pointer to the worker array through `0xBC55C0`, and
  pumps it once through `ClientApi_PumpRequestWorker`. The pool gate, allocation
  size, constructor/append/pump call targets, and modeled count boundaries are
  checked against the original sample.
- `ClientApi_PumpRouteWorkers` is called by `ClientApi_PumpRoutes` (`0xBC4550`),
  which iterates route records and aggregates the per-route return values.
  The pump-routes function has five code callers in the current IDB, including
  `0x3813A0`, `0x388BD0`, `0xBBDB60`, `0xBDE510`, and `0xE99940`.
- After the optional new-worker pump, the route pump returns the DWORD at
  tracker `+0x20` plus the number of workers whose completion pointer is
  nonzero (`0xBC413B`). The constructor therefore establishes an initial zero
  value for this gate/base field.

## Interpreted
- Growth is demand-driven and limited to one new worker per invocation of the
  route-worker pump. The `+0x20` value acts as a nonzero gate and as the base
  added to the completion count returned to `ClientApi_PumpRoutes`; it is not
  established as a boolean enabled flag.

## Unresolved
- The source of any post-construction nonzero value for tracker `+0x20` and
  the configuration meaning/source of the object at `tracker+0x28` and its
  `+0x24` limit remain unknown. A nonzero worker `+0x1C` is only established
  as a pointer/count condition here, not as a proven request-success state.

# Round 34: ClientApi route-pump thread loop

## Observed
- Worker-thread routine `0xBDE510` enters its outer loop only when byte
  `this+5` is nonzero. Each iteration calls a wait function with an event
  handle from `this+172` and timeout `3000` milliseconds, then exits if byte
  `this+4` is set.
- While DWORD `this+176` is nonzero, the routine acquires the route lock at
  `this+120`, increments `this+168`, calls `ClientApi_PumpRoutes` with the
  route manager at `this+116`, decrements the counter, and releases the lock.
  After the inner loop drains, it repeats while byte `this+5` remains nonzero.
- The original sample checks cover the outer enable gate, stop check plus
  3000-ms wait argument, the `this+176` active-count compare/branch at
  `0xBDE59A`, and the call from `0xBDE5F4` to `ClientApi_PumpRoutes`.

## Interpreted
- The wait timeout is an argument to the event-wait call; it does not prove a
  fixed 3-second pump interval. Route pumping occurs only while the observed
  active-count field is nonzero, subject to the surrounding wait/stop gates.

## Unresolved
- The thread object's field meanings beyond their observed uses, wait function
  identity, and the complete source of the route-active count are not established.
- A bounded follow-up identifies a conditional writer for the callback's
  count field. `0xBDE140` forms thread parameter `manager+4` at `0xBDE34F`;
  trampoline `0x12BFDD0` invokes that parameter's vtable slot `+0x0C`.
  Constructor `0xBDCE20` installs a subobject vtable whose corresponding
  on-disk slot points to `0xBDE510`. If that vptr is retained for dispatch,
  callback `+0xB0` aliases manager `+0xB4`. The constructor clears that
  manager field at `0xBDCF3C`, and `0xBDE327–0xBDE32C` atomically increments
  it after `0xBC43C0` returns nonzero and any intervening diagnostic returns.
  The separate field test at `0xBDE2FE–0xBDE30B` skips the diagnostic when
  the field is zero; a nonzero field reaches the same increment if that
  diagnostic returns.
  The constructor also builds a callback record with the manager pointer,
  target `0xBDDFB0`, and zero adjustment at `0xBDCF9D–0xBDCFAD`. If that
  record is dispatched through `0xBDE9E0`, the target receives the manager;
  after a conditional indirect call on the old `+0xB8` pointer returns,
  `0xBDE048` atomically subtracts one from manager `+0xB4`. Runtime vptr,
  thread creation, callback dispatch and the field's complete writer set
  remain unverified.
- `ClientApi_PumpRoutes` also has a separately observed global-lock caller at
  `0xE99940`; its call schedule is not determined here.

The separate wrapper `0xE99940` tries the lock at VA `0x1E617BC`, falls back
to entering it if necessary, increments VA `0x1E617EC`, and calls `0xBC4550`
with the manager loaded from VA `0x1E49B80`. A null manager reaches a
diagnostic call and is reloaded; no null-return branch precedes the pump.
On normal return the counter is decremented, the lock is left, and the pump
result is returned.

Read-only instruction decoding found calls at raw `0xE9D0AC`, `0xE9D0C4`,
`0xEA338F`, and `0xEA42F4`. At the first pair, a nonzero pump result leads to
`Sleep(10)` and another pump, repeated while the result remains nonzero. The
other two sites convert a zero result to wait timeout `0xFFFFFFFF` and a
nonzero result to `0x32`, then call through the `WaitForSingleObject` IAT
slot with the handle at VA `0x1E61854`. These are static call and argument
facts, not a measured cadence. Invocation of the enclosing routines, the
wait's outcome, and indirect callers remain unresolved.

# Round 35: ClientApi response retry and backoff

## Observed
- Retry helper `0xBC1130` reads response kind at `+8` and status at `+0xC`.
  It accepts kinds 2 and 4; kind 1 is accepted for status 408 or 501-599
  except 504. Other kinds/statuses return false.
- In `ClientApi_PumpRequestWorker` (`0xBC2B30`), request retry count `+0x3E`
  must be below retry limit `+0x3D` before the helper is called. A true helper
  result increments the count and sets request byte `+0x60` to 1. Reset
  initializes `+0x3D` to 2 as the high byte of word `0x0205` at `+0x3C`,
  while the low byte 5 remains the WinHTTP automatic-redirect limit; reset
  clears `+0x3E` and `+0x60`.
- The store at `0xBC35AF` precedes handoff of the same request pointer at
  `0xBC3612`. If that request later reaches the flag construction with
  `+0x60` still nonzero, `0xBC2CE3–0xBC2CE9` includes `0x100` in its
  `WinHttpOpenRequest` flags. The default first accepted retry has incremented
  count 1 below limit 2, assuming those fields are unchanged when compared;
  intervening writers, queue scheduling and actual reopening are unknown.
- After the count increments, the worker computes `2^count` seconds using
  `__libm_sse2_powf`, clamps to 120 seconds, adds the result to `_time64()`,
  and stores the absolute 64-bit deadline at request `+0x48/+0x4C`. Conversion
  helper `0x159DE70` truncates finite in-range values toward zero; the worker
  adds its low 32-bit result, which is sufficient for ordinary capped delays.
  A later pump compares `_time64()` with that nonzero deadline and takes a
  separate handoff through `0x12CE310` while the deadline is in the future.
- The worker logs `Queuing retry %u of %u.` while the count remains below its
  limit. At the limit it logs `Queuing final retry %u, resetting connection.`,
  closes the handle at request `+0x20` if present, and calls `0xBC38F0`.
  The handoff call at `0xBC3612` precedes this final-limit branch; this does
  not establish when handed-off work executes relative to the reset.
  CompanionTools checks the retry branches, helper, flag and counter stores,
  default, power function/constants, deadline stores, and final reset path.
- At `0xBC3612`, the handoff receiver is the queue pointer loaded from worker
  `+0`; the request is its argument. Ghidra 12.2 and independent instruction
  decoding show `0x12CE310` increments queue `+0x10`, allocates a new node,
  and updates the tail/tag at `+8/+0x0C` with `LOCK CMPXCHG8B` at
  `0x12CE3A5`. On normal continuation it stores the request at the old tail
  `+4`, then links the new node at old tail `+0`. These stores are separate
  from the tail CAS; this does not establish consumer scheduling or progress.
  If allocation returns null, the common path attempts stores through
  addresses 0 and 4 at `0x12CE353` and `0x12CE359`, rather than returning a
  clean failure. Runtime allocation and exception outcomes are unknown.
  Ghidra function evidence:
  `ev_1da5cd21ebf72f37da795d39175ddf1e4736e3a7c2cb85c2f7b4aa9e9def341d`.
- On a later pump, `0xBC2BBC` pops a node via `0x12CE400`; the helper
  advances the tagged head, reads the request from the old node `+4`, and
  recycles that node before returning the request pointer. If the stored
  deadline is still in the future, `0xBC2BF0` re-enqueues that pointer and
  branches away from this pass's normal request processing. This is not a
  wait or proof of when a subsequent pump executes.
- A null pop result branches at `0xBC2BC9` to the post-scan path at
  `0xBC329E`, rather than immediately returning. That path reads worker
  `+0x1C`; zero reaches the common epilogue, while a nonzero pointer reaches
  a separate check of its first DWORD (`0xBC32A4–0xBC32B8`). A nonzero
  DWORD also takes that epilogue; a zero DWORD clears worker `+0x1C` and
  continues into result processing at `0xBC32BE–0xBC32D6`. The same context
  field is passed as a request handle on the observed send path. Actual queue,
  handle transitions and completion timing remain unobserved.
- The deadline test uses the `_time64` sample taken once at worker entry
  (`0xBC2B72–0xBC2B7F`), not a fresh clock read for each popped request.
  An all-zero deadline bypasses the comparison. Otherwise
  `0xBC2BDB–0xBC2BEB` compares high DWORDs as signed values and, when equal,
  low DWORDs as unsigned; equality proceeds rather than re-enqueues. At
  creation, `0xBC35F5–0xBC360C` adds the conversion's low DWORD to the
  `_time64` low DWORD and propagates carry into its high DWORD. These are
  instruction-level rules; clock values, error returns and wraparound cases
  were not observed.

## Interpreted
- Request `+0x3D/+0x3E` are the retry limit/count, independent of automatic
  redirect limit `+0x3C`. The retry delay grows exponentially from 2 seconds
  for the first retry and is capped at 120 seconds. Setting `+0x60` enables
  the later `WINHTTP_FLAG_REFRESH` argument; effective cache behavior is not
  established.

## Unresolved
- The semantic names of response kinds 2 and 4, queue instance identity,
  complete consumer behavior, and runtime scheduling are not established.
