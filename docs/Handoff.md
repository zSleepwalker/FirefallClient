# Reverse-engineering handoff

## Latest continuation: texture and Login

The audit remains incomplete. At `836f802`, the session tracker covers 61
files and 1,289 bounded units: 987 unchecked, 302 partial, and none complete.
These are conservative section indicators, not verified claim counts. See the
session ledger and regenerate the tracker after repository changes; preserve
retired notes when reattaching reviews to changed units.

The latest passes corrected frame pacing and path resolution, traced shader
fallback, stream cleanup and control blocks, and qualified Login response
handling. The low-mip null-open branch returns false through common cleanup
without stream cleanup; diagnostic forwarding is category-gated. In Login,
the original response handler clears option byte `+0x9E2` after a retry helper
returns, even if that helper submitted another request with option 1. Other
writers, concurrency and runtime behavior remain unresolved. Details, exact
addresses and limitations are in `StartupConfig.md`, `LoginMode.md`, and the
session evidence ledger.

## Evidence audit handoff (December 4)

The audit remains **incomplete**. Continue bounded checks alongside other
unfinished reverse-engineering work. The session artifacts
`files\evidence-audit-ledger.md`, `files\audit-corpus-inventory.md`, and
`files\audit-section-coverage.md` retain the bounded results, source
comparisons, limitations, and worklist. The current retained REA export is
`files\firefall-evidence-bundle-audit-latest.json` (384 records, no tracked
unknowns; four retained-closure links point to missing Evidence
`ev_843a6d0d30b596d135e8d25951da30ccca15f6a57ee4c30d29cd08ad4fe1738f`).
The earlier `files\firefall-evidence-bundle.json` has 657 records
and retains prior app-mode queue Evidence still cited by the ledger; preserve
both exports. The tracker snapshot at `a9bac64`
covered 61 files and 1,288 bounded units: 986 unchecked, 302
partial, and 0 complete. The tracker revision field records repository HEAD
at generation time. Coverage counts are section-level indicators, not verified
claim counts; the tracker deliberately does not mark sections complete. If
these artifacts are unavailable, reconstruct coverage rather than assuming
the audit is complete.

## Recent callback and Login work

The bounded worker-context model and failure-path documentation were committed
in `a9bac64`. The focused Startup `--worker-context` check and 2,408
CompanionTools checks passed; binary-sample checks were not run and the full
Startup suite remains unverified. The context pointer's presence does not
establish completion or successful delivery. IDA bytes place the guarded
indirect response call at raw `0xBC37FC`, not `0xBC37F8` (the preceding
vtable load). The Login zero-candidate background-picker path reaches a
divide by zero only if the diagnostic returns normally; runtime behavior is
unknown. See the session ledger for evidence, retractions, and remaining
scope. Regenerate the tracker after repository changes; changed section IDs
retire their old notes, which must be reviewed before reattaching.

## Latest audit passes: scripting-object teardown and fingerprints

The first unchecked Startup unit was cross-checked against the pinned
`FirefallClient.exe` SHA-256 below. Ghidra maps VA `0x1033C60` to raw
`0xC33060` (`ev_7abedf327e3d890aa055ad3188b4ca9c069686f55e99ab657bc8624f5694a22f`);
its function analysis and pseudocode pages (`ev_77222b98d20e4366344a9f36768143fab183eac07da5e70c174169311e50c4c9`,
`ev_8d182945a87c51d7af290a7f5dc7fd6ebbb920a91fd078c59db7722efffe76b0`,
`ev_e2e5ac7754dfe8bae9785d84efb48efafcffb985a95d78894ca6f020939380a2`,
`ev_1e9db61922243f3ee1ddeb4d9f1855414223058e81a2cd534e8b8ac6cdee7889`)
corroborate the teardown sequence. Direct IDA disassembly confirms the call
at raw `0xC33291` precedes the `+0xF0` loop; payload dispatch at `+0xE8` and
`+0x118` uses virtual slot byte offset 0 with explicit argument 1. The separate
callback walker at raw `0xC376A0` maps to VA `0x10382A0`
(`ev_83d61828c5144523b9cb4161b9344172b20004940eb4e240b178c4bd3bec3add`);
Ghidra pseudocode (`ev_eadda90f87040a23a66af024776aa2a6c60caac7d0a22c2e017981854f7f3f29`,
`ev_11fe10589bc5e95502d5ec4301f8f6bf76d99d9e9ced97db0a74598154504f0c`)
and IDA independently show that it instead dispatches through slot `+0x14`
on the `+0xE8`, `+0x118`, and `+0x120` lists.

The `+0x118` reset at raw `0xC33973..0xC33993` calls `0xC0BE90`, then resets
the sentinel links and count. Ghidra maps VA `0x100CA90` to raw `0xC0BE90`
(`ev_3ab340c14f1659f1fb4928fc9ab22ee8663f8944bd9f9241963b20e23ddd09ee`);
its pseudocode (`ev_0de1685e93353da6591705ffafaaa5cc30de32f4481425393019a4df74e22878`,
`ev_52a5e997a2509280d701fc38a25b7957ea0848153e7df7e5d598e6df7ff50b55`)
shows recursion through node-relative `+8` and reference-count handling for
nonzero `+0x10` values. At the call sites, Ghidra treats the shared raw
`0x12C8D60` backend as no-return, but IDA shows caller fallthrough; do not
infer runtime termination. Similarly, `0xC3FC10` passes the conditional
container `+8` value, list-node addresses, and sentinel pointer to that backend;
the wrapper does not dereference node-relative `+8`. The backend's effects,
callback ownership, and runtime behavior remain unresolved. The Startup unit (`b6347e4386556bd2`) is now **partial**, not complete; later
cleanup helpers and ownership claims remain unchecked. The regenerated
tracker covers 61 files and 1,284 bounded units (994 unchecked, 290 partial,
0 complete). The latest retained REA export contains 384 records and no
tracked unknowns.

The sorted adapter-address MD5 and Windows-drive storage-serial MD5 units
received focused static cross-checks. Adapter Ghidra Evidence is recorded in
the ledger; IDA confirms the GetAdaptersInfo gates, type/length filters,
registry/PnP filtering, declared-length copies, sorting and MD5 sequence.
Windows-drive Ghidra dossiers `ev_219a31d859bcbb20ea44675012ffdf1f5627861a94a090db4a16bb6b8c87fa7b`
and `ev_154427f6635dc480a3f4a66679cfdbcf5813ab7d25dc8d8f61a5841057362050`
cover VA `0x167D330`/raw `0x127C730` and VA `0x167D150`/raw `0x127C550`.
IDA confirms the directory prefix, `CreateFileW` arguments, two storage-query
gates and MD5 input; it also confirms fallthrough where Ghidra marks cleanup
calls no-return. Both are static-only; no adapter, registry, directory, drive
handle or storage serial was queried. The full `Startup.Checks` run against
the pinned SHA-256 completed with 6,532 passes and 0 failures. The build
emitted nullable warning CS8629 at
`CapacityFinalCalleeAlternateShiftedFrameGateProjection.cs:222`; no check
failed. Both fingerprint units remain partial because the broader claims and
runtime behavior are not fully reconciled.

The legacy Windows-version code in `docs\MatrixCollectionAndSync.md` also
received a focused static cross-check. Ghidra's VA `0x1680CF0` maps to raw
`0x12800F0` (dossier `ev_517100f0269b5cc496fad93cbd013f06724686d58efebef09efd58f6617c7bd4`);
IDA confirms the `GetVersionExW` size/field packing and its mode-zero caller
passes zero, including service-pack bits. `Startup.Checks` validates the
projection and binary anchors; no host version API was queried. The broader
mode-zero descriptor/framing unit remains only partially reconciled.

The adjacent compressed-descriptor path was cross-checked at raw
`0x11E8910`, `0x1256370`, `0x124BC10`, and builder `0x124E720`. Ghidra
confirms zlib 1.2.8, default level 6, method 8, window 15, memory 8,
strategy 0, and flush 4. The version-string VA `0x1C7DF28` maps to file
offset `0x187CB28` (data mapping is address-specific, unlike the `.text`
rule); IDA reads `1.2.8` at that offset. Native code appends the original
length before hashing the compressed bytes plus footer, then appends the
digest. The synthetic framing check passed; no native compression was run.
This focused cross-check does not complete the broader mode-zero unit.

The mode-zero callback path was then traced across raw `0x124E010`,
`0x1286F00`, `0x12868D0`, and `0x12510F0`. Ghidra instruction Evidence
confirms the `+0x10` generated buffer pointer is passed as an indirect callback,
the callback receives the framed buffer and its length, and the callback's
return is ignored before the buffer is queued under the owner lock. Its arena
allocator calls the PE's imported `VirtualAlloc` with `0x3000` allocation type
and `0x40` protection (`PAGE_EXECUTE_READWRITE`); the generated provider stores
two assembled-span pointers at `+0x10` and `+0x14`. Evidence IDs are
`ev_252d23b31365cc1928c2b3772ccd056082bc02809d0b2d91698f35bce7108d9d`,
`ev_6ca3e0b70b66b9d69054841440b115900807694032fcf4270426ea51d3245dcc`,
`ev_fb15ab3335844969f002bbd763719b6a10c09785d0d80356f1e928c375968510`,
and PE imports `ev_5596d63a659db70a807f266771a8e272acc32c7843833646079b75aa9e23abfd`.
This is static evidence of generated executable memory being called through
the provider pointer; the transform algorithm, cipher identity, runtime
execution, and downstream packet/send ownership remain unresolved.

The pinned active sample and address-mapping rules are recorded below. A
different `.original` file must not be used as evidence for it. The current
IDA MCP health probe and survey confirmed the active `FirefallClient.exe`
database and pinned SHA-256. Its IDB presents one flat segment at base zero;
direct IDA addresses in this pass are file offsets, not loaded PE VAs. REA's
Ghidra import timed out at 330,000 ms and then at 900,000 ms, with no confirmed
out-of-memory failure. The runtime startup budget was raised from 900,000 to
1,800,000 ms; subsequent Ghidra segment, address-mapping, and function queries
succeeded. REA's `address_to_file_offset` verified the mapping for focused
cross-checks; use provider-normalized Ghidra addresses there and flat file
offsets for direct IDA queries. REA's IDA adapter remains unconfigured, but the
separate IDA MCP is available. Do not execute the sample or modify the
executable or IDB.

A `reverse-engineer` sub-agent was launched with the pinned hash and explicit
notice of the coordinator's REA/Ghidra and standalone IDA MCP access. Its
runtime reported that it exposed neither the audit artifacts nor those MCP
tools, so it produced no binary evidence. Do not count that attempt as an
audit result or delegate another binary-dependent scope to that runtime unless
tool access is confirmed.

Recent committed corrections include case 12's owner-count/map comparison
model (`db854a5`), conditional Vehicle selector evidence (`11ee3f8`,
`cfc62f7`), and message 39's receiver-base and null-path clarification
(`54737a0`). The case 12 focused checks passed; its count branch and empty
map initializer remain direct static observations, not binary-check byte
assertions. Vehicle route 3 constrains the input key low byte to `0x1A..0x1F`:
if unchanged at the callback, it takes `0x800420`, not the direct
`0x81BB90` branch. Its downstream receiver and forwarding remain unknown.
Message 39's store at receiver `+0x89C` corresponds to connection `+0x8A0`
on the documented static receiver-adjusted path; the managed null rejection
is a precondition, not a reconstruction of native failure behavior.

Recent bounded evidence covers World chat identity inputs, UI initialization
and angle correction, selected Matrix messages 35 and 38–68, and combat
selectors 0x5D–0x73. Secondary game-protocol selectors 0x74–0x75 have also
received focused live cross-checks; 0x75's parser/receiver discrepancy remains
static evidence only. The 0x5D/0x5E docs now distinguish allocation-failure
paths, field-width mismatches, and the 0x5E conversion split. Focused IDA reads
confirmed 0x5F parser-helper/consumer extents, the 0x60 consumer's four gated
metric calls, the 0x61/0x62 reader and receiver offsets, the 0x63 pointer
fields, the 0x64 gated blob helper and receiver arguments, and the 0x65
receiver's helper arguments. Ghidra additionally confirmed receiver paths for
0x66–0x73; it reports two unresolved calls in the 0x67 receiver. The 0x68
receiver's output labels and the 0x69 receiver's 64-byte copies and static
null-return path were also cross-checked; the 0x6A receiver path was
corroborated, the 0x6B and 0x6D wrapper arguments match, and the 0x6C wrapper
call was confirmed. Ghidra assembly also cross-checks the 0x6E float/key
fields; the 0x6F receiver pseudocode identifies its literal marker label.
The 0x70 receiver pseudocode also corroborates its `encounter` label and
conditional object call. Selector 0x71's receiver label and event ID, plus
helper `0xC24780`'s conditional record operations, were corroborated with Ghidra.
Selector 0x72's owner-state check and list walk were also corroborated. For
0x73, Ghidra confirms the receiver arguments and helper's list/table walks,
numeric code `0xD5`, and `playVO` label. The lookup target uses populated
`0x54`-byte vector entries; their semantic identity remains unknown.
Several parser dispatcher routes and nested
callees were not re-derived in this pass; all static size discrepancies remain
runtime-unknown. Native malformed-input and refill behavior, runtime delivery,
and most field semantics remain unresolved.
Ghidra independently resolved the 0x63 receiver and narrowed its type-string
branches: one compares against an unresolved static sequence, the other the
literal `"announce"`. Its log format is consistent with a 64-bit field at
`+0x28/+0x2C`, but that interpretation remains an inference. For 0x65, Ghidra
confirmed the receiver's three forwarded field addresses; its helper analysis
retains five unresolved calls and was not fully reconciled.
The selector 0x68 two-model trial was not comparable: neither sub-agent could
access REA/Ghidra, while MAI additionally inspected repository evidence. On
selector 0x69, both models reviewed the identical Ghidra evidence excerpt;
their technical conclusions were comparable, and MAI Code 2 Flash matched
Luna's analysis while adding a useful caution about inferred helper semantics.
Use MAI Code 2 Flash when the task and tool access are comparable to the
successful Luna comparison; later MAI reports without binary/REA access were
not comparable for binary verification.

## Live continuation: AssetDB root and path routes

The pinned `FirefallClient.exe` was inspected with Ghidra 12.1.2. At VA
`0x78BF10` (raw `0x38B310`), the decompilation clears the ordinary and
AssetDB path lists, reads `FilePaths.AssetPath` with fallback
`system/assetdb`, and sends that value through VA `0x78DEB0` to AssetDB add
VA `0x1718C80`. The add method invokes the shared normalizer at
`0x17186D0`, then inserts into the manager list at `this+0x10`, count
`+0x14`. Ordinary add VA `0x1718900` inserts at `this+8`, count `+0xC`,
through wrapper `0x12577D0`.

The base-root path also cross-checks: VA `0x17184B0` calls the base-path
provider at VA `0x16B7A90`, then passes its result or a static fallback to
setter VA `0x1718410`. The setter rejects an empty path, stores and logs the
root, changes `/` to `\`, and appends `\` when needed. Evidence:
`ev_d1f350d11639ee871571aa4d9322ed19dd2461917ee8c248c5d7fd7156ad919b`
and `ev_148d6b28f618ecd8f4b7433368e93352e6a5ad9e3fa1ae8dce2b06a8885b8d99`.

Evidence: loader pseudocode `ev_30125cf0ce9a76f42195c66ffab181ede4433d1418587f473bfe2f6a03fa0c02`,
helper pseudocode `ev_32c89bd8c0f70deaa46e3b7fd2126177464848cdbe98c5db0c38680dbd86d535`,
list writer decompilations `ev_6c80380a8a43895ce0a87b4681aba2ccfd16ee8d38c70423203b347b100085cd`,
and caller queries `ev_9df0da164f1852e5ae566f00f53bb60c7542c0a5ffe4c95516b79416ee4e4b46`,
`ev_3fc26a3c2e3a8d2964d71dd7e53a29848707f6f2794cc90d00b4632f94e60081`,
`ev_4dd685f743fcc5778de925e1b8298b282a5b16e634f4b6dabfc28e0825150b62`.
Ghidra recovered caller lists do not establish exhaustive discovery; the
ordinary-list mapping from `FilePaths`, runtime list contents, and AssetDB
on-disk format remain unresolved. No runtime behavior was observed.

The same Ghidra pass cross-checked the root logger at VA `0x1719000`, the
directory resolver at VA `0x171A120`, and raw `0x12BA030` (VA `0x16BAC30`),
which converts UTF-8 path/mode arguments and calls `_wfopen`. Evidence:
`ev_24ee727dc002e6285c5913c8b9b1f51add4f42c2948eb4e8f2df171511b21d71`
and `ev_1c26d65a8799ed75bf42d3b1c4bc56903a801504873a9a6f8f01356da23d5981`.
The ordinary-list directory filtering is supported statically; no filesystem
results or runtime path values were observed.

The low-mip `LMTD` reader is a separate texture-pack path, not evidence for the
generic AssetDB format. Ghidra confirms raw `0xEB38B0` / VA `0x12B44B0`
checks the four-byte `LMTD` header at raw `0x17E73D8`, then calls the
decompressor at raw `0xEB3840` / VA `0x12B4440` and writes entries to
in-memory rows with a `0x90` stride. This stride does not establish an
on-disk record layout. Evidence: `ev_843a6d0d30b596d135e8d25951da30ccca15f6a57ee4c30d29cd08ad4fe1738f`,
`ev_eb83dbb013740970ee366c0ffea4dc50d8a54d986d8711df0d4d28a5f6db4430`,
and `ev_9d9c5dac283dcd6539b14d842cbabca7407198869f16452f344e22e032dcaec0`.

The loader's bounded decompressed-stream layout is now traced in
`docs/StartupConfig.md` under “Coordinator Ghidra stream-layout trace
(static).” After the magic, the first positive 32-bit size is the output
buffer size and the second is the compressed input size. The decompressor
wrapper skips five leading compressed bytes before its internal decoder. Its
internal model-sizing formula and range-decoder initialization are strongly
LZMA1-compatible, but the exact codec profile and skipped-prefix meaning remain
unknown. The decompressed stream starts with a 32-bit entry count; each entry
has a NUL-terminated byte string followed by 88 fixed bytes copied into the
0x90-byte destination row. The final row dword at offset 0x8C is summed to size
a trailing payload buffer. Other field semantics and any post-payload bytes
remain unresolved. Evidence for the stream layout:
`ev_6439003593d2d12ccd5bf24439e2e7f24bc4fda7939790eafc20a42ca523889c`,
`ev_a65edc80c6f9574aceafcf0098c4c987e2224be606229746b58dba11c31e4bb7`,
`ev_98b4161fd1d3e8f9e178d18b45f303e4a474f77fe03bf02a982ed7239c53b877`,
and `ev_f2e940f8fc524ed78543d414fcf5f6ca86279726424cfadc14b50af2f88cb3e3`.
The LZMA1-compatible decoder identification is supported by
`ev_db2188e563c8f64bc86cca42a9750b999c266aabaa17af0b1a9dbf19ac783596`,
`ev_fd9c9894f98c3b5bfe9f2be6842af9411a7f4d6014093455d26132344262cc0b`,
and `ev_74ddedfb9390b23ee2de23b6c1a03029681ade25e64f4c077d9f22d4e2dacf5d`.
This remains a separate texture-pack reader and does not resolve generic
AssetDB file semantics.

A stale early Round 5 Hotfix summary in `docs/StartupConfig.md` was corrected
against its later Round 7/12 evidence: HTTP and local-copy routes are
identified, while destination/retry selection, complete failure behavior, and
downloader-to-apply sequencing remain unresolved. This was documentation
reconciliation, not a fresh binary analysis.

Round 11 records a Ghidra cross-check of the `*.cfg` expander at raw
`0x1361890`: it tokenizes comma/space/tab-delimited text and processes up to
six tokens to update matching 36-byte entries. A further caller-side trace
shows a selected entry's `+0x18` value rescaling caller fields `+0x4930` and
`+0x492C` under a gate; semantic field names and runtime execution remain
unknown. Evidence and limits are in `docs/StartupConfig.md` Round 11 and the
session evidence ledger.

A separate Ghidra cross-check of `0x304170` confirms the conditional
`localassets/firefall.ini` path through the existing merge helper; this remains
static evidence and does not establish runtime file contents or branch outcome.
Another bounded trace shows raw `0xEE5030` (`FUN_012E5C30`) uses the ordinary
search-root resolver with `engine/shadermodules`, builds `.shdmod` candidates,
and checks them with `_wstat64i32`, then passes the selected path to a
shader-module loader. The loader uses the generic `_wfopen` wrapper in `"rb"`
mode, reads the reported size into a blob, and then parses it; this is not an
AssetDB database-file read or generic `.pak` reader. See Round 12 in
`docs/AssetDB.md`. A second resolver caller, raw `0xEE5790`, also passes
`engine/shadermodules` and emits a shader-module-directory warning when no
roots are returned. The third reported caller, raw `0xF04400`, passes
`engine/autodetect` and continues into data processing; its caller discovery
remains non-exhaustive and it is not evidence of an AssetDB file-open route.

The RTTI follow-up (Round 13 in `docs/AssetDB.md`) identifies candidate
`tsAssetDB` and `fsAssetDB` hierarchy records and adjacent vftables at VAs
`0x1C7C298` and `0x1C7C2A0`; their first slots point to `0x14B3AD0` and
`0x14C00B0`. A mapped IDA byte read matched the Ghidra bytes. Ghidra pseudocode
labels a conditional cleanup-path vptr transition from `tsAssetDB` to
`fsAssetDB`, consistent with inheritance, but the RTTI layout remains an
inference and the broader virtual-method roles are unknown. `tfAssetDB` and
the generic AssetDB file format/reader remain unresolved. A separate adjacent
candidate table at `0x1C7C284` is linked to a descriptor named
`.?AV?$_Ref_count@VComponentDef@vcs@@@std@@` and is not attributed to either
AssetDB class. Constructor-like pseudocode at `0x14B3990` stores the
`fsAssetDB` vptr, assigns `DAT_01E4B190`, then stores the `tsAssetDB` vptr;
`0x1721A70` initializes an `fsAssetDB`-labeled object and the same global.
These bodies show initialization, not the generic file reader or runtime
reachability. Evidence IDs and limitations are recorded in the document and
audit ledger.

The audit also checked the capacity projection's shared raw target
`0x12C8E76`: Ghidra maps it to VA `0x16C9A76` and decodes an indirect `CALL`
through `0x01AC4A24`, which the complete PE import scan resolves to `abort`
from `MSVCR120.dll`. The same import slot is used by a second call at
`0x16C9A81`, guarded by a fresh ESI/stack comparison if the first call returns.
Both guards reach their calls on equality; the static evidence does not establish
runtime execution or returns. The preceding 49-byte window exactly matches the
projection's captured bytes, but that does not verify its full semantic model.
See the ledger and `StartupCapacityFinalCallee.md`.

Continue the incomplete coverage tracker from the session files; this
cross-check does not complete the AssetDB section or the wider audit.

## Evidence audit handoff (November 21)

The evidence audit is **incomplete**. Continue verifying accumulated claims
against the pinned sample before treating the historical handoff archives as
independent evidence or starting new reverse-engineering tasks. The detailed
batch ledger is in this session's `files\evidence-audit-ledger.md`; it records
coverage, corrections, unresolved claims and which checks were only inspected.
If that session artifact is unavailable, reconstruct coverage from the
committed documentation and binary checks rather than assuming a full audit.
A delegated reverse-engineering agent could not access REA/Ghidra; its Hotfix
response summarized existing documentation only and was not treated as fresh
binary evidence. The coordinator used the connected REA session for this pass.
At this earlier recorded snapshot, the tracker covered 61 files and 1,266
units: 1,000 unchecked, 266 partial, and 0 complete. The current snapshot is
summarized at the top of this handoff.

The active `FirefallClient.exe` is 40,197,848 bytes, SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
The separately hashed `.original` is not interchangeable. Code VAs in the
audited `.text` ranges are computed as `raw file offset + 0x400C00`; use PE
section mapping for other regions. The current IDA database uses a flat
file-offset segment at base zero, so IDA EAs in this pass are not those loaded
PE VAs. Analysis was read-only: do not infer runtime execution, indirect-call
effects, successful returns or historical IDA provenance from byte matches
or synthetic projections.

Audited batches include parser and IOCP receive paths; packet admission,
outgoing fragments and SDB conversions; AssetDB, INI and hotfix paths; and
selected scene, render and replay lifecycle claims. Corrections and targeted
anchors are committed on this branch after merged PR #3. Independent QA
resolved two evidence mistakes: `.include?` skips successfully on a nonzero
`_wstat64i32` result, and the configuration-expander call target is raw
`0x12BB660` (VA `0x16BC260`). One initial lifecycle QA used `.original`; its
findings were discarded and the review repeated on the pinned sample.

The last completed batch audited nine F32/F64/F16 conversions to U32/U64/S64:
the selected bounds and output widths agree with the managed model, but x87
exception/control-state effects remain unresolved. The 65,536-entry F16
expansion table matched the model bit-for-bit. Other SDB conversion cases
and the wider corpus still need claim-by-claim verification.

Important remaining boundaries: the corpus is not fully verified; synthetic
capture fixtures can allow inconsistent alias values; Native FP control state
and actual I/O outcomes are unknown. The parser's pre-constructor size gate
is not proven equivalent to `PostConstructorValidated`; the `FilePaths`
mapping and secondary initialization-failure-to-association reachability
remain unresolved. Engine slot-0 invocation, the active-scene global's
producer, and indirect replay serializer/recipient identities also remain
unresolved. Do not claim packet delivery, a completed callback, or ownership
solely from static call shapes.

## Live continuation: selector 0x74 (December 4)

The pinned sample remained SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
IDA read the `+0x154` vtable pointer at flat file offset `0x1870C14` as bytes
`40 E9 EC 00`, confirming VA `0xECE940`. Its disassembly at raw `0xACDD40`
and Ghidra pseudocode for `0xECE940` confirm the accessor/owner check,
message reads at `+0x28/+0x30/+0x34`, keyed lookup and absent-key insertion,
stores at record `+0x18/+0x1C`, and call to formatter `0x909B40`.
The formatter's observed payload construction sets tag `1`, passes record
`+0x18` to the payload helper, and dispatches numeric code `230`; no use of
record `+0x1C` appears in this formatter. Field and event semantics remain
unknown. Ghidra Evidence IDs and their facets are recorded in
`docs\MatrixSecondaryGameProtocol.md`.

The Ghidra address mapper returned decimal file offset `11328832`, which is
hex `0xACDD40`; it agrees with the PE `.text` delta and IDA's flat file offset.
A previous conversational conversion incorrectly rendered that decimal as
`0xACE340`; it was a transcription error, not a binary or document conflict.
The 0x74 review pair agreed on this correction from repository context, but
neither reviewer had live REA/IDA access, so that pair is not an independent
binary cross-check. The pinned IDA reads and Ghidra records above are primary
evidence. The earlier selector `0x69` paired review remains the basis for using
MAI Code 2 Flash as the default agent model.
For selector `0x75`, Luna and MAI Code 2 Flash reviewed the same supplied
IDA/Ghidra excerpts and reached comparable conclusions; both limited the
finding to a static layout discrepancy, and MAI additionally flagged the
separate destination tree and conditional blob copy. Neither review was an
independent live-binary query.

REA's first cold Ghidra query exceeded the default 330,000 ms startup deadline.
After reading the startup-deadline recovery guidance, the runtime budget was
raised to 1,800,000 ms; the focused receiver query and address mapping then
returned. The original executable and IDA database were not modified or run.
At that earlier checkpoint, `files\audit-section-coverage.md` reported 998
unchecked and 237 partial units across 61 files and 1,235 bounded units.
The increase reflected added selector 0x75 documentation, not audit progress.
The current tracker counts are at the top of this handoff. Do not treat this
selector cross-check as completion of the corpus.
Prioritize a bounded partial-unit reconciliation next, then continue the
remaining unchecked sections; only after the audit is complete should the
earlier reverse-engineering work resume.

The most recent coding-agent build and binary-verifier run passed; individual
audit batches often inspected focused checks without running them. The full
startup runner previously exceeded 11 minutes, so do not equate direct binary
verifier success with full-suite acceptance. PR #3 is merged; later audit
commits remain on this branch and were not part of that PR.

## Live continuation: selector 0x75 (December 4)

The pinned sample remains SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
IDA read the `+0x158` vtable pointer at flat file offset `0x1870C18` as bytes
`E0 E9 EC 00`, selecting receiver VA `0xECE9E0`. Its `.text` mapping gives raw
offset `0xACDDE0`; Ghidra independently mapped the VA to decimal offset
`11328992` (`0xACDDE0`).

IDA and Ghidra receiver evidence shows accessor `0x49DCC0`, owner field
`+0x43C8`, diagnostic code `0x673`, and a call to `0x909C60` with addresses
of message fields `+0x28` and `+0x30`. No null-return branch follows the
diagnostic in the receiver pseudocode. Helper `0x909C60` resets owner-state
tree header `+0x4C` and count `+0x50`, then copies the range referenced by
message `+0x28` through `0x90C580`. Separately, it traverses a tree header
read from message `+0x30`; keys at source-node `+0x10` are looked up or
inserted into a distinct owner-state tree at `+0x2C`, and source-node `+0x14`
is copied to the selected record at `+0x10`.

The parser constructor at raw `0x5264C0` initializes message `+0x30` as an
embedded 16-byte `slBlob` state, beginning with vtable value `0x1C80CC4`.
Reader `0x5EF090` invokes virtual slot `+0x10` on that state with remaining
input. The shared reader resizes the blob and copies bytes only when its
storage pointer at `+4` is non-null. No conversion connecting this producer
layout to the receiver's tree-header interpretation was found in the reviewed
paths. This supports a static layout discrepancy only; runtime reachability
and outcome, field meanings, and alternate producers remain unknown. No direct
`uiManager` dispatch call appears in `0x909C60`'s body.

Ghidra Evidence IDs: mapping
`ev_45111e0a73497cdd9c933bcd8738b22cf232c12530bb5d656d0acff73fc38bdf`;
receiver parent
`ev_28ac30b521860a1f76328979c99fbf6afd58cf848445055da6ee1c04dae93df1`
and inspected pages `ev_642ed595e5eca71c193888495d470604d838c8f3c68c55f6117c5ddb6e97c519`,
`ev_15f6c65c7c50d06a00f72329da970525b4a35e8e2fe3499b5c9481b0e771414b`;
parser reader parent
`ev_010066eea65a383a42a8eb8f276cc67befa27e865a54d7f45a848e87ec920a55`
and view
`ev_7df5edb85c9f01dd71eb4d429f0c78e879f63db08041df2e5d2550729bd0a63d`;
helper parent
`ev_6d982f7036ff30e3a0e41309b1655922d216149af1add672371334697ac58b18`
and inspected pages
`ev_cd5a748f09ab780a94dfaa0a203671abdae16a19905042ca0ffe23504de97544`,
`ev_a9561903e9c3d658830a888f18ce80c250a0322bcf7af38b710b5d1a199b809b`,
`ev_3370c3cbacd2cc2466248d2fdf3123432225e67c4363416ac64ebe3ffd2c61a6`.
The identical-evidence review pair is concurrence, not independent binary
verification. Documentation updated; no tests run (documentation-only).
Neither binary nor IDB was modified, and the executable was not run.

## Live continuation: Character selector 0x76 (December 4)

The pinned sample remains SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
IDA's flat-file bytes at raw `0x5265B0` show the `AbilityCooldowns`
constructor installing vtable `0x1C67038`, then initializing message `+0x28`
with `0x1C80CC4` and zeroing `+0x2C`, `+0x30`, and `+0x34`. Reader
`0x5EEE60` passes the state at `+0x28` to virtual slot `+0x10`. Shared reader
`0x12CB9D0` checks the blob storage pointer at `+4` before copying. The
receiver at raw `0xACE210` computes `(message[+0x2C]-message[+0x28]) >> 6`
and walks records with a `0x40` stride. These are static producer/consumer
layout observations; blob semantics, runtime reachability, and runtime outcome
remain unknown.

Ghidra mapped VA `0x9261B0` to raw `0x5265B0`
(`ev_e1e8be2be6a4467ccecfac8dc45fc81008ba0687d3acb5d47e770e347fe01f8e`),
VA `0xECEE10` to raw `0xACE210` (function Evidence
`ev_460eac9dbbe5e861a533be81cfcde31323d66c4171cb2a7fb504eab0f5582914`),
VA `0x9EFA60` to raw `0x5EEE60` (function Evidence
`ev_1c2709049fe5b7b805f836d95bcaeb320ac179d8c86e2449fee2e765fd396937`),
and VA `0x16CC5D0` to raw `0x12CB9D0` (function Evidence
`ev_38ad7808787c0d5b52d19ae17d48f475849cd46a677882b72f6578fc589c7295`).
The Ghidra constructor-function boundary did not match the direct IDA entry,
so only the address mapping, not Ghidra's constructor pseudocode, is cited for
that constructor. The previous callback-route assertion was removed because
this audit did not independently verify pointer preservation along that route.
Neither the executable nor IDA database was modified or run.

## Live continuation: BinaryLayout switch mapping (December 4)

The pinned sample's function at raw `0x1311100` is IDA-named
`Sdb_ConvertFieldValueByType`; Ghidra analyzed its corresponding VA
`0x1711D00` under the same SHA-256. The IDA disassembly references a byte
table at VA-like operand `0x17124C4`. Ghidra mapped that VA to file offset
`19,994,820` (`0x13118C4`), where direct IDA bytes contain the ordered type
indices; bytes at flat raw address `0x17124C4` are unrelated `.rdata` data.
Similarly, VA `0x1C5A3B8` maps to raw `0x1858FB8`, not flat raw address
`0x1C5A3B8`. The Ghidra pseudocode shows the conversion's nested type
dispatches, corroborating the correct PE-backed mapping context. Evidence:
Ghidra function `ev_95874da7b5ba6325247611794b49dad23258ccf651799b9ac84247a258ed5f66`;
mapping VA `0x17124C4` `ev_5f7521f8cf030c8da6a30f82c1888b07b64ab05be3d79006b1a3b1c2d014a0d7`;
mapping VA `0x1C5A3B8`
`ev_70ea0cd6836925ccb9650f3f478e9d46fbef9dc23f0f998aabc5c8b40b0c8810`.
The nested type dispatches are visible in pseudocode view
`ev_a094180f76985e1e2179c065b19615ef8d2c29bb0f20ff18b03511ab8d6e7ae5`.
IDA's decompiler query for raw `0x1311100` failed, so the exact historical
decompilation failure was not independently reproduced. PE header and section
values plus the three published mapping examples were also re-read; the target
was neither executed nor modified.

## Live continuation: ClientApi round 20

The pinned sample remains SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
IDA lookup identifies raw `0xBC1460`; Ghidra maps VA `0xFC2060` to raw
`0xBC1460` (`ev_85c21e6771e7a10a12647eed40898275c5f31f3db13cc42ac6f58eaccff7db47`).
The prior MAI report's `0xFC1460` coordinate is low by `0xC00`; Ghidra maps
that address to raw `0xBC0860` (`ev_a3b924126b652ad72aa391851c56acae5ea83b1d37796c1bc2e3e935ca1fe45a`).
Ghidra pseudocode for `0xFC2060` shows locking/counter updates, direct key
lookup, default-port suffix iteration, and adding the selected node's `+0x14`
value; decompiler-derived control/data flow remains static evidence.
VA `0x1C73534` maps to raw `0x1872134`
(`ev_c3fe3743d35b8e9de6b059d76ec5dc799505915531d8fccc327b859e605d4521`),
where IDA bytes and `get_string` spell `"%s:%d"`; its flat read at
`0x1C73534` instead returns unrelated text. Function and pseudocode Evidence are
`ev_e36b497c53759c76d585165d52dcdaeac5f06434ad0b50b668692a34b4f501e7` and
`ev_78db2b6c1a8fa84c68662281982478bff42d03f7da40bce13f00b740eed6a03c`.
The separate round-20 agent had no REA/IDA tools; its raw-byte observations
remain independent support, while its incorrect PE VAs are not carried
forward. Producer semantics, indirect call outcomes, and runtime policy remain
unknown.

## Live continuation: AssetDB round 9 and ClientApi round 21

For AssetDB round 9, coordinator IDA confirms parser entry raw `0x12DD300`;
Ghidra maps VA `0x16DE900` there (`ev_6d5506f127bd5d796035435eaae523814ab6a6227ee97f58f5843e7a21bcfcc2`).
The agent's alternative coordinate `0x16DD300` maps to raw `0x12DC700`
(`ev_6c857d7f4dab5ad42a273675eb9c804d17a7cea71a47b8c7c30f55c046e43a95`),
where IDA reads only the preceding short epilogue. The directive strings are
absolute PE VAs: `0x1C80D04/0x1C80D10/0x1C80D20` map to raw
`0x187F904/0x187F910/0x187F920` (Evidence `ev_5ba1ecb16b1ae4455fb76c2401e248e544184792eae7e8559406fc7ac33b4ec6`,
`ev_d043adfed322fcd41ba2bae6d7f0f91c4571cff57d98eecdfc0c522d2a58d188`,
`ev_2e44b719f3fb0a3551d69713f0d8785ce5d07621a1acaa17a90775418c59121e`);
IDA reads `include `, `include-all `, and `include? ` at those raw offsets.
The round-9 report's raw hotfix-gate bytes at `0x38673D` match IDA, including
the `[cvar+0x40]` test and zero-branch; semantics beyond zero/nonzero remain
unresolved.

For ClientApi round 21, coordinator IDA pseudocode/assembly for raw
`0xBC1990` confirms the call to `0xBC1460` at `0xBC1A18`, preserving its
result at `0xBC1A3F` across the indirect call at `0xBC1A5A`, then pushing that
call's separate return at `0xBC1A61` before the builder call at `0xBC1A6D`.
The builder at raw `0x12E4100` is mapped from VA `0x16E4D00`
(`ev_16c1f9699cc3ad54735a692b25f01839956435e85df9ad16e17e3ff59ea5913b`).
Its format-string VAs map to raw `0x1856168` and `0x18562D0`
(`ev_4c2c8afd0a0cdf7914d95d0b17248ca937c4d96e646129b4f4302471f3d9eab0`,
`ev_946440188300e270d0064c8ba755227d49ee090f0d8b50141f221746f32e4982`);
IDA's raw string reads match the documented `tc` query and `"Red5 %s %s %s"`
wrapper. Formatter callsite VA `0x16E4F99` maps to raw `0x12E4399`
(`ev_c772ac69df708c62f92be36f26af6fee1477dacf0393bf912abaa7b5677c0b57`);
IDA bytes there push version `2` and PE VA `0x1C57568` before the formatter
call. The same flat-IDB caveat applies: querying those PE VAs as IDA string
addresses returns no string, so use the mapped file offsets. The agents had no
REA/IDA tools; their reports are supporting static observations, not live
provider verification. No target execution or modification occurred.

## Live continuation: ClientApi round 22

IDA pseudocode for builder raw `0x12E4100` shows the first HMAC path using
object field `+0x3C`, then a second path using `+0x40` only when its pointer
and measured length are nonzero. REA/Ghidra independently maps VA `0x16E4D00`
to raw `0x12E4100` (`ev_9c0e9cab8fa02018bc337df06097ae7e6117ea460a87914cc9869f056099840a`);
its builder pseudocode (`ev_24b2e241c44ed080889d8cfb540d403f9e3ef173ffad58761f542e932bb856e7`)
shows the same optional second-key branch and `"Red5 %s %s %s"` wrapper. A null
first-key pointer is replaced with the empty-string buffer and length zero
before the helper call. The second digest buffer is initialized empty and
remains so when the `+0x40` branch is skipped.

Ghidra helper pseudocode supports the construction: `0x16EF6D0`
(`ev_87bf026e43868381530d09562854dc83f52204b5171e45f95b8e9edb21c2d0a6`)
normalizes keys longer than 64 bytes with SHA-1, forms the inner `0x36` pad,
and creates a SHA-1 hash; `0x16EF8F0`
(`ev_c42ff01a46bd54eb0de9f82b46f739e6145d80ca65fbebc38bee6c252727ef9b`)
feeds query bytes; `0x16EF970`
(`ev_753f3aaceb25455eb6a51e75ba5701ebb7bf7ec8568ebbed56e329b0da315449`)
finishes the inner digest and hashes the outer `0x5C` pad plus the 20-byte
inner digest; `0x16EF400`
(`ev_b689500f0d9b300bb72621f478c0bbb3301ec7583bdb1fdb901fd7389cf88269`)
converts 20 bytes to 40 lowercase hex digits. The key helper emits a diagnostic
for null/short input, but whether that reporter returns is not established.
Active-file PE import Evidence
`ev_1f7b34da09dc9c75fc4db724dfad1842e2be8b52ef85512a67e28a98213b8e09`
identifies the ADVAPI32 imports at VAs `0x1AC4038`, `0x1AC402C`, `0x1AC4010`,
and `0x1AC4030`. The 20-byte digest formatter uses VA table `0x1C58590`,
mapped to raw `0x1857190` (`ev_819cfd05cf3e3f9ccababf10a43e7298883a80fef0a3dc252ba8265c990ac003`);
IDA reads `0123456789abcdef` there. Runtime key sources/values, whether the
first-key empty/short path is reached, reporter behavior, native query encoding,
and runtime behavior remain unknown. The synthetic known-vector test validates
only the managed HMAC projection; binary import/table guards target
`FirefallClient.exe.original`, not the pinned active sample.

## Agent audit relay: Startup UI manager and shader pool reset

Two MAI Code 2 Flash reverse-engineering reports checked nonoverlapping
documentation scopes against the pinned active executable, both confirming
its size and SHA-256. The UI-manager pass covered `docs/StartupUiManager.md`
lines 3–40; the shader-pool pass covered `docs/StartupShaderPools.md` lines
61–101. Both agents reported that REA/IDA were unavailable to them, so their
local PE/disassembly and byte observations are supporting evidence, not live
provider verification; neither modified repository files or ran tests.

The UI-manager report supports the constructor/initializer byte gates,
descriptor callback/store sequence, cursor state/cache predicates, and
old-pair callback-gate slices. It leaves caller reachability, callback/API
outcomes, and object lifetime unresolved; some nested traversal/payload
details were not fully re-disassembled in its bounded pass. The shader-pool
report supports the documented function-entry bytes, arithmetic and dispatch
boundaries, reset callback call shape, and storage/helper sequences. It
explicitly does not establish allocator/reporter return behavior, callback
targets or effects,
memory validity, ownership, thread safety, or whole-loop termination.
Continue coordinator REA verification before treating either report as
complete; no audit unit is certified complete by these reports.

Coordinator Ghidra has now cross-checked the UI initializer: VA `0xFFBF10`
maps to raw `0xBFB310` (`ev_200ded2b1b64d62db6f044a0d7fcdf68a63dc62d011411d74eb687a2cb3d9676`),
and pseudocode (`ev_da8ec2556711b1fae71cc8b3b30b19999824a2d2c00c924ead94ece57778cd28`)
shows the vtable `+4` guard, partial-ready `+0x671` write, descriptor callback
through slot `+0x30`, store at `+0xA08`, state-sync slot `+0xB0`, and ready
write at `+0x672`. For the shader singleton destructor, Ghidra maps VA
`0x16CCE80` to raw `0x12CC280` (`ev_5827924860421c133fb93812556ec3ece055795f2698c568392a9f40dda1e803`);
its pseudocode (`ev_5993d20ffdb872e776cc84495bfaca70e1f8533270c9671669bb5928aee3fe63`)
confirms vptr replacement and `+8/+0xC` clears. Its helper target VA
`0x16C9960` maps to raw `0x12C8D60`
(`ev_d7c383962d8c9a02d83d1514f64dff28d1d35689584d4aa52dc9decbd5bf0e8f`);
helper pseudocode `ev_29308e586b60fccdf6bc9bf2d173609a3024a5b3ec240411763e1b56155303bd`
shows `VirtualQuery`/`VirtualFree` and abort paths. Ghidra flags this call
target no-return at the destructor callsite. Direct assembly additionally
shows a helper `RET` at VA `0x16CA05B` and caller bytes after the call, ending
in `RET 4` at VA `0x16CCEA9` (helper Evidence
`ev_a815177d4f02b902f3ea1691507a387e08fe9ddbabd796105d5889463ea135fc`;
caller Evidence
`ev_9b226a4d3794a0f5304de0d14fd50313617ce489b497663b086423322dab186e`).
This instruction stream contradicts the no-return classification, but static
evidence does not establish that the deleting path reaches either return at
runtime. `StartupShaderPools.md` now records the distinction without claiming
allocator identity or proven runtime return. The rest of both agent scopes
still needs coordinator-level verification.

The UI-manager report's `0x30B1B4` pointer-arithmetic claim is now verified
and corrected to identify distinct instructions: Ghidra's containing-function
resolution places VA `0x70BB50` around the raw `0x30B1B4` sequence
(`ev_8edcfd6ca0adb5d525fbf5642ffa4326bfa43afd8905035b3bd48d08cdb14b4f`).
Instruction Evidence `ev_7ae0dd4c90e2894e7f568c5b87ac312de2966acd83aa91b66f85618b223e88a6`
shows an indirect call at raw `0x30B1B4`, followed by `ADD EAX, 0x48` at raw
`0x30B1D8`; the adjusted pointer is pushed as an argument to a later virtual
call. The concrete source object and its semantics remain unresolved.

Coordinator follow-up verifies the old-pair nested traversal against the pinned active sample (SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`). Ghidra maps VA `0x10382A0` to raw file offset `0xC376A0` (`ev_83d61828c5144523b9cb4161b9344172b20004940eb4e240b178c4bd3bec3add`); this is the direct helper target called at raw `0xC06773` / Ghidra VA `0x1007373` (`ev_4c75203e3bf01eaaae96d3cec82022ea2650dd98aeb7390e9a5150a7ce909783`, incoming references `ev_d7209420c54310c48a1135c420d9c4fcc3396e93cabdcceb4dbfc1a16ab7c2b7`). Caller assembly Evidence `ev_1dc3f03855a9e962bd6839372ce1804f8a53930fbc06139b8aa4e1fa4d5dc2be` shows the outer entry's `+0x14` value loaded into ECX before the direct call, then its `+0x0D` byte checked after return; this can re-dispatch the entry if successor calculation is skipped. The earlier tentative VA `0x10082A0` was an address-arithmetic error; it maps to raw `0xC076A0`, not the UI helper. Ghidra helper assembly `ev_059cc9a17370301c7f9fb4454cc529773a1021aab25398d8c24e08e7bcb5e59a` and pseudocode `ev_409c3aacd49964b53f61c26a3c10d37fe049c5145755fc373e427c9911426f7d`, together with IDA's active `FirefallClient.exe.i64` disassembly at raw `0xC376A0`, confirm the two nested tree walks at manager offsets `+0xE8` and `+0x118`, followed by the entry list at `+0x120`. Both tree walks dispatch through node `+0x14` / vtable slot `+0x14`, inspect byte `+0x0D` after the callback, and compute successors through `+0x8`, `+0x0`, and `+0x4`; a nonzero byte skips successor calculation and can cause the current node to be dispatched again. The list calls through entry `+0x8` / vtable slot `+0x14` and advances via entry `+0x0`. Byte meaning, callback mutation, lifetime, and runtime behavior remain unresolved. `docs/StartupUiManager.md` now records the verified branch behavior; the broader audit remains partial.

Coordinator follow-up also checked the UI payload producer gate against the pinned sample. VA `0x1096000` maps to raw `0xC95400` (`ev_e31fdbc0c70517928a59208f081f62c2468ffda7e2706292f19cd1ad9dcf7a59`), and helper VA `0x10CAD90` maps to raw `0xCCA190` (`ev_89656b6c0cff8ac405273aed33658540632bd5dd2d344eb0d9dd17fa4c4c289a`). Producer pseudocode `ev_6948016f3dfdc41cecbfc0ae3ab3c3de061912e194075740486a60b5d6eeb1bd` and assembly `ev_b051b02a9c79ac210bb68ca4908a0657b59a82f98861ae66108c2320570533c6` confirm the derived-state call, virtual `+0x34` call before the two early gates, the byte `+0x300` test, and the threshold comparison against `+0x2EC`; helper pseudocode `ev_4cc798be7a1b11803013d8c56cd083c0e0808b92eb1afc19d4fb26b7002476b0` and assembly `ev_23bd9b287179d9802e250c2ebfcdf358812ae3ec473783ec9d0d4f7ecb058468` confirm the captured output writes, `_CIfmod` call path, and correction predicate. The threshold address VA `0x1C818E8` maps to raw `0x18804E8` (`ev_f7aa96c69f39b2ce40c9cf3af9e530bfcbed1e233e35457abdd43bfa9ff4c7ab`); its bytes `0A D7 23 3C` (`ev_5df81f424c715a81edde3ce2eee3285560de8ec50f8b830359ce4721e2e949fd`) encode `0.01f`. The same producer's pseudocode/assembly show two 8-byte-stepped ranges with conditional recursive calls; `docs/StartupUiManager.md` records their exact offsets and neutral predicates without assigning array or flag semantics. The early-return path, remaining producer call effects, and runtime outcomes remain unresolved.

Coordinator Ghidra also cross-checked the 16-byte append/growth chain against the active sample. Append helper VA `0x1097F80` maps to raw `0xC97380` (`ev_65d9613469518ff5306c6cb598afd82981fe3da5bdc05fd55adbb403ea473bd6`); pseudocode `ev_2a0698c6aa2c63dc0561ce7f6b35f867bae49ad4ded7cee00fce6f62060fad79` and assembly `ev_42489f38f8c93ee59ff467e4af5583df182722ff75d54127881d46bebdc6ae36` confirm the `[begin,end,capacity]` pointer fields, alias-range test, 16-byte-down alignment/rebase after growth, conditional four-DWORD copy, and unconditional `end += 0x10`. Capacity helper VA `0x10984F0` maps to raw `0xC978F0` (`ev_6f4f9ce5eaa8788e61817039ab0db0330924421e863ecea24d7f53d3ea101186`); pseudocode `ev_a367109b97678477c584fef97310d537041268856f0287dfc320faa1caafa970` confirms the used-count limit and growth arithmetic. Its growth helper VA `0x1098BA0` maps to raw `0xC97FA0` (`ev_18453cbae32995f02c0e2e375784b3fdaca54ffbb7553238f1672c8ca3d2a298`); pseudocode `ev_dfe5396578fb74cb301cf1bbda59751f9003d77be89766e35646f9d80c4ecf7a` and assembly `ev_0a7803f4e3f15a9371546f01c2637a3887419c86416b5125e8f148b8d00251d1` confirm the count bound, `count << 4` allocator request, zero-result `_Xbad_alloc` call, and subsequent pointer-field updates if control reaches them. The size allocator wrapper VA `0x16B8BB0` maps to raw `0x12B7FB0` (`ev_65997a82ab2a10939b5239e76fefcb75879b4649863c04ff927abc0000ce00a7`); pseudocode `ev_c4967622a2a72cdf9791bd901ae33ccffd83a606dcb26ed34126a4c86759d4c0` and assembly `ev_b8334243cdb689c4f739ffd9c7a4c7de673fdeb15a4b322eea95d4101e0eeb01` show it calls size-based allocator VA `0x16C9620` / raw `0x12C8A20` and a diagnostic on a null result. This corroborates the documented static sequence, not valid pointers, successful allocation, external helper behavior, or ownership.

Next pass: continue with the remaining partial UI payload claims in this document and `docs/StartupUiManager.md`. The constructor candidate at raw `0xC91F10` / VA `0x1092B10` directly zeros producer-read fields `+0x8C/+0x90` and `+0x310/+0x314` (Ghidra assembly Evidence `ev_68e130ed01c14da177160f94cbd77a5ecc5420a85cebb0883b8d8681a8def90c`), but its relationship to producer inputs remains open. Follow-up Ghidra assembly found that `uiOverlayFrame` also uses `+0x310/+0x314`: its constructor calls the `uiFrame` initializer, while config and rendering paths use the pair for texture- and region-associated values. This makes the producer field-owner/type mapping a concrete unresolved issue; REA unknown `unk_f050a1bcd70858fe988c15a2c7eb61d99abcc78a0d1ba32f10acbe51a7295b6e` records it. The separate `uiFrame` parent range at `+0x5C/+0x60` is initialized and passes entries to the producer, but does not prove which dynamic types reach the recursive loops. The active IDA MCP database matches the pinned SHA-256 and uses raw file-offset addresses (`base_address=0`); Ghidra `.text` VAs map by subtracting `0x400C00`. The current reverse-engineering agent lacked access to MCP tools, so its report is not independent verification; the coordinator used the live IDA/Ghidra connections directly. Continue through the remaining audit units using the session's coverage tracker and evidence ledger, regenerating the tracker after documentation changes. The broader audit remains partial; do not infer callback, allocator, ownership, or runtime behavior beyond evidence.

## ClientApi round 25: signature header key

The MAI Code 2 Flash report checked `docs/ClientApiWinHttp.md:134–147`
against the pinned 40,197,848-byte sample
(`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`).
The agent had no REA/Ghidra/IDA access and did not run tests, so its local
byte observations remain supporting evidence. Coordinator Ghidra then
verified VA `0xFC2590` as the active-sample function corresponding to raw
`0xBC1990`: pseudocode and assembly show the HMAC builder result, key VA
`0x1BB5328`, and lookup/insert through the map head at `this+0x20`, followed
by replacing the returned value slot. Evidence:
`ev_9209cc2e507772fe2f38e5c16bc209f4b63be89ca8f8178a32f460fb2e1abf2d`
and `ev_372434fcd356e70b2347ca8acd045ef197b5cf6f3cecb1575d7006ce970c7a8c`.
Ghidra's source mapping resolves key VA `0x1BB5328` to raw file offset
`0x017B3F28` (`ev_c7ca3bed052a06c88b23d76d672e9fc0af3acb77afe13d18f6033397ed4315e4`),
and the decompiled literal is `"X-Red5-Signature"`. Helper pseudocode
`ev_235273ce9f1ec65afe5632d37560a4859f96ee609440c08be46e15122e506c68`
supports the tree lookup/insert interpretation.

For `ClientApi_PumpRequestWorker`, coordinator Ghidra confirms the two
indirect calls through slot `0x1AC4CF4` at VA `0xFC3C69` and `0xFC3D7E`
(`ev_ad69c04b9939bd921e7b35a9a97d30ba707573a0be403fb30bdc8b0404e9bce3`,
`ev_942fc070a17de6c6dcc80284beeb04a6c547db8ddba294cad9987c9270c0c904`).
The pinned PE import-table inspection identifies that slot as
`WINHTTP.dll!WinHttpAddRequestHeaders`
(`ev_5596d63a659db70a807f266771a8e272acc32c7843833646079b75aa9e23abfd`),
and Ghidra's string inventory identifies VA `0x1C736C8` as `"%s: %s\r\n"`
(`ev_3ed3f8b5d41a5f9356f8c4cd7ed6644831719443b10e96ca3ae8ec2f3cc7dd8d`).
The agent's bounded local observations and repository guards independently
describe these callsites and formatting; those guards target
`FirefallClient.exe.original`, not the pinned active file. Worker-tree
identity with the `request+0x20` map, complete request-object layout, and
runtime header/network outcomes remain unresolved.

## ClientApi round 28: callback close transitions

Coordinator Ghidra directly analyzed the pinned active sample at SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
Callback VA `0xFC32E0` corresponds to raw `0xBC26E0` under the repository's
`.text` mapping. Pseudocode
`ev_e5db79123e4ad4b8c62482336646f0fec00bfe8a1a3838c8020accfd8526e0c8`
and assembly
`ev_57756160ba4e4e14a8727d02196480c0ba7c1724a58ef64e3dc34f780bf788d7`
confirm handle comparison, diagnostic continuation on mismatch, status
`0x800` response-kind `3` guard/store at VA `0xFC331D`, handle clear at
`0xFC3328`, optional callback through context `+0x18`, pointer clear, and
cleanup-helper call at `0xFC3346`. Ghidra marks that helper no-return; this
is a provider classification, not proof of runtime non-return. For other
statuses the callback gates on context `+0x14`, calls dispatcher VA
`0xFC29A0` / raw `0xBC1DA0`, then on nonzero result conditionally stores
response-kind `4` and calls the close-handle IAT at `0x1AC4CF8`. The pinned
PE import Evidence
`ev_5596d63a659db70a807f266771a8e272acc32c7843833646079b75aa9e23abfd`
identifies it as `WINHTTP.dll!WinHttpCloseHandle`.

Dispatcher pseudocode
`ev_e00beb871a698b55afb5b002f2e0bdf8c30f500a7bcd73f84e7e563001dca2a6`
and assembly
`ev_ef7ae58f548660c6a2f4807e359cb3f73313b37102abefcd96229885f69f4aa1`
now establish the key empty-body distinction: zero-length `READ_COMPLETE`
(`0x80000`) sets response kind 1 and explicitly returns 1, while zero-count
`DATA_AVAILABLE` (`0x40000`) still reaches `WinHttpReadData`; a successful
read path returns zero. The callback assembly
`ev_57756160ba4e4e14a8727d02196480c0ba7c1724a58ef64e3dc34f780bf788d7`
confirms that the nonzero result is stored in context `+0x14`, response kind 4
is written only when unset, and the handle is closed. Failure-helper Evidence
`ev_7e5980dbd29e0c0ef8f43357fbe07df9364062d178e46c8382a2b4b547bde6f0`
shows positive WinHTTP errors mapped to `0x80070000 | (error & 0xFFFF)`,
negative inputs preserved, and nonnegative results replaced by
`0x80004005`. The earlier Round 45 `DATA_AVAILABLE` claim was incorrect and
has been corrected in `ClientApiWinHttp.md`, `LoginNetwork.md`, and the
CompanionTools model/test. `CompanionTools.Checks --samples
D:\SteamLibrary\steamapps\common\Firefall\system\bin` reported 2,780 passed
and 0 failed; its binary assertions read the distinct `.original` file, not
the pinned active sample. Runtime notification order and API outcomes remain
unobserved; prior `.original` checks are supporting only.

## Current dispatcher/parser suffix review

New reviewed coverage now includes:

- **Dispatcher**: fallback diagnostic preparation (`BBDE1A..BBDE2A`), direct-call
  return bound at `BBDE2B`, and call-target arithmetic prefix
  (`BBDE2B..BBDE3D`, stop before `BBDE3E` JZ), plus both immediate
  branch projections:
  - nonzero path `BBDE40..BBDE49` (stop before `BBDE4B` JNZ),
  - zero path `BBDE3E` taken to `BBDE83` (stop before `BBDE86` indirect CALL),
  - nonzero-path opaque call boundaries at `BBDE5D` and `BBDE6C` with explicit
    normal-return stops at `BBDE63` / `BBDE6F`,
  - zero-path post-call window `BBDE8C..BBDE96` (stop before `BBDE97` JZ).
- **Parser first-branch**: FS restore (`BD34E2..BD34EC`), register POP chain
  (`BD34ED..BD34F0`), and frame/RET8 suffix (`BD34F1..BD34F6`).
- **Binary anchors**: independent first-branch chain anchors added to
  `StartupBinaryEvidence` for the three windows above plus one contiguous
  `BD34E2..BD34F6` assertion.

The latest full checks-project build (run 4748) succeeded with zero errors and
nine nullable warnings. This is compile evidence only, not focused runtime
acceptance.

The current focused dispatcher run now rebuilds and executes from the matching
focused output path and reports `Failures: 0` for the call-target prefix,
nonzero branch (including JB), zero branch, and dispatcher binary anchors.
Earlier stale-binary reports remain historical only and should not be used as
evidence for newer source revisions.

The current dispatcher source extends through the nonzero JB at `BBDE81` and
the zero-path `BBDE97` fallthrough window, with focused runtime acceptance now
recorded by the fresh focused run above.

The normal second-call parser suffix checks are registered in the main
`Program.cs` suite list:

- `SecondVirtualCallReturn`
- `SecondCallFsRestore`
- `SecondCallRegisterPops`
- `SecondCallFrameReset`
- `SecondCallReturn`
- `SecondVirtualCallPreparation`

An earlier note that these checks were awaiting acceptance/staging is stale;
that registration status does not add runtime evidence beyond the focused
results described above.

Second-branch focused runtime now completes conclusive fresh focused runs with
`Failures: 0` for FS restore, register pops, and frame return. Second-call
focused runtime also now completes conclusive fresh runs with `Failures: 0`
across virtual-call return, FS restore, register pops, frame reset, and return.

Previously assigned GPT-6 Luna work covered the `BBDE3E` branch boundary:

- **nonzero JZ-not-taken path** from `BBDE40` (agent `93b4088b`);
- **zero JZ-taken path** from `BBDE83` (agent `26355611`).

ClientApi/WinHTTP details are in [ClientApiWinHttp.md](ClientApiWinHttp.md).

## Latest continuation navigation (November 4)

The [verified import and receiver mappings](Handoff-Archive-05.md#november-4-continuation-verified-import-and-receiver-mappings)
and subsequent sections supersede earlier dynamic-import assumptions,
PrivateDialog receiver identification, AES "block-size" interpretation,
and tracker `+0x20` uncertainty. Active-sample identity and raw/VA mapping
are recorded there; do not merge evidence from `.original` without comparison.

Application shutdown's service-cell dispatch now reaches the concrete console
file-close path. Current continuation is the UI shader-source `slBlob`
lifecycle: read gates/tails, capacity reuse, preservation copy, pooled/nonpool
allocation and release, and wrapper copy/destruction have captured code and
immutable PE anchors. See the latest appended sections for corrections and
active assignments. Singleton teardown and source-initialization copy are
complete; current active scopes are tagged-pool replenishment and adjacent
drain identity. Callback publication and composite container semantic identity remain
parked. UI lifecycle, arithmetic/import regressions, and immutable backing-slot
projection code/checks are committed. Tagged-pool replenishment now also has a composed projection
through its initial loop gate and at most one entered iteration's repeat
decision; it reuses the bounded stage projections and does not model a whole
loop. Its focused checks run with
`dotnet run --project src\Startup\Checks\Startup.Checks.csproj -- --shader-pool-replenishment`;
the epilogue bytes at raw `0x12CE1F5` are additionally pinned in
`StartupBinaryEvidence`. No runtime behavior, allocator/push effects, later
iterations, or termination are established. The active handoff remains static
and IDA-backed, not REA Evidence: the REA IDA provider is still
unavailable/unconfigured, and no configuration was changed.
On November 14, the reconfigured REA MCP reported Ghidra 12.2 available and
opened the SHA-matched PE, but its first function query timed out after 330
seconds. A retry with a 1,200-second runtime startup limit reported Java heap
space exhaustion. A separate REA CLI attempt with a process-local 6G requested
heap and 1,200-second startup limit also timed out; its effective heap maximum
was not reported. Neither attempt produced function Evidence. The CLI did not
reuse the MCP session; no persistent configuration or binary was changed.
The separate helper at raw `0x12CC2B0` now has a distinct projection and full
`0x31`-byte sample anchor; its owner/vtable identity remains unresolved, and
the prior bounded scans found no direct pointer/caller binding. Do not broaden
that search without new evidence. A temporary REA 6.9.0 native-provider probe
reached the active IDA MCP but failed result normalization (`asm.lines` shape
and missing `ok` field); its partial Evidence is not complete. Direct IDA
disassembly and byte reads corroborate the helper. The resident REA MCP still
reports the IDA provider as unconfigured; no persistent REA registration was
changed.
The traceback fallback's state-0 unwind map is decoded and has no restore action.
VM-frame insertion/removal is a bounded unresolved stop, not an ongoing scan.
Normal native CRT return selects `exit(status)`.
Exit registration and its logger cleanup predicate are resolved.
Generic wrapper field `+8` is a duplicated diagnostic label:
MSVCR120.dll!_strdup/free; the earlier constructor candidate is another destructor.
Logger unwind binding is now composed
from the recorded guard initialization and exact EH action. Assertion interception is a bounded
unresolved stop. Mode-16 fixed scatter and normal
buffer release are resolved.
Shutdown-request callers
and texture writer dispatch/serialization are bounded unresolved stops,
not ongoing broad scans.
Descriptor `+0x24/+0x28` are structure pointers, both nonnull on normal
startup, not boolean configuration fields.
Replay timing callback `0x65C1F0` is bound through the object's vtable `+8`.
App `+0xB78` is a one-iteration timing override, not a stop flag.
The worker's queue-work guard and normal null write-prefix override are resolved.
The normal application startup descriptor explicitly enables shutdown autosave;
constructor allocation/readiness and conditional shutdown-export trigger are resolved.
Local bind port and remote-peer
endpoint are distinguished; SavedLanguage qualifies for settings.con export,
but automatic persistence remains conditional on the documented shutdown path.
Endpoint matching and language selector default/setter/availability are resolved. Reader nonnull `+4`
attachment and localization row ordering are unresolved bounded stops,
not ongoing broad scans. Reset sample
identity is confirmed and the exact triples clear before holder destruction.
Publication owner identity/consumers remain unresolved; the constructor's reciprocal link
is distinct. Arming
`0xBDFD80` forwards no request bytes to its concrete diagnostic-only target;
the loader's success/reset callback order is resolved.
Case-0 destination replacement, borrowed metadata ownership,
outer discriminator framing, type-1 byte copying, metadata-binding hashes,
and localization missing-ID/language fallback are resolved. ManagedUDP packet byte snapshots and provider identity
`tfGlobalizationManager` are resolved. Inspected closing-state maintenance
has no independent timeout; sentinel producers, localization accessor,
field assignment, and service allocation are resolved in bounded scope.
IOCP stop observation,
keyed-close ownership, and extension format-operand mapping are now
resolved in the later sections. Completed traces distinguish GUI logout event 83
from application HTTP drain, readiness from manager admission, and returned
VM-stack cleanup from the earlier partial-parse callable-selection effect.
All remain static evidence, not observed runtime behavior.

## ClientApi timer active-target cross-check

Rounds 26-27 now distinguish the pinned active `FirefallClient.exe`
(SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`)
from `FirefallClient.exe.original`
(SHA-256 `e0e8448393ac1ce05be73e06f62dd70e3eff3404cc2e7aaf3f04c79dec0de235`).
Coordinator REA/Ghidra assembly confirms the active sample's reset timer,
request-link/submit tick sequence, worker branch merge and pre-callback tick
stores. Round 27's tick reads are indirect calls through the worker's
stack-local pointer loaded from the `timeGetTime` IAT; the open-request call is
a separate direct import call. The active PE import table resolves timer and
WinHTTP imports. CompanionTools assertions reviewed here load `.original`;
they check reset bytes and lifecycle stores, not worker call/branch bytes.
Tests were not run, and field semantics/runtime timing remain unresolved.

The two Round 27 agent reports were comparable local-static analyses; MAI Code
2 Flash provided at least equal evidence detail to GPT-6 Luna. Round 26 was not
a comparable pair because Luna could not access the binary outside its
workspace. Use MAI Code 2 Flash for future subagents when the assigned work is
comparable; retain Luna only where the comparison condition is not met or the
task needs a different capability.

## Live continuation: hotfix HTTP fetcher

Coordinator REA/Ghidra and IDA verified the Round 7 hotfix route against the
pinned active sample (SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`).
Correct `.text` mapping is raw + `0x400C00`: raw `0x388330` maps to VA
`0x788F30`, and raw `0x388BD0` maps to VA `0x7897D0`. The earlier proposed VA
`0x7887D0` was an address-arithmetic error.

At raw `0x388330`, IDA disassembly confirms the `http://` comparison and calls
to `0x388BD0` / `0x388800`; Ghidra pseudocode independently shows the
7-byte `strncmp`. The HTTP routine spans raw `0x388BD0` through the
`RET 0x10` at `0x389003` (Ghidra VA `0x7897D0` through `0x789C03`).
Ghidra listing/pseudocode plus IDA disassembly confirm the readiness check,
request creation, callback attachment, 100 ms-to-5000 ms wait-interval ramp
(then repeated at 5000 ms), status-200
and nonempty-body gates, optional 16-byte digest comparison, `wb` output in
0x2000-byte chunks, close, and `_wunlink` on short writes. The direct calls
include raw `0x3843F0` (request constructor), `0xBC39B0` (readiness helper),
`0xBC43C0` / `0xBC4550` (request submission/pump helpers), `0x12F14A0`
(digest helper), `0x12BA030` (UTF-8-to-wide `_wfopen` wrapper), and
`0x12B76A0` (`_wunlink` wrapper). The digest chain seeds the standard MD5 state and performs block
buffering/padding. The compression transform at VA `0x170D150` (raw
`0x130C550`) consumes 16 DWORDs, performs 64 rotate/mix steps across four
rounds, and feeds the result back into the four state DWORDs. Ghidra
pseudocode/view and assembly Evidence:
`ev_66213bd0cd111621b015043bb76fb33425243d7cb3c1ca2c727bfc7b00c6eb7d` /
`ev_3aa22086ef2674e1350ffd5d568cda642414fbb8e116ec264af15ff1049b90ce` /
`ev_f2d95103292ee5cfb8361dc8ff87d30c456ea3f743eed28b885af05aee73dcf6`.
No runtime digest was observed.

Evidence: route selector Ghidra parent/view
`ev_7631120d5a731d3b789f94787f5d3c604e4d8ec7c6e50a075d0bee5d8e864b4c` /
`ev_431bc16951057fcf5b8a0bfc365bce98da1d0b128eadb00e80920245f363f011`;
HTTP route pseudocode/assembly
`ev_0f9d689d9c6758e60ec348bb2e88c261be64cacff416a5bcd7b2037ba6edbe14` /
`ev_16a4b5d80662a39a0259c38344150602071d2306ed565a1b5594e8bbd2d57d8e` /
`ev_cb625070e07979bd9a9f72c38fb468f03794f589eb81d24dc6f70022edd4348d`.
Helper pseudocode IDs are recorded in `docs/StartupConfig.md` Round 7. These
are static observations; HTTP outcomes, callback behavior and runtime file
effects were not observed.

Separate startup-config cross-check: Ghidra's complete pseudocode for raw
`0x304BB0` / VA `0x7057B0` corroborates the `firefall://` HKCU registration,
`registered_build` check, URL protocol values, expandable shell command, and
URI error path. Evidence parent/view:
`ev_ff5714f3733e6404ff8b9f5ade9f5ebcc4c14754872a18826515c9293233af7a` /
`ev_afc3803fdee9949b305d95c75a7091e115aa4f5f31c15248c879812fac7eaaf6`.
No registry writes or URI launch were observed.

Hotfix config follow-up (Round 12) verified the default
`[Hotfix] Download-Path` as `http://dl.firefall.com/hotfix` in the setup
routine at VA `0x787500` (raw `0x386900`), and the separate
`[Hotfix] Base-Path` lookup in VA `0x812E00` (raw `0x412200`). The latter helper also
recognizes `Hotfix-<n>` sections and the keys `Id`, `Level`, `File-*`,
`Asset-*`, `Description`, and `Description-*`, plus `[Hotfix] Level`. The
downloader at VA `0x787990` (raw `0x386D90`) writes `.include "%u\%s"`
entries for successfully fetched levels. Further Ghidra analysis shows that
after loading the fetched master INI, `0x787990` reads
`[Hotfix] Download-Path` at VA `0x787FEE` (raw `0x3873EE`), uses an empty
string fallback when absent, and copies the resulting shared-text reference
into manager field `+0x34` at VA `0x788053` (raw `0x387453`). The later
per-file loop calls wrapper VA `0x788E30` (raw `0x388230`), which calls route
VA `0x788F30` (raw `0x388330`) and may retry with alternate arguments. The
route formats a `%u` level component, composes path candidates from manager
fields including `+0x30` and `+0x34` plus a nested path value, and chooses
slash style based on whether that nested string starts with `http://`. It then
dispatches to separate HTTP and local-copy paths. Evidence IDs and limitations
are recorded in `docs/StartupConfig.md`. Static evidence establishes that the
parsed `Download-Path` is stored before per-file requests, but not which
candidate root is selected for each request or the final URL/destination.

IDA raw-offset pseudocode resolves the wrapper's selector sequence: it passes
`0` on the primary attempt and first fallback, then `1` on the final fallback.
With selector `0`, the route composes candidates from outer manager `+0x30`
and `+0x34` with the level and separate arguments; `+0x34` is where the
downloader copied `[Hotfix] Download-Path`. Selector `1` instead uses the
nested object's `+0x24` path value as the second candidate's base. The
`http://` check on the nested path chooses the HTTP vs. local-copy dispatcher.
Ghidra `analyze_function` Evidence for the route is
`ev_e9d99130250f750e60bc10dbf6e4ef7dd8fe6bb6270b17aa4f267798c6c6aff0`.

The `[Hotfix] Base-Path` helper VA `0x812E00` (raw `0x412200`) runs on the
downloader's nested object at outer `+0x24` and assigns its constructed text
through nested member `+0x14`. No direct dataflow from that member to outer
`+0x30` or the nested `+0x24` route value is established. Which attempt
succeeds, the exact relationship between `Base-Path` and the final local
destination, and the resulting effective URL remain unresolved. `Base-Path`
and `Download-Path` remain distinct. No target execution or network behavior
was observed.

The per-file path is now traced one step further. The nested Base-Path object
stores 120-byte section records in its `+0x2C..+0x30` vector; the downloader
selects each record and calls the consumer at VA `0x812250` (raw `0x411650`).
That consumer walks the record-relative `+0x14` child list, checks the
child-relative `+0x3C` UTF-8 path with `_wstat64i32`, and emits 32-byte entries
for stat failures or directory results. Each output entry carries child
`+0x10` shared text, `+0x18` byte, `+0x20` flag, and an optional 16-byte payload
at `+0x28`. The downloader walks these entries in `0x20` strides and calls the
route wrapper at VA `0x788E30` with the entry text, byte, optional payload
pointer, and level predicate. Thus per-file child entries reach route argument
construction, but the 120-byte parent records are not passed directly to the
route. The Base-Path object's `+0x14` string and the record-relative `+0x14`
child-list member are different fields. Ghidra Evidence for the consumer,
append helper, and downloader is `ev_599ef59500c3181bd0a1e2b9e38141e6e7b609f830f74ba167db1a26fde75a50`,
`ev_55580408ecaecc94796ef3355a2da223f4939f1ef7c7ae7144ce9890f7179592`, and
`ev_d5c5fe4892754acba82d85d0165e10acba0f4203f38aa013ba9efeee2665e0e3`;
IDA raw-offset pseudocode corroborates the call and stride chain. This does
not establish that the Base-Path string supplies any route root or which
candidate succeeds.

The configured Base-Path is composed into nested member `+0x14`, then with
nested `+0x0C` into `+0x1C` (IDA raw `0x41229E–0x4123E4`). That value is passed
to the section-record initializer at raw `0x4109C0` from `0x412593` and stored
at record `+0x0C`. However, the earlier claim that the per-child helper at raw
`0x410F60` composes record `+0x0C` and a byte into child `+0x28/+0x2C` is
withdrawn. Ghidra pseudocode for the same VA `0x811B60` shows `%u` formatting
of the input byte at `+0x08` into input-structure `+0x28`, another shared-text
value copied to `+0x2C`, and `+0x30` cleared. It does not show the claimed
record-field composition.

Callbacks VA `0x8117F0` and `0x811A10` copy four dwords from their incoming
optional values at `+0x08` into local fields `+0x18..+0x24` and set a presence
flag at `+0x10`, then call `0x811B60`. Insertion helper `0x811D50` constructs
and inserts a copy. Assembly resolves the object-base adjustment: `0x818E00`
copies the record to a wrapper at `+0x08`; `0x818E80` passes that wrapper to
`0x81C7C0`, which stores the shared-text pointer at new-node `+0x08` and calls
`0x8199B0` with source `wrapper+0x08` and destination `node+0x10`.
`0x8199B0` preserves source dwords `[6..9]`, so the callback's four dwords
at record `+0x18..+0x24` land at linked child-node `+0x28..+0x34`. The
consumer at VA `0x812250` walks that node list and conditionally reads the
same four dwords (`piVar5[10..13]`) when its flag at `+0x20` is set. The
optional value's byte-for-byte path into the consumer is established; its
semantic meaning and any derivation from Base-Path remain unknown. Assembly
and field-offset evidence is recorded in `docs/StartupConfig.md`.

The route argument mapping is now clearer: wrapper VA `0x788E30` passes its
third explicit argument (the optional pointer from the downloader) as route
VA `0x788F30`'s fourth explicit argument; the route passes that value as the
HTTP handler VA `0x7897D0`'s third explicit argument. The route's sixth
explicit argument is the retry selector, set by the wrapper as `0`, `0`, then
`1`; it is not the optional payload. The HTTP handler compares an optional
16-byte value and reports `Bad md5sum: expected %s for %s`; this supports
MD5-related handling at the HTTP layer, not that the callback value is a
computed MD5 or derived from the Base-Path string. The handler's exact
response-derived value relationship remains unknown. Evidence for the
callbacks, builder, insertion/copy, consumer, wrapper, route, HTTP handler,
and formatter is recorded in `docs/StartupConfig.md`.

Route-choice follow-up: the hotfix initialization routine calls the
configuration lookup with `"Hotfix"`, `"Download-Path"`, and the default
`"http://dl.firefall.com/hotfix"`; it then passes the returned shared-text value
to the Download-Path setter. That setter stores a shared-text pointer at
receiver `+0x24` and logs `Hotfix Download-Path = %s`. The route at VA `0x788F30`
reads its receiver's `+0x24` string and compares the first seven bytes with
`"http://"`: a match selects HTTP handler `0x7897D0`; otherwise it selects
`0x789400`, whose observed body copies between file streams. This establishes
the configured default and the static branch condition, not that runtime
configuration is unchanged, which branch succeeds, a full effective URL, or
the final output path. The HTTP handler accepts status 200 with a nonempty
response, optionally compares a 16-byte digest, and writes the response body
to a file handle; this remains static evidence. Ghidra Evidence:
`ev_300e13096e2483c74c55671aa0556b48ebd595c14647dabb52f433da62d6cfec`
(configuration lookup), `ev_041ebfb9ce073841cd90bc1a44461ba7fe03c24095e65e12f1e9ccfc7c65c6b6`
(Download-Path setter), `ev_1fc73ed3fe1957d9a9b9bda75a806beb21ccf5acfb6f98a5307b211dc9f755a3`
(route), `ev_fd5b5ba3339a203f016b6ee926e09b85d1f8f8dc0ff5af498e18d6ba2aad1285`
(default literal reference), `ev_dcf44f69f1a6084ae855e5d714aa9ed6711549f4a211cc5a401329bbebf3dd3c`
(route scheme-literal reference), `ev_f74dac7d310dae1ed588a6d2bb91f9878f12438caa25bc3ed28294428eca4ead`
(HTTP handler), and `ev_04c750af8f969630a503af9f50694d3258b53d4d42753d63c4d9486ef3096248`
(file-stream path).

Startup callback follow-up: the hash-verified PE has no TLS directory
(`tls: null`, zero callbacks examined). The CRT entry nevertheless compares
`[0x1F1B478]` with zero, passes that address to a helper, then conditionally
calls through it at VA `0x176BA9F`. Ghidra lists the location as an
`undefined4` with no bytes; its exact-reference list contains the guard, the
address push, and the indirect call, with no direct write reference resolved.
Fresh Ghidra analysis identifies the guard helper at VA `0x176BFA0` as the
Visual Studio `__IsNonwritableInCurrentImage` library routine: it locates the
containing PE section and returns true only when the section's write bit is
clear. A read-only parse of the pinned sample (size 40,197,848; SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`) places
VA `0x1F1B478` at RVA `0x1B1B478`, the final four bytes of `.data` virtual
range `[0x19C5000, 0x1B1B47C)`. It is beyond `.data` raw backing
(`0x71800` bytes), and `.data` has characteristics `0xC0000040` (write bit
set). Therefore the helper predicate is false for this address under the
sample's section map, so the combined indirect-call condition is not
satisfied in the normal image mapping. No raw file value is present for the
slot; zero-initialized virtual storage is consistent with the header but does
not identify a source-level declaration or prove a runtime value. The old
“dynamic TLS callback” label remains unsupported; the indirect target/source
and any writer remain unknown. Evidence:
`ev_b9827d78efd2db7ef934a9e23689c91ffae12a7a7d623fee2b7dada7b86ce3cf`
(PE TLS/load-config), `ev_b8fedc790077c44314cb6b8fc79ce8d6200d788e7617cfd84b65c3e2d5611dca`
(guard), `ev_dd1b640e97a788f91e17457ad6b5a88c8a3ad2b0535851fedb5549a160c2ee93`
(indirect call), `ev_687b69ef34ca7649491924337447dcdda92c767727560edd1bcc5b03a20fdaea`
(data slot), and `ev_87b8967b5146536d35e7a51be76f6407ce8cd388787144b7477ba862658d5902`
(resolved references). New Ghidra evidence: entry function/pseudocode dossier
`ev_dff3aee7e1760515a7753812cb11059e306670dea99c712a016dea19c725435e` /
page `ev_71ee4d9e2b438c060d41f8a85685c3a629960c071a4f0402d27b754acb88ff98`,
helper dossier `ev_5b669c3fed16244bed941bc86f9c6a461e5e81bf53da6c90dcf68889d9bc4a4b` /
page `ev_8556339d1291c79acf4a222936253dd5bc7247bb79d3a775e41829a2114a1aab`.
This is static analysis; no runtime initialization or call was observed.

The two delegated reverse-engineering agents (GPT-6 Luna and MAI Code 2 Flash)
did not have REA/IDA access despite connection details in their prompts. Their
reports were limited to prior documentation and were not treated as new binary
evidence. The coordinator verified the startup helper and PE section mapping
through the connected Ghidra session and a hash-verified local header parse.

On the next comparison attempt, Luna and MAI were run sequentially, with MAI
explicitly instructed to use REA and not substitute documentation. Both again
reported that REA tools were unavailable; this rules out simultaneous requests
as the sole observed cause but does not identify why child sessions lack REA.
The coordinator continued the INI trace directly through the connected REA
session. See Round 4 in `docs/StartupConfig.md` for the path setter, parser,
the `dir`/`platform`/`preview-ini` option branches, and the still-unresolved
parser path. Caller assembly shows `firefall.ini` is passed to the routine in
EDX while `App+0xA6C` is passed in ECX; the string is consumed while the
`config` option list is prepared, but a direct read of that exact path is not
yet established.
The previous Luna-versus-MAI reports were similar but neither independently
verified the binary, so they do not justify switching the subagent preference
to MAI Code 2 Flash.

Startup queue insertion follow-up: Ghidra assembly at VA `0x70EC3F..0x70EC45`
shows the insertion helper passing `app+0xB84` as the queue receiver. Its
sub-helper at VA `0x715C60` uses the queue's block-pointer array, capacity,
cursor, and count at `+4`, `+8`, `+0xC`, and `+0x10`; it stores two 8-byte
`{modeId, payload}` entries per allocated 16-byte block and increments the
count. The wrapper at VA `0x724C80` forwards the requested mode and a zero
payload. However, the helper at VA `0x70EAB0` bypasses normal insertion when
`app+0x0C` is nonzero and the requested mode is 1. The value of that flag and
the behavior of that special path at startup are not established, so
`docs/Startup.md` now describes the initial Login request conditionally rather
than claiming unconditional entry into Login. Its static call path invokes the
timing accumulator at VA `0x724A00` and then the mode dispatcher at VA
`0x70E450`; the accumulator is not the queue-drain routine. Evidence:
`ev_1d02d28a2dc62055c2ad01d067290e086f80ed65403eeb818ae686fa671e4e76`
(enqueue helper assembly), `ev_b8dc56404f87e2384e1fb97e55ddad610cf6f6a4954a8023738b007f33ca79c9`
(enqueue helper pseudocode), `ev_c686b0e1b86d28238333adb15cf082aac3655369f8895b81cc4b97064351d678`
(ring insertion helper), `ev_6681f1703129de6796bbabccf3f3c4e450245ba95a437e8c0d680d188596fa02`
(mode/zero-payload wrapper), `ev_f098419f70f1b01d39049a98b2113436bf22798c22e0a6d6f7257f34ecde05c1`
(timing accumulator), and `ev_a032783c43cd089127eb4a1dde47786e1087cdc8b2d1b66e16879427087edbf5`
(startup initialization pseudocode). This is static analysis; it does not
establish the runtime flag value or special-path outcome.

Second mode-request path cross-check: raw `0x30D790` (VA `0x70E390`) first
calls helper `0x70E2E0` with its two incoming flags, then resolves a selected
object through `0x8957F0`. It calls `0x890D50` only when that object exists,
its `+0x820` field is non-null, and its signed `+0x0C` value exceeds 3;
otherwise it submits `{1,0}` to the same mode-request helper. The selected
object's identity and the meaning of the helper's two state flags remain
unresolved. Evidence: `ev_2155993d0130807619cc1f65002243343adeebfeaabd82f52df541d982885f42`
(request-path pseudocode) and
`ev_e77126cbc70207b5a79e2c190e7e1e287a13d86ee50b2c7cca5ba660ee4483df`
(state-update helper pseudocode). This is static control-flow evidence, not
proof that either branch executes at runtime.

Next pass: resume the broader coverage tracker from its remaining unchecked
and partial units. The optional callback payload's meaning and effective
hotfix URL/local destination remain unknown. The startup pointer's source and
target remain unknown, though the writable-section guard is statically false
for this sample. The tracker counts are documentation-inventory status, not
proof that the audit is complete.

## Archived research notes

Detailed historical investigation notes are split by original section order:

- [Handoff archive 01](Handoff-Archive-01.md) (60 KB)
- [Handoff archive 02](Handoff-Archive-02.md) (44 KB)
- [Handoff archive 03](Handoff-Archive-03.md) (60 KB)
- [Handoff archive 04](Handoff-Archive-04.md) (61 KB)
- [Handoff archive 05](Handoff-Archive-05.md) (61 KB)
- [Handoff archive 06](Handoff-Archive-06.md) (60 KB)
- [Handoff archive 07](Handoff-Archive-07.md) (62 KB)
- [Handoff archive 08](Handoff-Archive-08.md) (62 KB)
- [Handoff archive 09](Handoff-Archive-09.md) (62 KB)
- [Handoff archive 10](Handoff-Archive-10.md) (61 KB)
- [Handoff archive 11](Handoff-Archive-11.md) (38 KB)
- [Handoff archive 12](Handoff-Archive-12.md) (62 KB)
- [Handoff archive 13](Handoff-Archive-13.md) (46 KB)
- [Handoff archive 14](Handoff-Archive-14.md) (45 KB)
- [Handoff archive 15](Handoff-Archive-15.md) (55 KB)

## Earlier audit checkpoint: CrashHandler and UI manager

At that checkpoint, the REA export `files\firefall-evidence-bundle-audit-latest.json`
contained 309 records and no tracked unknowns. All 15 Evidence IDs cited in
`docs/CrashHandler.md` were found in that export. The
`SetUnhandledExceptionFilter` IAT cross-check now has matching 14-reference
results from Ghidra and IDA MCP: querying IDA at VA `0x1AC417C` returns the
same sites as Ghidra after applying the documented `.text` mapping. IDA labels
the edges `data`; they are static references, not proof of execution. A query
at the computed raw IAT file offset `0x16C2D7C` returned no references, so use
the VA query for this IDA xref check rather than interpreting that empty result
as absence. `docs/CrashHandler.md` distinguishes temporary DLL-load guards
from the two installer paths and retains the runtime-state limitations.

A read-only PE load-config inspection independently confirmed that the pinned
PE32 has no TLS directory (`tls: null`, zero callbacks examined) while the
load-config directory is present. This supports only the absent
`IMAGE_DIRECTORY_ENTRY_TLS`; it does not rule out callbacks implemented by
other mechanisms. Evidence is recorded in the ledger.

A PE32 header cross-check also verified `AddressOfEntryPoint=0x136B9B0` at raw
`0x198`, `ImageBase=0x00400000` at `0x1A4`, and `SectionAlignment=0x1000` at
`0x1A8`; Ghidra maps VA `0x176B9B0` to raw `0x136ADB0`. This corrected the
OptionalHeader offset cited for ImageBase in `docs/StartupCapacityFinalCallee.md`.
IDA also disassembled the entry thunk as `CALL 0x136B4A4` then `JMP 0x136ADBA`;
this confirms only the static instruction sequence.

A bounded repository/check audit of `StartupUiManager.md` and
`StartupShaderPools.md` found broad projection-level checks for shader reset,
but no clear dedicated checks for UI-manager initialization, angle correction,
or concrete append/growth/recursive-range behavior. This was a source/check
coverage review only, not binary evidence. At that checkpoint, the tracker
reported 999 unchecked and 271 partial units. The current counts are at the
top of this handoff. Continue the evidence audit before resuming the earlier
reverse-engineering backlog.

A separate static UI-manager anchor was found through Ghidra: the
`.?AVuiManager@@` TypeDescriptor at VA `0x1E2CC90` has class-hierarchy
metadata whose two-entry base array names `uiManager` and `uiInterface`, a
layout consistent with `uiManager` deriving from `uiInterface`. The same
metadata includes `slSingleton<uiManager>` RTTI. This is a static RTTI
interpretation only; no constructor, initialization path, vftable behavior,
or UI append/growth/recursive-range behavior was traced. Details and Evidence
IDs are in the session ledger. A focused IDA raw-byte cross-check, using
Ghidra's per-address source mappings, matched the RTTI pointer fields at raw
offsets `0x18CD31C`/`0x18CD38C` and the singleton RTTI fields at
`0x189762C`/`0x1897838`; no code-level references were established. The
UI-manager implementation remains an unresolved audit item.

## Latest focused metadata-tail cross-check

The metadata text tail was cross-checked against the same pinned image.
Ghidra evidence `ev_760bcd050f7305e243a0eb7fe1e4a4b7b8ba8d5893ad7332e7c695f3e9e0b1e0`,
`ev_ce90f3ea7fd8774d4c2a223856bcaee01839cf982e10d03c9f3d36227cc892e4`,
`ev_2590333f4cb79b5756003a538bd9e1aac4fa371badf401eb784614c22ddc79c3`,
and `ev_3747946e8e0c5cdc0db52b2de2e58a51f0c88b7e4b2539d8889a99a3afefbe9c`
cover Ghidra VAs `0x1674130`, `0x1684320`, `0x1659870`, and `0x1659A90`.
IDA independently confirms raw offsets `0x1273530`, `0x1283720`,
`0x1258C70`, and `0x1258E90`. The converter attempts folder aliasing, falls
back to the original input on no match, applies locale `towlower`, shortens
only strings over 64 UTF-16 code units to first31 + `...` + last30, then
encodes strict UTF-8. Valid surrogate pairs combine; malformed pairs take the
native exception path, with a mismatched pair first diagnosing its following
code unit. The scalar encoder rejects surrogate values and values above
`0x10FFFF`; embedded NUL is encoded, with no BOM or trailing terminator.
These checks corroborate the representation algorithm only: locale-dependent
mapping, opaque source-field meaning, exception effects, and runtime behavior
remain unresolved.

## Latest focused module-path provider cross-check

The adjacent module-path provider was cross-checked against the pinned image.
Ghidra evidence `ev_fded775dbc5d841201e36b8f41d3e6093ab5d2d9b1aef30c3a1b51f05a04b0a2`
and `ev_ce052d35e0915bd3e1407215a778add3559460b376e1604434e1563d01d9d578`
cover VAs `0x166D7D0` and `0x166E5E0`; full pseudocode views are
`ev_d19030cbbaf70cc590ff97db0b2b4e5b45c9889a154763f18f3a00b5e19ce82d`
and `ev_e1a628d27be7437d6a380882b2930a475cfeed8f8f94ad43187fe90437fece29`.
IDA independently confirms raw offsets `0x126CBD0` and `0x126D9E0`.
The 16 bytes at raw `0x126CEE0` are four little-endian DWORDs containing
PE VAs `0x166DA53`, `0x166D9EF`, `0x166DA01`, and `0x166DA27`; these map to
the four IDA-flat switch targets listed in `docs\MatrixCollectionAndSync.md`.
`GetModuleFileNameW(NULL, ...)` begins with 260 UTF-16 units and retries
whenever the subsequent `GetLastError()` is 122, regardless of the return
count; the next capacity is `260 + 4 * previous`. The terminal non-122 path
requires a nonzero return and a successful `_wsplitpath_s` call. Its output
buffers have capacities 3 for drive and 256 each for directory, filename, and
extension. Selectors 0–3 yield full path, filename, filename plus extension,
and drive plus directory; unsupported selectors are rejected only after the
query and split gates. The C# projection consumes captured API/split results
only and does not query host state.

The existing checks cover retry capacities, return/error ordering, selector
outputs, split failures and unresolved captures. Static analysis does not
establish actual module-path results, API behavior on a running client, or
downstream folder enumeration.
The previously started full Startup.Checks run against the pinned executable
completed with exit code 0: 6,532 checks passed and none failed. The build
emitted nullable warning CS8629 at
`NetworkDispatcherFencedPublicationProjection.cs:385`; no test failure was
reported.

## Latest focused AssetDB list-writer cross-check

The active IDA MCP instance was `FirefallClient.exe`; the corresponding REA
session remained bound to the pinned SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`.
Fresh IDA decompilation at raw `0x1318080` shows the add routine calling the
normalizer at `0x1317AD0`, then inserting through `this[4]` and incrementing
`this[5]` (the manager offsets `+16` and `+20`). Wrapper `0x38D2B0` passes
`dword_1DFFF5C` as the manager and calls the add routine. Loader `0x38B310`
has four direct wrapper call sites at `0x38B4DD`, `0x38B7A4`, `0x38B9C0`,
and `0x38BA3A`; it also clears the `+8` and `+16` lists under the `+24` lock.
These raw function offsets independently match the existing Ghidra evidence
for the `AssetPath`-to-AssetDB-list route:
`ev_30125cf0ce9a76f42195c66ffab181ede4433d1418587f473bfe2f6a03fa0c02`,
`ev_32c89bd8c0f70deaa46e3b7fd2126177464848cdbe98c5db0c38680dbd86d535`,
and `ev_6c80380a8a43895ce0a87b4681aba2ccfd16ee8d38c70423203b347b100085cd`.

The global operand `0x1DFFF5C` is a PE VA, not an IDA-flat function address;
continue to use `docs\BinaryLayout.md` for absolute data-reference mapping.
Runtime path values, additional writers, the `FilePaths`-to-ordinary-list
relationship, the on-disk format, and the full name-to-file open path remain
unresolved. A delegated agent lacked IDA/REA access and contributed no new
binary evidence; the cross-check above was performed in the coordinator's
active IDA session.

## Latest synchronization registered-key bucket cross-check

The pinned `FirefallClient.exe` SHA-256 remained
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`;
IDA MCP was attached to its flat-file database. Raw `0x1248050` hashes four
little-endian DWORD-key bytes using the plain FNV-1a seed and multiplier, then
selects the bucket from mask `+0x14` and active count `+0x18`, subtracting
`1 + (mask >> 1)` with wrapping when count is not greater than the masked
hash. The complete 100-byte body has no engine final-mixing stage.
Raw `0x124C9B0` performs the bucket/node lookup, and `0x124C010` calls a
found node's `+0x0C` callback through slot zero and normalizes its byte
result. The parent copies the low word into the DWORD lookup key. These
observations match the existing offline hash and bucket projection.

The focused checks were inspected but not run in this pass. Table validity,
callback ownership and effects, actual delivery and runtime behavior remain
unknown. See the session evidence ledger for exact instruction offsets and
limitations.

## Latest inclusive random wrapper cross-check

A delegated read-only Capstone pass verified the pinned file's size and
SHA-256 before and after decoding raw `0x127FD70..0x127FDED`. The virtual
slot-zero sample is drawn before the unsigned bounds comparison. Reversed
bounds build an exception object with code `0x1C271921`; accepted bounds
compute `lower + sample % uint32(upper - lower + 1)` with no rejection
sampling. A singleton consumes a sample and the full unsigned range reaches
division with a zero divisor. The offline model reports that case rather
than emulating the native fault. The model and focused checks were inspected;
the checks were not run during this pass. Runtime exception/fault handling and
the MT generator itself are outside this bounded audit. The agent did not
have IDA or REA access and used local bytes instead.

## Latest MT19937 seed/twist and byte-comparator checks

Two delegated read-only Capstone audits checked the pinned sample's SHA-256
before and after. Scalar seeding at raw `0x127FFD0` and twisting at
`0x127FF20` match the saved MT19937 recurrence and completed state. Native
seed updates the index during its loop, and native twist resets the index
before the final state-word write; the C# model updates it after each whole
operation. The completed single-threaded results match, not necessarily
intermediate observations under concurrent access. Output tempering, array
seeding and concurrency remain outside this pass.

The comparator at raw `0x127C8F0` skips equal four-byte groups, orders by the
first unequal unsigned byte and returns false at equal common-prefix
exhaustion without a length tiebreak. This matches the bounded managed
comparator; native pointer validity and an equal-length invariant remain
unestablished. Adjacent heap algorithms were not audited in this pass.
The agents inspected existing checks but did not run them. Detailed raw
instruction evidence and limitations are in the session ledger.

On the 2026-12-07 resumption, REA started a fresh 7.0.0 session with no
retained evidence or active target. Its Ghidra provider reported the
installed version unsupported (requires 12.x at least 12.2); its IDA
provider reported no `REA_IDA_MCP_CONFIG`. Standalone IDA MCP remained
reachable and attached to `FirefallClient.exe`, so this did not prevent
read-only direct IDA work. Do not treat this session's empty REA ledger as
the earlier investigation's evidence; preserve the saved REA bundles.

## Latest MT19937 output and byte-heap checks

A delegated Capstone read of the pinned image corroborated output raw
`0x127FEA0`: the index is checked for equality with 624, the selected word
is loaded and the index incremented, then the documented tempering runs.
At vtable VA `0x1C7EBAC`, byte offset `+4` maps to raw `0x127FE40`, which
restores a base table pointer and conditionally calls a cleanup backend.
An initial agent report confused byte offset `+4` with indexed slot 4
(`+0x10`); a follow-up corrected that interpretation. The matrix notes now
name the byte offsets explicitly and describe the wrapper as destructor-like.
The cleanup backend and invalid index/runtime behavior remain unresolved.

Coordinator IDA disassembly of heap adjust `0x127FA80` and push `0x127FBD0`,
reviewed by an agent that lacked live binary access, confirms right-child
selection on comparator equivalence, the lone-left-child path and bounded
upward moves for valid nonnegative indices. It agrees with the managed model;
native invalid-index behavior and copy-helper internals remain out of scope.
Existing focused checks were inspected but not run in this pass.

Coordinator IDA analysis of array seeder `0x1280010` supports the documented
two mixing passes and state-index wrapping. A delegated review of the
supplied instructions agrees with the managed model for nonempty keys; native
count zero still enters the first loop and reads `key[0]`, while the managed
API explicitly rejects an empty span. Pointer validity and runtime outcome
are unknown. The agent did not independently access the binary; the focused
checks were inspected, not run.

## Latest byte-buffer introsort and pivot checks

Two delegated Capstone passes independently checked the pinned image.
The sorter wrapper at raw `0x127E4F0` derives its initial budget from the
12-byte-record count. At `0x127E8A0`, the <=32 insertion/no-op branch is
selected before the budget test; larger ranges use heap fallback for a
nonpositive budget or partition and budget decay for a positive one. The
smaller outside range is recursed, with ties recursing right. Heap callee
internals and the forwarded opaque argument remain outside this check.

Pivot helper `0x127F3D0` uses median-of-three through 41 records and a
count/8-step ninther starting at 42; order-three `0x127F8F0` follows the
documented three-comparison/copy pattern. These facts match the managed
model for valid ordered ranges. The indirect copy slot's identity, full
partition/insertion behavior, runtime values and invalid pointers remain
unresolved. Focused checks were inspected, not run. See the session ledger
for addresses and evidence boundaries.

Insertion helper raw `0x127F6F0` was independently checked against the pinned
image using Capstone. It saves each record, either shifts the entire prefix
when the saved value compares less than the first record, or shifts backward
only while it compares less than the predecessor. With the previously
documented prefix comparator, this statically predicts `[02, empty, 01]`
becomes `[01, 02, empty]`, matching the managed model. The focused check was
inspected, not run; malformed ranges and copy backend effects remain unknown.

The heap fallback callees `0x127F550` and `0x127F610` were reviewed against
coordinator-supplied IDA disassembly, not independently re-read by the agent.
For valid 12-byte-record ranges, make-heap visits parents from `count/2-1`
down to zero; sort-heap repeatedly moves the root to the last slot and
adjusts the shortened prefix, leaving one record. The managed loop boundaries
agree. Invalid ranges, cleanup backend effects and general ordering for
unequal-length prefix-equivalent buffers remain unresolved.

Partition helper `0x127EB60` was reviewed against both pages of a
coordinator-supplied IDA listing. Its equivalent-entry expansion, scan
branches, terminal rotations and two returned pointer boundaries agree with
the managed content-level model. This was not an independent binary reread
or runtime test, and it does not establish copy-helper ownership semantics or
general ordering for unequal-length common-prefix inputs.

An independent pinned-image Capstone pass checked byte-buffer construction
`0x3C60C0`, allocation helper `0x3C6180`, and assignment `0x3C7AF0`. It
resolved their copy slot VA `0x1AC489C` to `MSVCR120.dll!memmove` in the PE
import table. Empty assignment retains destination capacity; larger values
reuse capacity or free and allocate as needed. Distinct overlapping headers
are not established safe, and the managed sort/heap models project content,
not native allocation or lifetime behavior. No tests were run.

A separate pinned-image Capstone pass confirmed the successful generated
provider prefix at raw `0x1285060`/`0x1286F00`: one 60..100 count draw
precedes 264 low-byte table draws, matching the managed prefix's 265 calls.
Header and initial field writes agree. Native allocation, null-pointer and
interrupted-execution behavior are not modeled; later generation was not
re-audited and prefix checks were inspected, not run.

A pinned-image Capstone pass also checked mode-zero opening builder
`0x1285290`: numeric selector and descriptor sequence, header-byte-derived
choices and offsets agree with the managed boundary plan. Closing builder,
emitted bytes, input runtime values and mode-one behavior were outside this
pass; focused checks were inspected, not run.

Further pinned-image Capstone passes checked the mode-zero closing builder
`0x1285970` and numeric classifier `0x128A840`. The closing descriptors
match the managed plan; POP/28 labels rely on earlier operation mapping,
not literal 28 stores at the call sites. Classifier bands, fields and
diagnostic code match the bounded projection. Diagnostic callee effects,
native execution and emitted bytes remain unknown; checks were inspected,
not run.

Startup window analysis remains partial. The callback block is initialized at
`this+0xB8`, then copied from an incoming argument; six fields are checked on
the nonzero `this+0xC0` path. An app-local descriptor reaches a virtual slot-0
call and contains callback VA `0x703AF0` at `+0x50`; reaching the engine copy
depends on the service-cell alias, whose runtime state was not observed. The registered window
procedure is PE VA `0x01253940`, raw `0xE52D40`, not raw `0x1253940`.
Coordinator IDA jump-table bytes show `WM_DESTROY` returns zero and
`WM_CLOSE` calls `[EDI+0x50]` before returning one on normal continuation.
The helper sets window user data to the block pointer, so when that value is
retrieved, the call aliases guarded `this+0x108`. Store success, the indirect
target selection, and runtime delivery remain unknown. See `StartupConfig.md` for the
bounded evidence.

Pinned-image Capstone passes checked immediate operand factory `0x1284EF0`
and candidate advance helper `0x1286780`. Their sparse writes and
modulo-five call count agree with the managed projections on valid inputs.
The helper's indirect target and runtime flag are not established by this
pass; invalid storage and candidate pointers remain unknown. Checks were
inspected, not run.

Pinned-image Capstone passes checked the conditional-branch gates and
emitters and the seven numeric generated-operation pairs. Gate quirks,
emitter bytes, pair values and modulo-seven selection agree with the managed
models. That branch pass did not establish runtime candidate-array order
(subsequently resolved below);
operation names and indirect RNG behavior rely on other evidence. Checks
were inspected, not run.

A pinned-image pass established writer inline storage `+0x1C..+0x2B`:
initialization returns with cursor `+0x1E`, and subsequent descriptor
writes can consume more capacity. A second pass found distinct branch
variant registrations and selection from an already-ordered span; native
combined short/near order was then unproven; a later collector trace resolved
it, as noted below.

An additional direct binary search did not recover the variant enumerator;
a later trace resolved branch order below. Table-source arithmetic was
reviewed against coordinator-supplied IDA: scale/index/window and wrapped
base addition match the model, while runtime pointer validity remains unknown.

Pinned-image passes checked byte-loop wrapper construction/concatenation and
the mode-zero rotation decision. The wrapper's 24 selector draws per call
require valid nonempty candidates and the fresh nonzero discard flag; body
generation consumes additional draws. Rotation's preparatory parity choice
is separate from its header-derived operand. Indirect targets and native
candidate order remain unresolved; checks were inspected, not run.

A pinned-image pass confirmed the loop append helper copies 12-byte-record
spans via imported `memcpy`; empty lists are skipped, but zero-length
individual spans still reach `memcpy`. Arena growth requests executable
read/write pages, without proving allocation success or runtime page state.
The earlier contradictory prefix wording is corrected. A scratch-template
pass verified dispatch and decoded managed bytes, but did not independently
prove native lowering or candidate order.

An OR lowering pass found native emitters for opcodes `09` and `0B` and
ModRM arithmetic consistent with `D2`; its initial EDX gate assessment was
incorrect and was corrected as described below.

The candidate-list collector was located at raw `0x128D720`: it indexes an
operation table, calls each registered predicate and appends accepted
emitter results before selection. Follow-up traces checked branch and OR
entries against that table. On an empty list the helper preserves
diagnostic `0x3E000271` into the throw path; an initial contrary reading
mistook the jump target and was corrected against original bytes. No native
execution is implied.

The collector trace establishes that passing JNZ and JZ variants are
appended short before near. Rechecking OR gates against original bytes
confirmed that the default mode-zero EDX/EDX record accepts `09 D2` then
`0B D2`. This supersedes the earlier uncertainty and erroneous rejection
claim; actual runtime selection remains unobserved.

The mode-zero EAX/BL store descriptor was traced through all eight MOV
collector entries: only gate `0x1290CF0` passes and its emitter produces
`88 18`, matching the managed singleton. This depends on the specified
header and initialized registrations; runtime behavior remains unobserved.

For the default mode-zero loop descriptors, a review of coordinator-supplied
IDA disassembly found INC EAX candidates `40`, `FF C0`, and DEC EDX
candidates `4A`, `FF CA`, each in that order. This depends on the
documented header, initialized absent-operand fields and registration
order; the agent did not independently read the executable and no runtime
selection was observed.

An independent pinned-image check traced the first opening operations:
PUSH EBP admits `55`, and MOV EBP,ESP admits `89 E5` then `8B EC`.
The agent corrected its initial gate-rejection claim after rechecking the
alternate kind-4 code range; the result assumes the initialized mode-zero
provider and registry, not observed runtime selection.

The same pinned-image pass traced all mode-zero closing operations: six
explicit POP records each admit one candidate, followed by singleton LEAVE
and immediate RET candidates, yielding `5F 5E 5B 5A 59 58 C9 C2 08 00`.
The alternate mode and runtime state remain unobserved.

The remaining mode-zero opening PUSH and stack-load MOV candidates were
also traced through their collector gates and emitters; together with the
earlier prologue check they match the complete catalog opening sequence.
This covers only the specified initialized descriptors, not general
addressing or runtime output.

An independent arithmetic pass checked the mode-zero BL/EBX immediate
and CL/DL or ECX/EDX register forms against the collector. Candidate
bytes and order match the managed templates. Two initial gate-rejection
claims were corrected after inspecting alternate kind-4 paths; runtime
selection and unrelated addressing forms remain unobserved.

The same arithmetic pass traced EDI table operands with scales 1, 2, 4
and 8. The address and candidate bytes match the managed forms for mode
zero. An initial missing-index claim was corrected: the scaled path writes
the ESI descriptor before constructing the memory operand.

For mode-zero BL rotations with a direct immediate count, a separate
pinned-image gate pass confirms the `C0` candidate and the trailing `D0`
candidate only for count one. A follow-up confirms the CL-count path's
singleton `D2` candidate; preparatory MOV selection and runtime results
remain unobserved.

A pinned-image scratch-unary pass confirms the mode-zero BL `FE` and
EBX compact-then-`FF` INC/DEC candidates and ordering. The result is
conditional on the initialized descriptors, not observed runtime selection.

Independent static passes also checked mode-one scratch unary and RBX
immediate/register arithmetic candidates, including REX.W and native
ordering. These apply only when the mode-one builder path is supplied;
a native constructor selecting that mode is not established.

The explicit mode-one arithmetic table path was also traced for RDI and
RSI scales 1, 2, 4 and 8. Its candidate bytes match the managed forms for
the specified initialized descriptors; runtime selection remains unknown.

For mode-zero rotate-count preparation, a pinned-image pass confirms
the two ordered immediate MOV candidates for CL and ECX. It does not
establish which candidate is selected at runtime.

A second MOV pass confirms mode-zero table-preparation candidates for
ESI and EDI, with ESI prepared only for scaled addressing. The EDI
descriptor's high DWORD is sign-extended but its width-32 emission uses
only the low DWORD.

Mode-one preparation checks distinguish RCX and RSI's width-32 immediate
descriptors from RDI's sign-extended width-64 descriptor. The former have
one `REX.W C7` candidate; RDI has compact then `C7` candidates.

For the explicit mode-one rotate-count path, a separate pass confirms
the CL imm8 compact-then-ModRM alternatives and the singleton RCX imm32
preparation. Actual mode selection and candidate selection remain unknown.

For explicitly supplied mode one, BL immediate and CL-count rotation
gates and bytes also match the managed forms. The modeled dispatcher
zero-extends the count byte; arbitrary direct callers are not bounded.

For an explicitly supplied mode-one wrapper and default header, a
pinned-image gate pass confirms the singleton `88 18` store to `[RAX]`
from BL, with no prefix. Runtime mode and selection remain unobserved.

The same pass confirms singleton `48 FF C0` and `48 FF CA` candidates
for the mode-one wrapper's RAX increment and RDX decrement; compact unary
gates reject mode one.

A separate mode-one wrapper pass traces OR RDX,RDX through all nine
collector entries: slots 1 and 3 admit `48 09 D2`, then `48 0B D2`.
This is conditional on the supplied mode and header, not runtime evidence.

Mode-one wrapper tracing confirms 21 selector samples under nonempty
candidate sets, with construction and append orders distinguished; body
generation consumes additional draws. A separate gate pass confirms the
six mode-one opening PUSH candidates.

The mode-one closing pass confirms six singleton POPs followed by the
no-operand `C3` RET; the immediate-RET gate rejects that record.

Mode-one stack-load and branch passes confirm the two `E4`-SIB opening
loads and the saved JZ/JNZ displacement rules, including the native
128/129 exclusions. These remain static, conditional findings.

Constructor write sets were reviewed against coordinator-supplied IDA
listings. The classifier's invalid path calls a stub statically imported as
`MSVCR120.dll!_CxxThrowException`, supporting the model's omission of
post-call writes on normal exception dispatch; runtime binding and catches
remain unknown. A separate pinned-image pass checked immediate-width
dispatch `0x1299D00` and its original PE switch table; counts 1/2/4/8 and
little-endian output match the model. The exact inline capacity also depends
on separately established initialization. These checks were inspected,
not run.
