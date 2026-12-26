# hwstats.dll

Static, read-only analysis of the supplied 51,200-byte PE32 x86 DLL,
SHA-256 `fc2219902d1de45593edcb84a79e353316a067327b2bbb14b4da6a0f05533a2f`.
It is a distinct sample from `HWStats.exe`; matching names do not establish
identical code or runtime use. The DLL was not loaded or executed.

## Export table and link function

REA export Evidence
`ev_0da45af3bc89445a5a450cc2f184b2319ca630c2299a5e2aa8170c9c12048253`
lists four non-forwarded exports at image base `0x10000000`:
`hwStatsChanged` at `0x10001005`, `hwStatsGetMacAddr` at `0x100010A5`,
`hwStatsLink` at `0x10001046`, and `hwStatsWrite` at `0x10001050`.
The export directory calls the image `HWStats.dll`. Import Evidence parent
`ev_4d8fe69778956d7ffe4d37d1de097d2caa52c6899fe59ad5184d5eb89eac66c2`
reports eight standard import descriptors and no delay-import rows.
`files/hwstats-dll-inventory.json` is the Linux session export.

`hwStatsLink` jumps to `0x10003C30`. For a non-null argument, that body writes
the addresses of `hwStatsWrite`, `hwStatsChanged`, and `hwStatsGetMacAddr`,
in that order, into three consecutive four-byte slots; a null argument causes
no writes. REA Evidence `ev_bbbae522f172676a34e5b6a92d7a532aa32e7d31915b53f017ea364ff9558e18`.
Valid writable storage and a consumer of the table are not established.

The supplied `FirefallClient.exe` (SHA-256
`e0e8448393ac1ce05be73e06f62dd70e3eff3404cc2e7aaf3f04c79dec0de235`),
`HWStats.exe` (`0ae559da740de2c51a77a652906f021833a17e2a634757c15a6ade5beb9d679d`)
and `DumpTruck.exe` (`53796d440d586a306c36adae86744c580b9f9ecd3987d2c0d3cab0ea77add6e4`)
have no `hwstats.dll` descriptor in their complete REA standard and
delay-import inventories. Respective Evidence parents are
`ev_15206b04917d40795d088dc76280d686927e874ac1b89039db3c862e8ae2880d`,
`ev_80ba85440285983e02053994c6e4f59191408f828f3c1bd5cc74eebf9ebb49f0`,
and `ev_84957c71daf825885663aea434ef928aa7f6b57fbefe72517cbd354990b1dcd6`;
session export `files/hwstats-dll-client-imports.json`. This bounded table
observation does not rule out dynamic loading or another consumer.

`hwStatsChanged` jumps to `0x100036D0`, whose entire body is `mov eax, 1;
ret`; it does not inspect a prior report in this body. REA Evidence
`ev_4b0ef63dc4d3098122ed73cd7cf3f01e71307db1143d933a323556cdafce2dc7`.

## Report output lifetime

`hwStatsWrite` jumps to `0x10003B40` (REA Evidence
`ev_2790d6bda1638fa2b5b058ca21a45d737a867907a34458fd52427f319bab1123`).
The body calls `CoInitialize(NULL)`, initializes a report object with its
path argument, obtains a MAC address and emits a formatted line, calls
additional report helpers, destroys the report object, and then calls
`CoUninitialize`. The initialization result is not checked in this body.
This is static call order, not a claim that the report is generated.

The object constructor at `0x10003C80` initializes its name slots and depth,
uses this DLL's CRT stdout stream when the path is null, or calls
`fopen_s(&stream, path, "w")` otherwise. It ignores the `fopen_s` return
(`ev_eac0060e0285c652e608cea28db94e6b1b406da7ae58ce3625436b2ab6d26b22`).
The variadic writer at `0x10004060` calls `_vsnprintf_s` with size and count
`0xFD0`, then passes the buffer and stored stream to `fputs` without checking
the stream or either result (`ev_f40281fdf2370ec117bc36bca29d1bb7fcf80bb71a92f93ec4e92c854026729f`).
The destructor at `0x10003D20` frees 20 non-null stored pointers and closes a
non-null stored stream (`ev_8a6c55d611f6cbe81323d5cd28b8f424198995e7c974768c508967503afa933e`).
Thus, if normal control reaches cleanup after a null-path call, it calls
`fclose` on the selected CRT stdout stream as well. CRT behavior on failed
opens, formatting errors, and stream errors, and effects on other modules'
streams remain unverified.

## RAM and processor count

The report body calls `0x10003170`, which queries `GlobalMemoryStatus` and
shifts `dwTotalPhys` right by 20 to choose a RAM format. Below 1024 shifted
units, the assembly passes the original byte count to `ram = %d MB\n`;
otherwise it prints the shifted value divided by 1024 as
`ram = %.2f GB\n`. The MB-labelled branch therefore does not pass the
shifted value to the formatter. This uses the legacy 32-bit memory status
field, not an independently observed physical-memory measurement.

The same routine initializes both affinity masks to zero, calls
`GetProcessAffinityMask` for the current process without checking its return,
and counts set bits in the **system** affinity mask. It writes that count as
`nprocessors`: values below 10 are decimal digits, while larger values use
eight-digit hexadecimal prefixed by `0x`. On a failed API call that leaves
the initialized mask untouched, the resulting count is zero. It then calls
the `CPUID` section routine. Evidence:
`ev_077fa3c9c6c9f3c3b57d1291c476e9a9055cc0cc9f48d61d438c68d850d879cf`,
`ev_6beef31eabd190461afc394435e02491ceedfaf4fa629f26cc0c2ff92036e503`,
`ev_d66948626769c11433eed8d51ee51371f814dc20ba28e123a737492519a4573a`.
No runtime values or API outcomes were observed. Session exports are
`files/hwstats-dll-section-10003170.json` and
`files/hwstats-dll-numeric-format.json`.

## CPUID section

The `CPUID` section routine `0x10002F60` calls `0x10002B50` to populate a
68-byte local record. On its initialized path, the latter obtains the vendor
string from CPUID leaf 0 and derives family, model and stepping fields from
leaf 1. Its model-name helper uses a finite table of older AMD and Intel
families and models, plus Cyrix and Centaur vendor names; unmatched cases
leave the name empty. The section emits `processor`, a string `model`,
numeric `family`, a second numeric `model`, and `stepping`.

The section also passes `ProcessorNameString` and the registry path
`HARDWARE/DESCRIPTION/System/CentralProcessor/0` to a lookup-and-write helper.
If that helper returns nonzero, the caller tries the parent
`HARDWARE/DESCRIPTION/System/CentralProcessor`. The lookup uses registry API
calls under HKLM, but its decompilation has stack-tracking limitations; do not
equate the return with a verified successful value read without further
assembly analysis.

On the initialized path, `feature` and `os_support` encode MMX, SSE, SSE2 and
3DNow in bits 0 through 3. The first mask comes from CPUID feature bits;
the second uses results of instruction-check helpers, which are called only
for advertised features. `checks` is set to `0xF`. The section emits
individual named feature lines for both masks, along with their numeric
values. Exception handling and resulting behavior on unsupported hardware
are not fully resolved; if the initial CPUID check returns zero, the record
producer returns before initializing its output, while this section still
uses the local record. No target execution or runtime CPU values were
observed. Evidence:
`ev_d66948626769c11433eed8d51ee51371f814dc20ba28e123a737492519a4573a`,
`ev_5b662b560b4b284d900ab46f90e67bd60d1622f54a43925eb1f08fdd044742c2`,
`ev_ee144966d028749f3f6b2e2e67397fce6ffa5f4cfe15fb146c08c9845d093962`,
`ev_f76e51d7a1309f2168df8cc5dc21cf90666d65ef8232e864bd8cfd0e4a5386c8`,
`ev_bf08068b16b4dabb61c116b3036f08ff9a1cedcbc1292e95bc619b1c59deeceb`,
`ev_47e87646ca7efb0f8f83f47abcaf37bb703c7e8bec30d3eea4bd4665d35f00eb`,
`ev_a8fa1f20c4b458efafdc8ed0c3397c2dc46ff4740cf64bde19e8d56255db0307`.

## System section

`0x10003360` opens a `System` section, initializes an `OSVERSIONINFOA`
structure and calls `GetVersionExA` without checking its result. It selects a
label from platform and major/minor values, recognizing Win31/Win32s,
Win95, Win98, WinME, NT 3.51, NT 4.0, Windows 2000 and XP; other NT-class
versions receive `Win?? (NT-class)`. It queries `Version` under
`HKLM\SOFTWARE\Microsoft\DirectX` if opening that key succeeds, then formats
the selected label, version numbers, service-pack text and registry value as
the `GetVersionEx` report entry. The registry query result and value type
are not checked in this routine. Actual returned OS and DirectX values, and
the effects of failed calls, remain unobserved.

The same section passes five value names to the shared registry lookup and
report helper at `0x10002E00`, all under
`HARDWARE/DESCRIPTION/SYSTEM`: `Identifier`, `SystemBiosDate`,
`SystemBiosVersion`, `VideoBiosDate` and `VideoBiosVersion`. Their presence,
contents, and successful emission are not established. Evidence:
`ev_c2126530d666d18bb6be1231cf8c714585bc1d530dd6a302f4d1e5c32a48307a`,
`ev_f76e51d7a1309f2168df8cc5dc21cf90666d65ef8232e864bd8cfd0e4a5386c8`,
`ev_bf08068b16b4dabb61c116b3036f08ff9a1cedcbc1292e95bc619b1c59deeceb`.
The section export is `files/hwstats-dll-section-10003360.json`.

## Sound enumeration

The report body calls `0x10004980`, which stores the report pointer globally,
sets the label `soundplayback`, and calls `DSOUND.dll` import ordinal 2 with
the callback at `0x1000100F`. A negative return skips the second call;
otherwise it switches the label to `soundrecording` and calls ordinal 7 with
the same callback. The report caller does not inspect the helper's return.

The callback's thunk leads to `0x100048D0`. It skips a null first argument
and accepts an entry only while a shared global count is below 20. For an
accepted entry it copies the first 16 bytes, replaces the stored duplicate of
the second argument, and writes `%s = %s (%s)\n` with the current label,
second argument and third argument. This helper does not reset the shared
count before the two calls. Actual callbacks, devices and API outcomes were
not observed. The callback was not a registered Ghidra function; its
on-demand decompilation was checked against instructions, and its inferred
boundary is not a verified function boundary. Evidence:
`ev_ad120b41c8dd28e1b1a57a1d276b09ef56b8833f20379d646f16266bd7e11e17`,
`ev_d6b1eb83a6e389f7f104ccfa1e9f4213482905249bfd86bb2344d45898f48749`,
and the DLL import inventory parent
`ev_4d8fe69778956d7ffe4d37d1de097d2caa52c6899fe59ad5184d5eb89eac66c2`.
Session exports are `files/hwstats-dll-section-10004980.json` and
`files/hwstats-dll-sound-callback.json`.

## Direct3D adapter report

The report body calls `0x100024E0`, which loads `D3D9.DLL`, resolves
`Direct3DCreate9`, and calls it with `0x1F`. Each failed step writes its own
diagnostic; a loaded library is freed on the subsequent failure paths. After
obtaining an interface, it gets the adapter count. Counts below two cause one
call to the per-adapter writer with index zero, including when the count is
zero. For larger counts it starts at zero and re-reads the count while
iterating. It then releases the interface and frees the library.

The per-adapter writer `0x10001B60` emits `D3DVersion = 9` and `AdapterId`.
On a nonnegative `GetAdapterIdentifier` result it emits the driver,
description, driver version, vendor/device/subsystem IDs, revision, device
identifier and WHQL level. Only inside that successful branch does it query
device capabilities; a nonnegative result produces the `GetDeviceCaps`
section with capability fields, texture limits and shader information. It
also calls a DirectDraw helper before the identifier fields. Numeric fields
pass through the formatter described above;
do not assume its textual values represent correctly formatted floating
point fields. No live adapter count, identifiers, capabilities or failure
outcomes were observed. Evidence:
`ev_e86c507c49d3146b6a97e8263ac268ca14334af2b303624ceb5fa1a52d57ccdc`,
`ev_b3e8c07a21a05cba8d062302249aeb9fe6d09586580bb7c33b1f88bca685d412`,
`ev_18d37cd504c05cd73b6df79948faf07436a3bce3a9487c6d870d3fef1138ca24`.
Session exports are `files/hwstats-dll-section-100024e0.json` and
`files/hwstats-dll-report-10001b60.json`.

The DirectDraw helper `0x10001A80` calls `DirectDrawCreate` with a null
device identifier, then immediately dereferences the returned interface
pointer without checking that call's result. It queries another interface and,
on a nonnegative result, calls its vtable slot `+0x5C` with a `0x1000`
capability value and two output pointers. On another nonnegative result, it
emits those outputs as `GetAvailableVidMemTotal` and
`GetAvailableVidMemFree`. No interface release appears in this helper.
The queried interface identity, actual values and failure effects remain
unverified; the decompiler's stack reconstruction was checked against
assembly. Evidence:
`ev_18d37cd504c05cd73b6df79948faf07436a3bce3a9487c6d870d3fef1138ca24`.

## Monitor section

The report body calls `0x100030C0`, which opens a `Monitors` section and
enumerates subkey names under the normalized path
`HKLM\SYSTEM\CurrentControlSet\Enum\DISPLAY`. It skips names exactly equal
to `Default_Monitor`, case-sensitively, and emits every other returned name
using `model = %s\n` after the report indentation helper. These are registry
subkey names, not independently verified display model names. Evidence:
`ev_4e33f8377a14724fcfe630fe83d4a05c0001bb5b8bfedd13a1416afa6f8d71f7`,
`ev_25ac8290564be32e734459d65c8be2e1ab8a529026978a75b4cc3c3d10be1600`.

The count helper `0x10004600` and indexed-name helper `0x10004740` each
convert `/` to `\` and use `RegCreateKeyExA` with the HKLM root and access
mask `0x8`. The count helper calls `RegEnumKeyExA` starting at index zero
until the first nonzero return, then closes the key; zero can also result
from failure to open the key. For each index the name helper opens the key
again, calls `RegEnumKeyExA` once, closes it, and stores successful names in
a reusable global buffer. A failed enumeration clears an existing buffer;
a failed key open returns null. The report's subsequent comparison does not
check the returned pointer. Registry contents can change between the count
and indexed calls; actual names, API outcomes and runtime effects remain
unobserved. These details were checked in assembly because Ghidra reported
stack-tracking limitations for both registry helpers. Evidence:
`ev_79f8953f2d31a36736e9e423f2986cf8146a9adae2081558e50f4e2aa3856a61`,
`ev_0313d9d010da98ab805b1c63d1eb99f5374ef0690bb76d5aaf2ee704a13b7857`,
`ev_f554de24d68fec1be55d94602e8d700ff2f8a8c1c3790e81308822899863bf83`.

## DriveSpace section

The report body calls `0x10003930` to open `DriveSpace`, visit drive letters
`C` through `Z`, and query `GetDriveTypeA` on each root. Only type `3`
(`DRIVE_FIXED`) reaches the capacity helper. For each such drive, the helper
`0x10003250` calls `GetDiskFreeSpaceExA`; its calculations use the first
output, free bytes available to the caller, rather than total drive capacity.
On API failure it writes zero to the requested result slots. Evidence:
`ev_4e97e36436b20117bdaef9f0074ec9225a6bb28b9ef199a91a92d2d46c731f58`,
`ev_cb9eb755ba2dbae67ef9c7894750fb4a89d36570fcced2e006b161aaffd25059`.

The helper forms a single-precision MB value from the low 20 bits and a
signed 32-bit combination of the remaining bits, then forms its GB value
as MB divided by 1024 plus the high DWORD shifted right by eight. The report
accumulates both values separately. For each fixed drive it prints the GB
value when greater than 1, otherwise the MB value when greater than 1; it
uses three decimal places and omits the entry otherwise. It applies the same
selection to the accumulated `total`. These labels and calculations are
static observations, not a guarantee of conventional unit conversion or
observed disk values. Session exports are `files/hwstats-dll-report-section.json`
and `files/hwstats-dll-drives-capacity.json`.

## MAC-address helper

`hwStatsGetMacAddr` jumps to `0x100036E0` (REA Evidence
`ev_a44ca181c1bb27db2e765159049d77a3768a84d6b272aa92a1af84b3c8a67f23`).
It requests NetBIOS adapter enumeration (`0x37`) into a 256-byte stack
buffer, then for each returned LANA issues reset (`0x32`) and adapter-status
(`0x33`) requests. The status request uses `*` padded with spaces as its
call name and a 600-byte global result buffer. On the first zero status
return, it copies the first six result bytes to the supplied output pointer
and returns; if no status succeeds, it returns without writing those bytes.
No null-output check is present on the success path.

The enumeration and reset return values are not checked. The enumeration
buffer is not initialized by this function before the request, so failure
does not establish a valid count or adapter list. The report caller does not
initialize its six-byte destination before calling the helper and formats
those bytes afterward without checking a result. The actual values and API
failure behavior are unobserved, and the shared result buffer does not itself
establish concurrency safety.

The native function Evidence files in this Linux session are
`files/hwstats-dll-write-body.json`, `files/hwstats-dll-link-body.json`,
`files/hwstats-dll-changed-body.json`, `files/hwstats-dll-constructor.json`,
`files/hwstats-dll-writer.json`, `files/hwstats-dll-cleanup.json`, and
`files/hwstats-dll-mac-body.json`.
