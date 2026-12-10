# ClientApi / WinHTTP analysis handoff

Detailed ClientApi rounds moved here from [Handoff.md](Handoff.md) to keep the cross-project handoff concise. The focused login/network chronology and sample-backed models are in [LoginNetwork.md](LoginNetwork.md).

# Round 20: ClientApi URL lookup and host-suffix fallback

## Observed
- Active-binary evidence in this round is from `FirefallClient.exe`
  (40,197,848 bytes; SHA256
  `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`).
  The `0xBCxxxx` addresses below are direct flat-IDB coordinates/file
  offsets; for `.text`, the corresponding PE VA is the coordinate plus
  `0x400C00`. Resolve data through its PE section mapping rather than
  applying this `.text` conversion.
- `0xBC1460` is called by request handler `0xBC1990`; it returns the input
  integer plus the selected global-tree entry's field at `+0x14`. It acquires
  the tree lock through import slots `0x1AC4284/0x1AC4278`, increments the
  tree counter at global `0x1E003D0 + 0x38`, performs lookups through
  `0xBC4D60`/`0xBC61C0`, then decrements the counter and releases the lock.
- The first lookup uses key builder `0xBC1040`. On a miss, the routine scans
  the parsed host from its first `.` through later dots, forming suffixes
  starting with each dot (for example `.example.com`, then `.com`). It
  lowercases each suffix before lookup. This fallback runs only for the
  default-port cases selected by a 0/1 URL discriminator, with ports 80
  and 443 respectively. URL parser `0xBCE800` assigns 0 for a recognized
  case-insensitive `http://` scheme and 1 for `https://`; it also assigns 0
  when no `://` scheme is recognized and rejects other explicit schemes.
  It defaults the port to 80 or 443 accordingly unless one is specified.
  Adapter `0x323150` writes the parser output at request `+0x0C`, matching
  the lookup and updater inputs; its invocation on every request path is
  not established. The direct key is
  lowercased `host:port`, formatted by `"%s:%d"` at PE VA `0x1C73534`
  (raw `0x1872134`). The tree search is ordered; the comparison at `0xBC61C0`
  is an inline NUL-terminated byte comparison, not a literal `strcmp` call.
- The host-suffix behavior is modeled by
  `CaptureUrlHostPortLookupKey`, `CaptureDefaultPortHostSuffixLookupKeys`,
  and `CaptureClientApiServerClockOffsetEntries`; CompanionTools model cases
  use synthetic inputs for key normalization, default/non-default ports,
  case folding, multiple labels, and missing hosts.
  `CaptureClientApiAdjustedTimestamp` models the native 32-bit
  timestamp-plus-offset arithmetic. Separately, CompanionTools contains
  binary guards for the direct key formatter, lookup order, `strchr` suffix
  path, and direct/suffix value writes, based on a different
  `FirefallClient.exe.original` sample, not the active binary identified
  above.
- `0xBC1680`, called by `ClientApi_PumpRequestWorker` at `0xBC338D`, inserts
  or updates the direct `host:port` entry and, for default ports, the same
  suffix entries. The worker extracts the `"date"` response header and parses
  it at `0xBCB5A0` using the HTTP-date layout
  `"%3s, %d %3s %d %d:%d:%d %3s"`, `_strnicmp` month matching, and
  `_mkgmtime64`. The worker passes the low 32 bits of parsed server time
  and current `_time64()` to the updater; its subtraction at `0xBC16C2`
  uses 32-bit arithmetic and stores the result in node field `+0x14`.
  Lookup `0xBC1460` adds the
  matching offset to the input timestamp; no match leaves the timestamp
  unchanged. `0xBC4CB0` returns an existing value slot or inserts a missing
  key, and `0xBC7A10` performs balanced ordered-tree insertion. The previously
  documented sample-mapped bytes/imports and CompanionTools guards for this
  date/clock-offset path are from a different `FirefallClient.exe.original`,
  not the active binary.
- A later read-only check of the pinned sample confirms the call at
  `0xBC338D` and the current-time source: `0xBC2B65–0xBC2B6C` saves the
  IAT VA `0x1AC48D8` function pointer, identified in that PE as
  `MSVCR120.dll!_time64`. After the parsed 64-bit date passes the `-1`
  sentinel check, `0xBC3373` calls that pointer with null and passes only
  its EAX low DWORD to `0xBC1680`; the parsed low DWORD is passed in EDX.
  At `0xBC16C2` the updater subtracts the former from the latter. The live
  import binding, actual timestamps, and path execution remain unobserved.
- The pinned parser returns `EDX:EAX = -1` for null/empty input, fewer or
  more than eight scanned conversions, or a final token whose first byte is
  not `G` or third byte is not `T` (`0xBCB5B0–0xBCB634`). The middle byte
  is not a rejection test: `0xBCB638–0xBCB648` writes 1 to the `tm` flag at
  `+0x20` if it is `D`, otherwise 0. `GMT` therefore passes this local gate;
  other middle bytes can also pass. The parsed weekday is not subsequently
  checked, and an unrecognized month reaches `_mkgmtime64` with the
  zero-initialized month field still zero. The bounded body contains no
  explicit numeric range check before that call and returns its result
  directly. CRT validation, normalization, live imports, and observed server
  inputs remain unknown.
- At `0xBC3307–0xBC3345`, the pinned worker initializes and searches for
  literal `date` in the response tree. The search helpers `0x3104D0` and
  `0x316840` use case-sensitive bytewise comparisons. A sentinel result,
  null value, or empty value skips the parser at `0xBC3350–0xBC335F`.
  The `HEADERS_AVAILABLE` producer parses raw headers and calls name
  lowercasing helper `0x12B9B00` at `0xBC22C6` before ordinary map insertion
  at `0xBC2313`; the helper includes a `tolower` fallback. Thus differently
  cased ASCII `Date` names are normalized on this path before the
  case-sensitive lookup. Other producers, duplicate handling, and runtime
  header contents remain unverified.
- In the ordinary-header insertion helper, `0x31EAD0` either links the
  candidate via `0x31E930` or, when the final ordering predicate is false,
  cleans up the candidate subobject and candidate at
  `0x31EBE8–0x31EBF5`, returns the selected node, and sets its result flag to
  zero. That rejection block does not directly write the selected node's
  value at `+0x14`. Equal keys make the predicate false, but its false result
  alone is not proof of equality; complete duplicate policy and cleanup
  side effects are not established by this bounded trace.
  Active-sample disassembly additionally shows `0x326A20` conditionally
  decrementing references and clearing the candidate's `+0x14` and `+0x10`
  fields, in that order, if the intervening calls return
  (`0x326A56–0x326ADE`). Whether the selected node aliases the candidate,
  shares its referents, or is affected indirectly by cleanup remains unknown.
  At this caller, `0xBC7440` obtains the candidate from `0xBC7B70` and
  supplies its `+0x10` address as the key. `0xBC7B70` calls `0x31E260`,
  whose allocator request is `0x18` bytes; after a zero result it calls an
  indirect target and then continues to writes if that call returns
  (`0x31E260–0x31E293`). The request alone does not establish a successful
  allocation, distinctness from an existing node, or the failure outcome.
  REA's PE import evidence
  `ev_b8bc84aa2f47b3d934d4c52bdf772548ade743a5b74a34e55d5a7b9183eff681`
  identifies the file-image IAT entry at VA `0x1AC4424` as
  `MSVCP120.dll!?_Xbad_alloc@std@@YAXXZ`; the loaded target and outcome
  are not observed.

Round 20 Ghidra evidence: lookup-function mapping
`ev_85c21e6771e7a10a12647eed40898275c5f31f3db13cc42ac6f58eaccff7db47`
maps VA `0xFC2060` to raw `0xBC1460`; the earlier report's VA `0xFC1460`
maps instead to raw `0xBC0860`
(`ev_a3b924126b652ad72aa391851c56acae5ea83b1d37796c1bc2e3e935ca1fe45a`).
The string mapping for VA `0x1C73534` to raw `0x1872134` is
`ev_c3fe3743d35b8e9de6b059d76ec5dc799505915531d8fccc327b859e605d4521`;
the lookup-function and pseudocode records are
`ev_e36b497c53759c76d585165d52dcdaeac5f06434ad0b50b668692a34b4f501e7`
and `ev_78db2b6c1a8fa84c68662281982478bff42d03f7da40bce13f00b740eed6a03c`.
The separate round-20 report had no REA/IDA access: its raw-byte notes are
supporting observations, but its incorrect PE coordinate is not used. These
are static observations, not runtime provider verification or outcomes;
indirect-call and API return outcomes were not established.

## Unresolved
- The application policy for the learned server clock correction, including
  how long entries persist and when they are invalidated, is unknown. The
  PE-section-mapped string at VA `0x1C73534` is at raw `0x1872134`; a flat IDA
  read at raw `0x1C73534` instead returns unrelated text, so continue to use
  PE section mapping for data addresses.

# Round 21: ClientApi adjusted-time query field

## Observed
- The active sample pinned in Round 20 was independently hash-verified by the
  auditor before and after this analysis. In request handler `0xBC1990`,
  `0xBC1460` is called at raw `0xBC1A18`. Its return is pushed at
  `0xBC1A3F` and remains on the stack across an intervening indirect call
  through `[eax+0x0c]`; it becomes builder `0x12E4100`'s `[ebp+0x1C]`
  argument, formatted as `tc`. The indirect call's return is pushed at
  `0xBC1A61` as builder argument `[ebp+0x18]`, which is used in the `hbody`
  preparation path, not as `tc`.
- Builder `0x12E4100` formats its `tc` argument as the unsigned `tc` field
  in the inner request query.
- PE-mapped sample VA `0x1C57568` contains
  `ver=%d&tc=%u&nonce=%04x%04x%04x%04x&uid=%s&host=%s&path=%s&hbody=%s&cid=%llu`.
  The version argument is fixed at `2`; four calls to imported `rand()` supply
  nonce values truncated to 16 bits and rendered as four-digit lowercase hex;
  the named string fields are supplied in the order `uid`, `host`, `path`, and
  `hbody`; the `cid` conversion consumes a 64-bit unsigned value from two
  adjacent object words. The three other string inputs pass through raw
  helper `0x12E4810`. The local `hbody` value is prepared through the call
  chain `0x12EE8F0` -> `0x12EE980` -> `0x12EE800`: `0x12EE8F0` processes
  input, `0x12EE980` retrieves a 20-byte digest, and `0x12EE800` converts it
  to lowercase hexadecimal. The hash algorithm and the input's meaning were
  not established in this bounded pass.
- Builder `0x12E4100` then wraps the inner query as the middle `%s` in
  `"Red5 %s %s %s"` at VA `0x1C576D0`; the other two fields are separately
  constructed strings. `CaptureClientApiRequestQuery` is a formatting
  projection over supplied strings and omits the native string-preparation
  path. CompanionTools contains synthetic-input checks for this projection
  and separate binary guards based on a different `FirefallClient.exe.original`
  sample, not the active sample.

Round 21 Ghidra evidence: builder VA `0x16E4D00` to raw `0x12E4100`
(`ev_16c1f9699cc3ad54735a692b25f01839956435e85df9ad16e17e3ff59ea5913b`);
format-string mappings to raw `0x1856168` and `0x18562D0`
(`ev_4c2c8afd0a0cdf7914d95d0b17248ca937c4d96e646129b4f4302471f3d9eab0`,
`ev_946440188300e270d0064c8ba755227d49ee090f0d8b50141f221746f32e4982`);
and formatter-callsite VA `0x16E4F99` to raw `0x12E4399`
(`ev_c772ac69df708c62f92be36f26af6fee1477dacf0393bf912abaa7b5677c0b57`).
The raw string reads confirm the query and wrapper formats; the flat IDB does
not resolve those PE VAs as string addresses, so use the mapped file offsets.
The agents' reports lacked REA/IDA access and are supporting static observations,
not live-provider verification. The target was not executed or modified.

## Unresolved
- The native text encoding and semantic roles of several string/ID fields
  beyond their literal query keys remain unknown.

# Round 22: ClientApi request signatures

## Observed
- Code coordinates in this round are flat IDA/raw file offsets. The hex table
  operand is PE VA `0x1C58590`, which maps to raw `0x1857190`; the mapped bytes
  are `0123456789abcdef`.
- Builder `0x12E4100` enters a CryptoAPI SHA-1 construction using the key
  pointer at object `+0x3C`; a null pointer is replaced with the empty-string
  buffer and length zero before the helper call. The helper reports a null or
  shorter-than-eight-byte key, but whether that reporter returns is unknown.
  If it does return, `0x12EEB34–0x12EEB5F` continues rather than locally
  rejecting the key; a length below eight selects the copy at `0x12EEC37`,
  followed, if that call returns normally, by `CryptCreateHash` at
  `0x12EEC5A`. Key validity and the diagnostic's runtime behavior are unknown.
  It enters a second construction using `+0x40` only when that pointer is
  nonnull and its measured length is nonzero. Otherwise, the second digest
  buffer remains initialized empty and is passed as the third `%s` field.
  Import evidence identifies `CryptCreateHash`, `CryptHashData`,
  `CryptGetHashParam`, and `CryptDestroyHash`; the hash-algorithm argument is
  `0x8004` (CALG_SHA1). Helper `0x12EEAD0` reduces keys longer than 64 bytes
  to the 20-byte hash, zero-pads the key block, then hashes its XOR-with-`0x36`
  inner pad. `0x12EECF0` appends the query bytes. `0x12EED70` completes the
  inner SHA-1 digest, hashes the key-block XOR `0x5C` plus that digest, and
  obtains the outer digest.
- `0x12EE800` converts each 20-byte digest to 40 lowercase hexadecimal
  characters using the table at VA `0x1C58590`. The two strings become the
  first and third fields of `"Red5 %s %s %s"`, surrounding the query.
  `CaptureClientApiRequestSignature` models byte-level HMAC-SHA1 and
  lowercase-hex conversion. Its known-vector test uses synthetic inputs; the
  import/table guards inspect the separate `FirefallClient.exe.original`,
  not the pinned active executable.

Round 22 Ghidra evidence: builder VA `0x16E4D00` / raw `0x12E4100`
(`ev_9c0e9cab8fa02018bc337df06097ae7e6117ea460a87914cc9869f056099840a`)
and builder pseudocode
(`ev_24b2e241c44ed080889d8cfb540d403f9e3ef173ffad58761f542e932bb856e7`).
Helper mappings: VA `0x16EF6D0` / raw `0x12EEAD0`
(`ev_87bf026e43868381530d09562854dc83f52204b5171e45f95b8e9edb21c2d0a6`),
VA `0x16EF8F0` / raw `0x12EECF0`
(`ev_c42ff01a46bd54eb0de9f82b46f739e6145d80ca65fbebc38bee6c252727ef9b`),
VA `0x16EF970` / raw `0x12EED70`
(`ev_753f3aaceb25455eb6a51e75ba5701ebb7bf7ec8568ebbed56e329b0da315449`),
and VA `0x16EF400` / raw `0x12EE800`
(`ev_b689500f0d9b300bb72621f478c0bbb3301ec7583bdb1fdb901fd7389cf88269`).
Active-file import Evidence
`ev_1f7b34da09dc9c75fc4db724dfad1842e2be8b52ef85512a67e28a98213b8e09`
identifies ADVAPI32 imports at VAs `0x1AC4038`, `0x1AC402C`, `0x1AC4010`,
and `0x1AC4030`; table mapping Evidence
`ev_819cfd05cf3e3f9ccababf10a43e7298883a80fef0a3dc252ba8265c990ac003`
maps VA `0x1C58590` to raw `0x1857190`. These records support static
construction and coordinate claims, not runtime key values or outcomes.

## Unresolved
- Runtime sources and semantics of both signing keys, whether the `+0x3C`
  empty/short-key path is reached, whether its diagnostic returns, and the
  native text encoding used when hashing the query remain unresolved. The
  `+0x40` second construction is explicitly gated by a nonnull pointer and
  nonzero measured length; its runtime source remains unknown.

# Round 25: ClientApi signature header key

## Observed
- Active-sample Ghidra pseudocode and assembly for VA `0xFC2590` (raw
  `0xBC1990` under the repository's `.text` mapping) show the request value
  being built by `0x16E4D00`, key VA `0x1BB5328` passed to the string helper,
  and a map lookup/insert using the head at `this+0x20`. The returned value
  slot is conditionally replaced with the new signature. Ghidra's source
  mapping places the key bytes at raw file offset `0x017B3F28`, where the
  literal is `"X-Red5-Signature"`; it is modeled as
  `ClientApiRequestSignatureHeaderName`. Evidence:
  `ev_9209cc2e507772fe2f38e5c16bc209f4b63be89ca8f8178a32f460fb2e1abf2d`,
  `ev_372434fcd356e70b2347ca8acd045ef197b5cf6f3cecb1575d7006ce970c7a8c`,
  `ev_235273ce9f1ec65afe5632d37560a4859f96ee609440c08be46e15122e506c68`,
  and `ev_c7ca3bed052a06c88b23d76d672e9fc0af3acb77afe13d18f6033397ed4315e4`.
- The header-shaped key supports interpreting the signed query as an HTTP
  request header. Coordinator Ghidra confirms
  `ClientApi_PumpRequestWorker` calls through slot `0x1AC4CF4` at worker VAs
  `0xFC3C69` and `0xFC3D7E`
  (`ev_ad69c04b9939bd921e7b35a9a97d30ba707573a0be403fb30bdc8b0404e9bce3`,
  `ev_942fc070a17de6c6dcc80284beeb04a6c547db8ddba294cad9987c9270c0c904`).
  The pinned PE import table identifies the slot as
  `WINHTTP.dll!WinHttpAddRequestHeaders` (`ev_5596d63a659db70a807f266771a8e272acc32c7843833646079b75aa9e23abfd`),
  and Ghidra's string inventory identifies VA `0x1C736C8` as
  `"%s: %s\r\n"` (`ev_3ed3f8b5d41a5f9356f8c4cd7ed6644831719443b10e96ca3ae8ec2f3cc7dd8d`).
  The agent's bounded local observations and the CompanionTools binary
  guards independently describe both worker callsites, but those guards load
  `FirefallClient.exe.original`, not the pinned active sample.
  `CaptureClientApiRequestHeaderLine` models the map-entry format.

The supporting MAI Code 2 Flash report had no REA/Ghidra/IDA access and ran no
tests, so its byte observations are not provider verification. The coordinator's
cited Ghidra and PE-import records above are the active-sample cross-checks.

## Unresolved
- The worker tree's precise relation to the map object at `request+0x20` is
  inferred from the matching name/value layout and store path; a full request
  object type has not been reconstructed. Runtime header submission and
  callback/network outcomes were not observed.

# Round 26: ClientApi request timer defaults

## Observed
- `ClientApiRequest_Reset` at IDA address `0xBC1280` calls the imported
  `timeGetTime` at `0xBC1367` and writes the returned 32-bit tick at request
  offset `+0x68`. It then decrements EAX and writes that value to offsets
  `+0x6C`, `+0x70`, and `+0x74` (`0xBC136D` through `0xBC1377`).
- Ghidra assembly for the pinned active sample confirms the call at VA
  `0xFC1F67`, the `+0x68` store, `DEC EAX`, and all three predecessor stores
  (`ev_41c90663b7cac5dbdf8a247a9bf9f1944a971a593861b6fa9d1be04405175afe`).
  Active PE import Evidence identifies IAT slot `0x1AC4D24` as
  `WINMM.dll!timeGetTime`
  (`ev_69cb517e3682b1474c16471eb457fa2e257ed48d34631bd96e217e36c4e7443a`).
  A paired local static comparison reports the same bounded call/store bytes
  in `FirefallClient.exe.original`; its distinct SHA-256 is
  `e0e8448393ac1ce05be73e06f62dd70e3eff3404cc2e7aaf3f04c79dec0de235`,
  while the pinned active target is
  `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
- `ClientApiRequestTimerDefaults` models the tick and its predecessor with
  unsigned 32-bit wraparound. CompanionTools covers both ordinary and zero
  tick behavior; its binary assertion loads `.original`, not the pinned active
  target. These checks were inspected but not run during this audit.

## Interpretation and unresolved details
- The initialized fields likely participate in request timeout/elapsed-time
  tracking, but their individual runtime roles have not been traced. Do not
  conflate this millisecond tick source with the `_time64` seconds used by
  the server-adjusted query timestamp.

# Round 27: ClientApi request timer lifecycle

## Observed
- The same `timeGetTime` import is sampled at three further request lifecycle
  points. `dispatch_control_routine_BC43C0` (`0xBC43C0`) links the request into
  the tracker at `0xBC4503`, then calls the import at `0xBC4508` and stores the
  result at request `+0x6C` (`0xBC4512`).
  The lookup's nonnull node value bypasses route-entry setup; otherwise a
  second slot lookup may allocate a `0x38`-byte entry
  (`0xBC445D–0xBC44D4`). If that path still yields null, a diagnostic
  precedes the common call; if it returns, the call is made with null ECX
  (`0xBC44E3–0xBC4503`). Runtime allocation and diagnostic effects are unknown.
- `ClientApi_PumpRequestWorker` (`0xBC2B30`) calls the `WinHttpOpenRequest`
  IAT at `0xBC2DB7` when a URL is available. The worker loads the
  `timeGetTime` IAT entry into a stack-local function pointer at `0xBC2B9D`;
  both URL branches converge on an indirect call through that pointer at
  `0xBC2DD5` and store the result at request `+0x70` (`0xBC2DE1`). When no URL
  is available, the branch still samples the tick before the handle check.
- In the worker's response-completion path, after response processing and
  immediately before acquiring the request callback pair, it samples the same
  stack-local pointer at `0xBC37C9` and stores the result at request `+0x74`
  (`0xBC37D5`).
- Ghidra assembly for the pinned active executable confirms the dispatch call
  order (request-link helper, `timeGetTime` IAT call, then `+0x6C` store), the
  worker's indirect tick calls and `+0x70` store, and the completion tick call
  and `+0x74` store (`ev_634946e8c003fa34bfa71ae7f69f6ee18620ce7c5853a6b4fbf902a599a20327`,
  `ev_3a6b5d1d001a18dc73b075bf4b909a2aef61c6c6cb52a125b32198e06d09dd77`).
  Active PE import Evidence confirms `WINMM.dll!timeGetTime`,
  `WINHTTP.dll!WinHttpOpenRequest`, and `WINHTTP.dll!WinHttpCloseHandle`
  (`ev_69cb517e3682b1474c16471eb457fa2e257ed48d34631bd96e217e36c4e7443a`).
  A paired local static comparison reports the same bounded lifecycle bytes
  and import identities in `.original`; its identity remains distinct from
  the active target. CompanionTools loads `.original` and checks the reset
  sequence and three lifecycle store bytes, but not the lifecycle call/branch
  instructions. Those assertions were inspected but not run during this audit.

## Interpretation and unresolved details
- The stores provide request tracking, open-branch, and pre-callback tick
  checkpoints, but no elapsed-time arithmetic or consumer of these specific
  fields has been established. Their intended timer policy remains unresolved.

# Round 28: ClientApi WinHTTP callback close transitions

## Observed
- Coordinator Ghidra pseudocode and assembly for the pinned active sample
  (SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`)
  identify VA `0xFC32E0` as the callback (`0xBC26E0` under the repository's
  `.text` mapping). It compares the callback handle with the context handle;
  a mismatch reports a diagnostic and then continues. For status `0x800`,
  VA `0xFC331D` sets response-kind at context `+0x18`, offset `+8`, to 3 only
  when zero; VA `0xFC3328` clears the context handle. When byte `+0x11` is set,
  the callback invokes the object at `+0x18` with argument 1 only when it is
  nonnull, clears that pointer, then calls the cleanup helper at VA
  `0xFC3346`. The helper target is VA `0x16C9960`; although Ghidra flags the
  call as no-return, the helper has a static return epilogue at raw
  `0x12C9458–0x12C945B`. Runtime return behavior remains unknown. Evidence:
  `ev_e5db79123e4ad4b8c62482336646f0fec00bfe8a1a3838c8020accfd8526e0c8`,
  `ev_fa2b34801d3cd000b54c5f6ba0baf7c9b0dbc2fa529c6a9f3e7ee8c73b15a302`,
  `ev_57756160ba4e4e14a8727d02196480c0ba7c1724a58ef64e3dc34f780bf788d7`.
- For other statuses, dispatch is skipped once context `+0x14` is nonzero.
  Otherwise the callback calls dispatcher VA `0xFC29A0` (`0xBC1DA0` under
  the same mapping). A nonzero result is saved to context `+0x14` if still
  empty, response kind is set to 4 only if unset, and the callback closes
  the original handle through IAT slot `0x1AC4CF8`. The pinned PE import
  table identifies that slot as `WINHTTP.dll!WinHttpCloseHandle`
  (`ev_5596d63a659db70a807f266771a8e272acc32c7843833646079b75aa9e23abfd`).
  Ghidra pseudocode for the dispatcher is retained as
  `ev_e00beb871a698b55afb5b002f2e0bdf8c30f500a7bcd73f84e7e563001dca2a6`;
  it exposes several status branches but does not complete the status map.
- A bounded default branch is now resolved: unsigned status greater than
  `0x80000`, excluding exactly `0x100000`, `0x200000`, and `0x400000`,
  reaches `0xBC2594`, which jumps to the zero-result epilogue at `0xBC20CD`.
  With the stack-cookie check taking its normal matching path, EAX remains
  zero and the callback's result test at `0xBC2767` skips its nonzero-result
  close path. IDA and pinned file bytes support this subset only; other
  statuses, exceptional cookie behavior, live notification values, and
  other effects remain outside this conclusion.
- Separately, status `1` reaches the same zero-result epilogue via
  `0xBC1DE5–0xBC1E1B`. If context `+0x14` is zero and the cookie check
  returns normally with EAX preserved, the callback skips its error-state
  and close path; a nonzero context skips dispatch instead. A handle mismatch
  can still invoke the earlier diagnostic. This is a static route, not an
  observed notification.
- Status `0x400000` branches to `0xBC263F`: it calls slot `+0x0C` on the
  embedded request object at `+0x2C`, then compares context `+4` unsigned
  with the returned value. If context `+4` is at least that value, it clears
  request `+0x64` and calls `WinHttpReceiveResponse` with context `+0` and
  zero (`0xBC2588–0xBC258E`, `0xBC263F–0xBC26B4`). The virtual target,
  live status, API result and side effects remain unobserved.
- On the below-threshold branch, the same embedded receiver's slot `+0x0C`
  is called again. The code subtracts the context `+4` value from this
  second return modulo 2^32, caps the unsigned result at `0x10000`, and
  supplies it with the context value and zero to slot `+4`; that return is
  then used in a `WinHttpWriteData` call (`0xBC2655–0xBC267F`). The first
  comparison does not prove that the second return or target is unchanged,
  or that subtraction cannot wrap. The `0x100000` status arm also falls
  through to this shared comparison after its earlier work
  (`0xBC25D2–0xBC263F`); actual targets and API results are unknown.
- Request constructor `0x3843F0` installs vtable VA `0x1C80CC4` at
  `+0x2C` (`0x38444C`), though later calls and live identity can change
  the applicable value. If retained, its file-image slots `+0x0C` and `+4`
  select raw `0x12CB9C0` and `0x12CB960`, respectively. The former returns
  zero for null receiver `+4`, otherwise DWORD `+0x0C` of that pointee.
  The latter calls its own virtual slot `+0x0C`, diagnoses an unsigned
  offset above that result, then calls `0x12CBCB0` with the result and 1
  if the diagnostic returns; afterward it returns pointee `+4` plus offset
  or zero when receiver `+4` is null (`0x12CB960–0x12CB9CD`). The nested
  virtual call and helper effects also remain conditional.
- The previous bounded local audit of
  `FirefallClient.exe.original` reported the same callback store/call
  addresses, and CompanionTools checks those instructions and the import
  slot in `.original`. Those checks are not independent checks of the pinned
  active file; the Ghidra evidence above is.

## Interpretation and unresolved details
- The callback has explicit handle-closing and close-after-dispatch paths,
  and the status map has since been partially verified in Rounds 32 and 45.
  The meanings of response-kind values 3 and 4 and runtime callback effects
  remain unresolved.

# Round 29: ClientApi response context layout

## Observed
- `ClientApiResponse_Ctor` (`0x3845D0`) initializes a 0x20-byte response
  object and calls `ClientApiResponse_Reset` (`0xBC11D0`). Reset clears
  offsets `+4`, `+0xC`, and `+0x14`, sets `+8` to 1, initializes the
  tree-shaped sentinel at `+0x10`, and clears shared-text fields at `+0x18`
  and `+0x1C`.
- `ClientApi_PumpRequestWorker` allocates `0x20` bytes for this object, then
  stores its request pointer at response `+4` and sets response `+8` to 0.
  The callback previously traced changes `+8` to 3 on HANDLE_CLOSING or 4
  after a nonzero status-dispatch result. These are enumerated as observed
  states only; their broader meanings remain unresolved.
- CompanionTools now verifies the reset stores, constructor-to-reset call,
  allocation size, request pointer/kind initialization, and kind values.

## Interpretation and unresolved details
- The sentinel at `+0x10` appears to head an ordered container, likely the
  response's header collection based on its use in status/header processing;
  that association is not established by constructor code alone. The purpose
  of fields `+0xC`, `+0x14`, `+0x18`, and `+0x1C` is still unknown.

# Round 30: ClientApi response ownership

## Observed
- The response vtable's first code pointer resolves to `0x3845B0`, which
  forwards to destructor `0x3844B0`. That destructor releases shared-text
  fields at `+0x18` and `+0x1C`, then destroys the tree rooted at `+0x10`
  through `0x326EF0`.
- `ClientApi_DispatchWinHttpStatus` inserts response header name/value pairs
  into the container at response `+0x10`, supporting its identification as
  the owned response-header tree. The field-specific meaning of `+0x14` and
  the two shared-text values remains unresolved.
- CompanionTools checks the destructor's text-field cleanup and tree
  destructor call against the sample.

# Round 31: ClientApi WinHTTP callback context

## Observed
- `ClientApi_PumpRequestWorker` allocates a 0x1C-byte context at `0xBC2D0E`.
  It clears the context, explicitly zeroes byte `+0x11` and dword `+0x14`,
  stores the `ClientApiResponse` pointer at `+0x18`, and later stores the
  opened WinHTTP request handle at `+0`. The sample IAT slot `0x1AC4D0C`
  resolves to `WINHTTP.dll!WinHttpSetStatusCallback`; the call at `0xBC31E9`
  registers the callback with all notification bits (`0xFFFFFFFF`) and
  reserved argument zero. At `0xBC31F8`, the worker pushes this context as
  the final `dwContext` argument to `WinHttpSendRequest` (`0x1AC4D10` resolves
  to `WINHTTP.dll!WinHttpSendRequest`).
- `ClientApi_WinHttpStatusCallback` compares the callback's handle with
  context `+0`; a mismatch logs a diagnostic but continues. It gates
  non-closing status dispatch on context `+0x14`, accesses the response
  through `+0x18`, and tests byte `+0x11` on HANDLE_CLOSING.
- No nonzero write to byte `+0x11` was found in `ClientApi_PumpRequestWorker`;
  whether another path sets it and what ownership behavior it enables remain
  unresolved. Other context fields at `+4`, `+8`, `+0xC`, and `+0x10` are kept
  unnamed.
- CompanionTools checks the sample allocation size, initial flag/result
  stores, subsequent handle/result/response stores, and the callback/send
  import slots and callsites.

# Round 32: ClientApi WinHTTP response stages

## Observed
- `ClientApi_DispatchWinHttpStatus` (`0xBC1DA0`) handles callback status
  `0x100000` by counting completed upload bytes, updating request progress,
  and calling `WinHttpReceiveResponse` (`0x1AC4CE0`) after upload completion.
- Status `0x20000` queries the numeric response status and raw response
  headers through `WinHttpQueryHeaders` (`0x1AC4CE4`). The parsed header
  pairs are inserted into the response tree at `+0x10`, then the dispatcher
  calls `WinHttpQueryDataAvailable` (`0x1AC4CE8`).
- The header parser treats normalized `content-type` specially: after
  lowercasing the name, an exact comparison selects the value-assignment
  helper on response `+0x18`, while other names reach tree insertion at
  response `+0x10` (`0xBC22C6–0xBC2313`). Actual headers, prior field state
  and runtime helper effects remain unknown.
- For the numeric query at `0xBC2184`, zero return takes the error-helper
  path; a nonzero return stores the output DWORD at response `+0x0C`.
  The following raw-header query at `0xBC21C6` uses a null buffer and a
  zero-initialized length local. Its return is overwritten without a test:
  the subsequent branch tests that local instead. A nonzero local leads to
  allocation and another header query at `0xBC21FD`, whose return is tested.
  The probe's runtime error, output validity and loaded import target remain
  unobserved.
- On the nonzero-length branch, `0xBC21D4–0xBC21E5` passes twice that
  DWORD to `0x12B8030`, or `0xFFFFFFFF` if the multiplication overflows.
  Its return is passed to the later query without an intervening null check.
  If that query returns zero, `0xBC2203–0xBC220C` calls `0x12C8D60` before
  reading `GetLastError`; the value read is not established as the original
  query error. Helper effects and runtime outcomes remain unknown.
- Status `0x40000` reserves response-body capacity and starts
  `WinHttpReadData` (`0x1AC4CEC`). Status `0x80000` appends read bytes to
  response text at `+0x1C`, then requests more available data. A zero-byte
  read assigns observed response kind 1 if unset and returns the terminal
  result.
- On the nonzero `0x80000` path, the byte count is added to context `+8`
  modulo 32 bits. If context `+0xC` is zero, a `content-length` header
  lookup and base-zero conversion supply a cached value, with missing or
  zero converted values replaced by 1. A cached value greater than 1 is
  used as the progress denominator; otherwise a separate calculation is
  used. The resulting floating ratio is stored at request `+0x64`
  (`0xBC2443–0xBC250C`). Its fallback policy and runtime values remain
  unknown.
- Statuses `0x10000`, `0x200000`, and `0x4000` have separate secure-failure,
  request-error, and redirect handling paths. Redirect policy and the exact
  response-kind meanings are not fully established.
- CompanionTools checks the import-slot names, representative indirect call
  sites, and the callback-status numeric values against the sample/model.

# Round 33: ClientApi redirect header replay

## Observed
- On dispatch of status `0x4000`, the redirect arm clears response `+8`
  before checking request header count and context byte `+0x10`
  (`0xBC1F3D–0xBC1F5B`). Either a zero count or nonzero byte then reaches
  the zero-result epilogue without replay. This assumes valid pointers and
  normal return; a pre-existing nonzero context `+0x14` prevents dispatch.
- In `ClientApi_DispatchWinHttpStatus` (`0xBC1DA0`), the `0x4000`
  redirect branch calls `WinHttpCrackUrl` at `0xBC1F8C` and compares its
  parsed host text with the request's stored host text through `0x2FC540`
  (`0xBC1FF0`).
- The branch returns without replay when request `+0x24` is zero or callback
  context byte `+0x10` is already set. When the host comparison is unequal,
  it walks the request header tree, formats each entry into a temporary
  buffer, and calls
  `WinHttpAddRequestHeaders` at `0xBC2085` with `0x80000000`
  (`WINHTTP_ADDREQ_FLAG_REPLACE`). It then sets context byte `+0x10` at
  `0xBC20B5`.
- Round 34 identifies the request gate as a header count; Round 35 resolves
  the host comparison's file-image import. CompanionTools checks the import
  names, host-comparison call, replacement flag, header submission, and
  one-shot context-flag store.

# Round 34: ClientApi request header tree count

## Observed
- `ClientApiRequest_Reset` (`0xBC1280`) clears the DWORD at request `+0x24`
  while resetting the tree sentinel at `+0x20`.
- Request header insertion at `0xBC1990` passes `request+0x20` to the
  find-or-insert helper `0x4969A0`. Its insertion path enters the generic
  ordered-tree insert at `0x31D720`; the node-insert helper increments the
  container's `this+4` DWORD at `0x31E95F`. This confirms request `+0x24` is
  the header-tree element count.
- The `REDIRECT` handler's `request+0x24 != 0` condition is therefore a
  nonempty-header gate, not an unexplained request flag. CompanionTools checks
  the reset store, request tree base, insertion chain, and increment.

# Round 35: ClientApi redirect host comparison

## Observed
- The comparison helper `0x2FC540` calls import slot `0x1AC48A8` and tests
  for a zero return. Resolving the slot in the original PE import table
  identifies it as `_stricmp`, so redirect host comparison ignores ASCII
  case.
- An equal-host result branches directly to local cleanup and the zero-result
  epilogue, bypassing the `+0x10` store (`0xBC1FF0–0xBC1FF7`,
  `0xBC20B5–0xBC20CD`). Thus this branch does not locally consume the
  replay flag; later callback ordering and other writers remain unknown.
- The request URL parser at `0xBCE800` stores the host at request `+0x10`
  and calls `0x12B9B00` to lowercase the host; that helper calls imported
  `tolower` at IAT slot `0x1AC4978`.
- CompanionTools now verifies both IAT names and the host-normalization and
  comparison callsites.

# Round 36: Redirect comparison is host-only

## Observed
- The URL parser receives `request+0x0C`; its outputs are scheme at `+0x0C`,
  host at `+0x10`, port at `+0x14`, path at `+0x18`, and query at `+0x1C`.
- The redirect branch initializes `URL_COMPONENTS` with size `0x3C`, calls
  `WinHttpCrackUrl`, terminates its returned host using the returned host
  length, converts that host to shared text, and compares it against
  `request+0x10`. It does not read the cracked scheme or port for this
  comparison. Therefore only a host change triggers the observed
  cross-host header-replay condition; a scheme-only or port-only change does
  not.
- The replay flag is in callback-context byte `+0x10`, initialized to zero
  with the adjacent `+0x11` cleanup flag. It is set after the stored headers
  have been traversed and submitted, so subsequent redirect callbacks for
  this context skip replay. CompanionTools now includes the host-only policy
  cases and guards the URL-component offsets.

# Round 37: ClientApi automatic redirect limit

## Observed
- `ClientApiRequest_Reset` (`0xBC1280`) writes word `0x0205` at request
  `+0x3C` (`0xBC12CD`) and clears byte `+0x3E`. In
  `ClientApi_PumpRequestWorker` (`0xBC2B30`), `0xBC2F2F` zero-extends only
  request byte `+0x3C`; `0xBC2F2D` pushes a four-byte value length and
  `0xBC2F44` calls `WinHttpSetOption(handle, 0x59, &value, 4)`. Original
  sample IAT slot `0x1AC4D08` resolves to `WinHttpSetOption`. Microsoft's
  WinHTTP option reference names `0x59` as
  `WINHTTP_OPTION_MAX_HTTP_AUTOMATIC_REDIRECTS`; the initialized value is 5,
  while the call reads the current byte. The adjacent byte `+0x3D` is a separate retry
  limit initialized to 2, and `+0x3E` is the retry counter cleared at reset;
  their worker use is detailed in Round 50. CompanionTools checks the IAT,
  reset bytes, complete option-setup instruction sequence, and modeled
  redirect limit.
- The return is tested at `0xBC2F4A`: a zero result logs
  `Unable to limit redirects to %d` using the current request byte
  (`0xBC2F4E–0xBC2F62`, literal at raw `0x18722D4`). If the diagnostic
  returns, both outcomes join at `0xBC2F65`, which tests request `+0x24`;
  zero branches to `0xBC3104`. This failure branch does not itself return
  or set a response kind.

## Interpreted
- The client attempts to set the automatic redirect ceiling, initially five.
  A zero API return does not establish that the ceiling was applied; later
  request outcome, runtime byte value, and diagnostic side effects remain
  unknown.

# Round 38: ClientApi per-URL proxy configuration

## Observed
- `ClientApi_PumpRequestWorker` (`0xBC2B30`) enters the proxy path only when
  global-object byte `+0x10` and DWORD `+0` are nonzero. It builds a
  `WINHTTP_AUTOPROXY_OPTIONS` structure with `dwFlags=2`,
  `lpszAutoConfigUrl` from global-object `+4`, and
  `fAutoLogonIfChallenged=TRUE`; its other auto-detect/reserved fields are
  zero. It formats the request URL and calls `WinHttpGetProxyForUrl` at
  `0xBC2E7F` (original PE IAT `0x1AC4D00`).
- A successful lookup supplies a 12-byte `WINHTTP_PROXY_INFO`, passed to
  `WinHttpSetOption(handle, 0x26, &proxyInfo, 12)` at `0xBC2EEB`. If the
  lookup fails, the worker queries the current `WINHTTP_OPTION_PROXY` with
  `WinHttpQueryOption` at `0xBC2EB9`, then sets that value only when the query
  succeeds. A failed fallback query logs and skips the set. Both optional
  proxy strings are released with `GlobalFree` at `0xBC2F18/0xBC2F25`.
- The original PE import table maps slots `0x1AC4D00`, `0x1AC4D04`,
  `0x1AC4D08`, and `0x1AC4320` to `WinHttpGetProxyForUrl`,
  `WinHttpQueryOption`, `WinHttpSetOption`, and `GlobalFree`. Microsoft's
  WinHTTP references identify option `0x26` as `WINHTTP_OPTION_PROXY` and
  auto-proxy flag `2` as `WINHTTP_AUTOPROXY_CONFIG_URL`. CompanionTools
  verifies the imports, option setup, fallback query/set sites, and the
  automatic-proxy field values.

## Interpreted
- When enabled, the client resolves a proxy per request URL through its
  configured PAC URL and applies the returned proxy info to the request
  handle. On lookup failure, it attempts to retain the handle's existing
  proxy settings.

## Unresolved
- Names and initialization source for the global object fields at `+0`,
  `+4`, and `+0x10`.

# Round 39: ClientApi WinHTTP session settings

## Observed
- `0xBC39B0` calls `WinHttpOpen` at `0xBC3A4B` (original PE IAT
  `0x1AC4D1C`) with flags `0x10000000` (`WINHTTP_FLAG_ASYNC`). Its access
  type is 3 (`WINHTTP_ACCESS_TYPE_NAMED_PROXY`) when the proxy-name pointer
  at global-object `+8` is nonzero, otherwise 0
  (`WINHTTP_ACCESS_TYPE_DEFAULT_PROXY`); name and bypass are passed from
  global-object `+8/+0x0C`.
- On a valid session handle, the initializer calls `WinHttpSetOption` on
  that handle with option 79/value 2 at `0xBC3A71` and option 84/value
  `0x80` at `0xBC3A9A`. The Windows SDK defines these as
  `WINHTTP_OPTION_ENABLE_FEATURE` /
  `WINHTTP_ENABLE_SSL_REVERT_IMPERSONATION` and
  `WINHTTP_OPTION_SECURE_PROTOCOLS` / `WINHTTP_FLAG_SECURE_PROTOCOL_TLS1`.
  Each call supplies a four-byte value. Failures are logged but do not
  change the initializer's successful return when the session handle exists.
  CompanionTools verifies the import names, exact calls, option IDs, values,
  and asynchronous flag.

## Interpreted
- The session is asynchronous, enables SSL impersonation reversion for
  certificate operations, and sets its secure-protocol mask to the TLS 1.0
  bit only.

## Unresolved
- The source and actual contents of proxy name/bypass strings remain
  unknown. Runtime TLS behavior on newer Windows versions is not inferred
  from this legacy configuration alone.

# Round 40: ClientApi WinHTTP platform preflight

## Observed
- `0xBC39B0` starts by calling `WinHttpCheckPlatform` at `0xBC39DA`
  (original PE IAT `0x1AC4D18`). If the result is false, it returns false
  before attempting `WinHttpOpen`; a true result continues through session
  creation and option setup. The IAT name and call/branch are sample-backed
  in CompanionTools. Microsoft documents this API as checking whether the
  current platform is supported by WinHTTP.

## Interpreted
- ClientApi initialization has an explicit supported-platform gate;
  `WinHttpCheckPlatform` itself is synchronous despite the later async
  session flag.

## Unresolved
- No behavior is inferred for the unsupported-platform path beyond the
  initializer's failure return.

# Round 41: ClientApi callback-context teardown

- Resolved the callback-context `+0x11` cleanup flag's nonzero source.
  `ClientApi_WorkerDetachCompletionOnTeardown` (`0xBC2890`) tests worker
  `+0x1C` and writes `1` to its context's `+0x11` at `0xBC28CB`; it separately
  calls `WinHttpCloseHandle` for a nonzero worker handle `+0x20`, then
  clears that field without testing the call's return value
  (`0xBC28CF–0xBC28DD`), if the call returns normally. This does not prove
  a successful close. The registered WinHTTP callback
  checks the same context byte on `HANDLE_CLOSING`; when it is nonzero,
  the callback conditionally calls the response's virtual slot, clears
  pointer `+0x18`, and releases the context. With the byte zero, it clears
  the handle but skips that cleanup sequence (`0xBC2724–0xBC274E`); the
  preceding kind check dereferences `+0x18`, so a valid response is assumed
  on this reached path. Neither branch alone establishes eventual ownership
  or a leak. Sample checks now cover both
  sides of that flag, the context pointer store at `0xBC3280`, and the separate
  handle-close operation. This does not establish cancellation of the request
  handle at context `+0`.

# Round 42: ClientApi WinHTTP async errors

- `REQUEST_ERROR` (`0x200000`) checks the documented 8-byte async-result
  length, reads `dwError` at `+4` (not `dwResult`), and passes it through
  `0xBC1C40`. That helper preserves negative values, maps positive Win32 codes
  to `0x80070000 | (code & 0xFFFF)`, and maps zero to `0x80004005`. The
  sample-backed CompanionTools model and checks cover the field offset,
  length check, conversion, and representative positive/zero/negative cases.
  A length mismatch is logged but does not guard the subsequent read.
- On normal return, this conversion yields a nonzero result. If the callback
  reaches dispatch with context `+0x14` zero, the nonzero-result path sets
  response kind `+8` to 4 only when it is still zero (`0xBC2767–0xBC277D`);
  an existing nonzero kind is preserved. Thus this branch does not itself
  establish a kind-2 producer or a runtime timeout outcome.

# Round 43: ClientApi secure-failure diagnostics

- The `SECURE_FAILURE` callback reads a four-byte status mask when available,
  appends labels for bits `0x01..0x40` and `0x80000000`, then reports
  `ERROR_WINHTTP_SECURE_FAILURE` (12175) through the common failure helper.
  Short status data is treated as a zero mask without an assertion. The
  sample-backed model records the labeled-bit mask `0x8000007F`; individual
  client text labels are still encoded and unnamed.
- The dispatcher selects this path only for status `0x10000`
  (`0xBC1E15–0xBC1E1B`). It passes 12175 to helper `0xBC1C40`
  (`0xBC1F13–0xBC1F18`), whose positive-code conversion returns
  `0x80072F8F` on normal continuation (`0xBC1D1A–0xBC1D23`,
  `0xBC1D62`). A status-information length below four skips the mask read
  but still reaches that fixed error path. The dispatcher preserves the
  helper result across cleanup and bypasses its zero-result instruction at
  `0xBC20CD`; if callback context `+0x14` is still zero, the callback stores
  the error, sets response kind `+8` to 4 only if unset, and calls the
  `WinHttpCloseHandle` import (`0xBC2767–0xBC2785`). This is conditional
  static flow, not evidence that WinHTTP emits the notification or that the
  API call succeeds.

# Round 44: ClientApi pre-send failure handoff

- The worker gates off callback registration/`WinHttpSendRequest` when
  callback-context `+0x14` is nonzero (`0xBC31D8`). That branch closes the
  opened request handle, clears context
  `+0`, assigns observed response kind 4, and attaches the context to worker
  `+0x1C` for normal result delivery. Its error-capture path calls imported
  `GetLastError` and `ClientApi_WinHttpFailureHelper`. Two possible sources
  are zero returns from the `WinHttpAddRequestHeaders` calls at `0xBC3069`
  and `0xBC317E`: each logs, calls `GetLastError`, passes its result to
  `0xBC1C40`, and stores the helper result at `+0x14` (`0xBC30AE` and
  `0xBC31C3`). The later failure can overwrite the earlier result, and
  logging intervenes before each error read, so its original API error value
  is not established. Reaching the kind-4 arm requires the field still be
  nonzero at `0xBC31D8`; helper and other intervening effects remain relevant.
- A distinct no-request-handle predecessor also reaches the kind-4 store.
  When worker `+0x20` is nonzero, `WinHttpOpenRequest` is called at
  `0xBC2DB7`; a null return reaches `0xBC3236` and the store at `0xBC3273`.
  A zero worker `+0x20` skips the API call and reaches the same branch.
  Intervening cleanup and another call precede `GetLastError`, so its value
  is not established as the original WinHTTP error. Kind 4 passes the retry
  eligibility helper, subject to the separate retry limit and other gates;
  actual API failure and retry remain unobserved.

# Round 45: ClientApi empty-body status correction

- The empty-body terminal path is `READ_COMPLETE` (`0x80000`), not
  `DATA_AVAILABLE` (`0x40000`). For `READ_COMPLETE`, argument 2 is the number
  of bytes read. At VA `0xFC3023` / raw `0xBC2423`, zero skips body processing;
  response kind `+8` is set to 1 only if unset, and VA `0xFC3039` explicitly
  sets `EAX=1` before jumping to the epilogue at `0xFC2CCF`. This bypasses the
  normal `EAX=0` assignment at `0xFC2CCD`. Evidence: dispatcher pseudocode
  `ev_e00beb871a698b55afb5b002f2e0bdf8c30f500a7bcd73f84e7e563001dca2a6`
  and assembly
  `ev_ef7ae58f548660c6a2f4807e359cb3f73313b37102abefcd96229885f69f4aa1`.
- For `DATA_AVAILABLE`, the dispatcher reads the available-byte DWORD at VA
  `0xFC2FBC` / raw `0xBC23BC`, then reaches `WinHttpReadData` at VA
  `0xFC2FF9` / raw `0xBC23F9` even when the count is zero. On API success it
  jumps to the `EAX=0` path at `0xFC2CCD`; on API failure it calls the
  `ClientApi_WinHttpFailureHelper` at `0xFC2840`. Thus a zero available count
  does not itself set response kind 1 or produce the terminal return.
- The callback tests the dispatch result at VA `0xFC3367` / raw `0xBC2767`.
  The explicit `READ_COMPLETE` result 1 is stored at context `+0x14`; response
  kind 4 is written only if the existing kind is zero, so the kind 1 set by
  the dispatcher is preserved before the callback closes the handle. Callback
  assembly Evidence is
  `ev_57756160ba4e4e14a8727d02196480c0ba7c1724a58ef64e3dc34f780bf788d7`.
- On the `DATA_AVAILABLE` read-failure path, the dispatcher calls
  `ClientApi_WinHttpFailureHelper` (`0xFC2840`) and jumps past the common
  `EAX=0` assignment. The helper maps positive errors to
  `0x80070000 | (error & 0xFFFF)`, preserves negative values, and maps other
  nonnegative results to `0x80004005` (Evidence
  `ev_7e5980dbd29e0c0ef8f43357fbe07df9364062d178e46c8382a2b4b547bde6f0`).
  The epilogue helper at `0x176B896` compares ECX with the stack cookie and
  returns without changing EAX on a match (assembly Evidence
  `ev_c624ce936405950abe9acb7615747cc7a4f563a8252b16ac25c8fd5a80478b2b`),
  preserving that error result for the callback.
- The prior `LoginNetwork.md` Round 30 and CompanionTools assertions mislabeled
  the `READ_COMPLETE` zero-length branch as `DATA_AVAILABLE`; those records
  have been corrected. The `DATA_AVAILABLE` DWORD read is not preceded by a
  payload-length check.
- At the time of this correction, `CompanionTools.Checks --samples` reported
  2,780 passed and 0 failed. Its binary assertions inspect
  `FirefallClient.exe.original`, not the pinned active sample.

Runtime API behavior and notification ordering are not observed.

# Round 46: ClientApi WinHttpOpenRequest flags

- The worker passes `WINHTTP_FLAG_SECURE` (`0x00800000`) only when parsed
  HTTPS field `request+0x0C` equals 1, and `WINHTTP_FLAG_REFRESH` /
  `WINHTTP_FLAG_BYPASS_PROXY_CACHE` (`0x100`) when request byte `+0x60` is
  nonzero; `ClientApiRequest_Reset` initializes that byte to zero. The
  `WinHttpOpenRequest` call receives null HTTP-version, referrer, and accept-
  type pointers. The C# model/test and `LoginNetwork.md` Round 31 save this
  policy. Round 50 identifies a retry-path writer for the byte; effective
  cache behavior is not established.

# Round 47: ClientApi route-worker timeout

- `ClientApi_PumpRouteWorkers` at `0xBC3F80` pumps each worker. A nonzero
  callback-context pointer at worker `+0x1C` bypasses timeout evaluation; otherwise
  it computes unsigned 64-bit elapsed microseconds from `timeGetTime()*1000`
  and the worker timestamp at `+0x28/+0x2C`. Elapsed time must be strictly
  greater than `0x07270E00` (120 seconds) to remove the worker.
- With elapsed high DWORD zero and low DWORD at or below `0x07270E00`,
  including equality, the unsigned branch at `0xBC4007` skips removal and
  continues the scan at `0xBC4073–0xBC4083`; an exhausted scan falls through
  to the separate pool-growth gates. This does not establish pump cadence.
- A pinned-image trace ties `+0x1C` to the WinHTTP callback-context pointer;
  its presence does not by itself prove request completion or success. The
  route pump calls `0xBC2B30`, whose response-completion path contains a
  guarded indirect interface call at `0xBC37FC`. On that path `0xBC3331`
  addresses context `+0x18`, and `0xBC37FA` passes the response pointer from
  that slot to the acquired interface. For the Login request from `0x63B550`,
  the attached wrapper conditionally forwards to `0x63B7C0`, where
  `0x63B864` reads the response kind; see `LoginMode.md` for the callback
  chain and its live-owner gate. The target is not fixed for other requests.
  The worker's direct kind stores initialize it to 0 and set it to 4 on the
  traced setup-failure branch, not 2.
- `ClientApiCallbackDeliveryNativeLayout.CanEnterResponseHandling` projects
  the presence and zero-handle gate only; it does not infer a successful
  request or callback delivery.
- Removal logs, swap-removes the array entry, calls
  `ClientApi_WorkerDetachCompletionOnTeardown` (`0xBC2890`), then destroys
  the worker. That helper marks callback-context byte `+0x11` if present,
  closes and clears the WinHTTP handle at worker `+0x20`.
- The expiry check examines `+0x1C` on the same saved worker pointer later
  passed to teardown (`0xBC3FC3–0xBC3FD4`, `0xBC4062–0xBC4065`). If that
  field remains zero until teardown's reload, the helper skips its flag
  store. Calls and concurrent changes between the two checks are not ruled
  out; neither callback delivery nor a kind-2 producer follows from this.
- No correction for `timeGetTime` wrap is visible before the unsigned
  subtraction; the C# model records the resulting underflow behavior. The
  constructor seeds the timestamp at `0xBC2831`, and the pump path rewrites it
  at `0xBC2C0F`; that rewrite's cadence and the teardown helper's cancellation
  guarantees remain unresolved. Details and sample checks are in
  `LoginNetwork.md` Round 32.

# Round 48: ClientApi route-worker pool growth

- After pumping workers, `ClientApi_PumpRouteWorkers` considers appending one
  when tracker field `+0x20` is nonzero, the count of workers with nonzero
  callback-context pointer `+0x1C` is at least the worker-array length, and that length
  is below `*(DWORD *)(*(DWORD *)(tracker + 0x28) + 0x24)`.
- It allocates a `0x30`-byte worker, initializes it through `0xBC27A0`,
  appends it with dynamic-array helper `0xBC55C0`, and pumps it once through
  `ClientApi_PumpRequestWorker`. This gate allows at most one new worker in a
  single invocation; the settings object's meaning remains unknown.
- The `0x38`-byte tracker constructor `0xBC3AE0` initializes the pending queue
  at `+0x10`, stores its manager pointer at `+0x28`, and stores route text/value
  at `+0x2C/+0x30`. Its queue initialization helper zeroes tracker `+0x20`;
  the pump returns that field plus the count of workers with nonzero completion
  pointers (`0xBC413B`). Thus `+0x20` is not established as a boolean enable
  flag. The November 4 active-sample trace resolves it as the pending queue
  count: enqueue `0x12CE310` increments queue `+0x10` at `0x12CE32A`,
  while dequeue `0x12CE400` decrements it at `0x12CE47D`. Both operate
  on tracker `+0x10`. The former worker-array interpretation of that field
  is superseded; see the detailed pointer route in `Handoff.md`.
- `ClientApi_PumpRouteWorkers` is called by `ClientApi_PumpRoutes`
  (`0xBC4550`), which iterates route records and aggregates per-route return
  values. The pool gate, worker allocation, and call targets are checked in
  `LoginNetwork.md` Round 33 against the original sample.

# Round 49: ClientApi route-pump thread loop

- Routine `0xBDE510` enters its outer loop only when byte `this+5` is nonzero.
  Each iteration calls a wait function with an event at `this+172` and timeout
  3000 ms, then checks stop byte `this+4`.
- While DWORD `this+176` is nonzero, it locks `this+120`, increments
  `this+168`, calls `ClientApi_PumpRoutes` with the manager at `this+116`,
  decrements the counter, and unlocks. It repeats after the active count
  drains, subject to the outer enable gate.
- CompanionTools now checks the exact active-count compare/branch bytes at
  `0xBDE59A` as well as the surrounding gates and PumpRoutes call edge.
- The wait timeout is not evidence of a fixed 3-second pump cadence. Field
  meanings, wait identity, active-count source, and the invocation schedule of
  the separate global-lock caller `0xE99940` remain unresolved.

# Round 50: ClientApi response retry and backoff

## Observed
- Retry eligibility helper `0xBC1130` reads response kind at `+8` and status
  at `+0xC`. It returns true for kinds 2 and 4; for kind 1 it returns true
  for status 408 or 501-599 except 504. The other kinds/statuses return false.
- The Login response handler reads the same response field at `0x63B864`.
  Its table at raw `0x63C5C4` maps kind 2 to `Timeout`
  (VA `0x1BB533C`, raw `0x17B3F3C`), kind 3 to `Cancelled`
  (VA `0x1BB52F0`, raw `0x17B3EF0`), and kind 4 to `WinHTTP Error`
  (VA `0x1BB52E0`, raw `0x17B3EE0`). All take the non-kind-1 error
  route; the handler supplies status zero and skips HTTP-body error parsing.
  These are consumer labels, not a complete producer classification: the
  kind-2 producer is unverified, and kind 3 can be the unset-kind
  `HANDLE_CLOSING` fallback, not proof of a specific cancellation action.
  Detached cleanup can preclude delivery.
- A `REDIRECT` handler ordinarily returns zero, but failure of its
  `WinHttpCrackUrl` call or cross-host `WinHttpAddRequestHeaders` call
  routes through failure helper `0xBC1C40` and returns its result
  (`0xBC1F8C–0xBC1FA5`, `0xBC2085–0xBC2154`). On normal return that helper
  produces a negative value. If callback context `+0x14` was zero, the
  callback stores the result and sets response kind 4 only if that kind is
  still zero (`0xBC2751–0xBC277D`). If the worker later observes a negative
  context result, it enters the error path before the retry limit and
  eligibility checks (`0xBC32D6–0xBC32ED`, `0xBC358F–0xBC35A4`). This
  conditional chain does not establish a runtime redirect failure or retry.
- In `ClientApi_PumpRequestWorker` (`0xBC2B30`), the retry branch at
  `0xBC3592` compares request byte `+0x3E` with limit byte `+0x3D` using an
  unsigned comparison, then calls the helper at `0xBC359D`. When the count is
  below the limit and the helper returns true, it increments `+0x3E` at
  `0xBC35AA` and stores 1 in request byte `+0x60` at `0xBC35AF`. Reset clears
  `+0x60`, writes `0x0205` at `+0x3C` (redirect limit 5, retry limit 2), and
  clears `+0x3E`. An already-exhausted count instead branches directly to
  response processing at `0xBC3395`, skipping eligibility, increment, and
  the post-scheduling final-retry close/reset block. The helper-false branch
  rejoins that same response-processing path.
- The retry deadline uses imported `_time64` and imported
  `__libm_sse2_powf`: the worker loads `_time64` at `0xBC2B65`, calls it at
  `0xBC2B72`, and reuses that function pointer at `0xBC35B3`. After incrementing
  the retry count, it computes `2^count` seconds with `powf` at `0xBC35DB`,
  clamps the value to 120 seconds, adds it to the current `_time64` value, and
  stores the resulting 64-bit deadline at request `+0x48/+0x4C`
  (`0xBC35FD/0xBC360C`). At the start of a later pump, a nonzero deadline is
  compared with `_time64`; a future deadline calls `0x12CE310` at `0xBC2BF0`
  and skips the normal pump path.
- After scheduling, the worker logs `Queuing retry %u of %u.` from sample VA
  `0x1C7389C` while the count remains below the limit. When the increment
  reaches the limit, it logs `Queuing final retry %u, resetting connection.`
  from sample VA `0x1C7373C`, closes the handle at worker `+0x20` if present,
  and calls `0xBC38F0`. CompanionTools checks the retry policy/helper, count
  and flag stores, reset default, time/powf imports and call sites, constants,
  deadline stores, log strings, and final connection-reset call.

## Interpreted
- Request `+0x3D/+0x3E` act as a per-request retry limit and retry counter,
  separate from the automatic redirect limit at `+0x3C`. Eligible retries
  set the byte that later contributes `WINHTTP_FLAG_REFRESH` (`0x100`).
  Backoff grows exponentially from 2 seconds per retry count and is capped at
  120 seconds.

## Unresolved
- The producer and cause of kind 2 remain unresolved despite Login's
  `Timeout` label. The expiry/removal path and its direct teardown behavior are
  further traced in Round 51; no direct kind-2 store or response-completion
  callback call was observed there. Indirect cleanup effects, the earlier
  worker pump, and concurrent activity remain outside that bounded trace. The
  November 4 active-sample trace establishes that failed request opening/setup
  produces kind 4 and the concrete Login response handler labels it
  `WinHTTP Error`; this is a consumer translation, not complete producer
  coverage.
  `0x12CE310` requeues the request pointer on the same tracker queue;
  failed setup either retries or invokes an acquired weak callback before
  destroying the request. Response storage is recycled and callback context
  freed on both paths; exact callsites are in `Handoff.md`.
  The refresh flag argument is observed; effective cache behavior is not.

# Round 51: ClientApi route-worker expiry teardown helpers

## Observed
- The expiry arm at `0xBC4009–0xBC406D` saves the worker-array count minus one,
  logs, conditionally copies the last pointer-array entry into the current
  slot, calls helper `0xBC5530`, then calls teardown `0xBC2890` and frees the
  worker. These are static call and data-flow observations.
- Helper `0xBC5530` compares the current array count, computed as
  `(end-begin)/4`, with the saved count. If the count is still `n > 0`, the
  saved value is `n-1`; the `0xBC5544–0xBC5553` path moves the array end back
  by four bytes and returns without clearing the removed slot or calling the
  growth helper. Other count relationships take a separate branch that can
  call `0xBC5D40` and zero array entries; these operations affect the pointer
  array, not the response-kind field.
- Teardown `0xBC2890` sets callback-context byte `+0x11` when worker `+0x1C`
  is non-null, then calls the `WinHttpCloseHandle` import for a nonzero worker
  handle `+0x20` and clears that handle if the call returns normally. It does
  not directly call the response-completion callback.
- In the callback's `HANDLE_CLOSING` path (`0xBC270C–0xBC2746`), response
  kind `+8` is set to 3 only when currently zero. With the teardown flag set,
  the callback then invokes the response object's virtual slot. This path
  does not store kind 2; whether WinHTTP later delivers that notification is
  not established. The expiry logging edge reaches a category/logging sink,
  not the response context.

## Interpreted and unresolved
- In the inspected expiry arm, array helper, teardown body, and callback
  branch, no direct store of response-kind 2 or direct completion-callback
  invocation was observed. This bounded negative result does not exclude
  effects through the indirect cleanup slots at `0xBC292E` and `0xBC294F`,
  whose object types and destructor side effects remain unresolved, the earlier
  worker pump, or concurrent activity.
- Therefore this trace does not identify a kind-2 producer or establish that
  timeout expiry causes callback delivery. The static analysis used local
  x86-32 Capstone disassembly of the pinned image and did not execute or modify
  the target.

# November 4: admission and application-shutdown boundaries

Submission `0xBC43C0` rejects disabled manager `+0x21`, active drain
`+0x20`, or request validation failure before enqueue. Validation
`0xBC1380 -> 0xBCDF20` requires nonempty host, signed port 1..65535,
nonempty slash-prefixed path, and matching emptiness of content-type text
and body logical length. It does not check method, scheme, or a MIME literal.

An apparent `+8 = 2` store at raw `0xBC13FE` is not established as a
response-kind producer: `0xBC13F0` operates on its first argument's
`+0x28/+0x2C` and makes formatting calls, while the documented request reset
and validation routines use those same offsets (`0xBC1280`, `0xBC1380`).
This is consistent with a request-shaped object but does not prove its
identity. An IDA xref query for raw `0xBC13F0` returned no references;
computed and indirect calls are not excluded. Response-kind 2's producer
remains unresolved. The Login request builder at `0x63E565` also sets request
`+8` to 2 and calls `0x2FCC90` with `ECX = request + 0x28`
(`0x63E576–0x63E579`), matching `0xBC13F0`'s `+8` store and `+0x28` helper
call. This strengthens the request-shaped interpretation but still does not
establish the `0xBC13F0` receiver's identity.
For comparison, the worker's request-shaped `+8` value 2 selects the POST
entry in its method switch (`0xBC2C81–0xBC2C93`, table raw `0xBC38C0`).
If `0xBC13F0` receives that same request type, its store is consistent with
that selection; the shared object identity is not proven.
Manager initialization enables `+0x21` only after successful WinHttpOpen;
normal application startup does not continue to mode creation if that
initialization fails. Conditional rejected-submission traces therefore do
not demonstrate normal-startup failure.

Application shutdown calls `0xBC4620(3000)` at `0x3097B7`, ignores its
Boolean result, then calls `0xBBD570(3000)`. Drain blocks new submissions
but pumps existing work; it aggregates pending requests and workers with
completion contexts. Empty accounting returns one; timeout returns zero,
with no request destruction or handle cancellation in the drain itself.
The deadline test follows a pump without recounting, so work completing in
that pump can still produce timeout. A negative timeout loops indefinitely;
nonnegative timeout expires when unsigned elapsed ticks reach the deadline.
After each pump the loop calls `KERNEL32.dll!SwitchToThread`, falling
back to `Sleep(1)` when it returns zero. Direct PE OFT/IAT parsing resolves
the saved call target at IAT VA `0x1AC4188`; it is not a message-pump API.

Subsequent final release destroys manager/routes/workers and pending
requests; queued requests are deleted without ordinary completion delivery.
Detached active-context cleanup remains tied to HANDLE_CLOSING. Direct
completion-handle closure/descendant-handle guarantees are not established
by the inspected teardown. This is application shutdown, not GUI logout;
the latter's resolved event-83 notification does not prove HTTP cancellation.
Exact guards, ownership callsites, and remaining indirect edges are in
`Handoff.md`.

The final-reference arm of network release destroys the manager **before**
its separate 3000-ms tracking-vector pump. That deadline is not a gate on
manager destruction and does not bound the subsequent thread join: the join
receives zero, translated to INFINITE. Nonfinal releases only decrement the
network owner's refcount; application shutdown does not force that count to
one. The subsequent trace identifies the tracking vector as owning polymorphic UDP
socket handlers, not detached HTTP contexts. The pump explicitly skips
the destroyed/null manager. Residual handlers are deleted only after the
worker join returns, followed by IOCP closure and WSACleanup. This ordering
does not itself establish blocking: the worker's stop/wait path is a
separate boundary. The traced IOCP pass uses at most one 500-ms dequeue
wait and at most 100 dequeue attempts before checking stop again; the join
hook posts no stop sentinel. Quiet-stop observation therefore needs no
external completion, but callbacks/maintenance returning and scheduling
remain assumptions, not a total join-duration guarantee.

# Round 52: Login request-type stores at `+8`

## Observed
- `Login_QueueLoginRequest` (`0x63B550`) requests a `0x78`-byte allocation,
  calls `ClientApiRequest_Ctor` at `0x63B5FE`, writes `2` to the returned
  pointer's `+8` at `0x63B60D`, copies the Login callback pair to request
  `+0x50/+0x54`, then submits through `0x6499F0` (`0x63B653–0x63B663`).
- A second store at `0x63E565` is in `Login_PumpAutoLoginState` (`0x63E390`).
  Decoding the pinned bytes shows a `ClientApiRequest_Ctor` call at
  `0x63E548`, its result moved to `EBX` at `0x63E54D`, and the `EBX+8` store
  at `0x63E565`. The code passes Login `+0xA00` as the source pair and
  `EBX+0x50` as the destination to helper `0x6448E0`; it later submits `EBX`
  through `0x6499F0` at `0x63E5D7`. IDA's switch analysis does not include this
  body in the function CFG, so these instructions were decoded from the
  pinned bytes without changing the IDB.
- In the route worker, request `+8` value 2 selects the POST method entry
  (`0xBC2C81–0xBC2C93`, table raw `0xBC38C0`).

## Interpreted and unresolved
- These two Login `+8 = 2` stores are request-type/method initialization, not
  evidence of response-kind 2. They explain additional immediate-store
  matches but do not identify the response-kind producer.
- The separate store at `0xBC13FE` remains only consistent with a
  request-shaped object; its object identity is unproven. The producer and
  cause of response-kind 2, including whether timeout expiry triggers it,
  remain unresolved.

# Round 53: bounded response-kind store inventory

## Observed
- A read-only scan of IDA-defined instructions in raw `0xBC0000–0xBC6000`
  for `mov` destinations with displacement `+8` found no immediate value-2
  store besides `0xBC13FE`. The known response paths instead store kind 1 at
  `0xBC2432`, kind 3 at `0xBC271D`, and kind 4 at `0xBC277D` and `0xBC3273`.
- The offset is type-dependent: `ClientApiResponse_Reset` initializes
  response `+8` to kind 1 at `0xBC11DF`, while `ClientApiRequest_Reset`
  initializes request `+8` to 1 at `0xBC1288`. Their constructors call the
  corresponding reset routines (`0x384630` and `0x38447C`).
- The scan also found register-to-memory writes at `+8`. For example,
  `0xBC27A0` initializes a worker and copies a shared-text pointer into its
  `+8` field at `0xBC27EE`; that is not a response-kind write. Other such
  matches are register-valued writes whose object identities were not resolved
  by this scan.

## Interpreted and unresolved
- In this bounded, IDA-defined instruction range, the only direct immediate
  kind-2 candidate is the request-shaped `0xBC13FE` helper. The inventory does
  not cover stores expressed through other instructions, undecoded code, or
  effects in external/indirect callbacks. It does not identify a response-kind
  2 producer or establish a timeout cause.
## Round 54: response reset callsites outside the worker

IDA xrefs show `ClientApiResponse_Ctor` has one direct callsite, in
`ClientApi_PumpRequestWorker` at `0xBC2C53`. `ClientApiResponse_Reset` is also
called at `0x38149E` and `0x385BF1`, besides the constructor and worker calls.
At `0x38149E`, the caller resets a stack response object before constructing
and submitting a request; the reset establishes response kind 1, not kind 2.
The bounded direct-store inventory found no immediate `+8 = 2` write in that
caller. This adds no kind-2 producer; dynamic writes and indirect effects
remain unresolved.
## Round 55: Matrix Oracle ticket store is a request field

The previously noted `0x495101` candidate is in
`MatrixConnection_QueueOracleTicket` (`0x494E30`). That path allocates a
`0x78`-byte object at `0x494FC6`, passes it to
`helper_multicall_3233B0` at `0x494FE1`, and that helper initializes the
request layout and calls `ClientApiRequest_Reset` at `0x32343B`. The same
object receives `+8 = 2` at `0x495101`. This confirms another request-type
store, not a response-kind producer; the existing worker mapping associates
request value 2 with POST. Other unclassified binary-wide candidates and
dynamic response-kind writes remain unresolved.

## Round 56: unreferenced `+8 = 2` variadic helper

The candidate at `0xBC13FE` is inside `0xBC13F0`, a 91-byte variadic helper.
Its decompilation stores `2` at `a1[2]` (`+8`) and calls
`0x2FCC90(a1 + 0x28, a2)` at `0xBC1405`. `0x2FCC90` treats the destination as
shared text: for nonempty `a2`, it ensures capacity, copies the bytes, and
terminates the string; for empty input it only calls the capacity helper, so
an empty-string postcondition is not established. The wrapper then passes
`a3` and its `va_list` to `dword_1AC49B0`, calls virtual slots `+0x1C` and
`+4` on the object at `a1 + 0x2C`, and calls `dword_1AC49B0` again
(`0xBC1424–0xBC1447`). This is consistent with a string-producing helper, but
the receiver's request/response identity is not established by the function
body.

IDA reports no code or data xrefs to `0xBC13F0`; an exact 32-bit pointer-byte
search for its `.text` VA `0xFC1FF0` (raw `0xBC13F0` plus `0x400C00`) also
found no matches. Thus no direct caller or static function-pointer slot was
recovered. Computed or otherwise unindexed
references remain possible, so this does not prove the helper is unused.
`0xBC13FE` remains an unclassified kind-2 store and does not establish a
response-kind-2 producer.

## Round 57: whole-`.text` immediate-2 store scan

A read-only scan of IDA-defined code across raw `.text` offsets
`0x400–0x16C2C00` found 69 `mov` instructions with an immediate value of 2
written to a memory operand at displacement `+8` (all operand widths). This
includes unrelated stack locals and other structures; it is not a scan of
computed or indirect writes.

Four stores are in functions with direct `ClientApiRequest_Ctor` calls:

- `0x4A4B14` in `0x4A4A70`: the constructor returns `v9`, then the function
  stores 2 in `v9[2]`.
- `0x63B60D` in `Login_QueueLoginRequest`: already classified in Round 52.
- `0x7F4477` in `0x7F39F0`: the function allocates and constructs a
  `ClientApiRequest`, then stores 2 through the returned object's `+8`.
- `0x7F4E46` in `0x7F4DC0`: the constructor returns `v4`, then the function
  stores 2 in `v4[2]`.

The fifth confirmed request store, `0x495101`, is in the Oracle-ticket helper
that calls `ClientApiRequest_Reset`, as documented in Round 55. The nearby
`0xBB15FC` hit belongs to a string-to-value parser: `0xBB0FB0` allocates a
`0x1C`-byte result, assigns its `+8` tag based on parsed text, and is called
from `0xBB3C00`. It is not evidence of a `ClientApiResponse` write.

This full-section scan found no additional response-kind-2 producer. The
`0xBC13FE` helper remains unclassified because its receiver identity and
references are unresolved. The scan covers IDA-defined instructions and this
specific immediate-store form only; it does not prove that other write forms
or runtime effects are absent.

## Round 58: teardown cleanup-slot boundaries

The two indirect calls in `ClientApi_WorkerDetachCompletionOnTeardown`
(`0xBC2890`) are cleanup operations on worker-owned objects: at `0xBC292E`,
the function calls `routine_general_12CE400` on the worker's first container
and invokes slot 0 on the returned object with argument 1; at `0xBC294F`, it
does the same for each non-null pointer in the worker's `[+0x10,+0x14)` array.
`routine_general_12CE400` advances a lock-free container head, releases the
removed node's allocator reference, and returns the node's second DWORD.

The worker's completion-context pointer at `+0x1C` is used directly only to
set context byte `+0x11`; the visible cleanup calls receive the separate
container/array objects, not the response pointer. This narrows the direct
teardown path but does not identify the virtual destructor targets or exclude
captured/indirect side effects. No response-kind-2 write is visible in these
functions; producer identity and timeout causation remain unresolved.

## Round 59: `0xBB15FC` is a parser tag

The other notable non-request hit from the whole-`.text` scan, `0xBB15FC`, is
inside `0xBB0FB0`, which allocates and zeroes a `0x1C`-byte parse result. The
branch compares three input bytes with `sda` (string VA `0x1BB46EC`, mapped
through `.rdata` to raw file offset `0x17B32EC`) and stores tag value 2 at
result `+8`. Its caller `0xBB3C00` passes a text argument into this parser and
uses the returned object in a float-keyed, sorted collection. This establishes
the meaning of this particular `+8 = 2` as a parser tag, not a
`ClientApiResponse` write. The broader application meaning of `sda` remains
unknown.

## Round 60: non-`mov` immediate-2 stores

A second read-only scan of IDA-defined instructions across raw `.text`
`0x400–0x16C2C00` selected instructions whose first operand is a memory
operand with displacement `+8` marked modified by IDA, and whose second
operand is immediate `2`. It includes indexed operands and all operand
widths. Alongside the 69 `mov` hits from Round 57, it found 11 `add` hits and
11 `or` hits.

The `add` instructions are cursor, pointer, or local-counter advances rather
than assignments of a response kind. The three stack-argument/local-slot
advances are `0xB499E`, `0xF3B18`, and `0xBE509D`; the other hits advance
two-byte cursors or scan pointers at `0x327273`, `0x346C53`, `0x523573`,
`0x11FC1F6`, `0x129AA88`, `0x1370ACF`, `0x1370B3F`, and `0x13AD1C9`. The
`or` hits at `0x1455AFC`, `0x1455D69`,
`0x1455DD2`, `0x1455E45`, `0x1455EB5`, `0x14562F7`, and `0x14566C0` update
low-level allocator/list metadata. The other `or` hits (`0x13968DA`,
`0x13A84A5`, `0x15C3D80`, and `0x15CB870`) set bits in state or output
structures in their surrounding routines. For example, `0x15CB870` is in
`0x15CB750`, which reads a bounded 0–4 value, decodes bytes, and marks an
output structure; its callers are `0x15BFE10` and `0x15C0280`. No examined
context identifies these objects as `ClientApiResponse` or links them to its
response-kind handling.

This extends the direct immediate-2 check beyond `mov` and identifies no
additional response-kind-2 producer. It is not proof against indirect or
computed writes, non-immediate sources, instructions outside IDA-defined
functions, or runtime effects.

## Round 61: ClientApi register-valued `+8` writes

A bounded scan of IDA-defined instructions in raw `0xBC0000–0xBC6000` found
23 `mov` instructions with a register source and a first memory operand whose
displacement is `+8`. Six are stack argument-slot stores (`0xBC010A`,
`0xBC17B2`, `0xBC4B47`, `0xBC4D17`, `0xBC5D92`, and `0xBC5DA4`), not writes
to a field at object `+8`.

The other 17 are pointer or structure operations in the inspected contexts:
`0xBC0129` updates the end pointer of a 56-byte dynamic array;
`0xBC0539`, `0xBC0599`, `0xBC05E9`, `0xBC08D6`, `0xBC0976`, `0xBC0B19`,
`0xBC0BE9`, `0xBC0C39`, `0xBC0DB2`, and `0xBC0E60` copy a flagged record's
`+8` field; `0xBC121A` and `0xBC12BE` reset the separate header-tree sentinels
owned by response/request objects; `0xBC27EE` stores a worker shared-text
pointer; and `0xBC4351`, `0xBC4C28`, and `0xBC5FBE` initialize or reset tree
sentinel links. In particular, `0xBC121A` writes to `this[4] + 8`, not to
`ClientApiResponse + 8`.

No inspected register-valued store is identified as a response-kind write or
traced from a value of 2. This bounded range does not exclude register stores
outside it, computed/indirect writes, or runtime effects; `0xBC13FE` remains
the only unresolved direct immediate-2 candidate in the documented
ClientApi paths.

## Round 62: worker and callback response-kind stores

A function-scoped scan of the response `+8` writes in the worker and callback
paths found only the documented non-2 values. `ClientApi_PumpRequestWorker`
(`0xBC2B30`) clears the response kind at `0xBC2C7A` and `0xBC2D5D`, and
conditionally writes 4 at `0xBC3273`. `ClientApi_WinHttpStatusCallback`
(`0xBC26E0`) writes 3 at `0xBC271D` and 4 at `0xBC277D`. Its dispatcher,
`ClientApi_DispatchWinHttpStatus` (`0xBC1DA0`), clears the kind on the
redirect path at `0xBC1F40` and writes 1 at `0xBC2432` on the zero-byte
completion path.

For callback status `0x200000`, the dispatcher calls error helper `0xBC1C40`
with the status-information error value at `a4[1]` (`0xBC2586–0xBC25CD`).
The dispatcher itself does not assign response kind 2; if the helper returns
nonzero, the callback's existing error path assigns kind 4 only when unset.
These function-scoped observations narrow the known worker/callback paths,
but do not exclude indirect helper effects, other writers, or runtime
notifications. The kind-2 producer and timeout cause remain unresolved.

## Round 63: bounded request-timer field references

A read-only scan of IDA-defined instructions in raw `0xBC0000–0xBC6000` for
memory operands with displacement `+0x6C`, `+0x70`, or `+0x74` found six
references, all stores: `ClientApiRequest_Reset` clears the three fields at
`0xBC1371–0xBC1377`; request submission stores the `timeGetTime` result at
`+0x6C` at `0xBC4512`; the worker stores a tick at `+0x70` at `0xBC2DE1`;
and the pre-callback path stores a tick at `+0x74` at `0xBC37D5`. No loads,
comparisons, or elapsed-time calculations using those displacements were
found in this range.

This narrows only the ClientApi code-range references: consumers or aliases
outside the range, and the intended policy for these checkpoints, remain
unresolved.

## Round 64: embedded response reset caller

The additional `ClientApiResponse_Reset` call at `0x385BF1` is in
`orchestrator_385B10` (`0x385B10`), which initializes an 0x88-byte wrapper
and resets an embedded response at wrapper `+0x60`. Its direct caller is
`mid_dispatcher_like_386900` (`0x386900`), which allocates that wrapper at
`0x386B41`, constructs it at `0x386B6E`, stores it in the parent state, then
passes it through `0x12BFF20`. `0x386900` has four direct callers, including
the Matrix handlers at `0x490F5C` and `0x4913DE`.

The `0x386900` receiver has its own state bytes at `+0x60/+0x61`; its
existing-wrapper branch passes receiver `+0x64` to `0x411830`. That receiver
is distinct from the newly constructed wrapper, stored at receiver `+0x18`,
so the `+0x64` argument is not evidence of access to the embedded response.
The `0x12BFF20`/`0x12BFF70` bodies directly access wrapper fields `+4`, `+5`,
`+8`, `+0x0C`, `+0x14`, and `+0x18`, and dispatch through object-table offsets
`+4` and `+8`; they do not directly access the embedded response at
`+0x60/+0x68`.
The reset establishes kind 1, but this path does not identify a kind-2 writer;
the indirect targets and later asynchronous effects remain unresolved.

## Round 65: request timer-offset collisions nearby

A read-only scan of IDA-defined instructions in raw `0xBB0000–0xBF0000` found
99 operands using displacements `+0x6C`, `+0x70`, or `+0x74`, including
address-formation instructions and the six references already documented in
Round 63. These displacements recur in different object layouts. For example,
`0xBDE510` checks `this+0x74` at
`0xBDE5D4` and passes it to `ClientApi_PumpRoutes` at `0xBDE5F4`; that field is
not established as a `ClientApiRequest` timer. Other spot-checked contexts
include shared-text path composition at `0xBDDAB0` and overlapped UDP socket
setup at `0xBEC830`. The wider scan therefore does not identify additional
consumers of the request timer fields. A whole-`.text` scan attempt exceeded
the IDA MCP's 60-second limit and supplies no negative evidence; full-code
coverage remains unestablished.

## Round 66: request-layout evidence at `0xBC13FE`

The helper containing the `+8 = 2` store at `0xBC13FE` operates on a
request-shaped layout. `ClientApiRequest_Ctor` (`0x3843F0`) writes vtable VA
`0x1C80CC4` into object `+0x2C` at `0x38444C`; `ClientApiRequest_Reset`
calls that subobject's slot `+0x1C` at `0xBC12CA`, and the request validator
calls slot `+0x0C` at `0xBC13DC`. The matching vtable entries resolve to
`slBlob` operations at raw `0x12CBAC0` (resize/preserve), `0x12CB9C0`
(logical length), and `0x12CB960` (writable data at offset).

The `0xBC13F0` helper likewise passes its `+0x28` field to shared-text
helper `0x2FCC90` (`0xBC1405`) and invokes slots `+0x1C` and `+4` on the
subobject at `+0x2C` (`0xBC1427`, `0xBC1432`). This matches the request's
shared-text and `slBlob` fields. The known `ClientApiResponse` is only
`0x20` bytes (Round 29), so it has neither field; its `+8` response-kind
layout does not fit this helper.

IDA found no direct callers or static data references to `0xBC13F0`;
computed or unindexed references remain possible. The receiver is therefore
not proven to be a `ClientApiRequest`, but the `+8 = 2` store is strongly
request-consistent and is not evidence of a response-kind-2 producer. The
response-kind-2 producer and cause remain unresolved.
