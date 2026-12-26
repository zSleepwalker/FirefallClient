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

`GetCurServerName` (`0x100012B0`) formats one or two fields from a copied
current-server record, depending on a caller flag, and writes a terminated
result to the supplied destination. The exact field meanings and full
argument-validity contract are unresolved (Evidence
`ev_99ab8097b81605ad56e58ad288299f2c17d37e51ca9ea195a102c5f0f5685170`).

Ghidra evidence exports in this Linux session are
`files/launcher369-0x10001410.json`, `files/launcher369-0x10001430.json`,
`files/launcher369-0x10001280.json`, and `files/launcher369-0x100012b0.json`.
The DLL's PE inventories are in `files/launcher369-mcp-evidence.json`; the
client import inventory is in `files/linux-import-evidence.json`.
