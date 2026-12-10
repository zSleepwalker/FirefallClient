# Matrix secondary selectors: provenance and factories

### Message discriminator provenance cross-check

The four examples below trace constructor-written message `+0x10` values and
the conditional `0x81BB90` slot mapping only; they do not establish a global
selector namespace. In each parser case, the seemingly discriminator-like
DWORD is a stack local at `[esp+0x20]`, not a field in the allocated message:
selector `0x71` writes `0x79` at raw `0x81D560`, selector
`0x77` writes `0x7F` at `0x81D74A`, selector `0x79` writes `0x81` at
`0x81D7AC`, and route-3 `Vehicle::AbilityActivated` writes `0xD0` at
`0x81EF91`. Those local values remain semantically unassigned.

The constructors instead place their parser/message selector in the first
stack argument to the base helper, then that helper stores the argument at
message `+0x10`. For `Character::ForcedMovement` (`0x71`), `NPCInteraction`
(`0x77`), `PrivateDialog` (`0x79`), and `Vehicle::AbilityActivated` (`0x53`),
the constructor's stack immediate is respectively `0x71`, `0x77`, `0x79`,
and `0x53`; helper store instructions at `0x5A1191`, `0x5A1451`, `0x5A1531`,
and `0xB474D1` write that first helper argument to `[this+0x10]`. The helper
also writes a class-specific pointer to `+0x0C` (`0x1B5BDBC`, `0x1B5BD84`,
`0x1B5BD7C`, `0x1BB04E0`, respectively), copies the two constructor arguments
to `+0x18/+0x1C`, and zeros `+0x20/+0x24`; these other fields are not the
discriminator. The parser call sites pass source DWORDs `[ESI]` and
`[ESI+4]` as the constructor arguments. The helper temporarily installs its
common vptr `0x1C61B84` at `+0`, then its class-specific base vptr
(`0x1C65AF0`, `0x1C65AD0`, `0x1C65A70`, `0x1C72554`, respectively); each
derived constructor replaces that same primary vptr at `+0`. The four
concrete message vtables have RTTI Complete Object Locator offsets of zero.
For selector `0x71`, the separate state initializer
at `0x92B8A0` begins with a zero DWORD at message `+0x28`, not a secondary
vptr.

The receiver chain preserves the allocated message pointer: callback helper
`0x7FDC60` loads it from `[record]` into EBX at `0x7FDC6E`, loads the receiver
from callback-context `+8` at `0x7FDD47`, pushes the unchanged EBX at
`0x7FDD4E`, and calls `0x81BB90` at `0x7FDD4F`. The dispatcher loads its
message argument into EDI at `0x81BB95`, reads the DWORD at `[EDI+0x10]` at
`0x81BBB7`, subtracts `0x20`, bounds it through `0x7A`, and indexes the
receiver switch table. Each representative case sets ECX to the receiver and
pushes the unchanged EDI message pointer before its virtual call:

| Construction selector / stored discriminator | Parser stack local | Switch target / slot-call raw | Receiver slot | Vtable method VA / raw |
| --- | --- | --- | --- | --- |
| `0x71` Character `ForcedMovement` | `0x79` at `0x81D560` | `0x81C90B` / `0x81C92A` | `+0x148` | `0xECED30` / `0xACE130` |
| `0x77` Character `NPCInteraction` | `0x7F` at `0x81D74A` | `0x81CA0D` / `0x81CA2C` | `+0x160` | `0xECEEA0` / `0xACE2A0` |
| `0x79` Character `PrivateDialog` | `0x81` at `0x81D7AC` | `0x81CA63` / `0x81CA82` | `+0x168` | `0xECEF00` / `0xACE300` |
| `0x53` Vehicle `AbilityActivated` | `0xD0` at `0x81EF91` | `0x81C401` / `0x81C420` | `+0xD0` | `0xECB180` / `0xACA580` |

For messages that actually reach `0x81BB90`, the slot formula is
`4 + 4*(id-0x20)`. In particular, the `0xD0` parser stack local for Vehicle
`AbilityActivated` is not its discriminator; `0xD0` is that selector's
receiver-vtable byte offset, while the message field is `0x53`. The unchanged
message pointer and primary-vtable calls are proven only for this conditional
dispatcher path, not for every parser family.

### Parser-family collisions and callback route gate

The route-specific parser families below all construct different RTTI types
with the same value, `message+0x10 = 0x53`. The route-local stack DWORDs shown
are separate parser temporaries, not namespace IDs. Character route 0 and
Vehicle route 3 use selector tables; AreaVisualData route 2, Deployable route
4, Turret route 5, and LootStoreExtension route 6 branch directly in their
route dispatchers.

| Parser route | Route dispatcher / selector table | Case raw offset | Message class | Allocation | Parser stack local | Constructor → base helper | `+0x0C` metadata pointer | Primary vtable / RTTI |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Character nested route 0 | `0x81CCAD` / VA `0xC22444` | `0x81CCC3` | `Character::MarketRequestComplete` | `0x48` | `0x5B` at `0x81CCD1` | `0x524C30` → `0x5A0400` | `0x1B5BEAC` (`msg-83…`) | `0x1C67278` / `.?AVMarketRequestComplete@Character@firefall@@` |
| AreaVisualData route 2 | `0x81EE63` / direct case | `0x81EF1C` | `AreaVisualData::LootObjectCollected` | `0x40` | `0xCD` at `0x81EF2A` | `0xADBAA0` → `0xB07660` | `0x1BB0224` (`msg-83…`) | `0x1C723C0` / `.?AVLootObjectCollected@AreaVisualData@firefall@@` |
| Vehicle route 3 | `0x81EF6D` / VA `0xC2260C` | `0x81EF83` | `Vehicle::AbilityActivated` | `0x30` | `0xD0` at `0x81EF91` | `0xB093C0` → `0xB474B0` | `0x1BB04E0` (`msg-83…`) | `0x1C72998` / `.?AVAbilityActivated@Vehicle@firefall@@` |
| Deployable route 4 | `0x81F206` / direct case | `0x81F29E` | `Deployable::TookHit` | `0x60` | `0xD9` at `0x81F2AC` | `0xB27E80` → `0xB47C40` | `0x1BB03C4` (`msg-83…`) | `0x1C727A8` / `.?AVTookHit@Deployable@firefall@@` |
| Turret route 5 | `0x81F2EF` / direct case | `0x81F2F9` | `Turret::WeaponProjectileFired` | `0x48` | `0xDC` at `0x81F307` | `0xB36520` → `0xB47D90` | `0x1BB033C` (`msg-83…`) | `0x1C726E8` / `.?AVWeaponProjectileFired@Turret@firefall@@` |
| LootStoreExtension route 6 | `0x81F34A` / direct case | `0x81F354` | `LootStoreExtension::LootObjectCollected` | `0x40` | `0xDD` at `0x81F362` | `0xB43A70` → `0xB48040` | `0x1BB0280` (`msg-83…`) | `0x1C72608` / `.?AVLootObjectCollected@LootStoreExtension@firefall@@` |

In the route-2 selector `0x53` case, a null allocation sets the message
pointer to zero but still passes it to reader `0x83AD90`
(`0x81EF1C–0x81EF53`). That reader forms addresses at pointer offsets
`+0x28`, `+0x30` and `+0x38` for its callees (`0x83AD90–0x83ADBC`).
These null-derived addresses do not establish the callees' effects, runtime
allocation outcomes or safety.

The base helpers temporarily install a common vptr and then a class-specific
base vptr at `+0x00`; the derived constructors replace that with each
route-specific primary vptr. The helpers initialize `+0x08` to 1, store the
route-specific metadata pointer at `+0x0C`, store the compact parser selector
at `+0x10`, copy the stream QWORD to `+0x18/+0x1C`, and zero `+0x20/+0x24`.
They do not write `+0x14` in the observed common initialization sequence; its
meaning is unresolved. The metadata pointers differ, but their strings all
begin `msg-83`; neither that text nor the pointer is proven to be the runtime
namespace selector. The distinct derived RTTI/vptrs and parser-route cases
establish the parser family. A C# snapshot and byte checks for these
constructors and fields live in
`MatrixMessageNamespaceRoutingNativeLayout.cs` and
`StartupBinaryEvidence.cs`.

The stream parser at raw `0x821BA0` reads the envelope QWORD before the compact
selector and passes the QWORD address into `0x81CC50`; each route-specific
constructor passes its two source DWORDs to the base helper, which copies them
to `+0x18/+0x1C`. `tfGameSocketHandler` callback `0x7FDC60` first tests only
the low byte at `message+0x18`. If nonzero, it calls `0x800420`, which consumes
the full `+0x18/+0x1C` key through lookup helper `0x800070` and the socket
handler registries at `+0x24` and `+0x2C`. If the low byte is zero, it compares
`message+0x10` with the nested-message sentinel at `0x1DFC030`; a match takes
the nested path. Otherwise, a non-null callback-context `+8` receiver is
passed the unchanged message pointer at `0x81BB90`. The actual QWORD values
are runtime input and no sample stream was supplied. The Vehicle and Character
route examples admit the more specific conditional inferences below.

An independent static check of the pinned active `FirefallClient.exe`
(SHA-256 `97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`)
finds that the input QWORD key selects the parser route at raw
`0x81CC80..0x81CCA6` using the byte table at raw `0x82180C`: only key low
bytes `0x1A..0x1F` map to route 3. The Vehicle `AbilityActivated` constructor
copies that key to message `+0x18/+0x1C`. Thus, if the constructed message
reaches callback `0x7FDC60` with that key unchanged, the low-byte test at
`0x7FDC86` branches to `0x7FDD56` and calls `0x800420`, bypassing the
sentinel comparison and direct `0x81BB90` call. `0x800420` may look up a
runtime registry receiver and indirectly invoke its slot `+4`; this does not
establish delivery, its concrete class, or whether it forwards downstream.
Runtime forwarding and the final receiver remain unknown.

For Character route 0, the same pinned table maps low bytes `0x01..0x0E`
to route 0. For selector `0x71`, the route's jump table uses index `0x1E`
(`0x71 - 0x53`) and reaches the `Character::ForcedMovement` case at
`0x81D54F`, which passes the key DWORDs to `0x526230`. If that message
reaches `0x7FDC60` with its copied key unchanged, the nonzero low byte
selects `0x800420`, bypassing the direct `0x81BB90` call. Selector `0x71`
also bypasses the keyed helper's selector-9 special case and reaches its
general `0x800070` call. This establishes neither a registry hit nor delivery.

The nonzero-key branch is backed by two ordered, QWORD-keyed trees embedded in
the `tfGameSocketHandler` object. At raw `0x7FD670`, its constructor calls
`0x805130` twice and stores the resulting tree headers at `+0x24` and `+0x2C`;
the same constructor stores the factory pointer at `+0x14` (VA `0xC1BDB0` /
raw `0x81B1B0`). `0x800420` copies the message selector and both key DWORDs,
then passes the full key to `0x800070`. That helper searches `this+0x24` and
`this+0x2C` through `0x8013B0`; the tree search compares the key with node
`+0x10/+0x14`, and the mapped pointer is at node `+0x18`. On a first-tree
miss, after the `0x800BF0` creation checks allow it, the callback at context
`+0x14` is called with the QWORD; its dispatcher `0x81B1B0` accepts low-byte
values `0x02..0x35`; the full 52-entry selector mapping is resolved below.
Entry creation uses `0x806910` and tree insertion uses `0x8064C0`; a separate
guarded path at `0x800300` inserts a QWORD-keyed entry into the `+0x2C` tree.
At `0x8003CE–0x80041B`, that helper tests the low byte of its fourth stack
argument: nonzero reaches the two tree helpers; zero instead calls slot 0
of the first-argument object with argument 1. Earlier operations occur on
both paths. One caller supplies the byte from the object at global VA
`0x1E6068C` offset `+0x40` (`0x80088E–0x8008A7`); its meaning and runtime
value, indirect-call effects and insertion outcome remain unknown.
These observations establish the keyed lookup and registration mechanism, not
the meaning of an individual factory selector. The mapped construction cases
are recorded below using their constructors, installed primary vtables, RTTI,
and subsequent receiver call path.

For a first-tree miss, the creation gate can be narrowed further. At raw
`0x8000CD..0x800103`, `0x800070` passes the low key byte to `0x80A030` and
the separate first argument DWORD to `0x800BF0`. The latter's file-image jump
table at raw `0x800C28` sends values 3 or 4 to a path that writes 1 to the
caller's output byte and returns AL=1; values 5 through 7 write 0 and return
AL=0; all other DWORDs write 0 and return AL=1. Thus 3 or 4 reach the
factory path at `0x800108`; 5 through 7 go directly to `0x8002C1`. For the
remaining values, the caller goes to `0x8002C1` if `0x80A030` returned
nonzero, and otherwise searches the second tree at `0x800197`. The latter
helper returns nonzero for low-byte values `0x02..0x07`, `0x1B..0x1C`, or
`0x27`, and zero otherwise. The first argument and low key byte are separate
inputs; their semantics and actual runtime values are not established here.

On the factory path, a null context `+0x14` causes a diagnostic, but the
listing then reloads and calls that slot if the diagnostic returns. A null
factory result proceeds to the second-tree search; a nonnull result reaches
the first-tree insertion calls and sets the output flag. Diagnostic and
factory side effects and non-returning paths remain unknown.

### QWORD-keyed receiver factory: selectors 0x02..0x35

Factory `0x81B1B0` receives the key used by the `0x800070` registry-miss path.
It reads only the low byte of that argument for table selection:
`movzx eax, al; add eax, -2; cmp eax, 0x33; ja 0x81BA93; jmp
[0xC1C6A8+eax*4]`. Thus the table has 52 entries and accepts low-byte values
`0x02..0x35`; table VA `0xC1C6A8` maps to raw `0x81BAA8`. The low byte is a
factory selector, not evidence by itself of a message namespace. The full
QWORD remains the registry key at message `+0x18/+0x1C`. `0x800420` obtains the
registered object through `0x800070`, then uses the returned pointer as the
receiver in its compact-selector dispatch.

The table index is exactly `selector - 2`: selector `0x02` maps to index 0 and
`0x35` to index `0x33`; selector `0x01` underflows the unsigned bound and
`0x36` maps to `0x34`, so both take the out-of-range return. Within the table,
selectors `0x0F` and `0x11` also point to that same zero-return target
`0x81BA93` / VA `0xC1C693`; an in-range selector therefore does not imply
construction.

Each constructing case allocates the listed size through `0x12B7FB0`, calls
its constructor, and the constructor installs the listed RTTI-backed primary
vtable. Text targets use the verified raw-to-VA delta `+0x400C00`; vtable file
offsets use the original PE section map (`.rdata`), not that `.text` delta.
The `.rdata` mapping yields each vtable file offset, and the preceding pointer
resolves its Complete Object Locator (COL) and RTTI name.

| Key low byte | Case raw / VA | Allocation | Constructor raw | Primary vtable VA / raw | Primary slots `+04 / +08 / +0C / +18` (raw) | RTTI |
| --- | --- | ---: | --- | --- | --- | --- |
| `02` | `81B1F2 / C1BDF2` | `B80` | `53F980` | `1C66080 / 1864C80` | `540380 / 541220 / 5441B0 / 54DE00` | `.?AVBaseController@Character@firefall@@` |
| `03` | `81B230 / C1BE30` | `D80` | `54E7B0` | `1C65F1C / 1864B1C` | `54F4A0 / 5503D0 / 5536C0 / 55E160` | `.?AVNPCController@Character@firefall@@` |
| `04` | `81B26E / C1BE6E` | `11D8` | `55E830` | `1C65EF8 / 1864AF8` | `55EAA0 / 55EB10 / 561CF0 / 56B310` | `.?AVMissionAndMarkerController@Character@firefall@@` |
| `05` | `81B2AC / C1BEAC` | `12C0` | `56B970` | `1C65ED4 / 1864AD4` | `56BC20 / 56C0D0 / 56F3A0 / 576C80` | `.?AVCombatController@Character@firefall@@` |
| `06` | `81B2EA / C1BEEA` | `538` | `577320` | `1C65E8C / 1864A8C` | `577410 / 577480 / 5795A0 / 57FBD0` | `.?AVLocalEffectsController@Character@firefall@@` |
| `07` | `81B328 / C1BF28` | `A0` | `57FF80` | `1C65EB0 / 1864AB0` | `5800E0 / 580150 / 580470 / 580F40` | `.?AVSpectatorController@Character@firefall@@` |
| `08` | `81B366 / C1BF66` | `4F8` | `581070` | `1C65E2C / 1864A2C` | `581480 / 5817D0 / 5835C0 / 588500` | `.?AVObserverView@Character@firefall@@` |
| `09` | `81B3A4 / C1BFA4` | `420` | `588830` | `1C65DF4 / 18649F4` | `5889F0 / 588A90 / 589040 / 58A440` | `.?AVEquipmentView@Character@firefall@@` |
| `0A` | `81B3E2 / C1BFE2` | `58` | `58A530` | `1C65DAC / 18649AC` | `58A620 / 58A6E0 / 58AA90 / 58B4C0` | `.?AVAIObserverView@Character@firefall@@` |
| `0B` | `81B41D / C1C01D` | `1258` | `58B5F0` | `1C65D88 / 1864988` | `58B850 / 58BA50 / 58EA40 / 595090` | `.?AVCombatView@Character@firefall@@` |
| `0C` | `81B45B / C1C05B` | `A8` | `595680` | `1C65D58 / 1864958` | `595760 / 595820 / 595E30 / 596250` | `.?AVMovementView@Character@firefall@@` |
| `0D` | `81B499 / C1C099` | `438` | `5962A0` | `1C65D10 / 1864910` | `5963D0 / 596470 / 597590 / 59ACA0` | `.?AVTinyObjectView@Character@firefall@@` |
| `0E` | `81B4D7 / C1C0D7` | `1F8` | `59AEB0` | `1C65D34 / 1864934` | `59AFC0 / 59B060 / 59C600 / 59FF40` | `.?AVDynamicProjectileView@Character@firefall@@` |
| `10` | `81B515 / C1C115` | `88` | `AD9580` | `1C723D8 / 1870FD8` | `AD9790 / AD9830 / AD9BD0 / ADA370` | `.?AVObserverView@Melding@firefall@@` |
| `12` | `81B553 / C1C153` | `58` | `ADA400` | `1C7239C / 1870F9C` | `ADA4D0 / ADA570 / ADAB00 / ADBA10` | `.?AVObserverView@MeldingBubble@firefall@@` |
| `14` | `81B58E / C1C18E` | `158` | `ADBCE0` | `1C72378 / 1870F78` | `ADBE80 / ADBF40 / ADD790 / AE0EF0` | `.?AVObserverView@AreaVisualData@firefall@@` |
| `15` | `81B5CC / C1C1CC` | `628` | `AE10D0` | `1C72334 / 1870F34` | `AE1280 / AE1340 / AE1E80 / AE4170` | `.?AVParticleEffectsView@AreaVisualData@firefall@@` |
| `16` | `81B60A / C1C20A` | `760` | `AE42E0` | `1C722EC / 1870EEC` | `AE44A0 / AE4540 / AE5970 / AE9410` | `.?AVMapMarkerView@AreaVisualData@firefall@@` |
| `17` | `81B648 / C1C248` | `438` | `AE9640` | `1C72310 / 1870F10` | `AE9770 / AE9810 / AEA930 / AEE040` | `.?AVTinyObjectView@AreaVisualData@firefall@@` |
| `18` | `81B686 / C1C286` | `758` | `AEE240` | `1C722C8 / 1870EC8` | `AEE3F0 / AEE4B0 / AEF200 / AF1A60` | `.?AVLootObjectView@AreaVisualData@firefall@@` |
| `19` | `81B6C4 / C1C2C4` | `5C8` | `AF1C00` | `1C722A4 / 1870EA4` | `AF1D30 / AF1DD0 / AF3170 / AF68C0` | `.?AVForceShieldView@AreaVisualData@firefall@@` |
| `1B` | `81B702 / C1C302` | `570` | `B0A990` | `1C72868 / 1871468` | `B0AD20 / B0ADB0 / B0CE40 / B120B0` | `.?AVBaseController@Vehicle@firefall@@` |
| `1C` | `81B740 / C1C340` | `1120` | `B12490` | `1C72824 / 1871424` | `B12650 / B127E0 / B14E20 / B18EB0` | `.?AVCombatController@Vehicle@firefall@@` |
| `1D` | `81B77E / C1C37E` | `478` | `B19380` | `1C727E8 / 18713E8` | `B196E0 / B197A0 / B1B630 / B20100` | `.?AVObserverView@Vehicle@firefall@@` |
| `1E` | `81B7BC / C1C3BC` | `10F8` | `B204A0` | `1C727C4 / 18713C4` | `B20660 / B20720 / B22A80 / B26990` | `.?AVCombatView@Vehicle@firefall@@` |
| `1F` | `81B7FA / C1C3FA` | `B8` | `B26D40` | `1C72784 / 1871384` | `B26E50 / B26F20 / B27670 / B27E20` | `.?AVMovementView@Vehicle@firefall@@` |
| `21` | `81B838 / C1C438` | `78` | `AF6AE0` | `1C72254 / 1870E54` | `AF6C40 / AF6CE0 / AF6E50 / AF7260` | `.?AVAIObserverView@Anchor@firefall@@` |
| `23` | `81B873 / C1C473` | `1710` | `B281A0` | `1C72730 / 1871330` | `B285C0 / B286B0 / B2BCF0 / B34910` | `.?AVObserverView@Deployable@firefall@@` |
| `24` | `81B8B1 / C1C4B1` | `48` | `B34FC0` | `1C72700 / 1871300` | `B35130 / B35200 / B354B0 / B35C40` | `.?AVNPCObserverView@Deployable@firefall@@` |
| `25` | `81B8EC / C1C4EC` | `48` | `B35CC0` | `1C726C4 / 18712C4` | `B35DB0 / B35E50 / B36010 / B364C0` | `.?AVHardpointView@Deployable@firefall@@` |
| `27` | `81B927 / C1C527` | `128` | `B37030` | `1C72648 / 1871248` | `B37220 / B37290 / B37AA0 / B397C0` | `.?AVBaseController@Turret@firefall@@` |
| `28` | `81B965 / C1C565` | `D8` | `B39900` | `1C72618 / 1871218` | `B39AA0 / B39B60 / B3A450 / B3BFA0` | `.?AVObserverView@Turret@firefall@@` |

Each constructor calls the shared helper at raw `0xBCAD70`. It stores the
key's low/high DWORDs at receiver offsets `+0x18/+0x1C`, initializes fields
at `+0x08`, `+0x10`, and `+0x24` to zero, copies its first argument to `+0x20`,
and first writes the helper's unnamed vtable pointer at VA `0x1C660B4` to
offset `+0`. The derived constructor then replaces that pointer with the
listed RTTI-backed vtable. The six added COL offsets for selectors
`0x1B..0x21` are all zero, and no secondary vptr stores were observed in
those constructor bodies. The five constructors at selectors `0x23`, `0x24`,
`0x25`, `0x27`, and `0x28` also call this helper; their vtables map through
`.rdata`, their RTTI TypeDescriptors resolve through the PE section table, and
all five COL subobject offsets are zero.

These are the eight dispatch entries for selectors `0x0A..0x11`; the default
rows have no allocator or constructor:

| Selector | Table index | Entry raw | Target VA / raw | Result |
| --- | ---: | --- | --- | --- |
| `0A` | 8 | `81BAC8` | `C1BFE2 / 81B3E2` | `AIObserverView@Character` |
| `0B` | 9 | `81BACC` | `C1C01D / 81B41D` | `CombatView@Character` |
| `0C` | 10 | `81BAD0` | `C1C05B / 81B45B` | `MovementView@Character` |
| `0D` | 11 | `81BAD4` | `C1C099 / 81B499` | `TinyObjectView@Character` |
| `0E` | 12 | `81BAD8` | `C1C0D7 / 81B4D7` | `DynamicProjectileView@Character` |
| `0F` | 13 | `81BADC` | `C1C693 / 81BA93` | shared zero-return path |
| `10` | 14 | `81BAE0` | `C1C115 / 81B515` | `ObserverView@Melding` |
| `11` | 15 | `81BAE4` | `C1C693 / 81BA93` | shared zero-return path |

The bounded continuation for selectors `0x12..0x19` is:

| Selector | Table index | Entry raw | Target VA / raw | Result |
| --- | ---: | --- | --- | --- |
| `12` | 16 | `81BAE8` | `C1C153 / 81B553` | `MeldingBubble::ObserverView` |
| `13` | 17 | `81BAEC` | `C1C693 / 81BA93` | shared zero-return path |
| `14` | 18 | `81BAF0` | `C1C18E / 81B58E` | `AreaVisualData::ObserverView` |
| `15` | 19 | `81BAF4` | `C1C1CC / 81B5CC` | `AreaVisualData::ParticleEffectsView` |
| `16` | 20 | `81BAF8` | `C1C20A / 81B60A` | `AreaVisualData::MapMarkerView` |
| `17` | 21 | `81BAFC` | `C1C248 / 81B648` | `AreaVisualData::TinyObjectView` |
| `18` | 22 | `81BB00` | `C1C286 / 81B686` | `AreaVisualData::LootObjectView` |
| `19` | 23 | `81BB04` | `C1C2C4 / 81B6C4` | `AreaVisualData::ForceShieldView` |

The eight entries for selectors `0x1A..0x21` are:

| Selector | Table index | Entry raw | Target VA / raw | Result |
| --- | ---: | --- | --- | --- |
| `1A` | 24 | `81BB08` | `C1C693 / 81BA93` | shared zero-return path |
| `1B` | 25 | `81BB0C` | `C1C302 / 81B702` | `Vehicle::BaseController` |
| `1C` | 26 | `81BB10` | `C1C340 / 81B740` | `Vehicle::CombatController` |
| `1D` | 27 | `81BB14` | `C1C37E / 81B77E` | `Vehicle::ObserverView` |
| `1E` | 28 | `81BB18` | `C1C3BC / 81B7BC` | `Vehicle::CombatView` |
| `1F` | 29 | `81BB1C` | `C1C3FA / 81B7FA` | `Vehicle::MovementView` |
| `20` | 30 | `81BB20` | `C1C693 / 81BA93` | shared zero-return path |
| `21` | 31 | `81BB24` | `C1C438 / 81B838` | `Anchor::AIObserverView` |

The eight entries for selectors `0x22..0x29` are:

| Selector | Table index | Entry raw | Target VA / raw | Result |
| --- | ---: | --- | --- | --- |
| `22` | 32 | `81BB28` | `C1C693 / 81BA93` | shared zero-return path |
| `23` | 33 | `81BB2C` | `C1C473 / 81B873` | `Deployable::ObserverView` |
| `24` | 34 | `81BB30` | `C1C4B1 / 81B8B1` | `Deployable::NPCObserverView` |
| `25` | 35 | `81BB34` | `C1C4EC / 81B8EC` | `Deployable::HardpointView` |
| `26` | 36 | `81BB38` | `C1C693 / 81BA93` | shared zero-return path |
| `27` | 37 | `81BB3C` | `C1C527 / 81B927` | `Turret::BaseController` |
| `28` | 38 | `81BB40` | `C1C565 / 81B965` | `Turret::ObserverView` |
| `29` | 39 | `81BB44` | `C1C693 / 81BA93` | shared zero-return path |

Selectors `0x1B..0x1F` install five RTTI-named `Vehicle` receiver types;
selector `0x21` installs `Anchor::AIObserverView`. Each constructor calls
`0xBCAD70` and writes the two key DWORDs at receiver `+0x18/+0x1C`; the
constructor's initial helper vptr at VA `0x1C660B4` is replaced by the
primary vtable listed above. Section-aware `.rdata` mapping resolves each
vtable's Complete Object Locator and TypeDescriptor; all six COL subobject
offsets are zero. This bounded snapshot records the installed primary vptr
and does not claim a hierarchy-wide inventory of secondary subobjects.

This family assignment comes from the concrete constructor-installed vtables
and PE-resolved RTTI names, not from treating the low byte as a namespace ID.
The earlier six additions include five RTTI-named `Character` views and one
`Melding::ObserverView`; the current seven include `MeldingBubble::ObserverView`
and six `AreaVisualData` views; the selector `0x1A..0x21` entries add five
`Vehicle` classes and one `Anchor` class. The latest five add three
`Deployable` classes and two `Turret` classes. These are receiver types, not
parsed-message types. This evidence also corrects the provisional “message factory”
interpretation: these objects are registered against QWORD keys, not created
as per-message parser objects.

The receiver's primary slots are reached through the separate compact selector
at message `+0x10`: selector 1 calls `+0x08`; 2 calls `+0x18`; 3 and 4 call
`+0x0C`; 7 and 8 call `+0x04`; and 9 calls `+0x18`. Selectors 5 and 6 share
the direct helper at `0x800300` and do not call one of these primary slots.
The `+0x04` methods for `BaseController`, `NPCController`, `CombatController`,
and `ObserverView` dispatch message IDs from `message+0x10` over respective
observed ranges `0x53..0xC4`, `0x53..0xC4`, `0x56..0xA8`, and `0x5B..0xAB`,
subject to a class-specific condition. For BaseController, NPCController and
CombatController, the condition is the non-null virtual-receiver pointer at
`+0x2C`, not a Boolean state flag; the corresponding ObserverView field is
not classified here. They first forward to an optional nested object at receiver
`+0x10`; the dispatcher tables themselves are not decoded here. In
CombatController, `0x56BC44–0x56BC48` skips the ID dispatch when `+0x2C`
is null. One dispatch block at `0x56BC85–0x56BC8B` reloads that field and
calls its virtual slot `+4`; an intervening helper can affect the reloaded
value, and its concrete type remains unknown. The `+0x04`
methods for `MissionAndMarkerController`,
`LocalEffectsController`, `SpectatorController`, and `EquipmentView` forward
to that optional nested object and conditionally emit the fixed
"this view doesn't have any valid events" message, without a message-ID
argument. These forwarding/logging defaults are not empty stubs and differ
from the dispatchers' invalid-message-ID reporting.

For the newly mapped slots, `Vehicle::BaseController +0x04` handles exactly
message ID `0x5B` when a receiver at `+0x2C` is present; it first forwards to
an optional nested receiver at `+0x10`, and its invalid-ID path calls
`VIBE_LogUnhandledMessageId` with `message+0x10`. The `+0x08` compact-selector
body handler consumes byte data and a length, dispatches byte values through
`0xC1`, and logs values above that bound; individual payload cases remain
unmapped. Its `+0x0C` body handler accepts data and length and may forward to a
nested receiver at `+0x10`, but its large body is not exhaustively mapped. The
`Vehicle::CombatController +0x04` method first forwards to an optional nested
receiver at `+0x10`, then handles message IDs `0x53..0x5A` when a receiver at
`+0x2C` is present; its invalid-ID path calls `VIBE_LogUnhandledMessageId`
with `message+0x10`. `Vehicle::ObserverView`, `CombatView`, and `MovementView`
handle only IDs `0x55`, `0x57`, and `0x56`, respectively. Their invalid IDs
also use the ID-bearing logger; each valid path separately emits
`"received %s"` with `"msg-85"`, `"msg-87"`, or `"msg-86"` and may forward to
a receiver at `+0x2C`. By contrast, `Anchor::AIObserverView` forwards to an
optional nested receiver and may emit the fixed
`"this view doesn't have any valid events"` text through
`VIBE_LogEmitWithArgList`; that log call carries no message ID. The fixed
diagnostic is distinct from an invalid-ID report. These observations describe
the slot code, not message semantics inferred from the class labels.

For the newly mapped `Deployable` and `Turret` receivers, the vtable `+0x04`
targets were read from the installed vtables and traced as actual method bodies.
`Deployable::ObserverView` dispatches only IDs `0x54` and `0x55`, logs
`"received %s"` with `"msg-84"` / `"msg-85"` on those valid paths, and calls
`VIBE_LogUnhandledMessageId` with the supplied ID otherwise.
`Deployable::NPCObserverView` and `Turret::ObserverView` each handle only
`0x53`, using `"msg-83"` on the valid path and the same ID-bearing invalid
logger otherwise. These three methods first forward through an optional
receiver at `+0x10`; when the event receiver at `+0x2C` is present, valid IDs
are forwarded to it. `Deployable::HardpointView` and `Turret::BaseController`
instead forward to the optional `+0x10` receiver and may emit the fixed
`"this view doesn't have any valid events"` diagnostic when `+0x2C` is set;
their method bodies do not inspect a message ID. All five slot `+0x18` methods
store the `dword_1AC4D24` result at receiver `+0x28` and tail-call
`0xBCADF0`. The compact dispatcher routes selectors 1 and 3/4 through slots
`+0x08` and `+0x0C`, respectively; the five receivers' methods at those slots
are mapped by address, while their payload semantics remain outside this
bounded pass.

For selectors `0x0A..0x0C`, the `+0x04` implementations are message-ID
dispatchers: `AIObserverView` handles `0x69`, `CombatView` has a table for
`0x54..0x6C`, and `MovementView` handles `0x6E`; their invalid-ID branches
call `VIBE_LogUnhandledMessageId` with `message+0x10`. The `0x69` and `0x6E`
valid branches separately log `"received %s"` with fixed `"msg-105"` /
`"msg-110"` text, then may forward to an event receiver at `+0x2C`; each also
forwards to a separate optional receiver at `+0x10` before the ID gate.
The new `AreaVisualData::ObserverView`, `ParticleEffectsView`, and
`LootObjectView` `+0x04` methods dispatch only `0x54`, `0x55`, and `0x53`,
respectively; their invalid-ID branches also report `message+0x10` through
`VIBE_LogUnhandledMessageId`, while their valid paths may forward to the
receiver at `+0x2C`. By contrast, the `+0x04` methods for `TinyObjectView`,
`DynamicProjectileView`, `Melding::ObserverView`,
`MeldingBubble::ObserverView`, `AreaVisualData::MapMarkerView`,
`AreaVisualData::TinyObjectView`, and `AreaVisualData::ForceShieldView`
forward to optional nested receivers and conditionally call
`VIBE_LogEmitWithArgList` with the fixed text
`"this view doesn't have any valid events"` without a message-ID argument.
Across the 36 constructing receivers mapped through selector `0x35`, `+0x04`
has nineteen message-ID dispatchers and seventeen forwarding/logging defaults.
The fixed no-events
diagnostics are not invalid-ID reports or empty stubs.

All thirty-six mapped `+0x18` targets are short state-refresh wrappers: they call
the indirect helper at `dword_1AC4D24`, store its result at receiver `+0x28`,
and call `orchestrator_BCADF0`. They ignore payload arguments at this entry
point but are not no-op stubs. The `+0x08` and `+0x0C` targets are compact-selector
body handlers reached with data pointers and lengths; their individual payload
fields remain outside this bounded pass. The
`AIObserverView +0x08` target at `0x58A6E0` has a recovered disassembly
boundary (size `0x394`, ending in `retn 8` at `0x58AA71`); decompilation and
payload semantics remain unresolved. The earlier targets at `0x5536C0` and
`0x5795A0` have a function-boundary limitation, so none are classified
as empty stubs.

The exact table, constructor/vtable/RTTI snapshots, compact-selector call
sites, and original-image fingerprints are kept separately in
`MatrixKeyedReceiverFactoryNativeLayout.cs`,
`MatrixMessageNamespaceRoutingNativeLayout.cs`, and
`StartupBinaryEvidence.cs`. All selectors `0x02..0x35` are now bounded:
36 entries construct RTTI-backed receivers and sixteen table entries share the
zero-return target `0x81BA93` / VA `0xC1C693`.

Each case calls allocator raw `0x12B7FB0` / VA `0x16B8BB0`; its listed
constructor then calls the shared base-key helper raw `0xBCAD70` / VA
`0xFCB970`, which stores the full key at `+0x18/+0x1C`. The final four
constructing cases are:

| Selector | Table entry raw | Case raw / VA | Allocation | Constructor raw / VA | Primary vtable VA / raw | COL VA / raw | TypeDescriptor VA / raw | RTTI |
| --- | --- | --- | ---: | --- | --- | --- | --- | --- |
| `2D` | `81BB54` | `81B9A3 / C1C5A3` | `100` | `AF7300 / EF7F00` | `1C72278 / 1870E78` | `1CCA910 / 18C9510` | `1E29EC0 / 1A282C0` | `.?AVObserverView@Outpost@firefall@@` |
| `30` | `81BB60` | `81B9E1 / C1C5E1` | `11A0` | `B3C0F0 / F3CCF0` | `1C725E4 / 18711E4` | `1CCBA18 / 18CA618` | `1E2A3F0 / 1A287F0` | `.?AVObserverView@ResourceNode@firefall@@` |
| `33` | `81BB6C` | `81BA1F / C1C61F` | `1690` | `AFC100 / EFCD00` | `1C721E0 / 1870DE0` | `1CCA8A0 / 18C94A0` | `1E29EEC / 1A282EC` | `.?AVObserverView@CarryableObject@firefall@@` |
| `35` | `81BB74` | `81BA59 / C1C659` | `758` | `B43B10 / F44710` | `1C72574 / 1871174` | `1CCBA04 / 18CA604` | `1E2A3B4 / 1A287B4` | `.?AVLootObjectView@LootStoreExtension@firefall@@` |

Each derived constructor calls the shared base-key helper `0xBCAD70` before
installing its primary vtable. Text methods use raw+`0x400C00` for VA
conversion; vtable and RTTI addresses use the original PE `.rdata` section map.
The COL subobject offset is zero for each. The four `+0x04` methods are at raw
`AF7420`, `B3C320`, `AFC430`, and `B43CC0`: the first three forward through an
optional receiver at `+0x10` and conditionally emit the fixed
`"this view doesn't have any valid events"` diagnostic, without consuming a
message ID. The `0x35` method accepts exactly message ID `0x53`; invalid IDs
call `VIBE_LogUnhandledMessageId` with the value at `message+0x10`, while the
valid route may log `"received %s"` with `"msg-83"` and forward to a nested
receiver at `+0x2C`.

For these four receivers the `+0x08/+0x0C/+0x18` raw targets are, respectively,
`AF74C0/AF8DC0/AFBBF0`, `B3C3C0/B3EAB0/B43640`,
`AFC4D0/AFF670/B070E0`, and `B43D80/B44AD0/B47330`. The `+0x08/+0x0C`
targets receive compact-body data pointers and lengths; their payload fields
and consumer tails remain unresolved. Each `+0x18` target stores the
`dword_1AC4D24` result at receiver `+0x28` and calls `0xBCADF0`.

The following matrix is the complete 52-entry table summary. A zero-return
entry targets `0x81BA93`; every other selector constructs the RTTI type shown.

| Selector | Factory result | Selector | Factory result | Selector | Factory result | Selector | Factory result |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `02` | `Character::BaseController` | `03` | `Character::NPCController` | `04` | `Character::MissionAndMarkerController` | `05` | `Character::CombatController` |
| `06` | `Character::LocalEffectsController` | `07` | `Character::SpectatorController` | `08` | `Character::ObserverView` | `09` | `Character::EquipmentView` |
| `0A` | `Character::AIObserverView` | `0B` | `Character::CombatView` | `0C` | `Character::MovementView` | `0D` | `Character::TinyObjectView` |
| `0E` | `Character::DynamicProjectileView` | `0F` | zero | `10` | `Melding::ObserverView` | `11` | zero |
| `12` | `MeldingBubble::ObserverView` | `13` | zero | `14` | `AreaVisualData::ObserverView` | `15` | `AreaVisualData::ParticleEffectsView` |
| `16` | `AreaVisualData::MapMarkerView` | `17` | `AreaVisualData::TinyObjectView` | `18` | `AreaVisualData::LootObjectView` | `19` | `AreaVisualData::ForceShieldView` |
| `1A` | zero | `1B` | `Vehicle::BaseController` | `1C` | `Vehicle::CombatController` | `1D` | `Vehicle::ObserverView` |
| `1E` | `Vehicle::CombatView` | `1F` | `Vehicle::MovementView` | `20` | zero | `21` | `Anchor::AIObserverView` |
| `22` | zero | `23` | `Deployable::ObserverView` | `24` | `Deployable::NPCObserverView` | `25` | `Deployable::HardpointView` |
| `26` | zero | `27` | `Turret::BaseController` | `28` | `Turret::ObserverView` | `29` | zero |
| `2A` | zero | `2B` | zero | `2C` | zero | `2D` | `Outpost::ObserverView` |
| `2E` | zero | `2F` | zero | `30` | `ResourceNode::ObserverView` | `31` | zero |
| `32` | zero | `33` | `CarryableObject::ObserverView` | `34` | zero | `35` | `LootStoreExtension::LootObjectView` |

The `0xBD7060` fan-out is a separate conditional side path: `0x7FDC60` reaches
it when the message predicate at `message+0x18` returns zero and context
`+0xB0` is non-null; its selector is `3` for a zero callback argument and `2`
otherwise. `0xBD7060` serializes the message QWORD and message data into an
output stream in this order: raw eight bytes from message `+0x18/+0x1C`, a
compact positive UInt16 encoding of message `+0x10`, then the message vtable's
slot-`+0` serialization. It then passes the selector separately to
`0xBD7460`. The latter stores that selector in the recipient callback's local
header at `0xBD7482`; it is not serialized into the stream. That function
iterates 32-bit recipient pointers in its owner's vector `[+0x2C,+0x30)`
(capacity at `+0x34`), stepping four bytes at a time. For each item it
performs an indirect `__thiscall` through vtable slot `+0x0C`, passing the
output-buffer pointer separately from an eight-byte local header: DWORD
`owner[+0x20]` at header `+0`, WORD output length at `+4`, selector byte at
`+6`, and zero byte at `+7`. The length is narrowed to WORD when the header
is populated. The exact concrete type of every vector entry is not established.

A representative registration path is visible at raw `0x7FE1C0`: it lazily
allocates a `0x48`-byte state object, calls `0xBD6E10`, appends a recipient
pointer to the state's `+0x2C` vector with `0xBD8C90`, then calls the
recipient's vtable slot `+4`. The constructor copies the caller's pair at
`this+0x0C` to state `+0x18/+0x1C`, stores its QWORD argument at `+0x08/+0x0C`,
and zeroes vector fields `+0x2C/+0x30/+0x34`. A concrete recipient on this
observed insertion path is `nl::DefaultReplayWriter`: `0x7FE360` constructs it
at `0xBD7EA0`, whose final vtable VA `0x1C73ADC` has matching RTTI; its slot
`+0x0C` resolves to VA `0xFD9010` / raw `0xBD8410`. That method checks the
record/input lengths through `0x12A0660` and returns a Boolean. This is a
representative recipient of the observed `0x7FE1C0` insertion path, not proof
that every `0xBD7460` vector or the `0x7FDC60` context's `+0xB0` state uses
that class: no direct call from `0x7FDC60` to `0x7FE1C0` was found, and the
shared `+0xB0` offset alone does not establish object identity.

The following replay-path checks through the `0x493880` caller use the pinned
active `FirefallClient.exe` (40,197,848 bytes, SHA-256
`97362d668ff64778193a64759265e4ae90842043c4a15b627df9902fd9135445`),
not the separate historical `.original` sample cited below. They do not
establish that the two files are identical.

The writer
returned by `0xBD7EA0` is stored at enclosing object `+0xB4` and
passed as the first argument of `0x7FE1C0` (`0x7FE4D2–0x7FE50A`,
`0x7FE569–0x7FE56F`). The latter appends that argument, then calls its
slot `+4` with the selected state pointer and does not test the result
(`0x7FE29A–0x7FE2BB`). The writer file-image slot `+4` selects `0xBD8260`,
which accepts that pointer as a 24-byte write source on a conditional path.
This is a candidate dispatch, not evidence of live vptr selection or I/O.
Before the replacement, `0x7FE466–0x7FE473` passes a nonnull current
`+0xB4` value to `0x7FE2D0`. Following the allocation and optional
constructor call, `0x7FE4E1–0x7FE504` diagnoses a nonnull candidate equal
to the field but continues if the diagnostic returns. It then reloads the
field, stores the candidate even when zero, and calls the reloaded old
pointer's slot `+0` with argument 1 if nonnull (`0x7FE504–0x7FE518`).
The prior helper and diagnostic may affect state; actual aliasing, virtual
target, and ownership effects remain unknown.
For a selected writer slot `+0xC`, `0xBD8410` first passes the header
pointer and length eight to `0x12A0660`, requiring a return of eight; it then
passes the payload pointer and zero-extended WORD at header `+4`, returning
true only if the second return equals that WORD (`0xBD8416–0xBD8460`).
The fan-out `0xBD7460` does not test recipient return values and returns true
after iterating if its payload pointer and length inputs are nonzero
(`0xBD746C–0xBD74D2`), assuming calls return normally. These are conditional
static dispatch paths, not proof of complete writes or delivery.
Before writer construction, `0x7FE360` initializes a stack object at
`[ebp-0x198]` with file-image vtable VA `0x1C80CC4` and zero fields
`+4/+8`; an output object at `[ebp-0x1B8]` stores its address at `+0x1C`.
The output object is passed to `0x7FD4D0`, then to `0x12ED900`
(`0x7FE3D5–0x7FE461`). The former calls `0x12EE6E0` on the output object,
including at `0x7FD50D`. If `0x12ED900` reaches its virtual call with that
backing pointer and its file-image vptr unchanged, slot `+0x1C` selects
`0x12CBAC0`, forwarding to `0x12CBCB0`, which can replace backing fields
`+4/+8` (`0x12ED907–0x12ED92B`, `0x12CBE07–0x12CBE15`; vtable raw
`0x187F8C4`). The initial zeros therefore do not establish the pair later
supplied to the writer; actual dispatch, conditions and values remain unknown.
If `0x12EE6E0` receives a request larger than output `+0xC`, it calls output
slot `+0x10` with the difference (`0x12EE705–0x12EE718`). The initial
output vtable's file-image slot selects `0x12ED9B0`, which, subject to its
limit check, invokes the backing object's slot `+0x1C` and then directly
calls `0x12CBCB0` on that backing object (`0x12ED9D5–0x12EDA18`; output
vtable raw `0x187FD44`). Reaching those operations and retaining the
initial pointer and vptr through intervening calls remain conditional.
Separate state routine `0xBD6F90` records its argument at `+0x20` and,
when `+0x10` is nonzero and the sign bit of the wrapped difference
`+0x20 - +0x24` is clear, iterates the `+0x2C/+0x30` vector and calls
each recipient's slot `+8` with `+0x24` (`0xBD6F9C–0xBD6FE7`). It then
adds `+0x10` to `+0x24` and can repeat (`0xBD6FF8–0xBD7004`). If that
state is the registered state and a retained recipient is the writer with
its file-image vptr, slot `+8` selects `0xBD8380`. State identity, live
vptr selection, loop termination and successful I/O remain unobserved.
Direct caller `0x7FF3C0` checks receiver `+0xB0` and, if non-null, passes
it as `ECX` to `0xBD6F90` with the low result of `0x159DD10`
(`0x7FFB57–0x7FFB7D`). This establishes a conditional receiver path but
does not by itself prove it is the same instance registered by `0x7FE1C0`.
After the index loop exits, `0xBD6F90` takes a fresh snapshot of vector
begin/end and calls each recipient's slot `+0x10` with the original
argument, without checking return values, then returns `AL=1` if all calls
return normally (`0xBD7006–0xBD7041`). The writer file-image slot
`+0x10` selects raw `0xBD8470`, a `ret 4` stub (slot raw `0x18726EC`);
live dispatch and any callback effects on the vector remain unknown.
Another direct registration caller, `0x7FE670`, constructs an object with
`0xBE0340`, stores it at receiver `+0xB8`, then passes that field as the
recipient to `0x7FE1C0` (`0x7FE7F9–0x7FE889`, `0x7FE915–0x7FE923`).
That constructor installs vtable VA `0x1C73CE0` (`0xBE0384`); file-image
slots `+8` and `+0x10` select raw `0xBE0600` and `0xBE0A80`
(table raw `0x18728E0`). The state used by `0x7FF3C0`, recipient lifetime,
and live vptr selection are not established by this registration alone.
At `0xBE0600`, the slot-`+8` candidate reads the DWORD pair at recipient
`+0xC0/+0xC4`, passes it with `1000` to `0x159DD10`, and uses the
stack argument and that result in a second helper call before writing a
new pair to `+0xC0/+0xC4` (`0xBE0630–0xBE0675`). Units and live
dispatch remain unknown. It then calls recipient `+4`'s slot `+8` with the
original argument and the address of recipient `+0xEC`; after preparing a
local output object, it calls recipient `+4`'s slot `+0xC`, then `0xBE0FF0`,
and normally returns `AL=1` (`0xBE06DB–0xBE06E8`, `0xBE0812–0xBE089B`).
Indirect effects, acceptance and delivery are not established.
`0xBE0FF0` first requires recipient `+4` and a nonzero return from its
argument's slot `+0xC`. It then snapshots recipient `+0xE0/+0xE4` and
calls recipient `+4`'s slot `+0x10` with that argument and each
40-byte-spaced entry until pointer equality (`0xBE0FF6–0xBE1037`).
The helper does not itself write recipient fields; callback effects and
termination with live bounds remain unknown.
At `0xBE0A80`, the slot-`+0x10` candidate compares the wrapped difference
between a `0x1AC4D24` call's result and recipient `+0xAC` against `+0xA8`.
On the qualifying path it processes entries between `+8/+0xC` in 16-byte
steps, conditionally iterates `+0xE0/+0xE4` in 40-byte steps, invokes
indirect callbacks, then sets `+0xC` to `+8` (`0xBE0AAD–0xBE0B72`).
Callback behavior, field semantics and live execution remain unknown.
In the representative construction route, `0x7FE670` stores the object
returned by `0xBE1620` at receiver `+0xBC`, then supplies it to `0xBE0340`,
which stores it at the recipient's `+4` (`0x7FE7AC–0x7FE851`,
`0xBE036A–0xBE037C`). The nested object's initial vtable VA `0x1C73C98`
has file-image slots `+8` and `+0xC` selecting `ret 8` and `ret 4` stubs
at raw `0xBE1850` and `0xBE1860`; slot `+0x10` selects `0xBE1870`
(table raw `0x1872898`). The latter tests nested `+0xC`, returning if
null or tail-jumping to `0xBED2E0` otherwise (`0xBE1873–0xBE1881`).
These selections require retained live vptrs and object identity.
`0xBE1620` requests `0xA0` bytes and, when allocation returns non-null,
calls `0xBEC2E0`; it stores the result, or zero on the null allocation
branch, at nested `+0xC` after a separate call to `0xBBD730`
(`0xBE1679–0xBE16B3`). On the candidate forwarded path, `0xBED2E0`
proceeds beyond its state gate only for receiver `+0x54` equal to 1 or 2
and a nonzero return from its first argument's slot `+0xC`. It then
requests `0x30` bytes, conditionally copies fields from the second argument,
and passes the constructed pointer to `0x12CE310` with receiver `+0x20`
as `ECX` (`0xBED341–0xBED408`). If allocation returns null, subsequent
instructions still address through that null-derived pointer; diagnostic,
allocator and live execution effects are unobserved.
After storing nested `+0xC`, `0xBE1620` checks a non-null core's `+0x54`;
nonzero invokes a diagnostic and, if it returns, the core receives the
address of nested `+8` at core `+0x40`. The method then reloads nested
`+0xC`, passes its own argument twice to `0xBEC830` when non-null, and
logs on a null core or an `AL=0` result. If calls return, it returns the
nested receiver either way (`0xBE16B3–0xBE1718`). Diagnostic effects,
actual state and success are not established.
`0xBEC2E0` initializes its `+0x20` subobject via `0x12CE210` and sets
`+0x54` to zero (`0xBEC321–0xBEC365`); later calls can affect that state,
so initialization does not establish its value at the forwarding gate.
The called `0x12CE310` atomically increments destination `+0x10`, calls
`0x12CDE60`, and uses a `lock cmpxchg8b` retry on destination `+8`
before storing the supplied pointer into a selected node
(`0x12CE327–0x12CE3E5`). The caller has no null guard before stores through
the helper result (`0x12CE339–0x12CE359`), but `0x12CDE60` itself retries
when its pop returns zero and normally returns only a nonzero result
(`0x12CDE65–0x12CDEBA`). Refill failure, non-returning calls, concurrent
effects and live reachability remain unknown.
`0x12CE210` clears receiver `+0x10`, conditionally calls `0xBBFAC0` when
the global at VA `0x1E003BC` is zero, reloads that global, and calls
`0x12CDE60` (`0x12CE213–0x12CE252`). Its subsequent null-result branch
stores zero to receiver `+0/+8`; a nonzero result is first cleared for
eight bytes and stored to those fields. Both paths clear `+4/+0xC` and
return the receiver (`0x12CE257–0x12CE27C`). The callee's retry loop
means the null-result branch is not established as reachable on a normal
return. In `0x12CDE60`, a nonzero pop is followed by atomic increment of
receiver `+0x10` and unsigned division by receiver `+0x18`, without a
local zero-divisor check (`0x12CDE84–0x12CDE99`); actual divisor values
and effects of other calls are unobserved.
Refill routine `0x12CE0F0` computes a wrapped 32-bit request from
`(receiver[+0x14] + receiver[+0x1C]) * receiver[+0x20] +
receiver[+0x18] + 3` and calls `0x12C8A20` (`0x12CE105–0x12CE119`).
If that call returns zero, a diagnostic path precedes the common call to
`0x12CDA60` with receiver `+8` and the allocation result, including zero
(`0x12CE11E–0x12CE165`). If those calls return, the routine divides an
address derived from the result by `+0x18` and iterates up to `+0x20`,
passing derived entries to `0x12CDA60` (`0x12CE16A–0x12CE1F3`).
The caller ignores the refill return and retries its pop. Allocation,
diagnostic and push-helper effects, divisor values and live outcomes are
unknown.
`0x12CDA60` tests its node argument and calls a diagnostic for zero. If
the diagnostic returns, the common path reads the receiver's first two
DWORDs, stores the sampled low DWORD through the node pointer and
attempts a `lock cmpxchg8b` on the receiver, retrying on a mismatch
(`0x12CDA69–0x12CDACB`). Thus a zero allocator result passed by the
refill path can reach an attempted store to address zero, conditional on
the preceding calls returning and the earlier receiver reads completing.
No actual fault or runtime reachability is established.
`0xBEC830` compares core `+0x54` with zero and takes a diagnostic path
for a nonzero value, not an immediate return (`0xBEC880–0xBEC89A`).
On reaching its common setup continuation it writes `1` to `+0x54`; a
zero return from the `+0x3C` object's slot `+4` leads to a direct write
of `3` and an `AL=0` return (`0xBECD6D–0xBECDC7`). A separate indirect
call at `0xBECE96` returning nonzero, followed by an error value other
than `0x3E5`, also leads to `+0x54 = 3` and `AL=0`
(`0xBECE96–0xBECF09`). The other branch reaches `AL=1` after another
call (`0xBECF0B–0xBECF2B`); intervening calls may affect state, so its
final live value remains unknown.
Separate wrapper constructor `0xBE1040` stores a conditional `0xBEC2E0`
result at its own `+0xC`, calls `0xBEC830` with that pointer and two
zero arguments, and, on nonzero `AL`, reloads `+0xC` for a call to
`0xBECF50` (`0xBE1099–0xBE10D3`, `0xBE1112–0xBE113E`). In
`0xBECF50`, a nonzero result from `0xBCCA60`, a nonzero input WORD and
receiver `+0x54 == 1` lead to a call to `0xBE35D0`. If its `AL` is
nonzero and `0x483640` returns, the routine writes `2` to receiver
`+0x54` and returns `AL=1` (`0xBECF78–0xBECF99`,
`0xBECFED–0xBECFFA`, `0xBED05D–0xBED083`). This establishes a
conditional state-2 path for that wrapper, not identity with the
separately constructed `0xBE1620` recipient or live dispatch.
A byte-wise search of the complete active file found no occurrence of the
little-endian DWORD for `0xBECF50`'s PE VA `0xFEDB50`; this does not
exclude computed addresses, other encodings or runtime-generated pointers.
The `0xBE11D0` teardown routine conditionally passes its `+0xC` field
to `0xBED1C0` (`0xBE120D–0xBE1214`). After an intervening call,
`0xBED1C0` reads core `+0x54`, clears `+0x40`, and uses a four-entry
file-image jump table: values 1 and 2 select the path that writes 4 to
`+0x54` and calls `0xBED0F0` (`0xBED20B–0xBED24A`; table raw
`0xBED2C8`). Values 0 and 3 select separate paths writing 5. Callee
effects, actual state and receiver identity at runtime remain unknown.
In `0xBED0F0`, a nonzero byte at receiver `+0x81` skips its indirect
call. Otherwise it sets that byte to 1, then calls the object at `+0x3C`
through slot `+8`, passing the receiver and address of `+0x44`
(`0xBED135–0xBED16F`). A null `+0x3C` takes a diagnostic path but still
reaches a dereference if that call returns. After the indirect call, a
`+0x44` value other than `-1` takes another diagnostic path
(`0xBED172–0xBED18E`). The indirect target, diagnostic effects and actual
close or later state transition remain unobserved.
In pump `0xBEDAA0`, an unchanged queue snapshot whose first DWORD is zero
branches to a return based on whether state differs from 5; it does not
perform the state-5 store. Otherwise the routine calls `0x12CE400`;
zero retries, values at least `0x10` take a separate path, and value 2
calls `0xBED0F0` and returns (`0xBEDAC0–0xBEDB07`,
`0xBEDB90–0xBEDBAB`, `0xBEDC84–0xBEDC93`). For a returned value 1,
state 4 reaches `+0x54 = 5` and a call to `0xBEC5B0`; other nonzero
values below `0x10` besides 2 take a diagnostic first
(`0xBEDBAC–0xBEDC20`). A separate handle diagnostic can also precede
the state check. All continuation claims assume intervening calls return;
live queue values and completion delivery remain unknown.
`0xBED590` checks receiver `+0x44` and byte `+0x80`, taking diagnostic
paths for values other than `-1` and zero respectively; if those calls
return, both paths converge on a call to `0x12CE310` with receiver `+8`
and argument `1`, after setting `+0x80` to 1 (`0xBED593–0xBED5E8`).
The file-image vtable at VA `0x1C73D78` selects `0xBED590` at slot
`+0x1C` and `0xBEDAA0` at slot `+0x14` (raw slot addresses `0x1872994`
and `0x187298C`). This is a candidate producer/pump association; live
vptr selection, publication and consumption of the token remain unknown.
The same file-image vtable's slot `+0x20` selects `0xBED5F0`
(raw slot `0x1872998`). That routine branches around additional calls
when its argument is zero; if the calls on the nonzero branch return,
both paths call `0x12CE310` with value 2 and receiver `+8`
(`0xBED619–0xBED66D`). The pump's value-2 branch calls `0xBED0F0`.
Same-instance dispatch and token delivery remain conditional.
The token producers and pump pass receiver `+8` to their queue helpers.
In `0x12CE310`, the count increment and tail-pair CAS precede stores of
the argument and new-node pointer to the old tail (`0x12CE327–0x12CE32A`,
`0x12CE3A5–0x12CE3ED`). In `0x12CE400`, a stable null link returns
zero; a successful head-pair CAS precedes a count decrement, reading the
old head's `+4`, and recycling that head (`0x12CE410–0x12CE49C`).
These instructions support compatible publication and consumption paths,
not proof that the same live queue publishes or returns a particular item.
In its subsequent 40-byte entry pass, `0xBE0A80` tests entry `+0x24` for
nonzero and compares the wrapped difference between a captured
`0x1AC4D24` result and entry `+0x20` against three times entry `+0x24`,
using an unsigned `jbe` (`0xBE0B75–0xBE0BCE`). When the comparison permits
removal, it copies selected fields from the final entry into the current
entry and subtracts `0x28` from the end pointer before rechecking the
current index (`0xBE0C60–0xBE0CE6`). The field meanings and actual
reachable values are unknown.
The state constructor `0xBD6E10` directly sets its first five DWORDs:
zero at `+0`, a zero-extended WORD from the supplied pair at `+4`,
two constructor arguments at `+8/+0xC`, and another argument at `+0x10`
(`0xBD6E95–0xBD6EAD`). It does not directly store state `+0x14` in its
body; allocator and intervening effects are not characterized. Thus the
contents of the full 24-byte candidate write source remain unobserved.
On the `0x493880` call path, if owner byte `+0x918` is nonzero, the
caller loads owner `+0x930/+0x934` as two arguments and calls `0x7FE360`
with owner `+0x910` as receiver (`0x49388C–0x4938D7`). If the state is
newly constructed along the representative route, those two arguments
reach state `+8/+0xC`; the pair copied to state `+0x18/+0x1C` instead
comes from the receiver's `+0xC/+0x10`
(`0x7FE561–0x7FE56F`, `0x7FE217–0x7FE227`, `0xBD6E38–0xBD6E52`).
Existing-state reuse, intervening calls and live values remain unknown.
If `+0x910` is zero, the caller diagnoses it but reloads the receiver and
still calls `0x7FE360` if the diagnostic returns. The arguments were loaded
before the diagnostic; the receiver is loaded afterward. The callee reads
`[receiver+4]` at `0x7FE390`, so an unchanged zero receiver reaches a read
at address 4. Diagnostic effects, memory accessibility and runtime outcome
are unknown.
The `context+8` route to `0x81BB90` remains separate; its concrete
`tfGameProtocolHandler` recipient and selector-`0x53` slot mapping below do
not identify the fan-out recipient type or message namespace.

The concrete `tfGameProtocolHandler` has primary vtable VA `0x1C71EC0`, with
COL VA `0x1CCA404` and object offset zero. Its RTTI hierarchy contains
`tfGameProtocolHandler` and `MessageHandler` base descriptors, both at
subobject offset zero; no secondary vtable group was observed for this class.
On the conditional `0x81BB90` path, selector `0x53` indexes slot `+0xD0`,
target VA `0xECB180` / raw `0xACA580`. That method reads `message+0x34`.
Consequently, a `Vehicle::AbilityActivated` object of allocated size `0x30`
would have an apparent extent mismatch if it reached this slot. As noted
above, an unchanged route-3 key takes the callback's `0x800420` branch rather
than its direct `0x81BB90` call; downstream forwarding is unknown. This
extent conflict remains hypothetical, not a claim that the parser routes
Vehicle messages to that method.

The historical factory and routing observations were recorded against the
original executable (`FirefallClient.exe.original`, 40,197,848 bytes,
SHA-256 `E0E8448393AC1CE05BE73E06F62DD70E3EFF3404CC2E7AAF3F04C79DEC0DE235`)
read directly in that earlier work; it has not been independently checked in
the current audit. For both sets of checks, `.text` VAs are raw offsets plus
`0x400C00`, and `.rdata` references use the applicable PE section table.
No native execution, IDB edits, or sample edits were performed in the current
audit. These observations do not repair or reinterpret the already-recorded
field/extent conflicts.
