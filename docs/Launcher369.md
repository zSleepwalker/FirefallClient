# 369 launcher companion DLL

Static, read-only analysis of the supplied `369_Launcher.dll`: 14,336 bytes,
SHA-256 `d8bc0e84426aa012d0e244721c5a7c706aa1377f7bc922600e2f328573beea17`.
The DLL was not executed, and no live account or server data was inspected.
Addresses below are preferred PE VAs.

## Declared interface

Its PE export directory names `FireFall_Launcher.dll` and contains 13 named,
non-forwarded exports, including server-list accessors, user-information
accessors, and initialization/cleanup functions (REA Evidence
`ev_b582faf2056f84300584a3e47b3e44ccc8f567baa983165c877bcad42c43ea43`).
Complete standard and delay-import inventories list only `KERNEL32.dll` and
`MSVCR90.dll`; the former includes Windows mapping APIs (Evidence
`ev_17af901c8017e2199cfa0edc314dad0ea9026b1073016be13ef4e50a5a125a7d`).
These declarations do not establish which functions are called at runtime.

The supplied client's complete standard and delay-import inventory contains
neither `369_Launcher.dll` nor `FireFall_Launcher.dll` (Evidence
`ev_15206b04917d40795d088dc76280d686927e874ac1b89039db3c862e8ae2880d`).
That bounded check does not exclude dynamic loading or another consumer.

## Shared-data lifecycle

`LoginToken_Init` (`0x10001100`) returns success immediately when its global
initialized byte is already nonzero. Otherwise it resets its mapping object,
configures a name, and calls the mapping helper at `0x10001B40`. On its
open path that helper uses `OpenFileMappingA` and `MapViewOfFile`, both with
access `0xF001F`; a successful map stores the view and returns a nonzero
low byte. An initializer at `0x100027E0` constructs the source name object
from the literal `SM_LoginToken`; the init path copies that object into the
mapping object before opening it. The initializer has a static reference
from `0x100030BC`, but actual initializer execution, intervening writes,
the effective runtime name and mapping contents are not established. REA
decompiled the initializer on demand because Ghidra had not registered it
as a function; the instruction at the entry was also checked in the file.
Evidence:
`ev_761e77900144d2f24dc38ca3a4513b5e96442793d823a3198161e5ebaa0b483d`,
`ev_521820293a638465e66b4a42f2431f1785e15ff79440dc2a78dc502e30cf7892`,
`ev_f9ce7ef641b605a8bfe12d952816aa0b90f807c176bb834f85a8dd13dfebf73e`,
`ev_03bfaaff41b1adc6b9973a17b16b4f2a94e8a58e786d935f3d3d211e27c3186e`,
`ev_e4c3f11638fb81231cf988b3986bbb6af6baf5eea6f662199f4b31bda5fbb633`,
`ev_062e2f29687362f07d07b20c2c98e6e4886ca45d3ad70d9f389eabaacc8968fc`,
`ev_322d415c816ec32e037ad264c463ad663470547517547d0e7ee723e1bdaffeeb`.

The initializer stores the helper's low return byte in the global flag
**before** checking the mapped header. Its first call can therefore return
false after a successful map if the header checks fail, while a later call
can return true immediately from the flag without repeating those checks.
The checks require the recorded status to be 0 or 13, a non-null view, a
DWORD value of 1 at view offset `+8`, and a DWORD at `+0xE` below `0x100000`
that equals the DWORD at that offset from the view. These are static control
flow and data-layout observations, not evidence of actual mappings or
successful initialization.

`LoginToken_UnInit` (`0x10001180`) calls `0x10001CC0`, clears the flag and
returns a success low byte. The helper unmaps a non-null view and closes a
non-null mapping handle only when its internal state is not 1 and the handle
is present. It does not check the results of those cleanup APIs. Evidence:
`ev_6641b2584e1fa32f949dac9e33c3b3728b6807b52733a9e1bf78d0046eb1adb4`,
`ev_55ed03e7663e7bb73818a8a354a19daa4e803da52ee9c239626afbade821eba2`,
`ev_e4383e206370ce568bb517da3e558945fbc6c0951cb3a3899ea15294ad98bbdb`,
`ev_297c629ae70c5b795a02e05171500d85c24e59d98a6a0ba2fbcb49f3fb8723f4`.
The session exports are `files/launcher369-lifecycle-10001100.json`,
`files/launcher369-lifecycle-10001180.json`, and
`files/launcher369-mapping-10001b40.json` / `10001cc0.json`.

## User and record exports

The exported `M_USER_INFO` constructor clears `0x210` bytes and its assignment
operator copies `0x210` bytes. The corresponding `M_SERVER_INFO`
constructor and assignment operator operate on `0x218` bytes. These sizes
describe those code paths, not verified field layouts or caller allocations.
Evidence:
`ev_0b03fb160df45572ba9cb01efb1129302bf8cdff464c05fc812cf95f2f9e8ae8`,
`ev_a0b153e1db72a2e1ff04c387e7a9b55e29b3abe64d883b8b75a8eca3eab48785`,
`ev_262523edc8751afbdd0d98c6c887942c169af5abef0ef6a823f9cabc6812349d`,
`ev_adfe97ed11536b9c10143e1e4e037d2c63fb91cf66289a54f0d59c81b7cdcc21`.

With a mapped view present, `GetUserTypeID` (`0x10001260`) returns the DWORD
at offset `0x48E`; otherwise it returns zero. `GetCurUserName`
(`0x100011A0`) scans a NUL-terminated byte string beginning at view offset
`0x28E`. For a valid destination, a size from 2 through `INT_MAX`, and a
source length representable as a nonnegative signed integer, it copies at
most `size - 2` bytes, appends NUL and returns the copied length; with no
view it returns zero. It does not bound the initial source scan in this
routine. Other input sizes, actual names and the meanings of type IDs are
not established. Evidence:
`ev_3e628ac10efaa5196a8775c3753cf294da12b7f5529d6725823f0d437507ada6`,
`ev_15b9062fc633ab124e03ad02ce295fae47103522080a75d34a7008e8aa9d1bd8`.

## Server getters

With the global data pointer present, `GetServerCount` (`0x10001410`) reads
a 32-bit count at offset `0x49A`; otherwise it returns zero. The getter at
`0x10001280` copies the current server's `0x218`-byte record from offset
`0x49E` to the supplied output buffer. `GetServerInfo` (`0x10001430`) rejects
a negative index or one at least the signed count, and otherwise copies a
`0x218`-byte record from offset `0x6B6 + index * 0x218`. These copy getters
signal success in the low return byte; their upper return bits are not a
reliable Boolean. Record meanings, actual counts, and buffer ownership have
not been established. Evidence:
`ev_6d56e867ddb4f1b63b19fa73e16c9da604d5d578c7b8b9992d3c77a1d582a6ea`,
`ev_6ba9b5840ff241a3d06dc42894f2e2323a003747e032fb2b94ab7ada5ebe4301`,
`ev_98958297f77950262a7e7e405b83f46e5c7432ada7dbb8d0a70891e24f67a6be`.

`GetCurServerName` (`0x100012B0`) first copies the current record. With a
zero flag it formats the NUL-terminated bytes at record offset `+0x88` as
`%s`; with a nonzero flag it formats the bytes at `+0x08` and `+0x88` as
`%s.%s`, in that order. With successful formatting and allocation, valid
strings and destination, a size from 2 through `INT_MAX`, and a formatted
length representable as a nonnegative signed integer, it copies at most
`size - 2` bytes and appends NUL. The low
return byte is 1 on that path and 0 if the view is absent or adding `0x28E`
to its address wraps to zero. Field meanings, other argument values and
actual results remain unresolved (Evidence
`ev_99ab8097b81605ad56e58ad288299f2c17d37e51ca9ea195a102c5f0f5685170`).

Ghidra evidence exports in this Linux session are
`files/launcher369-0x10001410.json`, `files/launcher369-0x10001430.json`,
`files/launcher369-0x10001280.json`, and `files/launcher369-0x100012b0.json`.
The DLL's PE inventories are in `files/launcher369-mcp-evidence.json`; the
client import inventory is in `files/linux-import-evidence.json`.
