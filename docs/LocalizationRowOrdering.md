# Localization row-order mapping

## Target and address convention

Target: `D:\SteamLibrary\steamapps\common\Firefall\system\bin\FirefallClient.exe`, 40,197,848 bytes, SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`. Addresses below are raw file offsets unless labeled PE VA. The PE section table maps `.text` raw offsets to VAs with `+0x400C00`; the `.rdata` descriptor mapping is given separately.

## Observed

- The catalog record at raw `0x19DC05C` (PE VA `0x1DDDC5C`) contains hash `0x97DFAFF9` at `+4`, stride `0x1C` at `+8`, field count `7` at `+0x14`, descriptor VA `0x1B798C0` at `+0x18`, initializer VA `0xB40FF0` at `+0x1C`, and a null callback at `+0x20`. The descriptor VA maps through `.rdata` to raw `0x17784C0`; the initializer VA maps to raw `0x7403F0`.
- In mapper `0x1311BD0`, the layout comparator call at `0x1311CDB` is followed by a conditional branch at `0x1311CE2` to `0x1311FD9`. That branch skips the row-conversion loop; the comparator's exact equality semantics are not established by this byte check.
- For each conversion-loop iteration, the source address is calculated from the source base plus `[ebx+8] * ecx` (`0x1311E10–0x1311E1B`); the destination address is calculated from the destination base plus `[edi+8] * ecx` (`0x1311E1E–0x1311E26`). The loop increments `ecx` and compares it with the row count at `0x1311EF3–0x1311EFA`. Thus, the same row index is used on both sides.
- On the branch to `0x1311FD9`, the mapper bypasses per-row conversion. Its null-callback path tests `edi+0x20` and stores `esi` in the result holder at `+0x0C` (`0x1311FD9–0x1311FFE`). `esi` is assigned from an earlier indirect call at `0x1311D8A`; that call's semantic result is not established here.
- The catalog initializer at raw `0x7403F0` zeroes fields through `+0x14`; it does not write `+0x18` in the inspected routine.

## Interpretation and limits

This mapper preserves row ordinal positions on its conversion path: source row `i` is written to destination row `i`. The branch to `0x1311FD9` bypasses that conversion, and the catalog's callback is null. No sort or permutation is present in the bounded row-conversion sequence. This establishes only the mapper's positional behavior; it does not establish that the published rows are sorted by the candidate key at `+0x18`.

The source row order and values are unavailable. A differing source schema may convert the `+0x18` field, and later mutation or another publisher is outside this trace. The unsigned-sorted-key assumption in `LoginNetwork.md` therefore remains unverified.

Method: read-only local PE parsing and x86-32 Capstone disassembly of the pinned executable. Inspected raw ranges include `0x1311CDB–0x1311CE2`, `0x1311D84–0x1311DA4`, `0x1311E10–0x1311E26`, `0x1311EF3–0x1311EFA`, `0x1311FD9–0x1311FFE`, catalog record `0x19DC05C–0x19DC080`, and initializer `0x7403F0–0x740424`.
