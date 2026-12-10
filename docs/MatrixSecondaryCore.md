# Matrix secondary selectors: core entries

### Secondary-selector entries `0x20..0x7A`

This is the separate second table used by the leading-byte-zero and
`0xF0..0xFF` path in `0x81CC50`. Its index is `selector - 0x20`, with accepted
selectors `0x20..0x7A`, and the DWORD table is at VA `0xC22630` (raw file
offset `0x821A30`). It is distinct from the keyed-receiver factory's selector
range `0x02..0x35` and route0's nested Character selectors `0x53..0x7A`.
Secondary selectors `0x53..0x7A` overlap route0's Character selector values
numerically, but belong to separate tables and dispatch paths. In particular,
secondary selectors `0x78..0x7A` below are `VendorProductsResponse`,
`VendorPurchaseResponse`, and `ConductorGlobalAnnouncement`; they are not
route0's `OpenMovieDialog`, `PrivateDialog`, and `PublicDialog` cases.
The original PE confirms `.text` raw offsets map to VA with `+0x400C00`;
`.rdata` vtable/COL locations map with `+0x401400`, while `.data` TypeDescriptor
locations map with `+0x401C00`. Vtable names below were resolved through their
MSVC complete-object locators, not by treating VAs as raw offsets.
Selectors outside `0x20..0x7A` reach the shared zero-return block at raw
`0x8217D9`.

| Selector | Table index | Target VA / raw | Alloc size | Constructor (raw) | Vtable VA / RTTI | Body reader (raw) |
| ---: | ---: | ---: | ---: | ---: | --- | ---: |
| `0x20` | 0 | `0xC1FFBB` / `0x81F3BB` | `0x38` | `0x813400` | `0x1C6E258` / `EncounterToUIMessage` | `0x853B10` |
| `0x21` | 1 | `0xC20023` / `0x81F423` | `0x50` | `0x813630` | `0x1C6E288` / `VotekickInitiated` | `0x853A20` |
| `0x22` | 2 | `0xC2008B` / `0x81F48B` | `0x40` | `0x8138A0` | `0x1C6E278` / `VotekickResponded` | `0x8538D0` |
| `0x23` | 3 | `0xC200F3` / `0x81F4F3` | `0x30` | `0x813AF0` | `0x1C6E228` / `ScoreBoardEnable` | `0x356CF0` |
| `0x24` | 4 | `0xC2015D` / `0x81F55D` | `0x40` | `0x813BA0` | `0x1C6E248` / `ScoreBoardInit` | `0x853720` |
| `0x25` | 5 | `0xC201C5` / `0x81F5C5` | `0x30` | `0x813EA0` | `0x1C6E238` / `ScoreBoardSetWinner` | `0x337180` |
| `0x26` | 6 | `0xC2022F` / `0x81F62F` | `0x28` | `0x813F50` | `0x1C6E1F8` / `ScoreBoardClear` | none |
| `0x27` | 7 | `0xC20283` / `0x81F683` | `0x58` | `0x813FC0` | `0x1C6E218` / `ScoreBoardAddPlayer` | `0x851490` |
| `0x28` | 8 | `0xC202EB` / `0x81F6EB` | `0x30` | `0x814170` | `0x1C6E208` / `ScoreBoardRemovePlayer` | `0x356F80` |
| `0x29` | 9 | `0xC20356` / `0x81F756` | `0x48` | `0x814230` | `0x1C6E1D8` / `ScoreBoardUpdatePlayerStats` | `0x851410` |
| `0x2A` | 10 | `0xC203BE` / `0x81F7BE` | `0x40` | `0x814390` | `0x1C6E1E8` / `ScoreBoardUpdatePlayerStatsFromStats` | `0x851370` |
| `0x2B` | 11 | `0xC20426` / `0x81F826` | `0x48` | `0x814500` | `0x1C6E1B8` / `ScoreBoardUpdatePlayerStatus` | `0x8506B0` |
| `0x2C` | 12 | `0xC2048E` / `0x81F88E` | `0x38` | `0x8145F0` | `0x1C6E1A8` / `MatchLoadingState` | `0x356CF0`, `0x8503E0` |
| `0x2D` | 13 | `0xC20502` / `0x81F902` | `0x30` | `0x814780` | `0x1C6E1C8` / `MatchEndAck` | `0x356F80` (shared continuation) |
| `0x2E` | 14 | `0xC2054A` / `0x81F94A` | `0x40` | `0x814840` | `0x1C6E188` / `ServerProfiler_SendNames` | `0x34E700` twice |
| `0x2F` | 15 | `0xC205BE` / `0x81F9BE` | `0x38` | `0x8149D0` | `0x1C6E178` / `ServerProfiler_SendFrame` | `0x34D6D0` |
| `0x30` | 16 | `0xC20628` / `0x81FA28` | `0x48` | `0x814B50` | `0x1C6E198` / `TempConsoleMessage` | `0x84F7F0` |
| `0x31` | 17 | `0xC20690` / `0x81FA90` | `0x28` | `0x814EF0` | `0x1C6E148` / `ReloadStaticData` | none |
| `0x32` | 18 | `0xC206E4` / `0x81FAE4` | `0x30` | `0x814F60` | `0x1C6E138` / `EncDebugChatMessage` | `0x12EE010` |
| `0x33` | 19 | `0xC2074E` / `0x81FB4E` | `0x30` | `0x8150F0` | `0x1C6E168` / `SendRadioMessage` | `0x84F650` |
| `0x34` | 20 | `0xC207B6` / `0x81FBB6` | `0x30` | `0x8151B0` | `0x1C6E158` / `NpcBehaviorInfo` | `0x12EE010` (shared with `0x32`) |
| `0x35` | 21 | `0xC207FE` / `0x81FBFE` | `0x38` | `0x815340` | `0x1C6E108` / `NpcMonitoringLog` | `0x84F550` |
| `0x36` | 22 | `0xC20866` / `0x81FC66` | `0x48` | `0x815560` | `0x1C6E128` / `NpcNavigationInfo` | `0x84F490` |
| `0x37` | 23 | `0xC208CE` / `0x81FCCE` | `0x40` | `0x815730` | `0x1C6E118` / `NpcHostilityDebugInfo` | `0x84E200` |
| `0x38` | 24 | `0xC20936` / `0x81FD36` | `0x48` | `0x815890` | `0x1C6E0D8` / `NpcPositionalDebugInfo` | `0x84D830` |
| `0x39` | 25 | `0xC2099E` / `0x81FD9E` | `0x40` | `0x815A80` | `0x1C6E0F8` / `NpcShapeDebugInfo` | `0x84C960` |
| `0x3A` | 26 | `0xC20A06` / `0x81FE06` | `0x50` | `0x815C70` | `0x1C6E0E8` / `NpcVoxelInfo` | `0x84BC10` |
| `0x3B` | 27 | `0xC20A6E` / `0x81FE6E` | `0x38` | `0x815E40` | `0x1C6E0B8` / `DebugDrawInfo` | `0x609E50` |
| `0x3C` | 28 | `0xC20AD8` / `0x81FED8` | `0x30` | `0x815F90` | `0x1C6E0A8` / `NpcDevCmdResponse` | `0x12EE010` twice |
| `0x3D` | 29 | `0xC20B4C` / `0x81FF4C` | `0x60` | `0x8161A0` | `0x1C6E0C8` / `DevRequestObjectPositions` | `0x84BA20` |
| `0x3E` | 30 | `0xC20BB4` / `0x81FFB4` | `0x38` | `0x8163A0` | `0x1C6E088` / `DevRequestSpawnTables` | `0x84B470` |
| `0x3F` | 31 | `0xC20C1E` / `0x82001E` | `0x38` | `0x8164E0` | `0x1C6E078` / `DevRequestResourceNodeDebug` | `0x84E230` |
| `0x40` | 32 | `0xC20C88` / `0x820088` | `0x48` | `0x816630` | `0x1C6E098` / `MissionObjectiveUpdated` | `0x84A7F0` |
| `0x41` | 33 | `0xC20CF0` / `0x8200F0` | `0x38` | `0x816880` | `0x1C6E048` / `MissionStatusChanged` | `0x84A640` |
| `0x42` | 34 | `0xC20D58` / `0x820158` | `0x30` | `0x816960` | `0x1C6E038` / `MissionReturnToChanged` | `0x84A520` |
| `0x43` | 35 | `0xC20DC0` / `0x8201C0` | `0x40` | `0x816A20` | `0x1C6E068` / `MissionsAvailable` | `0x84A480` |
| `0x44` | 36 | `0xC20E28` / `0x820228` | `0x30` | `0x816B80` | `0x1C6E058` / `MissionActivationAck` | `0x849AB0` |
| `0x45` | 37 | `0xC20E90` / `0x820290` | `0x30` | `0x816C40` | `0x1C6E008` / `BountyStatusChanged` | `0x8499F0` |
| `0x46` | 38 | `0xC20EF8` / `0x8202F8` | `0x30` | `0x816D00` | `0x1C6E028` / `BountyAbortAck` | `0x8498D0` |
| `0x47` | 39 | `0xC20F60` / `0x820360` | `0x50` | `0x816DC0` | `0x1C6E018` / `BountyActivationAck` | `0x849790` |
| `0x48` | 40 | `0xC20FC8` / `0x8203C8` | `0x40` | `0x816FC0` | `0x1C6DFD8` / `BountyListActiveAck` | `0x849760` |
| `0x49` | 41 | `0xC21030` / `0x820430` | `0x40` | `0x817120` | `0x1C6DFF8` / `BountyListActiveDetailsAck` | `0x8496A0` |
| `0x4A` | 42 | `0xC21098` / `0x820498` | `0x40` | `0x817260` | `0x1C6DFE8` / `BountyListAvailableAck` | `0x849600` |
| `0x4B` | 43 | `0xC21100` / `0x820500` | `0x30` | `0x8173A0` | `0x1C6DFB8` / `BountyClearAck` | `0x849560` |
| `0x4C` | 44 | `0xC21168` / `0x820568` | `0x30` | `0x817460` | `0x1C6DFA8` / `BountyClearPreviousAck` | `0x8494C0` |
| `0x4D` | 45 | `0xC211D0` / `0x8205D0` | `0x40` | `0x817520` | `0x1C6DFC8` / `BountyListPreviousAck` | `0x849420` |
| `0x4E` | 46 | `0xC21238` / `0x820638` | `0x38` | `0x817660` | `0x1C6DF88` / `BountyRerollResponse` | `0x849380` |
| `0x4F` | 47 | `0xC212A0` / `0x8206A0` | `0x30` | `0x817800` | `0x1C6DF78` / `DisplayUiTrackBounty` | `0x3370A0` (direct) |
| `0x50` | 48 | `0xC2130B` / `0x82070B` | `0x38` | `0x8178C0` | `0x1C6DF98` / `Achievements` | `0x848FC0` |
| `0x51` | 49 | `0xC21375` / `0x820775` | `0x30` | `0x817A10` | `0x1C6DF48` / `AchievementUnlocked` | `0x356F80` (shared continuation) |
| `0x52` | 50 | `0xC213BD` / `0x8207BD` | `0x30` | `0x817AD0` | `0x1C6DF38` / `TotalAchievementPoints` | `0x3370A0` (shared continuation) |
| `0x53` | 51 | `0xC21405` / `0x820805` | `0x38` | `0x817B90` | `0x1C6DF68` / `MissionCompletionCounts` | `0x848610`, `0x12EE010` |
| `0x54` | 52 | `0xC21479` / `0x820879` | `0x38` | `0x817D60` | `0x1C6DF58` / `ContentUnlocked` | `0x847DC0` |
| `0x55` | 53 | `0xC214E1` / `0x8208E1` | `0x30` | `0x817F20` | `0x1C6DF08` / `ClientUIAction` | `0x12EE010` (shared continuation) |
| `0x56` | 54 | `0xC21529` / `0x820929` | `0x30` | `0x8180B0` | `0x1C6DF28` / `ArcCompletionHistoryUpdate` | `0x847A70` |
| `0x57` | 55 | `0xC21593` / `0x820993` | `0x38` | `0x818220` | `0x1C6DF18` / `JobLedgerEntriesUpdate` | `0x6095C0` |
| `0x58` | 56 | `0xC215FD` / `0x8209FD` | `0x30` | `0x818370` | `0x1C6DED8` / `TrackRecipe` | `0x3370A0` (shared continuation) |
| `0x59` | 57 | `0xC21645` / `0x820A45` | `0x28` | `0x818430` | `0x1C6DEF8` / `ClearTrackedRecipe` | none |
| `0x5A` | 58 | `0xC21699` / `0x820A99` | `0x30` | `0x8184A0` | `0x1C6DEE8` / `SlotTech` | `0x3370A0` (shared continuation) |
| `0x5B` | 59 | `0xC216E1` / `0x820AE1` | `0x40` | `0x818560` | `0x1C6DEB8` / `InteractableStatusChanged` | `0x846A50` |
| `0x5C` | 60 | `0xC21749` / `0x820B49` | `0x38` | `0x818640` | `0x1C6DEA8` / `SendTipMessage` | `0x846960` |
| `0x5D` | 61 | `0xC217B1` / `0x820BB1` | `0x30` | `0x818730` | `0x1C6DEC8` / `DebugEventSample` | `0x846850` |
| `0x5E` | 62 | `0xC21819` / `0x820C19` | `0x38` | `0x818800` | `0x1C6DE88` / `DebugLagPlayerSample` | `0x846760` |
| `0x5F` | 63 | `0xC21881` / `0x820C81` | `0x48` | `0x8188E0` | `0x1C6DE78` / `DebugLagSimulationSample` | `0x8465C0` |
| `0x60` | 64 | `0xC218E9` / `0x820CE9` | `0x30` | `0x818A10` | `0x1C6DE98` / `DebugLagRaiaSample` | `0x846580` |
| `0x61` | 65 | `0xC21951` / `0x820D51` | `0x58` | `0x818AE0` | `0x1C6DE48` / `DebugEncounterVolumes` | `0x846480` |
| `0x62` | 66 | `0xC219B9` / `0x820DB9` | `0x40` | `0x818CE0` | `0x1C6DE38` / `Trail` | `0x844AD0` |
| `0x63` | 67 | `0xC21A21` / `0x820E21` | `0x38` | `0x818E40` | `0x1C6DE68` / `EncounterDebugNotification` | `0x844A10` |
| `0x64` | 68 | `0xC21A89` / `0x820E89` | `0x60` | `0x819070` | `0x1C6DE58` / `EncounterUIScopeIn` | `0x8448B0` |
| `0x65` | 69 | `0xC21AF1` / `0x820EF1` | `0x50` | `0x819310` | `0x1C6DE08` / `EncounterUIUpdate` | `0x842940` |
| `0x66` | 70 | `0xC21B59` / `0x820F59` | `0x30` | `0x8194D0` | `0x1C6DE28` / `EncounterUIScopeOut` | `0x356F80` (shared continuation) |
| `0x67` | 71 | `0xC21BA1` / `0x820FA1` | `0x90` | `0x819590` | `0x1C6DE18` / `DisplayUiNotification` | `0x8428B0` |
| `0x68` | 72 | `0xC21C0C` / `0x82100C` | `0x38` | `0x819750` | `0x1C6DDF8` / `DisplayMoneyBombBanner` | `0x8420B0` |
| `0x69` | 73 | `0xC21C74` / `0x821074` | `0x68` | `0x819900` | `0x1C6DDC8` / `SetPreloadPosition` | `0x6087E0` |
| `0x6A` | 74 | `0xC21CDE` / `0x8210DE` | `0x38` | `0x8199B0` | `0x1C6DDE8` / `PlaySoundId` | `0x841F80` |
| `0x6B` | 75 | `0xC21D46` / `0x821146` | `0x40` | `0x819A90` | `0x1C6DDD8` / `PlaySoundIdAtLocation` | `0x841ED0` |
| `0x6C` | 76 | `0xC21DAE` / `0x8211AE` | `0x38` | `0x819B60` | `0x1C6DD98` / `PlayDialogScriptMessage` | `0x841DE0` |
| `0x6D` | 77 | `0xC21E16` / `0x821216` | `0x40` | `0x819CC0` | `0x1C6DDB8` / `StopDialogScriptMessage` | `0x841D40` |
| `0x6E` | 78 | `0xC21E7E` / `0x82127E` | `0x38` | `0x819E20` | `0x1C6DDA8` / `PingMap` | `0x841C60` |
| `0x6F` | 79 | `0xC21EE6` / `0x8212E6` | `0x38` | `0x819EF0` | `0x1C6DD78` / `PingMapMarker` | `0x841B70` |
| `0x70` | 80 | `0xC21F4E` / `0x82134E` | `0x40` | `0x819FC0` | `0x1C6DD68` / `EncounterPublicInfo` | `0x841AA0` |
| `0x71` | 81 | `0xC21FB6` / `0x8213B6` | `0x38` | `0x81A120` | `0x1C6DD88` / `RequestActiveEncounters_Response` | `0x841950` |
| `0x72` | 82 | `0xC2201E` / `0x82141E` | `0x30` | `0x81A260` | `0x1C6DD48` / `ShoppingListInit` | `0x5B9670` |
| `0x73` | 83 | `0xC22088` / `0x821488` | `0x50` | `0x81A3D0` | `0x1C6DD38` / `SetClientDailyInfo` | `0x8417D0` |
| `0x74` | 84 | `0xC220F0` / `0x8214F0` | `0x38` | `0x81A570` | `0x1C6DD58` / `GlobalCounterUpdate` | `0x841730` |
| `0x75` | 85 | `0xC22158` / `0x821558` | `0x38` | `0x81A720` | `0x1C6DD08` / `GlobalCounterMilestoneInfo` | `0x841430`, `0x355E50` |
| `0x76` | 86 | `0xC221CC` / `0x8215CC` | `0x38` | `0x81A930` | `0x1C6DCF8` / `ChatMessageList` | `0x83ECF0` |
| `0x77` | 87 | `0xC22236` / `0x821636` | `0x50` | `0x81AA70` | `0x1C6DD28` / `CurrentLoadoutResponse` | `0x83E000` |
| `0x78` | 88 | `0xC2229E` / `0x82169E` | `0x60` | `0x81AC60` | `0x1C6DD18` / `VendorProductsResponse` | `0x83DF60` |
| `0x79` | 89 | `0xC22306` / `0x821706` | `0x48` | `0x81AE20` | `0x1C6DCE8` / `VendorPurchaseResponse` | `0x83B9F0` |
| `0x7A` | 90 | `0xC2236E` / `0x82176E` | `0x88` | `0x81B000` | `0x1C6DCD8` / `ConductorGlobalAnnouncement` | `0x83B8F0` |

All 91 entries have 91 distinct, nonzero table destinations. No shared case or
zero-valued table slot occurs. Selector `0x26`
does have a distinct allocation-failure branch to the common zero-return block;
that is a case-path result, not a zero table entry. Selectors `0x28` and `0x2D`
share a body-reader continuation at raw `0x81F72E`, but their selector-table
destinations and RTTI-identified types remain distinct. Selectors `0x32` and
`0x34` likewise have separate table targets, constructors, and RTTI, while
sharing the NUL-terminated text reader at raw `0x12EE010` through continuation
`0x81FB27`.

All 91 constructors call a selector-specific base-metadata initializer
before storing the derived vtable. For selectors `0x20..0x27` these helpers
are `0x823020`, `0x823090`, `0x823100`, `0x823170`, `0x8231E0`, `0x823250`,
`0x8232C0`, and `0x823330`; for `0x28..0x2F` they are `0x8233C0`, `0x823430`,
`0x8234A0`, `0x823510`, `0x823580`, `0x8236F0`, `0x823760`, and `0x8237D0`;
for `0x30..0x37` they are `0x823840`, `0x8238B0`, `0x823920`, `0x823990`,
`0x823A00`, `0x823A70`, `0x823AE0`, and `0x823C50`; selectors `0x38..0x3F`
use `0x823DB0`, `0x823F20`, `0x824090`, `0x824100`, `0x824170`, `0x8241E0`,
`0x824250`, and `0x8243C0`; selectors `0x40..0x47` use `0x824430`,
`0x8244A0`, `0x824510`, `0x824580`, `0x8246E0`, `0x824750`, `0x8247C0`,
and `0x824830`; selectors `0x48..0x4F` use `0x8248A0`, `0x824910`,
`0x824980`, `0x8249F0`, `0x824A60`, `0x824AD0`, `0x824B40`, and `0x824BB0`;
selectors `0x50..0x57` use `0x824C20`, `0x824D80`, `0x824DF0`, `0x824E60`,
`0x824FD0`, `0x825040`, `0x8250B0`, and `0x825120`. The
`0x8250B0` initializer also installs a base vtable before initializing the
common metadata fields. Selectors `0x58..0x5F` use `0x825190`, `0x825200`,
`0x825270`, `0x8252E0`, `0x825350`, `0x8253C0`, `0x825430`, and `0x8254A0`;
selectors `0x60..0x67` use `0x825510`, `0x825580`, `0x825700`, `0x825770`,
`0x8257E0`, `0x8258C0`, `0x825930`, and `0x8259A0`; selectors `0x68..0x6F`
use `0x825AA0`, `0x825B10`, `0x825B80`, `0x825BF0`, `0x825C60`, `0x825CD0`,
`0x825D40`, and `0x825DB0`; selectors `0x70..0x77` use `0x825E20`, `0x825E90`,
`0x825F00`, `0x825F70`, `0x825FE0`, `0x826050`, `0x826130`, and `0x8262A0`;
selectors `0x78..0x7A` use `0x826310`, `0x826380`, and `0x826400`.
Each helper sets a base flag DWORD at `+0x08` to 1, stores its
descriptor-anchor pointer at `+0x0C`, stores the constructor-supplied type
DWORD at `+0x10`, copies the parser input's first two DWORDs to `+0x18/+0x1C`,
and zeros DWORDs at `+0x20/+0x24`. Thus the message body begins at `+0x28`.
The descriptor anchors are opaque metadata pointers; class identities in the
table come from the section-aware vtable RTTI names. The cases for selectors
`0x28..0x2F` write parser-local DWORD literals `0x08..0x0F` into a separate
stack slot. The cases for selectors `0x30..0x37` write `0x10..0x17` there.
Their roles are unknown; numerical coincidence with table indexes does not
establish that they are selector indexes or message discriminators.
Selectors `0x38..0x3F` likewise store parser-local DWORD literals `0x18..0x1F`;
these are recorded separately from selector/table indexes and their roles are
unknown. Selectors `0x40..0x4F` store parser-local DWORD literals `0x20..0x2F`
in the same separate slot; their roles are also unresolved and they are not
the constructor type IDs or table indexes.
Selectors `0x58..0x5F` store parser-local DWORD literals `0x38..0x3F` in that
separate slot. These remain distinct observations from the selector, native
constructor type ID, and descriptor anchor; no role is assigned to the values.
Selectors `0x60..0x67` similarly store parser-local DWORD literals `0x40..0x47`
in that separate slot; their roles are unknown and distinct from selector,
constructor type ID, and descriptor anchor.
Selectors `0x68..0x6F` similarly store parser-local DWORD literals `0x48..0x4F`;
their roles remain unknown and distinct from selector, type ID, and descriptor
anchor. Selectors `0x70..0x77` similarly store parser-local DWORD literals
`0x50..0x57`; selectors `0x78..0x7A` store `0x58..0x5A` in the same separate
slot. These values remain unknown and distinct from selector, type ID, and
descriptor anchor.

Conditional receiver details for zero-low-byte keys:

- `0x20` reaches slot `+4`, file-image target `0xACBDC0`. Its first text
  can select an `ENC_MENU_` branch that routes on `ARC_` or `VEH_`; if
  that branch is entered but neither matches, it does not fall through to
  generic UI forwarding. Otherwise `ENC_JOB_PROVIDERS` invokes `0x927180`
  before the generic UI call, which passes the QWORD and both text fields
  through the resolved object's slot `+0x120`. The job-provider parser's
  quoted-token path can write terminators into its input buffer
  (`0x12E69D6–0x12E69F2`), so the second string's original bytes are not
  guaranteed to survive before forwarding. Receiver state and delivery are
  unobserved.
- `0x21` reaches slot `+8`, file-image target `0xACD970`. It builds event
  `381` fields from the two strings, first QWORD, DWORD, and final byte.
  For its timeout field it converts the wrapping unsigned 64-bit difference
  between the second QWORD and the value addressed by receiver `+8` to
  double, multiplies by `1e-6`, then converts to float. A match between the
  first QWORD and an independently obtained local pair clears the final
  participant byte (`0xACD970–0xACDB14`). On the inspected initialization
  path, handler `+8` points to a separately allocated child stored at root
  `+0x74` (`0x9B7A93–0x9B7B21`, `0xAC8CE8`). The update path initially
  selects `timeGetTime()*1000`, or a replay value when its conditional
  branch succeeds, then passes it to setter `0x4061E0`
  (`0x65C1FE–0x65C2E1`). Replay callbacks can occur before that setter,
  so the reference may be the previous value. A shared epoch with the
  message QWORD, runtime binding and delivery remain unknown.
- `0x22` reaches slot `+0x0C`, file-image target `0xACDB70`, which builds
  event `382` from the QWORD, two strings, a zero/nonzero Boolean and two
  zero-extended WORDs (`0xACDC50–0xACDCE0`). The payload uses the literal
  labels `defendant_id`, `defendant`, `respondant`, `should_kick`,
  `votes_for`, and `votes_against`; it does not establish vote rules or
  delivery.
- `0x23` reaches slot `+0x10`, file-image target `0xACBD40`, which passes
  whether the body byte is nonzero to `0x85CBA0`. On normal return that
  helper stores the Boolean at its receiver `+0x25`; enabling can also
  invoke a conditional chat-related path (`0x85CBB9–0x85CC8A`). No live
  state change or message delivery is established.
- `0x24` reaches slot `+0x14`, file-image target `0xACBB50`, which passes
  message `+0x28` to state helper `0x85BCF0`. The helper clears state
  `+0x30`, exchanges the parsed vector and related fields, conditionally
  rebuilds team entries and dispatches numeric events `195` and `287`
  (`0x85BD3E–0x85C117`). Runtime receiver binding and delivery remain
  unknown.
- `0x25` reaches slot `+0x18`, file-image target `0xACBD00`. It writes
  the body byte unchanged to state `+0x28` and sets state `+0x30` to one
  (`0xACBD23–0xACBD31`); the byte's meaning and runtime effects remain
  unestablished.
- `0x26` reaches slot `+0x1C`, file-image target `0xACBB90`. Helper
  `0x85C1C0` clears the state `+0x30` flag and collection lengths,
  destroys the existing `0xA8`-stride records, and dispatches numeric
  event `287` with `update = "cleared"` on normal continuation. It does
  not directly clear the winner byte at `+0x28` (`0x85C1ED–0x85C28C`).
  Runtime invocation and event delivery remain unobserved.
- `0x27` reaches slot `+0x20`, file-image target `0xACBBC0`. If state
  `+0x30` is zero and the first QWORD is not already present, helper
  `0x85C2D0` adds a record and dispatches numeric event `287`; a conditional
  team update can dispatch `195` (`0x85C312–0x85C4D7`). Its body occupies
  `29 + S` bytes where `S` includes the string terminator: two QWORDs,
  text, DWORD, byte, DWORD, then four bytes. In particular, object DWORD
  `+0x4C` is populated from only one wire byte (`0x851490–0x851503`,
  `0x851780–0x8517DB`). Live delivery remains unobserved.
- `0x28` reaches slot `+0x24`, file-image target `0xACBC00`. With state
  `+0x30` clear and a matching QWORD, helper `0x85C530` dispatches event
  `287` with `update = "removed"` before rescanning and removing the
  record. On a successful rescan, `0xB4BE80` replaces it with the last
  record and shortens the collection. Callback effects may change the
  rescan; dispatch and delivery are conditional.
- `0x29` reaches slot `+0x28`, file-image target `0xACBC40`, which passes
  the QWORD and blob to `0x85C670`. Helper `0xB4BFF0` finds the matching
  `0xA8`-stride record, copies state byte `+0x25` to record `+0xA0`,
  and calls `0xB4EA00` with the blob if either the old or new record byte
  is nonzero. On every normal return `0xB4BFF0` returns zero, so the
  event `287` branch in `0x85C670` is not reached through this call.
  Blob interpretation, exceptional behavior and live delivery remain
  unresolved.
- `0x2A` reaches slot `+0x2C`, file-image target `0xACBC80`, which passes
  the QWORD and collection to `0x85C7E0`. Helper `0xB4C060` finds the
  matching `0xA8`-stride record and copies state byte `+0x25` to record
  `+0xA0`. If either the old or new record byte is nonzero, it processes
  each collection item via `0xB4B9E0`. Unlike the misleading decompilation,
  the instructions at `0xB4C101–0xB4C107` return whether the local
  accumulator is nonzero. Recognized switch cases increment that accumulator
  after `0xB4C290` returns (`0xB4BB16–0xB4BB1D`); a nonzero result permits
  event `287` in `0x85C7E0`. Runtime binding and delivery remain unobserved.
- `0x2B` reaches slot `+0x30`, file-image target `0xACBCC0`, which calls
  `0x85C950`. When state `+0x30` is clear and a QWORD match exists,
  `0xB4C1A0` copies 20 bytes from message `+0x30` to record `+0x18`,
  including native padding. If the first byte changes, the handler dispatches
  event `287` with `update = "team"` before dispatching event `287` with
  `update = "status"` (`0x85C9E9–0x85CB20`); otherwise only the latter is
  dispatched. Reentrant effects, event delivery and padding contents remain
  unknown.
- `0x2C` reaches slot `+0x34`, file-image target `0xACBD80`, which calls
  `0x85D2E0`. A nonzero body byte activates state `+0x84`, copies the
  vector to `+0x88`, and dispatches event `292` if previously inactive.
  A zero byte deactivates an active state, clears the vector and dispatches
  `294`; zero while inactive does neither. When already active and the byte
  remains nonzero, the handler compares old and new item flag bytes by
  index, dispatches `293` for each changed byte, then copies the vector.
  The event exposes the new item's `PlayerName` and flag bits 0 and 1 as
  `Connected` and `Loaded`; changes in other bits also trigger it. The loop
  uses the new length without an observed old-length check
  (`0x85D410–0x85D440`), so equal-length, stable-order updates avoid relying
  on that unresolved case. Runtime binding, reentrancy and delivery remain
  unobserved.
- `0x2D` reaches slot `+0x38`; the file-image `tfGameProtocolHandler` target
  `0xAC8940` consists of `ret 4` and does not itself inspect the body,
  update state, or dispatch an event. The separate conditional fan-out after
  the callback (`0x7FDD5E–0x7FDD81`) may invoke other recipients, so this
  no-op does not establish that the message has no downstream effects.
  Runtime binding and delivery remain unknown.
- `0x2E` reaches slot `+0x3C`, file-image target `0xACCB80`. If global
  pointer VA `0x1E6A46C` is non-null, helper `0xE64A00` applies the two
  vectors in order to separate WORD-keyed name maps at owner `+0x190` and
  `+0x1B0`. Duplicate keys overwrite earlier text, absent keys remain and
  empty vectors do not clear maps. After the helper returns, the handler
  stores `timeGetTime() - 5000` modulo 32 bits at owner `+0x18C`.
  Name categories, runtime binding and delivery remain unknown.
- `0x2F` reaches slot `+0x40`, file-image target `0xACCBC0`. If global
  pointer VA `0x1E6A46C` is non-null, `0xE65290` collects missing root and
  node names. When either list is nonempty and unsigned wrapping elapsed
  time since owner `+0x18C` exceeds 5000, it updates the marker before an
  optional indirect call with the lists. Global byte VA `0x1E49A5A` gates
  structure and sample refresh, but not name requests or filling a null
  selection from visible row zero. During sample refresh direct children
  are paired by position, without comparing their IDs (`0xE8DBF0–0xE8DC57`).
  Runtime endpoint, transmission, callback binding and delivery are unknown.
- `0x30` reaches slot `+0x44`, file-image target `0xAC9760`. On normal
  continuation it handles nonempty text fields in order `+0x2C`, `+0x28`,
  `+0x30`, `+0x34`: the first can post a chat notification and event `335`,
  the next two invoke separate global virtual methods under their respective
  conditions, and the last dispatches event `139` with `type` set to that
  text. The `data` field is included only when the blob's virtual length
  exceeds one (`0xAC97A2–0xAC98F7`). Chat logging and indirect recipients may
  have further effects; text encoding and live delivery remain unknown.
- `0x32` reaches slot `+0x4C`, file-image target `0xAC9CB0`. If a current
  chat object exists, the handler calls `0x6E3460` with the parsed text,
  channel `notification`, author `Encounters`, and zero ID and flags.
  That helper can dispatch event `335` and then call the chat log helper.
  Channel filtering, runtime binding, subscribers and delivery remain
  unobserved.
- `0x33` reaches slot `+0x50`; file-image target `0xACAB10` is `ret 4`, so
  that receiver does not itself inspect the body or update state. Other
  bindings and the separate conditional fan-out remain unresolved.
- `0x34` reaches slot `+0x54`, file-image target `0xACAB30`, which reads
  twelve DWORDs from the message and returns the last; it does not directly
  update state or dispatch an event. The final read is object `+0x2C`, whose
  value and purpose remain unknown. Runtime binding and separate fan-out
  effects are unobserved.
- `0x35` reaches slot `+0x58`, file-image target `0xACAB50`, which passes
  both texts to a logger using `[%s] %s` and unsigned body byte plus one as
  severity. Logger `0xA69E00` forwards only if severity meets its runtime
  threshold. Indirect logger effects and live delivery remain unknown.
- `0x36` reaches slot `+0x5C`, file-image target `0xACAB90`. It removes
  the body QWORD's existing key range from receiver state `+0x4C`. If the
  first parsed vector is nonempty, it inserts the key and copies both
  vectors; an empty first vector does not insert even when the second is
  nonempty (`0xACABDC–0xACAC66`). Runtime binding and downstream effects
  remain unknown.
- `0x37` reaches slot `+0x60`, file-image target `0xACAD20`. It removes
  the body QWORD's matching key range from receiver state `+0x54`, then
  inserts that key and copies the vector only when it is nonempty
  (`0xACAD4B–0xACAD90`). Neither inspected handler directly dispatches an
  event. Runtime binding and downstream effects remain unknown.
- `0x38` and `0x39` reach slots `+0x64` and `+0x68`, file-image targets
  `0xACADA0` and `0xACB1E0`. Each maintains a QWORD-keyed tree at receiver
  `+0x5C` or `+0x64`, respectively, with nested text-keyed vectors. For an
  existing QWORD, nonempty text inserts or replaces its nested vector;
  empty text and an empty vector remove the outer entry. For a missing
  QWORD, insertion requires both nonempty text and a nonempty vector.
  Empty text with a nonempty vector does not change the tree. The `0x38`
  nested value also carries the trailing byte (`0xACADF0–0xACB098`,
  `0xACB22C–0xACB42D`). Runtime binding and downstream effects are unknown.
- `0x3A` reaches slot `+0x6C`, file-image target `0xACB530`. A zero
  trailing byte replaces receiver vectors `+0x6C` and `+0x78`; nonzero
  inserts first-vector elements at the existing second-vector length and
  appends the second vector. The former insertion position is not visibly
  checked against the first vector's length (`0xACB543–0xACB58E`). The
  handler does not read the body QWORD; downstream effects are unknown.
- `0x3B` reaches slot `+0x70`, file-image target `0xACB5A0`, which reads
  fourteen DWORDs from the message object and returns the last; it does not
  follow the vector pointer or directly update state. Other bindings and
  separately gated fan-out effects remain unknown.
- `0x3C` reaches slot `+0x74`, file-image target `0xACB7A0`, which passes
  the two texts in order to the logger as `[COMMAND] %s` and `[RESPONSE] %s`
  at severity 2. The logger's runtime threshold gates forwarding; indirect
  sink and fan-out effects remain unknown.
- `0x3D` reaches slot `+0x78`, file-image target `0xAC9950`. If receiver
  flag `+0x38` is set, the handler clears it and the lengths of its three
  vectors at `+0x14`, `+0x20`, `+0x2C`, then appends the first three message
  vectors. A nonzero first byte sets the flag and dispatches event `258`
  with `type = "debug"` (`0xAC998F–0xAC9AD2`). The handler does not
  directly use the second byte or fourth vector. Runtime binding and delivery
  remain unknown.
- `0x3E` reaches slot `+0x7C`, file-image target `0xAC9B30`, which assigns
  the message vector to receiver `+0x3C` through `0xACEDE0`; an empty source
  clears the destination. Text fields are shared-reference copies, not a
  demonstrated deep copy. Runtime binding and downstream effects are unknown.
- `0x3F` reaches slot `+0x80`, file-image target `0xACB5C0`. It logs the
  input count, copies the records into receiver vector `+0x6C`, clears and
  resizes its DWORD vector at `+0x78` to that count, and sets its last item
  to one when nonempty (`0xACB5EE–0xACB63D`). Runtime binding and downstream
  effects remain unknown.
- `0x40` reaches slot `+0x84`, file-image target `0xAC9CF0`. It searches
  36-byte metadata records using the low DWORD of the body QWORD. A matching
  record with byte `+0x20` set causes no helper call; otherwise byte `+0x21`
  and byte `+0x23` select between objective-update helpers `0x936EF0` and
  `0x8ECA20`. No table match takes the latter path. The first helper receives
  the last body DWORD as float bits; the fallback does not load it as that
  final argument (`0xAC9D0E–0xAC9DC2`). Metadata contents and live effects
  remain unknown. Both helpers can replace the supplied index with the
  DWORD in a record whose first text matches; an out-of-range index stops
  the indexed update. `0x936EF0` requires an existing keyed record, uses
  28-byte objective entries, and sends event 208 on a successful indexed
  update; a status change writes entry `+0x18`, sets parent status to 3
  for input 2 or 2 otherwise, and adds a `completed` property
  (`0x936F46–0x936F68`, `0x937188–0x9371BC`, `0x9375EC–0x9375F8`).
  `0x8ECA20` returns on a metadata miss, but may construct the keyed record
  before rejecting an invalid index. Its entries have 84-byte stride;
  status is at `+0x4C` and status 2 also copies `+0x48` to `+0x44`.
  A successful indexed update sets byte `+0x50`; metadata byte
  `+0x21 != 0` or `+0x23 == 3` gates event 208, while entry bytes
  `+0x41/+0x0C` separately gate events 200/201
  (`0x8ECA92–0x8ECBA0`, `0x8ECCAA–0x8ECCDA`,
  `0x8ECFBF–0x8ED02E`). Callback effects and conversion results are unknown.
  On record construction, `0x8EC340` searches a 24-byte-stride source range
  by row DWORD `+4`, then uses each matching row's DWORD `+0x10` as an
  index into a temporary 84-byte-stride vector. It grows the vector to
  index plus one if necessary and checks the resulting length before writing.
  Entry `+0` receives that index; a shared-text reference resolved from row
  `+0x0C` populates entry `+4`; row bytes `+0x14/+0x15` are booleanized
  into entry `+0x41/+0x40`, and entry `+0x4C` is set to zero
  (`0x8EFEA0`, `0x8EC3F9–0x8EC509`). Newly appended entries initialize
  selected fields rather than clearing all 84 bytes (`0x8EE660`, `0x8F0330`);
  source-table contents and field meanings remain unknown. The source row's
  DWORD `+0` selects a 32-byte row by its DWORD `+0x1C`; that row's DWORD
  `+0x0C` selects a 24-byte row by its DWORD `+0x10`
  (`0x8EC512–0x8EC5B6`). On both matches, fields from the two rows populate
  the embedded entry subobject; the 32-byte row's reference at `+0x14` resolves
  to a byte range consumed in eight-byte units, ignoring a trailing partial
  unit (`0x8EC639–0x8EC78D`). If either join misses and entry byte `+0x0C`
  is set, the embedded payload is destroyed and that byte cleared
  (`0x8EC794–0x8EC7A2`).

  `0x32C070` loads the three source ranges with catalog keys `0xB5EFED45`,
  `0xF7209497` and `0x205B9B2E`, respectively (`0x32C57D–0x32C592`,
  `0x32C653–0x32C668`, `0x32C7FF–0x32C818`). Their file-backed descriptors
  at raw `0x19DB9A4`, `0x19DB97C` and `0x19D8D54` specify row sizes
  24, 32 and 24, and 7, 6 and 6 fields. Relevant join fields have descriptor
  hashes: first row `+0/+4/+0x10` = `0xAC2989AC/0xAB9361F1/0x0A8F47DA`;
  second `+0x0C/+0x1C` = `0xFF20D6A7/0x05F38D1E`; third `+0x10` =
  `0x05F38D1E` (field arrays raw `0x17762D8`, `0x1776260`, `0x1742758`).
  Hashes do not prove names; table contents and runtime behavior remain unknown.
- `0x41` reaches slot `+0x88`, file-image target `0xAC9DD0`, which searches
  the same metadata table using the low DWORD of the body QWORD. With a
  match, metadata bytes `+0x20/+0x21` select helper `0x937690` or `0x8ED270`;
  the former can update an existing record and dispatch event `209` when its
  status changes. Except after the former path's early return, it also
  conditionally passes both QWORD halves to `0x438600` for eligible objects
  (`0xAC9E77–0xAC9FC6`). Status meaning, runtime binding and delivery remain
  unknown. For incoming status 3, the `0x8ED270` path is selected when
  metadata byte `+0x20` is nonzero or both `+0x20/+0x21` are zero. With
  an existing or successfully created record containing at least one
  84-byte element, a transition from status 1 or 2 to 3 calls `0x8EE330`;
  input status 7 can store 3 but skips that call (`0xAC9EA4–0xAC9EF0`,
  `0x8ED30A–0x8ED481`). `0x8EE330` increments the matching 24-byte
  `missions` vector entry's QWORD with carry or appends an entry initialized
  to 1, and stores the low DWORD of the `_time64` output at `+0x10`
  (`0x8EE330–0x8EE3AD`). The QWORD search key is the incoming low DWORD;
  actual transitions and clock results remain unobserved.
  For input 4, 5, 6 or 7, `0x8ED270` is selected only when both metadata
  bytes `+0x20/+0x21` are zero. With an existing record and at least one
  84-byte element, an input differing from stored status 3, 4 or 5 first
  invokes cleanup, removes and reconstructs the record. Inputs 4–6 then
  store the input; 7 stores 3. Stored statuses 0, 3–6 invoke cleanup.
  For a changed existing record, inputs 4–6 dispatch event 199 if metadata
  `+0x23 != 3`, or event 215 otherwise; input 7 skips those events and the
  completion counter (`0xAC9EA4–0xAC9EF0`, `0x8ED3D8–0x8ED4EA`,
  `0x8ED698–0x8ED6EF`). Effects of the event listeners remain unknown.
- `0x42` reaches slot `+0x8C`, file-image target `0xAC9FF0`. Helper
  `0x8ED740` inserts the body DWORD into a state tree when the body byte is
  nonzero and removes a matching key when it is zero. Independently of a
  tree change, the helper scans eligible objects and can construct a
  `RequestMissionAvailability`; a selected endpoint and further gates
  control submission (`0x8ED76E–0x8ED88F`). For each scanned object with
  type byte `+8 == 1`, bit 0 at `+0x219` set and DWORD `+0x21C` equal to
  the incoming DWORD, it constructs a request. Submission requires a
  nonnull selected view with nonzero `+0x820` and signed `+0x0C > 3`.
  The channel-2 application buffer is 21 bytes: owner QWORD with low byte
  forced to `04`, byte `AB`, the object's QWORD at `+8`, and incoming
  LE DWORD (`0x407A80`, `0x8ED830–0x8ED88F`, `0x44F6E0`, `0x4536F0`,
  `0x455510`). The object QWORD's low byte is `01` on this path. Delivery
  and response pairing remain unknown.
- `0x43` reaches slot `+0x90`, file-image target `0xACA040`. If the trailing
  QWORD is zero or in `0xFFFFFFFFFFFFFF00..0xFFFFFFFFFFFFFFFF`, it logs
  each record's first DWORD. Otherwise it clears that QWORD's low byte,
  looks up the resulting pair and conditionally passes the vector to
  `0x438980` for a found object whose type byte is one
  (`0xACA05A–0xACA0F4`). The helper clears object vector `+0x4CC8`;
  record byte 0 appends its DWORD with a zero DWORD, and bytes 0, 1, 2, 3
  select IDs `0x442`, `0x444`, `0x443`, `0x441`, respectively.
  It removes all four IDs, then adds at most one with priority 3, 0, 2, 1.
  Other bytes reach a diagnostic. The original jump table at raw `0x438CA8`
  and aligned case instructions establish this mapping despite IDA's
  invalid switch (`0x438980–0x438C95`). IDs are not established as UI
  events; listener effects and runtime binding remain unknown. Accessor
  `0x438CC0` reads the vector with a 1-based unsigned index, returning the
  eight-byte entry in `EDX:EAX` or zero for index zero or greater than the
  vector length (`0x438CC3–0x438D05`). For entries written by this `0x43`
  path, the low DWORD is the record DWORD and the high DWORD is zero.
  A runtime caller or VM projection of this accessor is not established.
- `0x44` reaches slot `+0x94`, file-image target `0xACDE80`. Helper
  `0x8EE1E0` dispatches event `203` with `missionId`, Boolean `success`, and
  `reason`. The final byte maps 0..3 to `INVALID_ZONE`, `PLAYER_LOW_LEVEL`,
  `CAMPAIGN_ACTIVE`, and `CAMPAIGN_CHAIN_INCOMPLETE`; other values map to
  `UNKNOWN` (`0x8EE27B–0x8EE2EB`). Runtime binding and delivery remain
  unknown. Separately, `ActivityDirector.RequestMission` reaches `0x908DC0`
  and constructs `RequestPushMission` with its input DWORD. A wrapping
  unsigned elapsed comparison against state `+0x14` controls cadence;
  state `+0x18` advances before view selection. A nonnull view with nonzero
  `+0x820` and signed `+0x0C > 3` gates submission. The successful channel-2
  application buffer is 13 bytes: owner QWORD with low byte forced to `04`,
  byte `AD`, and input LE DWORD (`0x908DEE–0x908E4E`, `0x90CAE0`,
  `0x90EBC0`, `0x90FB60–0x90FBEE`). Correlation with this acknowledgment,
  timing units, and delivery remain unproved.
  Separately, `Player.AbortCampaignMission` reaches `0xA22170` and calls
  `0x908E70` with converted argument 1 through manager `+0x43C8`; the
  binding requires a nonnull context with nonzero `+0x4D20` and an argument.
  A null manager reaches a diagnostic before the call, rather than a
  demonstrated safe return. The same unsigned wrapping cadence comparison
  and pre-selection state update apply at `0x908E9E–0x908EC1`.
  A nonnull selected view with nonzero `+0x820` and signed `+0x0C > 3`
  gates the outgoing `AbortCampaignMission` command. Its successful
  channel-2 application buffer is owner QWORD with low byte forced to `04`,
  byte `98`, then converted LE DWORD: 13 bytes (`0xA32432`, `0xA47680`,
  `0xA22175–0xA221E7`, `0x908EC4–0x908EFE`, `0x90CB50`, `0x90ED74–0x90EDBE`,
  `0x90FC50`). Conversion edge cases, clock units, delivery and response
  pairing are unproved.
- `0x45` reaches slot `+0x98`, file-image target `0xACE710`. When the
  zero-extended status byte equals one, helper `0x984830` logs a lookup and
  dispatches event `206` with `bountyDefId`, including when the lookup
  finds no record. Other status values do not take that path. Runtime binding
  and downstream event effects remain unknown.
- `0x46` reaches slot `+0x9C`, file-image target `0xACE3C0`, which normalizes
  the success byte and calls `0x984380`. If success is nonzero or the reason
  is 1 or 2, the helper removes a matching ID from a state collection if
  present; if the ID equals the current ID it also clears that ID and
  dispatches event `175` with `bountyDefId=0` (`0x9843C3–0x9843EC`,
  `0x986390–0x98642D`). On normal continuation it dispatches event `204`
  with `bountyDefId`, Boolean `success`, and `reason`. Reason values 0..4
  map respectively to `NONE`, `INVALID_BOUNTY`, `NOT_ACTIVE`,
  `MISSION_FAILED_TO_ABORT`, and `REROLL_FAILED`; all others map to `UNKNOWN`
  (`0x984432–0x9844CB`).
- `0x47` reaches slot `+0xA0`, file-image target `0xACE420`, which normalizes
  success and calls `0x984510`. If success is nonzero, the helper finds or
  inserts an ID-keyed entry and replaces its stored ID, byte `+0x2E`, DWORDs
  `+0x30/+0x34`, byte `+0x38`, QWORD `+0x40`, and shared text `+0x48`.
  Otherwise that update is skipped. On normal continuation either path
  dispatches event `205` with `bountyDefId`, Boolean `success`, and `reason`
  (`0x98454A–0x9846B1`). Reason codes 0..16 map respectively to `NONE`,
  `INVALID_BOUNTY`, `INACTIVE`, `MISSION_FAILED_TO_START`, `MISSION_MISMATCH`,
  `ALREADY_ACTIVE`, `NO_AVAILABLE_SLOTS`, `LOADING`, `NOT_GROUP_LEADER`,
  `EXISTING_GROUP_TOO_LARGE`, `INVALID_GROUP_LEADER`, `INVALID_GROUP_MEMBER`,
  `MISSING_GROUP_LEADER`, `MISSING_GROUP_MEMBER`, `NO_GROUP_BOUNTIES_AVAILABLE`,
  `ACTIVATE_GROUP_LEADER_FAILED`, and `ACTIVATE_GROUP_MEMBER_FAILED`. Code 17
  and all other values map to `UNKNOWN` (`0x80AFD0–0x80B099`; strings resolved
  from the original image with the `.rdata` VA-to-file mapping). Runtime
  bindings, subscribers and delivery of both bounty acknowledgements remain
  unknown.
- `0x48` reaches slot `+0xA4`, file-image target `0xACE5C0`, which passes the
  normalized byte `+0x28`, DWORD `+0x2C`, and embedded object `+0x30` to
  `0x985050`. For a nonzero first byte, that helper processes the embedded
  bytes and calls `0x983C20` inside nested loops; zero skips this processing.
  On either path it can subsequently traverse a state collection and perform
  threshold-gated diagnostics (`0x98509D–0x985475`). The embedded schema and
  the complete effects of the called helpers remain unresolved.
- `0x49` reaches slot `+0xA8`, file-image target `0xACE620`. It passes the
  normalized byte `+0x28` and embedded object `+0x2C` to `0x9854A0`.
  A nonzero byte enters blob processing and calls `0x983C20`; zero instead
  takes a threshold-gated logging path (`0x9854E6–0x985C21`). The embedded
  schema and resulting state effects remain unresolved. Both routes are
  conditional on the callback binding; live delivery is unobserved.
- `0x4A` reaches slot `+0xAC`, file-image target `0xACE670`. It passes the
  normalized byte `+0x28` and embedded object `+0x2C` to `0x985C50`. Zero
  takes a threshold-gated failure-log path; nonzero processes the buffer and
  logs available-bounty information. Within the parsing loop a parsed value
  of 4 selects helper `0x983E30`, while other values select `0x983C20`
  (`0x985C96–0x985F17`). The payload grammar and complete helper effects are
  unresolved; this is not evidence of live delivery or a persistent update.
- `0x4B` reaches slot `+0xB0`, file-image target `0xACE500`. It passes the
  normalized byte `+0x28` and DWORD `+0x2C` to `0x984EC0`. When the first byte
  is nonzero, the helper scans a collection and removes entries whose DWORD
  at record `+0x14` equals the second field; zero skips the scan. The helper
  also logs using a table indexed by that second field (`0x984EC0–0x985004`,
  removal helper `0x986580`). A missing-state diagnostic is not an observed
  early return. Runtime binding and delivery remain unknown.
- `0x4C` reaches slot `+0xB4`, file-image target `0xACE560`. It logs
  `Clear Previous Bounties` with success/fail selected by byte `+0x28` and a
  label indexed by DWORD `+0x2C` (`0xACE58B–0xACE5B9`). The image's first
  14 labels, indices 0..13, are `Unknown`, `Quick`, `Daily`, `Weekly`, `Group`,
  `QuickPvP`, `DailyPvP`, `WeeklyPvP`, `Unknown`, `Regular`,
  `Conductor Weekly`, `Conductor Daily`, `PrimeTime`, and `Seasonal`. No
  bounds check is visible in this handler; no direct state write or UI-event
  dispatch is shown there. Runtime binding, fan-out and delivery remain unknown.
- `0x4D` reaches slot `+0xB8`, file-image target `0xACE6C0`. It passes the
  normalized byte `+0x28` and embedded object `+0x2C` to `0x985F50`; zero takes
  a threshold-gated log path and nonzero processes the span, including calls
  to `0x983C20` in a loop (`0x985F96–0x98614F`). The inner grammar and
  complete helper effects remain unresolved.
- `0x4E` reaches slot `+0xBC`, file-image target `0xACE760`. It passes DWORD
  `+0x28`, normalized byte `+0x2C`, and shared text `+0x30` to `0x984970`.
  The helper logs the values and dispatches event `207` with `bountyDefId`
  and Boolean `success` (`0x9849D0–0x984A52`); the text is not included in
  the two observed event properties. These targets are conditional on the
  receiver binding; event subscribers and live delivery remain unknown.
- `0x4F` reaches slot `+0xC0`, file-image target `0xACE810`. It passes DWORD
  `+0x28` to `0x986390`, which stores it at state `+0x28` and dispatches
  event `175` with property `bountyDefId` (`0x9863CB–0x98642D`). Runtime
  binding, event subscribers and delivery remain unknown.
- `0x50` reaches slot `+0xC4`, file-image target `0xACA100`. The handler
  iterates the message vector with eight-byte stride, searching two runtime
  tables of 36-byte rows by each record's first DWORD. An eligible match
  requires metadata byte `+0x21` nonzero and `+0x20` zero; the first table
  takes precedence. It may resolve text through `0x6A6B00 → 0x13122D0`.
  Record byte `+4` selects the log label `(Completed)` when nonzero and
  `(Incomplete)` otherwise (`0xACA12B–0xACA293`). The direct receiver does
  not write the 48-byte achievement state rows; it returns the vector count.
  ID meanings, loaded table contents, indirect helper effects, runtime binding
  and delivery are unknown.
- `0x51` reaches slot `+0xC8`, file-image target `0xACA2B0`. Its handler reads
  the QWORD's low DWORD as an ID, with state and metadata guards and an
  additional early-exit path. It can call `0x9379F0`; a matching metadata row
  with byte `+0x21` nonzero can lead to `0x937690` in mode 3, which increments
  a record's two-DWORD value with carry and may dispatch event `209` on a
  status change. Separately, a matching metadata path can dispatch event
  `210` with `name`, `achievementId`, and Boolean `isCombatAward`
  (`0xACA40B–0xACA4E2`, `0x937A3C–0x937A5F`, `0x9376F6–0x9378AB`).
  When global byte `+0x0F` is zero, a successful lookup yielding nonempty
  text with substring `eadshot` starting after the first character exits
  before both paths (`0xACA353–0xACA3BA`); the file-backed search is
  case-sensitive. On mode 3, `0x937690` increments the matched row even if
  its stored status was already 3, adds metadata DWORD `+0x10` to the state
  DWORD, stores the low `_time64` result at row `+0x28`, and updates its
  28-byte entries. Only the status-change branch dispatches event 209
  (`0x9376F6–0x9378AB`).
  A matching metadata row can also reach `0x937A70` regardless of byte
  `+0x21`: it formats context and localized row text using
  `PLAYER_RECEIVED_AWARD` when metadata byte `+0x20` is nonzero, or
  `PLAYER_UNLOCKED_ACHIEVEMENT` otherwise. With a current chat it passes
  the result and channel `achievement` to `0x6E3460`, which may dispatch
  event 335 subject to its own channel checks (`0x937A3C–0x937C71`,
  `0x6E3460–0x6E3605`).
  Runtime binding, event consumers and delivery are unknown.
- `0x52` reaches slot `+0xCC`, file-image target `0xACA530`. It stores message
  DWORD `+0x28` in the first DWORD of the object referenced by owner `+0x43C4`
  and returns that value (`0xACA539–0xACA56B`). A missing-state diagnostic
  does not visibly return early. That is the same state object whose first
  DWORD `0x937690` increments on mode 3 and whose 48-byte rows are initialized
  by `0x936670` (`0x49FF35–0x49FF64`, `0x937744–0x937747`). This direct
  receiver does not dispatch an event; runtime binding and delivery are unknown.
  Despite its name, VM `GetAchievementPointTotal` uses a different path:
  `0xA47850 → 0xA10030` reads owner `+0x4130` and, if nonnull, calls
  `0x1343450` with key `0x12D4C`, an empty text literal and type 2; otherwise
  it returns zero to the VM (`0xA32753–0xA3276D`, `0xA10030–0xA10085`).
  The literal is a file-backed NUL at raw `0x17504C5`, not the preceding
  `application/json` string. A connection between this keyed collection and
  owner `+0x43C4` has not been established. A whole-file scan of the pinned
  executable for little-endian `0x12D4C` found only raw `0xA1005D` in this
  getter; this does not exclude computed keys, indirect input, other files or
  runtime data. The conditional keyed `InventoryUpdate` path can populate
  the owner `+0x4130` collection with input-supplied keys and types; see
  `MatrixSecondaryGameProtocol.md`. Actual delivery of this key is unproved.
- `0x53` reaches slot `+0xD0`, file-image target `0xACA580`. If the message
  text `+0x34` equals `missions`, it clears the logical length of a state
  vector and copies the message records to it. Otherwise `0x937E40` searches
  a 48-byte-stride ordered record range by each message record's first DWORD
  and updates existing matches from native offsets `+8/+0xC/+0x10`, without
  an observed insertion. The QWORD is written at row `+0x18/+0x1C` and the
  final DWORD at row `+0x28`; repeated keys update the same matching row in
  input order (`0xACA588–0xACA64B`, `0x937E40–0x937ED4`). A
  missing-state diagnostic does not visibly stop either path. Runtime binding,
  state identities and delivery remain unknown.
  Separately, `0x936670` initializes those 48-byte achievement rows from
  metadata pointers whose underlying 36-byte row has `+0x21 == 1` and
  `+0x20 == 0`, passing metadata DWORD `+0x1C` as the key to `0x936B40`.
  On its ordinary append path the row starts with that key and DWORD 2,
  a copied vector of 28-byte entries, zero byte `+0x14`, zero QWORD `+0x18`,
  a pointer-count at `+0x20` from `0x9365B0`, and zero DWORDs `+0x24/+0x28`.
  Its 28-byte entries are indexed and receive text from the same
  24-byte-stride source described under `0x40`
  (`0x9366E0–0x93674D`, `0x936B93–0x936D1C`, `0x936DF1–0x936E4B`).
  Duplicate-key diagnostics and allocation-failure outcomes are unproved.
  The `missions` vector is searched by `0x8EE0C0` in 24-byte strides, returning
  the first matching key or a zeroed result on a miss. VM registration
  `GetMissionInfo` routes through `0xA476D0 → 0xA24240 → 0xA230F0`, which
  exposes the low DWORD of the returned QWORD as `timesCompleted`; for state
  3 and a nonzero returned key it passes the final DWORD, zero-extended, to
  file-backed `MSVCR120.dll!_localtime64` for formatted `completed_at` fields
  (`0xA324C4–0xA324DC`, `0x8EE0C0–0x8EE115`,
  `0xA23433–0xA23589`). Runtime conversion and presentation are unobserved.
  The other range is searched by `0x9368D0`, reached by VM entry
  `GetAchievementInfo` (`0xA47840 → 0xA0F880`); a miss returns null.
  A matched row with byte `+0x14` clear can initiate a separate
  `RequestAchievementStatus` path (`0x93695E–0x9369B4`). It requires a
  selected view with nonzero `+0x820` and signed `+0x0C > 3`; on the
  successful serialization path it submits channel 2 with 13 application
  bytes: owner QWORD with the low byte replaced by `04`, byte `A9`, and
  the row key as LE DWORD (`0x939540`, `0x93A500`, `0x93AF10`,
  `0x320900`). This outgoing `0xA9` is not the separately routed incoming
  `ChatPartyUpdate`, and response pairing remains unproved. On a gated result
  path, `0xA0F880` passes both DWORDs at row `+0x18/+0x1C` to a formatter
  using file-backed `%u`, then publishes the resulting string as
  `completion_count` (`0xA32736–0xA3274E`, `0xA0FDA3–0xA0FDED`).
  High-DWORD treatment by the formatter and runtime output are unverified.
  The file-backed usage for `Player.PlaySinImprint(achievement_id, vod_id)`
  identifies another consumer of the same ordered rows. `0xA10100` converts
  two arguments and subtracts one from the second. `0x937D70` requires a
  matching row and a signed index at least zero and below row `+0x20`, then
  obtains an indexed metadata DWORD and checks it against a separate tree;
  a match calls `0x4665E0` with that DWORD and `0x18`
  (`0xA1010F–0xA101DA`, `0x937D70–0x937DDE`). This consumer does not read
  the count fields written by `0x53`; metadata values and call effects are
  unknown. The indexed pointer range comes from catalog `0x14B5C12E`:
  `0x737C50` appends pointers to 12-byte rows into groups keyed by row DWORD
  `+0`, preserving input order and duplicates on normal allocation. It also
  builds separate groups keyed by row DWORD `+4`. `0x9365B0` returns the
  first group or an empty vector; the selected pointer's DWORD `+4` feeds the
  separate tree lookup (`0x32D5AF–0x32D5C5`, `0x737CA0–0x737D86`,
  `0x9365B0`, `0x937DAE–0x937DCE`). File-backed descriptor raw `0x19DB83C`
  specifies three type-3 fields at `+0/+4/+8`, hashes
  `0xAB9361F1/0x8B9910FF/0x0A8F47DA` (field array raw `0x1776490`).
  Those hashes do not establish field names or a network schema.
  Separately, `0x937EE0` skips an input key already in its state tree, and
  otherwise inserts it before looking up the catalog's `+4` group. Exactly
  one matching catalog row and an existing achievement row keyed by its `+0`
  cause an OR into achievement row `+0x24`: `1` shifted by catalog DWORD
  `+8` minus 1, with x86's five-bit shift-count masking. Zero or multiple
  matching catalog rows, or a missing achievement row, instead take logging
  paths (`0x937EF3–0x937FD1`). The helper's success path emits no event.
  A conditional keyed `UnlocksUpdate` path supplies first-list record keys
  for category `dialog_script`; see `MatrixSecondaryGameProtocol.md`.
  Runtime binding, delivery and effects remain unproved.
- `0x54` reaches slot `+0xD4`, file-image target `0xACA7E0`. It dispatches
  event `130` with `contentType` from shared text `+0x28`, `contentId` from
  DWORD `+0x2C`, and `duration` from the low DWORD of the QWORD at `+0x30`
  (`0xACA84D–0xACA89D`). Runtime binding, event subscribers and delivery
  remain unknown.
- `0x55` reaches slot `+0xD8`, file-image target `0xACA8E0`. It retains the
  shared text at `+0x28` and calls `0x8EDBD0`, which dispatches event `197`
  with that text as `action`, using an empty string if its pointer is null
  (`0xACA914–0xACA966`, `0x8EDC47–0x8EDC8B`). Runtime binding, subscribers
  and delivery remain unknown.
- `0x56` reaches slot `+0xDC`, file-image target `0xACDE30`. It passes the
  message tree and owner field `+0x43D0` to `0x927F60`. An empty tree returns;
  otherwise the helper inserts or updates destination tree entries by key,
  copies the QWORD and trailing DWORD, and dispatches event `222` with null
  payload arguments. It does not show removal of entries absent from the
  message (`0x927F6F–0x928070`). Runtime binding and delivery remain unknown.
- `0x57` reaches slot `+0xE0`, file-image target `0xACE310`. It resets the
  logical length of the state vector at owner field `+0x43D0` plus `0x90`,
  copies the message vector through `0x929920`, and dispatches event `227`
  with null payload arguments on normal continuation (`0xACE347–0xACE37C`).
  Event `227` is registered as `ON_JOB_LEDGER_UPDATED` (`0x3D9AA5–0x3D9AAF`,
  string raw `0x1748FB4`).
  Runtime binding, subscriber effects and delivery remain unknown.
- `0x58` reaches slot `+0xE4`, file-image target `0xACA980`. It passes the
  message DWORD and type 1 to `0x909120`. An existing key returns true; an
  absent zero returns false. An absent nonzero key clears the existing tree,
  sets state byte `+8`, and attempts insertion and resolution (`0x909120–0x9091B7`).
  Resolution may dispatch event `219`; failed resolution removes the inserted
  entry (`0x9092A0–0x909461`). Runtime binding and delivery remain unknown.
- `0x59` reaches slot `+0xE8`, file-image target `0xACA9D0`. It calls
  `0x90A7B0` on the tree in owner field `+0x43C8`, restores sentinel links,
  zeros its count and sets state byte `+8` to one (`0xACA9FB–0xACAA27`).
  It does not read the message argument. A missing-state diagnostic does not
  visibly return before the subsequent dereference. Runtime binding, fan-out
  and delivery remain unknown.
- `0x5A` reaches slot `+0xEC`, file-image target `0xACAA30`. It passes the
  DWORD `+0x28` and internal index 9 to `0x4BCBD0`, which looks up a
  24-byte-stride table and returns false if no match. When the current value
  at slot 9 differs from the matched value, `0x4AF9C0` can perform cleanup and,
  after a successful operation, store the input DWORD at vector element 9
  if present. Depending on the outcome, event `50` can be dispatched; the
  matched continuation may also call `0x94E4E0`, which conditionally dispatches
  event `129` (`0x4BCC2F–0x4BCD4A`, `0x4AF9C0–0x4AFAB0`,
  `0x94E521–0x94E66E`). Runtime binding and delivery remain unknown.
- `0x5B` reaches slot `+0xF0`, file-image target `0xACA660`. For a zero QWORD
  or a QWORD in `0xFFFFFFFFFFFFFF00..0xFFFFFFFFFFFFFFFF`, the final byte
  selects insertion or removal of the DWORD in a tree keyed by the first
  byte. For other QWORDs it selects insertion or removal in a separate
  QWORD-keyed tree; the first byte and DWORD are not directly used on that
  branch (`0xACA678–0xACA7CB`). Runtime binding and delivery remain unknown.
  In a separately gated object update, `0xB66BF0` tests either membership in
  byte-key `0x22` using the DWORD at `[[object+0x27C]+0x34]` or membership
  of the QWORD at object `+8` in the other set. Both paths obtain the state
  through the same manager field `+0x43BC` used by `0xACA660`
  (`0xB67107–0xB6714F`, `0xAC8AA0`, `0xB90180`, `0xB90440`).
  The QWORD helper counts the equal range and returns whether it is nonempty;
  its decompiler's constant-zero return omits the out-parameter update
  (`0xB90450–0xB90477`, `0xB90770`, `0xB90EE0`). A false-to-true transition calls
  `0x7A7B80` with ID 840 and sets object byte `+0x28D`; a true-to-false
  transition calls `0xFE9670` for 840 and clears the byte
  (`0xB67158–0xB671D2`). This numeric ID is not established as a UI event.
- `0x5C` reaches slot `+0xF4`, file-image target `0xACB860`, which dispatches
  event `122`. `idx` is a nonempty lookup text for the first DWORD, or the
  DWORD itself otherwise; `loc_message` uses that DWORD and `loc_header` is
  added only when the second DWORD is nonzero. A match for the first byte
  supplies `hint` and `hint_description`; the WORD indexes a duration table
  (e.g. index `0x3C00` yields float `1.0`). The final byte is stored
  unnormalized in the tag-3 `persistent` property (`0xACB8DB–0xACBA78`,
  `0xC24424–0xC24427`). Duration units, runtime tables, binding and delivery
  remain unknown.
- `0x5D` reaches slot `+0xF8`, file-image target `0xACBF40`. If receiver
  `+8` is non-null, it combines each body WORD with the high 16 bits of
  `[receiver+8]+8`, adjusting by `0x10000` when the instruction-level
  difference exceeds `0x8000`; ties are not adjusted. It passes both results,
  the first byte, and 3 if the last byte is zero (otherwise 2) to `0x3343B0`
  (`0xACBF4F–0xACBFD0`). That helper records a 16-byte entry only when the
  first byte is at most 10, state `+6` is zero and `+5` is nonzero; its write
  index wraps modulo 3000 (`0x3343B0–0x3344F4`). Runtime binding and delivery
  remain unknown.
- `0x5E` reaches slot `+0xFC`, file-image target `0xACBFE0`. When receiver
  `+8` is non-null, it reconstructs the first three WORDs around the high
  16 bits of `[receiver+8]+8`, with `0x10000` adjustments for differences
  exceeding `0x8000`. Subject to instrumentation gates, it submits five
  float values to `0x481430`: reference minus reconstructed third, reconstructed
  first minus second, first minus third, fourth WORD, and fifth WORD
  (`0xACC008–0xACC310`). Units, runtime binding and delivery remain unknown.
- `0x5F` reaches slot `+0x100`, file-image target `0xACC330`. When the
  instrumentation state byte `+4` is nonzero and `+5` is zero, it passes
  the WORDs as floats to `0x481430`, in native-offset order `+0x28`, `+0x2A`,
  `+0x2C`, `+0x2E`, `+0x32`, `+0x30`, `+0x36`, `+0x34`, `+0x38`, `+0x3A`,
  `+0x3C`, `+0x3E`, `+0x40` (`0xACC35B–0xACC95B`). Field meanings, runtime
  binding and delivery remain unknown.
- `0x60` reaches slot `+0x104`, file-image target `0xACC980`. Subject to the
  same instrumentation gates, it converts the four WORDs to floats and passes
  them to `0x481430` for state offsets `+0x38C`, `+0x39C`, `+0x3AC`, and
  `+0x3BC` (`0xACC980–0xACCB5B`). Field meanings, runtime binding and
  delivery remain unknown.
- `0x61` reaches slot `+0x108`, file-image target `0xAC9740`. The receiver
  reads 22 DWORDs across the message and returns the last, without dereferencing
  vector pointers or directly updating state (`0xAC9740–0xAC9750`). Separate
  fan-out may still have effects; runtime binding and delivery remain unknown.
- `0x62` reaches slot `+0x10C`, file-image target `0xACB650`. When a global
  gate is set it removes the DWORD-keyed range from receiver `+0x4C` and, for
  a nonempty vector, installs a copy and clears an associated vector.
  Independently, if `0x60FB60` returns non-null, it passes the vector and
  DWORD to `0x60FBD0` with byte values 0, 1, and other mapped to modes 0, 1,
  and 2 respectively (`0xACB684–0xACB77E`). The mode-0/1 path reads a first
  resulting point without an adjacent emptiness check (`0x60FE51–0x60FE67`);
  runtime behavior and binding remain unknown.
  Before incoming-key handling, `0x60FBD0` calls `0x60F990`, which may submit
  outgoing metadata ID 22 independently of the received key. It requires
  `0x6112C0` to return false, nonzero manager `+0x30`, clear byte `+0x34`,
  and a selected view with nonzero `+0x820` and signed `+0x0C > 4`.
  The unsigned 64-bit difference between `1000 *` the unsigned return of
  `0x1AC4D24` and view QWORD `+0xD0` must be at least `0x2DC6C0`;
  the new timestamp is stored before submission (`0x615477–0x6154DD`).
  `0x6112C0` suppresses this path for mode byte 2 or 3, or when its global
  byte `+0x40` is clear (`0x6112C0–0x611351`).

  For this caller, `0x617A10 → 0x6182C0` writes a 38-byte application
  buffer: view QWORD `+0x878` LE, byte `16`, descriptor DWORD `[6]` LE, a
  zero byte, then six 32-bit descriptor values `[0]..[5]` LE. The view QWORD
  overwrites the constructor's initial target; the byte is not a string.
  `0x616E10` conditionally submits the buffer on channel 2. After the gate
  passes, `0x60F990` advances its local cycle and updates matching state
  without checking the send result (`0x60F9BA–0x60FAE6`). Values, timing
  units, transport acceptance, and any response pairing are unknown.
  Two observed producers populate the seven-DWORD descriptor: `0x60F3B0`
  copies three values from offsets `+4..+0xC` of an object returned by
  virtual slot `+0x44`, three from a matched row's value object `+0xC..+0x14`,
  and the row DWORD `+8`. `0x60F450` uses the same getter for its first
  three values, three supplied floats for the next three, and its lookup
  argument for the final DWORD. It checks the supplied floats against six
  bounds before enqueueing (`0x60F3B0–0x60F418`, `0x60F450–0x60F5BA`,
  `0x613360`). Their precise semantics, coordinate system, and getter's
  runtime target remain unknown.
- `0x63` reaches slot `+0x110`, file-image target `0xACCBE0`. Second text
  `chat` selects channel `notification`, and `announce` selects `broadcast`;
  both use author `EncounterDebug` and the first text as message if the
  current-chat lookup succeeds. `0x6E3460` can dispatch event `335` subject
  to its gates. Other second-text values take a logging path
  (`0xACCBEB–0xACCCEB`). Runtime binding and delivery remain unknown.
- `0x64` reaches slot `+0x114`, file-image target `0xACCD00`. It calls
  `0x977150` only for version WORD 2; other versions take a diagnostic path.
  The helper removes any existing matching QWORD-keyed entry, stores a
  replacement, parses the two blobs and traverses the tree. A nonempty
  helper-produced vector can trigger event `360` with `encounterId`,
  `encounterType`, and `encounterEvent`; tree
  processing can also trigger event `362` (`0x9771AB–0x9774C0`). The complete
  embedded-blob schemas are unresolved.
  For each tree row, `0x9774C0` calls `0x88BF80`, processes each 24-byte
  vector item through `0x88C1B0`, then calls `0x88BE20`. When the latter's
  context byte `+8` is set, it emits event `362` with `op: "add"`, QWORDs
  `cardId` and `targetObj`, and optionally `templateName` (`0x88BE4C–0x88BF24`).
  `0x88BF80` can also call that helper when its lookup gates pass and the
  matched object's `+0x140` is nonzero; the final call remains separate.
  For an item, `0x88C1B0` emits `op: "update"` with `cardId` and `targetObj`
  only when context byte `+8` is set and the pair from `0x35E700` differs
  from saved `+0x10/+0x14` (`0x88C242–0x88C2CE`). These are static paths;
  subscriber behavior and field semantics remain unknown.
  The WORD-length descriptor blob is read by `0x9752D0` before the
  remaining-slice reader `0x975660` (`0x97723B–0x97724C`). On normal parsing
  its layout is a NUL-terminated state text, followed until exhaustion by
  records `key:u8, type_flags:u8, count:u8, text:NUL-terminated bytes`;
  type 4 additionally reads a NUL-terminated text. The low seven type bits
  must be below 9; bit 7 is saved separately. The count is literal, including
  255; zero reaches a diagnostic, and a count above one sets the descriptor
  flag (`0x975349–0x9755C6`). The full key byte is inserted, but the
  subsequent `0x975660` lookup masks its header to seven bits, so inserted
  keys above 127 cannot match that lookup. Duplicate keys reach an insertion
  diagnostic. These descriptors dynamically define types and counts; fixed
  key meanings, encoding and malformed-input outcomes remain unknown.
- `0x65` reaches slot `+0x118`, file-image target `0xACCD70`. Helper
  `0x977750` looks up the full QWORD and, on a match, processes the
  remaining-slice blob before the WORD-length blob. The former can trigger
  event `360`, then event `359` when an associated type string is nonempty.
  Event `359` is emitted once after the event-360 loop when that blob and
  type string are nonempty, even if the loop has no entries; its sole
  property is the input QWORD `encounterId` (`0x9777D4–0x97793D`). It is
  registered as `ON_ENCOUNTER_UI_UPDATED` at `0x3DA571–0x3DA583`.
  The remaining-slice reader `0x975660` continues until the slice is
  exhausted. Each record starts with a byte whose low seven bits select an
  existing descriptor; if that descriptor has more than one 24-byte element,
  an index byte follows. Bit 7 is stored on the selected element and, when
  set, skips the payload without clearing old fields. No adjacent index bounds
  check is visible. `0xFF` is a header, not a terminator. For bit 7 clear,
  the file-backed jump table at raw `0x975A94` selects:

  | Descriptor type | Payload |
  |---|---|
  | 0, 1 | LE32 |
  | 2, 3 | LE64 |
  | 4, 6 | LE16, sign-extended in state |
  | 5 | None; may append descriptor text for event 360 |
  | 7 | Flags byte, then LE32 if bit 1 is set, otherwise LE64 |
  | 8 | Byte, zero-extended in state |

  Descriptor definitions and type semantics are not established. The
  static reader's missing-descriptor and insufficient-input paths reach
  exception machinery; caller handling is unknown.
  In the latter, a record whose key's low byte is `0xFF` enters creation
  through `0x9774C0`: its vector can trigger `update`, and its final
  `0x88BE20` call can trigger `add` independently of the earlier
  `0x88BF80` target-lookup gates. Otherwise a nonzero count processes
  indexed values through `0x88C1B0` and can trigger `update`; a zero count
  removes an entry through `0x977630` and can trigger `remove`
  (`0x977A48–0x977CB3`). The shared event-362 context-byte, changed-value
  and payload conditions are described for `0x64` and `0x66`. Delivery and
  malformed-input behavior remain unknown.
- `0x66` reaches slot `+0x11C`, file-image target `0xACCDB0`. Helper
  `0x977F20` looks up the full QWORD; for a match it calls `0x977E20` before
  unlinking and cleaning up the entry. A nonempty associated text permits
  event `361` with `encounterId` (`0x977E75–0x977ECC`, `0x977F43–0x977F7F`).
  It also drains child entries through `0x977630`; a nonnull child with
  context byte `+8` set reaches `0x88AE40`, which clears that byte and emits
  event `362` with `op: "remove"`, QWORDs `cardId` and `targetObj`, and
  optionally `templateName` (`0x977F55–0x977F6B`, `0x97772D–0x977731`,
  `0x88AD93–0x88AD99`, `0x88AE7B–0x88AFF8`). Event subscribers and delivery
  are unknown.
- `0x67` reaches slot `+0x120`, file-image target `0xACCDF0`, which can
  dispatch event `167` with `text`. It adds `dur` and `banner_type` only for
  nonzero corresponding DWORD and byte values. Nonempty vector entries form
  formatting arguments: tag 0 uses text, 1 formats the DWORD as `%u`, and 2
  formats the float as `%.2f` (`0xACCDF0–0xACD395`). Unknown tags provide no
  argument and are skipped, compacting later argument indices; an empty
  vector instead passes the DWORD at message `+0x28` to an
  indirect resolver (`0xACCEAF–0xACCEC9`). Event `167` is registered as `ON_NOTIFY`
  (`0x3D95B7–0x3D95C3`, string raw `0x17489A0`); the event call is not gated
  by the optional `dur` or `banner_type` values. With a nonempty vector,
  `0xACD26F–0xACD287` passes the key and formatted argument vector to
  `0x3909C0`, which calls `0x6A8AB0` (`0x3909C6–0x3909E8`). A zero key
  copies its initially empty shared-text value and bypasses both the
  nonzero-key lookup and substitution path (`0x6A8ADA–0x6A8B59`; empty
  literal raw `0x17455B9`). This zero-key result is specific to the nonempty
  vector route. For the empty-vector route, one file-image candidate is
  `0x3906F0`: initializer `0x31C9F0` installs wrapper vtable VA `0x1C608E4`,
  whose second entry targets `0x312710`; that routine stores a constructed
  object at VA `0x1E00100`. The object's constructor `0x38FC50` installs
  vtable VA `0x1C629B8`, whose slot zero targets `0x3906F0` (file-backed
  entries raw `0x185F4E8` and `0x18615B8`). The candidate passes an empty
  argument vector to `0x3909C0`. Actual runtime initialization, selected
  manager, lookup text and virtual postprocessing remain unknown.
  In the first template form, a leading byte `1..24` counts three-byte
  records preceding the NUL-terminated base text. Each record selects an
  argument and a position computed from signed bytes as `64 * second + third`;
  an unsigned comparison clamps it to the current text length. Valid
  arguments are inserted in record order, and missing indices are skipped
  (`0x6A8CE7–0x6A8E2E`). Lookup contents, other template forms, postprocessing
  and malformed-input outcomes remain unknown.
- `0x68` reaches slot `+0x124`, file-image target `0xACD440`. A successful
  first-DWORD lookup can dispatch event `176` with `title_label`,
  `sponsor_label`, `brand_label`, `icon_id`, `duration`, and
  `sponsored_by_name`; the last two come from the message's second DWORD and
  text. A lookup miss or null record takes a logging path
  (`0xACD4BE–0xACD5CA`). The lookup uses table VA `0x1E5A830`; its initializer
  `0x74AF80` builds entries from supplied `0x18`-byte records keyed by their
  DWORD at `+0x14`. The selected record supplies the title, sponsor, brand,
  and icon from `+0`, `+0x10`, `+8`, and `+4`, respectively; the first three
  pass through an indirect resolver (`0xACD4E1–0xACD57E`). Runtime table
  contents and resolver targets remain unknown. Event `176` is registered
  as `ON_MONEY_BOMB_BANNER` at `0x3D9674–0x3D9680`, string raw `0x1748AF8`.
- `0x69` reaches slot `+0x128`, file-image target `0xACD610`. It copies the
  64-byte body and adds the image float constant 1.5 to the copy at `+0x38`.
  When an obtained object's byte `+0x18C` is nonzero and its pointer `+0x14C8`
  is non-null, it sets the pointee byte `+0x108` and copies the modified body
  to pointee `+0xC8` (`0xACD62E–0xACD67E`). A null obtained pointer is still
  dereferenced by this path; successful null-path behavior is not established.
  The constructed pointee's vtable VA `0x1C6FE28` has slot `+0x40` targeting
  `0x933CD0` (file-backed raw `0x186EA68`). When invoked through that
  unchanged vtable with pointee byte `+0x108` set, its override copies the
  64-byte value from `+0xC8` to pointee `+8` and `+0x48` and places DWORDs
  from `+0xD8/+0xDC/+0xE0` in a caller output. The modified `+1.5` value is
  instead at pointee `+0x100`; the override does not clear the flag
  (`0x9349F3–0x934A19`, `0x93500D–0x93504D`). Runtime vtable identity,
  field meanings and invocation remain unknown.
- `0x6A` reaches slot `+0x12C`, file-image target `0xACDED0`. Under a global
  object gate, the second QWORD selects an optional object; zero and
  `0xFFFFFFFFFFFFFF00..0xFFFFFFFFFFFFFFFF` bypass lookup, otherwise the lookup
  key has its low byte cleared. A found object invokes virtual slot `+0x70`.
  The result or null, first QWORD and constant 12 go to `0x369080`
  (`0xACDED6–0xACDF5C`).
- `0x6B` reaches slot `+0x130`, file-image target `0xACDF70`, which passes
  the three DWORDs as floats, the QWORD, 12 and 60 to `0x368EA0`. That helper
  conditionally sets a temporary object's location, calls `0x369080`, passes
  60,000 to `0x100C5D0` and cleans up. A null temporary object reaches a
  subsequent dereference (`0x368EA0–0x369002`). The shared `0x369080` branches
  on the signed QWORD and optional object: a positive value passes its low
  DWORD to `0x360420`, while a nonpositive value passes the negated low DWORD
  to `0x369660` or `0x369A30` depending on whether that object is present
  (`0x369087–0x3690FC`). A creation/cache-miss path from `0x360420` calls
  `0x363590`, which searches 16-byte records by DWORD `+8` using `0x376100`
  (`0x3604C4`, `0x3635FE–0x36361D`, `0x37612E–0x376151`). The record base
  and count are populated from lookup key `0xED0EA4DD`
  (`0x32C1E4–0x32C1F9`). The compiled catalog at raw `0x19DC444` identifies
  16-byte rows for that key. The startup load path composes a configured
  DB path with `clientdb.sd2` and conditionally invokes the table-publishing
  callback after parsing (`0x30926D–0x309331`, `0x13104A7–0x13104BB`).
  Table name, runtime file selection and contents remain unknown.
  Audible playback and live delivery remain unproved.
- `0x6C` reaches slot `+0x134`, file-image target `0xACDFA0`, which passes
  the DWORD, constants 12 and 0, and the vector to `0x466790`. That helper
  conditionally selects or creates state after a DWORD lookup; a nonempty
  vector participates in selection using its first record
  (`0x4667C3–0x4669B6`). A lookup miss or record DWORD `+8 == 0` bypasses
  state processing; record byte `+0x22 == 1` selects the manager's primary
  state (`0x4667C3–0x466881`). For a selected state, `0x465A10` skips if its
  byte `+0xA9` is nonzero or DWORD `+0x94` matches the input key. Otherwise
  it looks up metadata byte `+0x26` in table VA `0x1E55350` and calls
  `0x4653F0` with the vector only on a hit with nonzero value
  (`0x465A3D–0x465ABE`). Runtime table contents and indirect effects remain
  unknown; the allocation-failure path is not established as safe. For a
  nonempty vector, a candidate's pair is loaded from its `+0x58` pointee
  `+8/+0xC` only when that pointer is non-null and candidate `+0xA0` is neither
  zero nor one; otherwise the pair is `(0,0)`. It compares both DWORDs with
  the first vector record and also accepts a separate empty-state condition
  (`0x4668A0–0x466933`). In `0x4653F0`, a one-record vector can copy both
  DWORDs unchanged to `+8/+0xC` of each internal item when its constructed
  group count is at most one (`0x465720–0x465758`). Multi-record resolution
  masks the first input DWORD's low byte before lookup while preserving the
  second (`0x464187–0x4641A6`). The later queue scan checks for a duplicate
  input key in either of an existing item's first two DWORDs only within
  the metadata-priority-scanned prefix; on a match it takes the discard path
  (`0x465B30–0x465B5A`, `0x465BE3`). On the non-primary-state branch, an
  empty vector requires the matched metadata record's first DWORD to be
  nonzero before state creation (`0x4669D2–0x466A29`).
- `0x6D` reaches slot `+0x138`, file-image target `0xACDFC0`. If the manager's
  first pointer is non-null it passes the DWORD, constant 12, and Boolean
  trailing byte to `0x465D40`, which conditionally updates state and removes
  matching list entries. The direct receiver does not pass the parsed vector
  (`0xACDFC0–0xACDFE7`). In `0x465D40`, the Boolean and a match against
  state `+0x94` gate updates to `+0xA0` and `+0x98`
  (`0x465DC2–0x465E33`). Independently, the list at `+0x48` is scanned for
  entries whose first DWORD matches the input or whose nonzero second DWORD
  matches it. Matches receive `+0x10 = 3`, are passed to `0x466160`, then
  released and unlinked (`0x465E39–0x465E8F`). `0x466160` appends to another
  list and trims its count to at most 32 (`0x466160–0x4661C4`). That list also
  has another writer; a separate consumer logs it as `Dialog History`, with
  status 3 labeled `Dequeued` and other statuses `Played` (`0x464FD0`,
  `0x4661D0–0x4662CF`). Those are diagnostic labels, not proof of playback.
  For a true Boolean and matching state key, when state `+0xA0` is 4 and its
  current item's `+0x10` is 1, the helper selects an interrupt branch.
  After the list scan, a nonnull selected/default object, a successful
  `0x1010BA0` lookup for 101, and global byte `0x1E4AB77` gate a call to
  `0x101D710` (`0x465DD9–0x465E18`, `0x465EAF–0x465F59`). Runtime effect
  and audible playback remain unknown.
- `0x6E` reaches slot `+0x13C`, file-image target `0xACD6A0`. It dispatches
  event `239`, supplying the first three DWORD bit patterns as float-typed
  `x`, `y`, `z`. A nonzero fourth DWORD can select registry text for `type`.
- `0x6F` reaches slot `+0x140`, file-image target `0xACD800`. It dispatches
  event `239`, supplying the QWORD as `encounterMarkerId`. A nonzero DWORD
  can select registry text for `type` (`0xACD8A8–0xACD916`).
  Event `239` is registered as `ON_MAP_PING` at `0x3D9B9F`, with its string at
  raw `0x17490E4`. The type DWORDs at message `+0x34` and `+0x30`,
  respectively, use lookup `0x327890` on table VA `0x1E5A4F0`. Zero keys,
  missing entries, or zero entry values skip the `type` field; other values
  are passed to `0x13122D0` and the resulting pointer and measured length to
  the property builder (`0xACD74F–0xACD79C`, `0xACD8AD–0xACD8FD`).
  Initialization `0x74A750` indexes supplied eight-byte records by their
  DWORD at `+4`, retaining a pointer to each record; the receiver resolves
  its string from the record at `+0`. The loader uses catalog key
  `0x8EA547DF` for these records (`0x32F34F–0x32F366`,
  `0x74A775–0x74A7AA`; catalog raw `0x19DC82C`). This catalog key is not a
  ping type. File-backed field descriptors at raw `0x177BF0C` describe
  four-byte type-11 `+0` and type-3 `+4` fields, with hashes `0x2108BA1B`
  and `0x05F38D1E`. For the string-reference DWORD `v`, `0x13122D0` uses
  displacement `(v >> 1) & 0x7FFFFF` and length `v >> 24` when even; when
  odd, it reads a LE WORD length at backing offset `v >> 1` and uses
  displacement `(v >> 1) + 2`. The odd length read precedes the range
  diagnostic, and its behavior if the diagnostic returns is unresolved.
  A zero length returns null; cached decoding and backing data depend on
  runtime state. Loaded DWORD-to-text mappings and event delivery remain
  unknown.
- `0x70` reaches slot `+0x144`, file-image target `0xACDFF0`. It dispatches
  event `363` with the QWORD as `encounter`. If the blob is nonempty it
  appends one zero byte and supplies the blob as `data`
  (`0xACE08D–0xACE0DF`). The `Encounter.RequestPublicInfo` script
  registration uses callback thunk `0xA47D90` to `0x9DF6E0`
  (`0xA3317A–0xA33194`). It checks that a helper-returned argument's low
  byte is `0x31`, then, given a selected view with nonzero `+0x820` and
  signed `+0x0C > 4`, builds outgoing metadata ID 25. `0xA4B720` writes
  the view's two context DWORDs, compact ID `0x19`, and the argument's
  QWORD: 17 application bytes submitted on channel 2
  (`0x9DF71B–0x9DF78C`, `0xA3BAA0`, `0xA4B797–0xA4B7AE`, `0xA45B0E`).
  The names suggest a public-info request, but correlation with selector
  `0x70`, argument semantics and delivery are unproved.
- `0x71` reaches slot `+0x148`, file-image target `0xACE130`. It dispatches
  event `365`, with `data` only if the blob is nonempty (`0xACE1A2–0xACE1CF`,
  `0xC24780`). Embedded blob semantics and actual event delivery remain
  unknown. For both `0x70` and `0x71`, `0xC24780` stores a nonempty blob in
  a type-7 property value without parsing it (`0xC247B7–0xC24838`). The
  `0x70` appended-byte operand at `0xACE0B2` is PE VA `0x1B53F77`, mapping
  to raw `0x1752B77` and byte `0x00`. The image registers event 363 as
  `ON_ENCOUNTER_INFO` and 365 as `ON_ACTIVE_ENCOUNTERS` through manager slot
  `+0x28` (`0x3DA5CB–0x3DA601`; strings raw `0x1749C4C` and `0x1749CD4`).
  Runtime listener binding remains unknown. The
  `Encounter.RequestActiveEncounters` script registration pairs its name
  with thunk `0xA47DA0` to `0x9DFA20` (`0xA33199–0xA331B3`). That callback
  constructs outgoing metadata ID 26 and calls `0xA3BB40` on the selected
  view without an intervening null check; the gate dereferences the view and
  requires `+0x820` nonzero and signed `+0x0C > 4`. On its passing path,
  the writer emits the view's two DWORDs at `+0x878/+0x87C` followed by
  compact ID `0x1A`, with no additional body in this writer: nine
  application bytes submitted on channel 2 (`0x9DFA65–0x9DFA91`, `0xA3BB40`,
  `0xA4B887–0xA4B899`, `0xA45C3D`). No null-view outcome, transaction
  correlation with selector `0x71`, or delivery is established.
- `0x72` reaches slot `+0x14C`, file-image target `0xACAA70`. It passes the
  tree to `0x9090A0`, which calls `0x909120` using each pair's second DWORD.
  An existing key returns without replacement; a missing zero returns false;
  a missing nonzero clears existing state and enters a path that can dispatch
  event `219` and conditionally request `FindServiceProvider`. Since the
  walker continues after each call, a later distinct missing nonzero key can
  clear an entry inserted for an earlier key (`0x9090B7–0x909109`,
  `0x90916A–0x9091B7`). Submission has further gates (`0x909120`, `0x909980`,
  `0x90CFD0`).
  In `0x9092A0`, the request is gated by a separate output flag from
  `0x9D4C00`, not by that helper's return byte, which instead gates the
  subsequent event/state path (`0x9093B2–0x909416`). The request constructor
  takes byte 1 and two owner DWORDs; the first is transformed as
  `(value & 0xFFFFFF04) | 4` (`0x9099AA–0x9099CE`). A non-null selected
  remote-view pointer is required; `0x90CFD0` further requires nonzero
  `[view+0x820]` and signed `[view+0x0C] > 3`.
  `0x910130` writes the two DWORDs, compact code `0xC3`, and request byte
  `1`, in that order: ten application bytes on this path
  (`0x90F42B–0x90F45E`, `0x9101A7–0x9101BE`, `0x325BE0`, `0x320900`,
  `0x3273D0`). The buffer is passed with numeric route 2 to the submission
  routine, whose channel-2 fragmentation is documented in
  `MatrixConnectionTransport.md`; this is distinct from parsed-message route
  2. The DWORD meanings, eventual peer and actual delivery remain unknown.
  The caller initializes the request flag to zero and passes `a6=0` to
  `0x9D4C00`, so its early threshold store is skipped. After a successful
  lookup and nonempty prerequisite record range, the helper's final store sets
  the flag if an aggregate remains nonzero. That aggregate begins at one and
  can be cleared by count comparisons or zero flags from recursive calls
  (`0x9D4C6D–0x9D4D94`, `0x9D4EF0–0x9D4EFB`,
  `0x9D50DA–0x9D50E2`, `0x9D5164–0x9D516E`, `0x9D5245–0x9D5250`,
  `0x9D4FBC–0x9D4FC3`).
  If a matched record has a nonempty `0x14`-byte-stride range at `+0x18`
  but an empty range at `+0x0C`, the helper sets the request flag and returns
  zero; the caller attempts the request, then removes the inserted entry
  rather than dispatching event 219 (`0x9D4C2B–0x9D4C2D`,
  `0x9D4CA5–0x9D4CBC`, `0x9D4D7E–0x9D4D94`,
  `0x9D4FC0–0x9D4FC8`, `0x9093EA–0x909427`). This does not establish a
  request-response pairing with any incoming message.
  Recursive calls may take an early threshold path: it compares `a7` against
  the sum of `0x1343450` and `0x1342750` results
  for the prerequisite range's first record key. `0x1342750` counts
  linked nodes whose referenced record starts with that key
  (`0x1342753–0x1342776`). `0x1343450` also participates in later per-record
  comparisons: on its aggregate-vector branch, it returns a sole entry's
  `+8` DWORD or sums those DWORDs for a multi-entry vector, except that a
  null entry pointer or zero associated length returns the current entry's
  `+8` DWORD instead (`0x13434F5–0x1343543`). Other string-selection paths
  exist. The stored values and recursive-result semantics remain unresolved.
- `0x73` reaches slot `+0x150`, file-image target `0xACAAC0`. Helper
  `0x8EDD10` stores the scalar at state `+0x28`, zeros `+0x2C`, rebuilds a
  vector using matching old records or, for unmatched keys, matching
  36-byte metadata records; a newly created record has `+4` set to 3
  (`0x8EDDF7–0x8EDECA`). Catalog key `0xB1B6829E` supplies the metadata
  pointer and count (`0x32C307–0x32C31E`, `0x737070`); its file-backed
  descriptor at raw `0x19DB9F4` specifies 36-byte rows and 12 fields.
  File-backed descriptors for row `+0x1C/+0x20/+0x21/+0x22/+0x23` have
  hashes `0x05F38D1E/0xC7B2FCCF/0xBE387CBE/0xB7C7A10B/0x7AC82341`
  and type codes `3/1/1/1/1`, respectively (raw `0x17765BC–0x177661F`);
  the hashes do not establish field names.
  The unmatched-key search compares row DWORD `+0x1C` unsigned; matching
  metadata byte `+0x23 == 3` selects state vector `+0x0C`, otherwise
  vector `+0` (`0x8EDE5B–0x8EDEBF`, `0x8EC806–0x8EC83C`).
  On normal continuation, including an empty
  collection, it dispatches event `213` with `playVO`: whether the unsigned
  64-bit difference between the value returned via `0x1AC48D8` and the
  zero-extended scalar is less than `0x12C` (`0x8EDD59–0x8EDD92`,
  `0x8EDF2F–0x8EDF55`). File-backed PE imports identify that slot as
  `MSVCR120.dll!_time64`; runtime binding and result are not observed.
  Event `213` is registered as `ON_NEW_DAILIES`
  (`0x3D997D–0x3D9989`, string raw `0x1748EBC`). VM entry `GetMissionIds`
  maps to thunk `0xA476A0 → 0xA22400` (`0xA32464–0xA3247C`, key raw
  `0x17A8B8C`). Subject to its root and state gates, this reader walks both
  state vectors in `0x14`-byte strides and inserts each record's first DWORD
  into a sequentially indexed VM table (`0xA22460–0xA2255A`). Units, scalar
  meaning, metadata semantics, and runtime delivery remain unresolved.
- `0x74` reaches slot `+0x154`, file-image target `0xACDD40`. On normal
  continuation it finds or inserts the text key in state `+0x2C`, writes both
  DWORDs, and calls `0x909B40`. That helper builds local `leaderboard` and
  `counter` properties using the key and first DWORD, then dispatches event
  `230` with two zero arguments, not the local property object
  (`0xACDD79–0xACDDD2`, `0x909BB5–0x909C17`). Event 230 is registered as
  `ON_GLOBAL_COUNTER_UPDATED` (`0x3D9ADC–0x3D9AEE`, string raw `0x1749034`);
  runtime listeners remain unknown. VM entry `RequestGlobalCount`
  (`0xA30FF3–0xA3100D`, key raw `0x17A7DFC`) uses thunk
  `0xA46BB0 → 0x9F6C50`, reaching `0x909A00`. Its cadence gate either calls
  the cached-event path or constructs metadata ID 29 (`0x909A2E–0x909AB9`,
  `0x81321D–0x81324A`). The callback accepts VM tag 4 as text, calls a
  conversion helper for tag 3, and passes null to the shared-text helper for
  other tags (`0x9F6CD1–0x9F6D1A`); it returns zero after the request call.
  The cadence comparison is unsigned; the below-interval branch calls
  `0x909B40`, whereas a failed send gate has no visible local fallback.
  With a selected view, `0x90C4E0` requires nonzero
  `+0x820` and signed `+0x0C > 4`, then copies view `+0x878/+0x87C` to the
  descriptor and calls `0x90E2B0`. Writer `0x90F8D0` emits those two DWORDs
  little-endian, compact ID `0x1D`, and the request text including its
  terminator: `10 + L` application bytes for stored text length `L`
  (`0x90F941–0x90F98E`). On its successful serialization path the sender
  submits on channel 2 (`0x90E342–0x90E37E`). The caller passes the selected
  view directly to this gate, which dereferences `+0x820` without a null check
  (`0x909A82–0x909A89`, `0x90C4E0–0x90C4EE`). Null-view outcome,
  request/response correlation and delivery are not established.
- `0x75` reaches slot `+0x158`, file-image target `0xACDDE0`, and passes both
  collections to `0x909C60`. The helper clears and repopulates state `+0x4C`
  from the first collection. For each second-collection entry it finds or
  inserts its text key in state `+0x2C` and writes the DWORD; absent keys in
  that latter state are not cleared by this path (`0x909C72–0x909D4A`).
  For a given key, `0x74` writes record `+0x18/+0x1C`, whereas `0x75`
  writes `+0x10`, preserving the other fields (`0xACDDC5–0xACDDCC`,
  `0x909D47–0x909D4A`). During parsing, duplicate text keys replace the
  first collection's entire nested vector or the second collection's DWORD,
  respectively, on normal continuation (`0x841390`, `0x841526–0x841530`,
  `0x83FF20`, `0x355DB0`, `0x355F5C–0x355F68`).
  Reader `0x9F65E0` accesses both collections, exposing group `id` and a
  `milestones` collection whose records contain `milestone` at `+0`, `msg`
  from the pointer at `+8` with an empty-string fallback, and `achieved_at`
  at `+0xC` (`0x9F6793–0x9F6811`, `0x9F68F3–0x9F69E6`,
  `0x9F6A69–0x9F6AA1`). For each group it looks up the key in the second
  collection and formats its DWORD as `%u` for an outer key. A miss takes a
  diagnostic path but rejoins before the value load
  (`0x9F6AB3–0x9F6B3E`); the miss-path runtime outcome is unknown. An empty
  first collection takes the empty-VM-table path (`0x9F66B7–0x9F66E7`).
  The VM builder associates `RequestGlobalMilestoneInfo` with thunk
  `0xA46BA0 → 0x9F65E0` (`0xA30FD4–0xA30FEE`, key raw `0x17A7DE0`);
  the reader's separate usage text calls the nested `msg` field `message`.
- `0x76` reaches slot `+0x15C`, file-image target `0xACE210`, which walks the
  native records and passes fields to `0x6E2590`. With an absent blob and
  current chat, the helper can reach display event `335` and chat logging;
  with a present blob it calls structured-chat consumer `0x6E3670`
  (`0xACE225–0xACE286`, `0x6E25B9–0x6E2678`).
- `0x77` reaches slot `+0x160`, file-image target `0xACE2A0`. If the root
  and its `+0x4D20` pointer are non-null, it passes the QWORD and structure
  at message `+0x30` to `0x4C9250`. That helper inserts or finds a state-map
  entry, swaps the structure with it, stores an opaque two-DWORD result and
  dispatches event `356` (`0x4C9250–0x4C9354`). Map lookup hashes the first
  key DWORD but matches both DWORDs (`0x4E3490–0x4E3504`); the swapped
  structure begins at entry `+0x14` and the `_time64` output pair at `+0x38`.
  Event 356 contains the QWORD as `player_id` in a type-5 value
  (`0x4C9337–0x4C9354`, `0xC245E4–0xC245ED`) and is registered as the
  image spelling `ON_PLAYER_LOADOUT_RECIEVED` (`0x3DA532–0x3DA544`, string
  raw `0x1749C30`). `Remote.GetLoadout` (`0xA2EBC0`) passes entry `+0x10`
  to converter `0xA04EC0`. The converter reads the cached structure: its
  `id` is the response DWORD at message `+0x30` or `+0x34`, and `name`
  comes from message `+0x38`; `player_name` instead comes from entry `+0x10`.
  The index is 1 if `0x30EBB0` returns 3 and 0 otherwise, both for the ID
  and for a `0x2E0`-stride vector record. No vector-length check is visible
  before selected-record reads (`0xA2EC32–0xA2EC4A`,
  `0xA04F32–0xA050CF`). The record's DWORDs at `+0xF8/+0x1F0` become
  `chassis`/`backpack`; its byte at `+0x2D8` becomes the image spelling
  `archtype_level` (`0xA050CF–0xA0512B`, `0xA05793–0xA057CE`).
  Separately, `0x9FEAC0` can dispatch the same event
  356 from a usable cache entry without a new response. Its `_time64`
  subtraction compares the high DWORD as signed, then the low DWORD unsigned
  against 15 if the high DWORD is zero (`0x9FEC24–0x9FEC86`). When no
  matching usable entry exists or this signed comparison exceeds 15, it can
  construct metadata ID 30 and pass
  the two DWORDs from the resolved object's `+8/+0x0C` as its payload
  (`0x9FEBD3–0x9FED19`). `0xA3BF60` requires nonzero `[view+0x820]` and
  signed `[view+0x0C] > 4`, then copies view `+0x878/+0x87C` to descriptor
  `+0x18/+0x1C`. Its encoder writes those two DWORDs, compact ID `0x1E`,
  then the descriptor's payload pair at `+0x28/+0x2C`: 17 application
  bytes, submitted on transport channel 2 (`0xA3BF60–0xA3BFEF`,
  `0xA4BB07–0xA4BB1E`, `0xA45E50–0xA45F1E`). Pair semantics, time units,
  outer framing and delivery remain unknown.
- `0x78` reaches slot `+0x164`, file-image target `0xACE2E0`. Helper
  `0x991320` inserts or updates a full-DWORD-keyed state entry, copies the
  remaining object and dispatches event `228` with `vendor_id`
  (`0x9913A3–0x991483`). `RequestVendorProductList` can reach `0x9910B0`;
  it requires cache-state byte `7` and a matching vendor DWORD, emits event
  228 for a sufficiently recent entry, and otherwise can schedule outgoing
  metadata ID 31 (`0xA17EC0`, `0x9910B0`, `0x990FE0`). Scheduling has a
  cadence gate and requires a selected view with nonzero `+0x820` and signed
  `+0x0C > 4`. The encoder writes the view's two DWORDs at `+0x878/+0x87C`,
  compact ID `0x1F`, and the vendor DWORD: 13 application bytes, submitted
  on transport channel 2 (`0x992A90`, `0x9939A0`, `0x9934F0`). This shares
  the response cache, but does not establish a transaction-level pairing or
  delivery. `GetVendorProductList` uses `0x991220` and builds a VM value
  for a non-null cached structure or returns VM nil (`0xA17FC0`, `0x7C1560`).
  The lookup requires state byte 7, matching vendor DWORD, a cache entry and
  a signed 64-bit current-minus-stored value below 600; a missing entry first
  triggers the request path (`0x99122B–0x9912FC`). No time unit or live
  cache behavior is established. Relative to that cached structure (message
  `+0x30`), its fields are: `id` from QWORD `+0`, formatted as `%llu` or
  nil for zero; `remote_id` from DWORD `+8`; `title` from text `+0x0C`;
  `faction_id` from DWORD `+0x10`; `faction_discounts` from vector `+0x14`;
  and `products` from vector `+0x20`. Discount entries expose `min` (DWORD)
  and `discount` (float). Product entries expose `id` (QWORD, decimal text
  or nil), `item_sdb_id`, `quantity`, `duration` (DWORDs at `+8/+0x0C/+0x10`),
  `prices` at `+0x14`, `restrictions` at `+0x20`, and Boolean `priority`
  at `+0x2C`. Price entries expose `id`, `currency_type`,
  `currency_remote_id`, and `amount`; restrictions expose `type` and
  `options` (`0x7C1170`, `0x7C1290`, `0x7C0DF0`, `0x7C1010`). Restriction
  options text goes through `0xC639B0` and `0xCA0E50`, rather than being
  directly pushed as text. For empty input `0xC639B0` returns zero without
  parsing or pushing a value, and its caller does not test that result
  (`0x7C10DE–0x7C113B`, `0xC639E9–0xC63A8A`). Consequently the next
  assignment receives the numeric index as target, the `options` key, and
  the restriction table as value, rather than the intended target and value.
  If the number-type metatable has no applicable assignment method,
  `0xCD0950` reaches the VM error path (`0xCD09CA–0xCD09DC`, `0xCD0A2B–
  0xCD0AEC`, `0xCD01F0`); metatable configuration and live outcome are
  unknown. These are VM field labels, not additional wire fields; string
  encoding and live UI consumption remain unknown.
- `0x79` reaches slot `+0x168`, file-image target `0xACE300`, which routes to
  `0x991510`. When the first byte is nonzero and the text is empty, the helper
  substitutes `PURCHASE_SUCCESSFUL`. It dispatches event `229` with `success`,
  `vendor_id`, `product_id`, `price_id`, and `code` (`0x991548–0x991662`).
  `success` preserves the input byte rather than normalizing it
  (`0x9915DB–0x9915E5`). Event 229 is registered as
  `ON_VENDOR_PURCHASE_RESPONSE` (`0x3D9ACD–0x3D9AD9`, string raw
  `0x1749050`).
  Separately, `0xA180D0` constructs a candidate outgoing
  `VendorPurchaseRequest` (metadata ID 238) from four converted low DWORDs:
  the first two are zero-extended to QWORDs, the latter two become present
  DWORD optionals, and the text optional is absent. Its first body QWORD is
  zero and its second comes from owner fields `+8/+0x0C`
  (`0xA1815A–0xA182CD`, `0x53DCA0`). `0x9916B0` applies a time-difference
  gate and two validation helpers before constructing the request. Its
  target pair derives from the owner pair with the first DWORD transformed
  to `(value & 0xFFFFFF00) | 2` (`0x3264C0`); the second is unchanged.
  Submission requires a selected view with nonzero `+0x820` and signed
  `+0x0C > 3` (`0x992E30`). `0x993B20` writes that target pair, compact
  ID `0xEE`, four body QWORDs, then the two presence-byte/DWORD pairs and
  the absent-text byte: 52 application bytes for this caller, sent to
  channel 2 (`0x993B97–0x993BD8`, `0x5B4F10`, `0x9938AE`). The local
  `0x9916B0` success return does not prove submission. Both validation
  helpers consult the same cache as `0x991320`: this caller sets both
  optional gates, so their preferred lookup uses request DWORD `+0x54`.
  A cached product QWORD must match request `+0x38`, and a nested price
  QWORD must match request `+0x40`. The second validator also requires the
  nested record DWORD `+0x10` to be unsigned less than or equal to the
  `0x1343450` result for its DWORD `+0x0C` (`0x9919A0`, `0x991B70`).
  This threshold's semantics, the named purchase response's causal
  relationship and actual delivery remain unknown.
- `0x7A` reaches slot `+0x16C`, file-image target `0xACE390`. Helper
  `0x4D6C10` inserts or updates a state entry keyed by message `+0x30` when
  the last byte is nonzero, or removes a matching entry otherwise. It builds
  local `action_id` and `activated` properties but dispatches event `357`
  with two zero arguments, not that property object (`0x4D6C4A–0x4D6D4A`).
  Event 357 is registered as `ON_CONDUCTOR_GLOBAL_ANNOUNCEMENT`
  (`0x3DA547–0x3DA559`, string raw `0x1749C0C`); runtime listeners remain
  unknown. A separate reader `0xA22890` checks the same state collection at
  `+0x1BC4/+0x1BC8`, then `0xA3CA10` walks its nodes and builds values via
  `0x7C5630`. The latter associates record DWORDs `+8`, `+0`, and `+4`
  with image strings `id`, `start_time`, and `end_time`, respectively; a
  record gate at `+0x48` adds an `announcement` value via `0x7C17E0`
  (`0xA228C7–0xA228DD`, `0xA3CA89–0xA3CAB7`, `0x7C5681–0x7C57AD`).
  That nested value has `chat_announcement` and `banner_announcement` from
  indirect string resolutions of block DWORDs `+0/+4`, and `banner_style`
  from the C-string pointer at block `+8` (`0x7C1854–0x7C1A64`). Null
  resolved strings use an empty-string fallback; runtime resolver targets
  remain unknown. These names do not establish time units, a specific
  listener, or network output.

The success-gated `0x48` and `0x4A` blobs are consumed by a JSON-like token
parser, not proven conventional JSON (`0x98513B–0x985227`,
`0x985D19–0x985E9D`). For a nonempty blob, a trailing NUL is excluded from
the parse span, or a NUL is appended if absent. The `0x48` path consumes an
object, an array directly inside it, and category objects containing a
`category` token followed directly by another array of records. The `0x4A`
path consumes an object containing `category`, an array, and then `Total`.
No field-name lookup precedes these array openings. Required names are sought
forward in order, with unmatched values skipped; remaining properties are
skipped at object close (`0x3846A0–0x384750`).

For `0x48`, an empty outer array has the instruction-derived example `{[]}`
(`7B 5B 5D 7D`): the root and array openers are followed by the closing
array test and root closer (`0x98513B–0x985227`, `0x322F50`, `0x384040`,
`0x12E63C0`, `0x384650`). This is not a runtime-tested payload or a claim
that conventional JSON is accepted. No end-of-input check is visible after
the root close on this path.

For `0x4A`, `{category:0[]Total:0}` is an instruction-derived empty-list
example: the parser seeks `category`, opens an unlabelled array, consumes
its close, then seeks `Total` (`0x985D19–0x985E9D`). It is not a
runtime-tested payload; table contents and malformed-input behavior remain
unknown. The analogous `0x4D` empty-list example is `{category:0[]}`
(`0x985FFA–0x9860E6`), also untested.

Both use ordinary-record parser `0x983930`, which seeks `bountyDefId`,
`missionId`, `bountyEvent`, `bountyType`, `missionStatus`, `localizedNameId`,
`localizedName`, `bountyLevelBandId`, `bountyLevelBandMinLevel`,
`bountyLevelBandMaxLevel`, and `bountyIsRare`, followed by `bountyRareChance`
only when rare is true. Numeric tokens beginning `-` become zero; other
ordinary numeric tokens are converted base 0 and stored as low DWORDs.
`category` and `bountyEvent` use low-byte base-0 conversion, except tokens
starting with `t` map to 1. Rare uses exact `true`/`false`; chance is converted
to float. In `0x4A`, category 4 instead reads `encounterId`, `targetId`,
`numPlayers`, `maxPlayers`, and `status`, then directly enters a nested
ordinary record (`0x983D00–0x983E24`). These paths populate temporaries and
log; no persistent bounty update is visible in the traced record helpers.
The `0x48` path subsequently traverses existing state for conditional logging.
No captured blob, complete syntax, error behavior, or live delivery is proven.

Outgoing `AssignBounties` (`0x9B`) builds a kind-4 target and requires a
selected view, nonzero view `+0x820`, and signed view `+0x0C > 3`
(`0x9840B0`, `0x988710`). Writer `0x98B130` emits ten application bytes:
target as two LE DWORDs, byte `9B`, then the low byte of object DWORD `+0x28`.
`0x989D50` conditionally submits on channel 2. Field meaning, outer framing,
delivery and response pairing remain unproved.

Outgoing `AbortBounty` (`0x9C`) builds a kind-4 target and requires a
selected view, nonzero view `+0x820`, and signed view `+0x0C > 3`
(`0x984130`, `0x988780`). Writer `0x98B220` emits 13 application bytes:
target as two LE DWORDs, byte `9C`, then LE DWORD `+0x28`. Virtual writer
`0x5BCF80` confirms the body; `0x989E80` conditionally submits on channel 2.
Field meaning, outer framing, delivery and response pairing remain unproved.

The VM binding `CancelGroupBounty` points through `0xA47B60` to `0xA2A710`
(`0xA32D54–0xA32D6E`). This path requires a nonnull context with nonzero
`+0x4D20`, and a nonnull manager at `+0x43B8`. It traverses a copied linked
list sourced from manager `+0x44` in order. The first entry whose DWORD
`+0x14` equals 4 and whose DWORD `+0x1C` resolves through `0x8EC160` to a
nonnull record with DWORD `+4` equal to 2 supplies its DWORD `+0x10` to
`0x984130` (`0xA2A7C2–0xA2A81E`). No matching entry reaches a separate
VM-result path instead. The meaning of these fields and actual delivery are
not established by this static trace.

Outgoing `ActivateBounty` (`0x9D`) builds a kind-4 target and requires a
selected view, nonzero view `+0x820`, and signed view `+0x0C > 3`
(`0x9841B0`, `0x9887F0`). Writer `0x98B310` emits 13 application bytes:
target as two LE DWORDs, byte `9D`, then LE DWORD `+0x28`. Virtual writer
`0x5BCEA0` confirms the body; `0x989FB0` conditionally submits on channel 2.
Field meaning, outer framing, delivery and response pairing remain unproved.

Outgoing `ListActiveBounties` uses message ID `0x9E`. Caller `0x984BE0`
constructs its target from the context QWORD with the first DWORD's low byte
replaced by `4`. With a selected view, nonzero view `+0x820`, and signed view
`+0x0C > 3`, writer `0x98B7B0` emits 11 application bytes: the target as two
LE DWORDs, byte `9E`, the low byte of message DWORD `+0x28`, and byte
`+0x2C`. Serializer `0x98A5B0` conditionally submits on channel 2
(`0x984BE0`, `0x988A20`, `0x98A5B0`, `0x98B7B0`, `0x5BCDB0`). Outer framing,
delivery and a response pairing remain unproved.

Outgoing `ListActiveBountyDetails` (`0x9F`) uses the same kind-4 target and
view gates (`0x984C60`, `0x988A90`). Writer `0x98B8B0` emits 14 application
bytes: target as two LE DWORDs, byte `9F`, LE DWORD `+0x28`, and byte `+0x2C`.
Virtual writer `0x5BCBF0` confirms the body layout; `0x98A6E0` conditionally
submits on channel 2. Field meanings, outer framing, delivery and response
pairing remain unproved.

Outgoing `ListAvailableBounties` (`0xA0`) uses the same kind-4 target and
view gates (`0x984CE0`, `0x988B00`). Writer `0x98B9A0` emits 14 application
bytes: target as two LE DWORDs, byte `A0`, low byte of message DWORD `+0x28`,
and LE DWORD `+0x2C`. Virtual writer `0x5BCA50` confirms the body layout;
`0x98A810` conditionally submits on channel 2. Field meanings, outer framing,
delivery and response pairing remain unproved.

Outgoing `ClearBounties` (`0xA1`) uses the same kind-4 target and view gates
(`0x984AE0`, `0x988940`). Writer `0x98B5D0` emits ten application bytes:
target as two LE DWORDs, byte `A1`, then the low byte of object DWORD `+0x28`.
Virtual writer `0x5BC8A0` confirms the body; `0x98A350` conditionally submits
on channel 2. Field meaning, outer framing, delivery and response pairing
remain unproved.

Outgoing `ClearPreviousBounties` (`0xA2`) and `ListPreviousBounties` (`0xA3`)
use the same kind-4 target and view gates (`0x984B60`, `0x9889B0`, `0x984D60`,
`0x988B70`). Their writers `0x98B6C0` and `0x98BAA0` each emit ten
application bytes: target as two LE DWORDs, the respective ID byte, then the
low byte of object DWORD `+0x28`. `0x98A480` and `0x98A940` conditionally
submit on channel 2. Field meaning, outer framing, delivery and response
pairing remain unproved.

`RefreshBounties` constructor `0x535920` initializes metadata ID `0xA7` and
installs vtable VA `0x1C66628`; the file-backed first two targets are raw
`0x5BC1A0` and `0x5BC150`, both `C2 04 00` empty body stubs. No direct
constructor call or jump was found in the bounded `.text` scan. This does
not exclude indirect construction or establish an outgoing header, send
gate, channel, delivery or response pairing.

For outgoing `RequestRerollBounties` (`0xA4`), caller `0x984230` builds a
one-DWORD vector and a kind-4 target. Under the same view gates
(`0x988860`), writer `0x98B400` emits the target, `A4`, and the vector via
`0x608D10`: the one-item case is byte `01` then one LE DWORD, for 14
application bytes. The general writer uses chunked byte counts and LE DWORD
items, with a terminating zero after an exact multiple of 255. `0x98A0E0`
conditionally submits on channel 2. Field meaning, outer framing, delivery
and response pairing remain unproved.

Outgoing `TrackBounty` (`0xA5`) first looks up its DWORD argument: a missing
nonzero value is rejected, while zero proceeds (`0x9862D0`). Under the same
kind-4 target and view gates (`0x988CC0`), writer `0x98BC70` emits 13
application bytes: target as two LE DWORDs, byte `A5`, and LE DWORD `+0x28`.
`0x98ABA0` conditionally submits on channel 2. Field meaning, outer framing,
delivery and response pairing remain unproved.

Outgoing `SetBountyVar` (`0xA6`) requires a matching non-sentinel lookup
(`0x984DE0`) before the same target and view gates (`0x988BE0`). Its writer
`0x98BB90` emits the target, `A6`, and the body from `0x5BC2A0`: LE DWORD
`+0x28`, followed by each of two shared-text buffers at `+0x2C/+0x30`, each
copied with its stored length plus one byte and no length prefix. Null text
copies one zero byte from VA `0x1C5EA68` / raw `0x185D668`. Non-null text
copies its existing trailing byte rather than checking or adding a terminator;
embedded zeros are copied even though reader `0x5BC270` stops at the first
zero. The total is `15 + length1 + length2` application bytes. `0x98AA70`
conditionally submits on channel 2. Text semantics, malformed buffers, outer
framing, delivery and response pairing remain unproved.

Outgoing `ClaimBountyRewards` (`0xFA`) uses the same kind-4 target and view
gates (`0x984300`, `0x9888D0`). Writer `0x98B4F0` emits nine application
bytes: target as two LE DWORDs, then byte `FA`, with no subclass body.
`0x98A210` conditionally submits on channel 2. Outer framing, delivery and
response pairing remain unproved.

The success-gated `0x49` details blob uses the same ordinary record parser.
After a `category` token, it directly enters an ordinary record, then a
separate object seeking `activationtime` and `lastresettime`, then an array
of objects seeking `key`, `bountyValue`, and `missionValue`, in that order.
The times are converted via base-0 signed 64-bit parsing and `_gmtime64`;
array values select logging comparisons. `0x4D` likewise reads `category`
followed directly by an array of ordinary records (`0x98558E–0x98580B`,
`0x985F50–0x9860E6`). These paths populate temporaries and log; no persistent
bounty update is visible in the traced record paths. The tokenizer and blob
termination limitations above apply. In `0x49`, an array entry whose
`missionValue` equals the file-backed string `NOT FOUND` selects a distinct
logging branch (`0x9859D4–0x985A0E`; VA `0x1B99730`, raw `0x1798330`).

Tokenizer `0x12E6640` skips whitespace and commas and accepts quoted or
unquoted tokens; unquoted tokens permit ASCII letters, digits, `_`, `+`, `-`
and `.`, with a 255-byte limit. Quoted tokens accept either matching quote
character and can decode into the input buffer. Escapes include control-byte
forms, hexadecimal forms and numeric forms; numeric continuations accept
`0` through `8` while using base-eight arithmetic (`0x12E697D–0x12E69BE`).
The parser's exact error and malformed-input outcomes are not assumed to be
safe; this syntax is not proof of conventional JSON.

Body reads, with field labels deliberately limited to offsets and widths:

- `0x20` `EncounterToUIMessage`: raw QWORD at `+0x28`, then
  NUL-terminated shared-text reads at `+0x30` and `+0x34`.
- `0x21` `VotekickInitiated`: raw QWORD at `+0x28`; shared text at `+0x30`
  and `+0x34`; DWORD at `+0x38`; raw QWORD at `+0x40`; byte at `+0x48`.
- `0x22` `VotekickResponded`: raw QWORD at `+0x28`; shared text at `+0x30`
  and `+0x34`; byte at `+0x38`; WORDs at `+0x3A` and `+0x3C`.
- `0x23` `ScoreBoardEnable` and `0x25` `ScoreBoardSetWinner`: one byte at
  `+0x28` via their respective readers. Neither has a body gate.
- `0x24` `ScoreBoardInit`: a three-pointer record vector at
  `+0x28/+0x2C/+0x30`, followed by bytes at `+0x34`, `+0x35`, `+0x38`,
  `+0x39`, then shared text at `+0x3C`. The collection reader first clears
  existing `0xA8`-stride records. It then reads a byte run count, parses that
  many records when nonzero, and reads another run count only when the prior
  count was `0xFF`; zero ends the sequence. Each record reader at `0x852B70`
  reads QWORDs at `+0x00/+0x08`, shared text at `+0x10`, DWORD at `+0x14`,
  byte at `+0x18`, DWORD at `+0x1C`, bytes at `+0x20/+0x24/+0x29/+0x28`,
  then nested readers at `+0x2C`, `+0x94`, `+0x88` in that order. The
  `+0x2C` reader consumes 18 DWORDs, a byte-run collection of four-DWORD
  items, a DWORD at `+0x80`, and a byte at `+0x84`. The `+0x94` reader
  inserts byte-run entries of three DWORDs (first DWORD used as the tree key);
  it is followed by a DWORD at `+0x9C` and byte at `+0xA0`. The final `+0x88`
  collection contains `0x5C`-stride records. Names and semantics for these
  nested values remain unknown.
- `0x26` `ScoreBoardClear`: no body-reader call; its allocation is exactly the
  `0x28`-byte base object.
- `0x27` `ScoreBoardAddPlayer`: raw QWORDs at `+0x28/+0x30`, shared text at
  `+0x38`, DWORD at `+0x3C`, byte at `+0x40`, DWORD at `+0x44`, byte at
  `+0x48`, then byte at `+0x4C`, byte at `+0x51`, and byte at `+0x50`.
- `0x28` `ScoreBoardRemovePlayer`: raw QWORD at `+0x28`.
- `0x29` `ScoreBoardUpdatePlayerStats`: raw QWORD at `+0x28`, then a
  four-byte wire gate. Gate value 1 reads a WORD-length-prefixed blob into
  `+0x34`; other values call the `_CxxThrowException` thunk at
  `0x5F33BA–0x5F33C7`, not a demonstrated reset path. The nominal body is
  `14 + N` bytes, where `N` is the WORD length. Short reads depend on stream
  callbacks. The gate is not retained by this reader. The constructor
  initializes `+0x34` to the static value `0x1C80CC4`; neither the gate's
  application meaning nor the blob's semantic type is inferred.
- `0x2A` `ScoreBoardUpdatePlayerStatsFromStats`: raw QWORD at `+0x28`, then a
  byte-counted collection at `+0x30` (begin/end/capacity pointers at
  `+0x30/+0x34/+0x38`). Count `0xFF` continues with another count byte; any
  smaller count ends the collection after its items. Each collection item
  reads a DWORD, then a map whose DWORD count frames repeated NUL-terminated
  keys and DWORD-tagged values. The tag table at `0x12F4C6C` selects a
  NUL-terminated string for tag 1; one byte for 2, 6, 13; two bytes for 3,
  7, 10; four bytes for 4, 8, 11; and eight bytes for 5, 9, 12, 14. Tag 15
  reads another such map; tag 16 reads a byte-counted sequence of tagged
  values with `0xFF` continuation (`0x12F49C0`, `0x12F5760`, `0x12F7850`).
  Other tags have no payload-reader call in this switch. The empty body is
  nine bytes; native top-level entries have `0x10`-byte stride. Field
  meanings and safe handling of truncated input remain unresolved.
- `0x2B` `ScoreBoardUpdatePlayerStatus`: raw QWORD at `+0x28`, then byte at
  `+0x30`, DWORD at `+0x34`, byte at `+0x38`, byte at `+0x3C`, byte at
  `+0x41`, and byte at `+0x40`, in that read order. The constructor
  initializes WORD `+0x40` to 1; a complete read overwrites both bytes.
  The nominal body is 17 bytes. The event-producing handler uses the first
  three scalar fields as `teamId`, `battleframeId`, and `pvpRank`; the
  remaining scalar meanings are unknown.
- `0x2C` `MatchLoadingState`: byte at `+0x28`, then a byte-counted vector at
  `+0x2C/+0x30/+0x34`. Count `0xFF` continues with another count byte; any
  smaller count ends the vector after its items. Each `0x10`-stride item
  reads raw QWORD, NUL-terminated shared text, then one byte. The minimum
  body is two bytes.
- `0x2D` `MatchEndAck`: raw QWORD at `+0x28`; it reuses selector `0x28`'s
  `0x356F80` body-reader continuation. On allocation failure, its case
  branches to selector `0x28`'s zero-object block at `0x81F72C`, then reaches
  the same reader at `0x81F72E`.
- `0x2E` `ServerProfiler_SendNames`: two vectors at
  `+0x28/+0x2C/+0x30` and `+0x34/+0x38/+0x3C`, each read by `0x34E700`.
  Each vector uses a byte count with `0xFF` continuation; any smaller count
  ends it after its items. Each item reads a WORD followed by NUL-terminated
  shared text and has `0x08`-byte native stride. The minimum body is two
  zero count bytes.
- `0x2F` `ServerProfiler_SendFrame`: root vector at
  `+0x28/+0x2C/+0x30`, with byte counts and `0xFF` continuation; any smaller
  count ends its list after its items. Each root
  entry is a WORD followed by a recursively counted child vector. Root entries
  have `0x10`-byte native stride (WORD at `+0`, child vector at `+4`). Each
  nested entry reads nine WORDs before its child vector, uses `0x20`-byte
  native stride (first WORD at `+0`, child vector at `+4`, eight trailing
  WORDs at `+0x10..+0x1E`), and recursively repeats the same nested shape.
  The empty body is one zero count byte. These WORDs remain offset-only
  fields; no protocol recursion limit is established.
- `0x30` `TempConsoleMessage`: four NUL-terminated shared-text reads at
  `+0x28`, `+0x2C`, `+0x30`, and `+0x34`, then a WORD-length-prefixed byte
  blob at `+0x38`. The prefix is a 16-bit little-endian length; zero skips the
  blob read. Its constructor writes `0x1C80CC4` to `+0x38`; that initializer
  value is recorded without assigning it a semantic name. Minimum body: six
  zero bytes.
- `0x31` `ReloadStaticData`: allocation is `0x28` bytes, exactly the common
  message header. No body-reader call follows its constructor.
- `0x32` `EncDebugChatMessage`: one NUL-terminated shared-text field at
  `+0x28` via `0x12EE010`.
- `0x33` `SendRadioMessage`: DWORDs at `+0x28` and `+0x2C`, in that order,
  through the four-byte stream readers `0x3370A0` and `0x353310`.
- `0x34` `NpcBehaviorInfo`: one NUL-terminated shared-text field at `+0x28`
  via the same reader and continuation as selector `0x32`.
- `0x35` `NpcMonitoringLog`: NUL-terminated shared text at `+0x28`, one byte
  at `+0x2C`, then NUL-terminated shared text at `+0x30`.
- `0x36` `NpcNavigationInfo`: raw QWORD at `+0x28`, followed by two distinct
  byte-counted vectors. The first vector at `+0x30/+0x34/+0x38` uses count
  bytes (`0xFF` continues with another count; any smaller count ends after
  its items); each item is three
  DWORDs (12 wire bytes) and is appended with 12-byte native stride. The
  reader zero-extends each count byte into its item-loop counter and
  decrements it at raw `0x84E390`; the `jnz` at `0x84E391` returns to the
  item reader at `0x84E294`. The second vector at `+0x3C/+0x40/+0x44` uses
  the same count framing and has `0x70`-byte native entries. Each entry begins
  with seven 32-bit values. Its byte counter is incremented and compared with
  the current chunk count at `0x84F374`; `jb` at `0x84F376` returns to raw
  `0x84EC90` while the count is not reached. The instruction-aligned gate
  producer starts at raw `0x84EF2E` (raw `0x84EF30` is inside its `mulss`
  instruction): it squares and sums staged scalar values, subtracts a
  referenced DWORD, ANDs with a referenced 128-bit value, then uses `comiss`
  against a referenced scalar. The following `jb` at `0x84EF54` targets
  cleanup/exit at raw `0x84F3A4`; because `comiss` sets CF for below and
  unordered comparisons, the branch can cover either case. The referenced
  file-image constants make the predicate compare approximately `0.001f`
  against the absolute difference of the four squared values' sum and
  `1.0f`; the branch is taken when the difference exceeds that threshold or
  is unordered. Runtime-modified constants and application meaning remain
  unresolved. When the branch is not taken, the reader consumes three more
  DWORDs and one byte, for 41 wire bytes per item. The minimum body is ten
  bytes.
- `0x37` `NpcHostilityDebugInfo`: raw QWORD at `+0x28`, then a byte-counted
  vector at `+0x30/+0x34/+0x38`. Each wire item is a QWORD followed by a DWORD
  (12 wire bytes), stored at `0x10`-byte native stride. Count `0xFF` continues
  with another count; any smaller count ends the vector after its items.
  The minimum body is nine bytes.
- `0x38` `NpcPositionalDebugInfo`: raw QWORD at `+0x28`, shared text at
  `+0x30`, then a byte-counted record vector at `+0x34/+0x38/+0x3C`. Each
  record reads a QWORD followed by eight DWORDs (0x28 wire bytes and native
  stride), then the message has a byte at `+0x40`. Count `0xFF` continues
  with another count; any smaller count ends after its items. The minimum
  body is 11 bytes.
- `0x39` `NpcShapeDebugInfo`: raw QWORD at `+0x28`, shared text at `+0x30`,
  then a byte-counted record vector at `+0x34/+0x38/+0x3C`. Each record reads
  a leading byte, sixteen DWORDs, four more DWORDs, and a trailing byte
  (0x52 fixed wire bytes); the native stride is `0x58`. The sixteen-DWORD
  reader processes four groups of four DWORDs. Count `0xFF` continues with
  another count; any smaller count ends after its items. The minimum body is
  ten bytes.
- `0x3A` `NpcVoxelInfo`: raw QWORD at `+0x28`; a byte-counted three-DWORD
  vector at `+0x30/+0x34/+0x38` (12 wire bytes and native stride); a
  byte-counted DWORD vector at `+0x3C/+0x40/+0x44` (four wire bytes and
  native stride); then a byte at `+0x48`. Both vectors use byte counts with
  `0xFF` continuation; any smaller count ends after its items. The minimum
  body is 11 bytes.
- `0x3B` `DebugDrawInfo`: a byte-counted byte vector at
  `+0x28/+0x2C/+0x30`. Each item consumes one byte and has one-byte native
  stride. Count `0xFF` continues with another count; any smaller count ends
  after its items. The minimum body is one byte; the payload remains opaque.
- `0x3C` `NpcDevCmdResponse`: two NUL-terminated shared-text reads at `+0x28`
  and `+0x2C`, using the same text reader in sequence.
- `0x3D` `DevRequestObjectPositions`: bytes at `+0x28` and `+0x29`; a
  byte-counted three-DWORD vector at `+0x2C/+0x30/+0x34`; then byte-counted
  DWORD vectors at `+0x38/+0x3C/+0x40`, `+0x44/+0x48/+0x4C`, and
  `+0x50/+0x54/+0x58`, in that order. Items are 12 or four wire bytes,
  respectively, with matching native strides. All four vectors use byte
  counts with `0xFF` continuation; any smaller count ends after its items.
  The minimum body is six bytes.
- `0x3E` `DevRequestSpawnTables`: a byte-counted record vector at
  `+0x28/+0x2C/+0x30`. Each item reads NUL-terminated shared text, five DWORDs,
  one byte, then another NUL-terminated shared text; its native stride is
  `0x20`. Count `0xFF` continues with another count; any smaller count ends
  after its items. The minimum body is one byte.
- `0x3F` `DevRequestResourceNodeDebug`: a byte-counted three-DWORD vector at
  `+0x28/+0x2C/+0x30`, with 12 wire bytes and `0x0C` native stride. Count
  `0xFF` continues with another count; any smaller count ends after its
  items. The minimum body is one byte.
- `0x40` `MissionObjectiveUpdated`: raw QWORD at `+0x28`, DWORD at `+0x30`,
  separate NUL-terminated shared texts at `+0x34` and `+0x38`, byte
  zero-extended into DWORD `+0x3C`, then DWORD at `+0x40`. Minimum body:
  19 bytes.
- `0x41` `MissionStatusChanged`: raw QWORD at `+0x28`, then one wire byte
  zero-extended into a DWORD at `+0x30`.
- `0x42` `MissionReturnToChanged`: DWORD at `+0x28`, then one wire byte
  stored as a byte at `+0x2C`.
- `0x43` `MissionsAvailable`: a byte-counted vector at
  `+0x28/+0x2C/+0x30`, followed by raw QWORD at `+0x38`. Each wire item is a
  DWORD then a byte (five bytes); entries are stored at eight-byte native
  stride. Native output at `0x84A39D..0x84A3B4` writes two DWORDs per record;
  the second is loaded as a DWORD from a stack slot where only a byte write was
  identified in the inspected slice. The upper three bytes of that store are
  unestablished by this bounded inspection. The count helper loops over each
  chunk and reads another count byte only when the current count is `0xFF`;
  any smaller count ends after its items. The minimum body is nine bytes.
- `0x44` `MissionActivationAck` and `0x46` `BountyAbortAck`: DWORD at `+0x28`,
  then bytes at `+0x2C` and `+0x2D`; each body is six bytes.
- `0x45` `BountyStatusChanged`: DWORD at `+0x28`, then one wire byte
  zero-extended into a DWORD at `+0x2C`.
- `0x47` `BountyActivationAck`: DWORD at `+0x28`, bytes at `+0x2C/+0x2D/+0x2E`,
  DWORDs at `+0x30/+0x34`, byte at `+0x38`, raw QWORD at `+0x40`, then
  NUL-terminated shared text at `+0x48`; minimum body size is 25 bytes.
  This reader is called with the object
  in ECX and the stream as its stack argument; selectors `0x40..0x46` use the
  opposite register/stack ordering. Its constructor writes zero at
  `+0x28/+0x2C/+0x2E/+0x30/+0x34/+0x38/+0x40/+0x44/+0x48`. The zeroing
  WORD store at `+0x2C` also initializes byte `+0x2D`; no allocator zero-fill
  behavior is inferred.
- `0x48` `BountyListActiveAck`: byte at `+0x28`, then one wire byte at `+0x2C`
  stored zero-extended as a DWORD, then a WORD-length-prefixed byte span passed
  to the embedded object at `+0x30`; minimum body size is four bytes. Its
  constructor initializes byte `+0x28`,
  DWORD `+0x2C`, and the four-DWORD embedded-object region at `+0x30..+0x3C`;
  the first embedded DWORD is `0x1C80CC4`, the remaining three are zero.
- `0x49` `BountyListActiveDetailsAck` and `0x4A` `BountyListAvailableAck`:
  byte at `+0x28`, then a WORD-length-prefixed byte span passed to the embedded
  object at `+0x2C`; minimum body size is three bytes. Each constructor
  initializes byte `+0x28`, stores
  `0x1C80CC4` at `+0x2C`, and zeros DWORDs `+0x30/+0x34/+0x38`.
- `0x4B` `BountyClearAck` and `0x4C` `BountyClearPreviousAck`: byte at `+0x28`,
  then one wire byte at `+0x2C` stored zero-extended as a DWORD; each body is
  two bytes. Each
  constructor initializes byte `+0x28` and DWORD `+0x2C`; the second reader
  consumes one byte, not the entire initialized DWORD.
- `0x4D` `BountyListPreviousAck`: byte at `+0x28`, then a WORD-length-prefixed
  byte span passed to the embedded object at `+0x2C`; minimum body size is
  three bytes. Its constructor
  initializes byte `+0x28`, stores `0x1C80CC4` at `+0x2C`, and zeros DWORDs
  `+0x30/+0x34/+0x38`.
- `0x4E` `BountyRerollResponse`: DWORD at `+0x28`, byte at `+0x2C`, then
  NUL-terminated shared text at `+0x30`; minimum body size is six bytes. The
  constructor initializes DWORD
  `+0x28`, byte `+0x2C`, and DWORD `+0x30`; it does not write the intervening
  bytes `+0x2D..+0x2F`, and this reader does not consume them.
- `0x4F` `DisplayUiTrackBounty`: one DWORD at `+0x28`, read directly by the
  case through `0x3370A0`; unlike `0x48..0x4E`, it has no separate body-reader
  function. Its body is four bytes.
- `0x50` `Achievements`: a byte-counted record vector at
  `+0x28/+0x2C/+0x30`. Each wire record is a DWORD followed by one byte (five
  bytes); native records have eight-byte stride. Count `0xFF` continues with
  another count byte; any smaller count ends after its items. The minimum
  body is one byte. Only a byte write to the second native DWORD is established
  before the DWORD is copied; its upper bytes are unestablished.
- `0x51` `AchievementUnlocked`: one raw QWORD at `+0x28`, via the shared
  `0x356F80` reader continuation (`0x81F72E`, call at `0x81F73C`); body size
  is eight bytes.
- `0x52` `TotalAchievementPoints`: one DWORD at `+0x28`, via the shared
  `0x3370A0` reader continuation (`0x8206E3`, call at `0x8206F1`).
- `0x53` `MissionCompletionCounts`: a byte-counted record vector at
  `+0x28/+0x2C/+0x30`, followed by NUL-terminated shared text at `+0x34`.
  Each record is a DWORD, QWORD, then DWORD (16 wire bytes) stored at
  24-byte native stride. Count `0xFF` continues with another count byte; any
  smaller count ends after its items. The minimum body is two bytes. The reader
  clears the vector before processing chunks.
- `0x54` `ContentUnlocked`: NUL-terminated shared text at `+0x28`, then a
  DWORD at `+0x2C` and raw QWORD at `+0x30`, in that order; minimum body size
  is 13 bytes.
- `0x55` `ClientUIAction`: one NUL-terminated shared-text field at `+0x28`
  through the shared `0x12EE010` continuation (`0x81FB27`, call at `0x81FB34`).
- `0x56` `ArcCompletionHistoryUpdate`: a byte-counted sequence of 16-byte
  records inserted into a tree rooted at `+0x28`; each record is a key DWORD,
  QWORD, then trailing DWORD. Count `0xFF` continues with another count byte;
  any smaller count ends after its items; the minimum body is one byte. Its
  constructor allocates a `0x20` sentinel and
  initializes its three pointer links to itself. It writes WORD `0x0101` at
  sentinel `+0x0C`; this is one word store spanning two adjacent bytes, not
  evidence for two independent byte fields. The reader resets the tree before
  reading and inserts records through `0x8479F0`; no field meanings are
  inferred.
- `0x57` `JobLedgerEntriesUpdate`: a byte-counted DWORD vector at
  `+0x28/+0x2C/+0x30`. Each item is four wire bytes and four-byte native
  stride. Count `0xFF` continues with another count byte; any smaller count
  ends after its items. The minimum body is one byte; exactly 255 entries
  require a terminating count after the first chunk, such as `0x00`
  (`0x6095EC–0x609641`, `0x60975A–0x60976E`). Refill failure and truncated
  input behavior remain unresolved.
- `0x58` `TrackRecipe`: one DWORD at `+0x28`, via the same reader and
  continuation as selector `0x52`.
- `0x59` `ClearTrackedRecipe`: no body-reader call; its allocation is exactly
  the `0x28`-byte base object.
- `0x5A` `SlotTech`: one DWORD at `+0x28`, via the same reader and
  continuation as selectors `0x52` and `0x58`.
- `0x5B` `InteractableStatusChanged`: byte at `+0x28`, DWORD at `+0x2C`, raw
  QWORD at `+0x30`, then byte at `+0x38`; body size is 14 bytes.
- `0x5C` `SendTipMessage`: byte at `+0x28`, DWORDs at `+0x2C/+0x30`, WORD at
  `+0x34`, then byte at `+0x36`; body size is 12 bytes.
- `0x5D` `DebugEventSample`: WORDs at `+0x28/+0x2A`, then bytes at
  `+0x2C/+0x2D`; body size is six bytes.
- `0x5E` `DebugLagPlayerSample`: five WORDs at `+0x28`, `+0x2A`, `+0x2C`,
  `+0x2E`, and `+0x30`; body size is ten bytes.
- `0x5F` `DebugLagSimulationSample`: thirteen WORDs at two-byte intervals
  from `+0x28` through `+0x40`; body size is 26 bytes.
- `0x60` `DebugLagRaiaSample`: four WORDs at `+0x28`, `+0x2A`, `+0x2C`,
  and `+0x2E`; body size is eight bytes.
- `0x61` `DebugEncounterVolumes`: four byte-counted vectors. The first
  contains four-DWORD (`0x10`-wire-byte) records at `+0x28`; the next two
  contain `0x40`-wire-byte records at `+0x34` and `+0x40`; the last starts at
  `+0x4C` and contains NUL-terminated shared text followed by `0x40` bytes.
  Their native strides are respectively `0x10`, `0x40`, `0x40`, and `0x44`.
  Each count is a byte; `0xFF` continues with another count and any smaller
  count ends that vector after its items. The minimum body is four bytes.
  Record payload meanings remain unresolved.
- `0x62` `Trail`: DWORD at `+0x28`, byte at `+0x2C`, then a byte-counted
  vector at `+0x30` of three-float records (12 wire bytes and 12-byte native
  stride). Count `0xFF` continues; any smaller count ends after its items.
  Minimum body size is six bytes.
- `0x63` `EncounterDebugNotification`: raw QWORD at `+0x28`, then
  NUL-terminated shared-text reads at `+0x30` and `+0x34`; minimum body size
  is ten bytes.
- `0x64` `EncounterUIScopeIn`: raw QWORD at `+0x28`; a WORD-length-prefixed
  byte blob at `+0x30`; WORD at `+0x40`; a tree at `+0x44` with its root
  pointer and count at `+0x44/+0x48`; then the embedded blob at `+0x4C`
  receives all remaining bytes in the current input slice, if any. Tree
  entries read a QWORD key, QWORD, DWORD, then a byte-counted vector of tagged
  entries. Both count levels continue on `0xFF`; any smaller count terminates
  after its items. The minimum syntactic body is 13 bytes; receiver blob
  parsing imposes additional requirements.
  Tagged entries have `0x18`-byte native stride. Tag `0` reads a DWORD to
  `+8` and clears DWORD `+0x0C`; tag `1` reads a DWORD to `+0x10`; tags `2`/`3`
  read a QWORD to `+8`; tag `4` reads one byte to
  WORD `+0x14`; tag `6` reads a WORD to `+0x14`; tag `7` reads a byte to WORD
  `+0x14`, then reads a DWORD to `+0x10` when bit `0x02` is set, otherwise a
  QWORD to `+8`; tag `8` writes WORD 1 without a payload. Special tag `0xFE`
  writes WORD 0, and `0xFF` takes a no-payload path. Tag `5` and values
  `0x09..0xFD` reach the same invalid/unsupported path. These tag values and
  fields have no assigned application semantics.
- The `0x64` first blob's version-2 receiver parser `0x9752D0` reads an initial
  NUL-terminated text, then records until the blob slice is exhausted. Each
  record is `[key:u8][type_flags:u8][count:u8][NUL text][optional NUL text]`;
  the last text is present when `type_flags & 0x7F` equals 4. Low-seven-bit
  types 9 or greater enter a failure path. Bit 7 is stored separately. Count
  resizes an in-memory vector rather than consuming additional blob records;
  zero invokes a diagnostic and values above one force the stored flag to 1.
  Duplicate keys also invoke a diagnostic (`0x975349–0x975610`). The minimum
  complete blob is one NUL byte; a zero-length blob still reaches the initial
  text read. Truncated-input outcomes and field meanings remain unknown.
- The `0x64` and `0x65` remaining-slice blob is parsed until exhausted by
  `0x975660`. Each entry begins with a header byte: low seven bits look up an
  existing descriptor, and bit 7 is stored as a flag. If the descriptor's
  24-byte-stride element vector has more than one element, an index byte
  follows; otherwise the index is zero. No adjacent index bounds check is
  visible. A set flag skips the typed payload (`0x9756F0–0x97580D`).
  Otherwise the descriptor's type, not a byte in this entry, selects:
  type 0 or 1: four bytes; 2 or 3: eight bytes; 4 or 6: a sign-extended
  WORD; 5: no payload and possible output of descriptor text; 7: one flags
  byte followed by four bytes if its bit 1 is set, eight otherwise; 8: one
  byte. The original file's jump table is at `0x975A94`; the payload cases
  are at `0x975814–0x975A39`. Type 5 can append descriptor text only when
  an output vector is supplied and the context text is nonempty; callers can
  use the result for event `360`. Missing keys and short reads enter error or
  diagnostic paths whose outcomes are unknown.
- The scope-in and update event-360 paths build one event per produced text
  with `encounterId` from state `+0x10/+0x14`, `encounterType` from state
  `+0x18`, and that text as `encounterEvent` (`0x97731A–0x977356`,
  `0x977870–0x9778C1`). The image registers event number 360 as
  `ON_ENCOUNTER_UI_EVENT` through the global manager (`0x3DA586–0x3DA598`);
  the two IDA direct references to generic listener insertion `0xBF9B40`
  (`0xC35AD8`, `0xC35CF0`) do not identify an event-360 listener. The drain
  uses a record's `+8` value in the call to `0xC3B3C0`
  (`0xC38D49–0xC38D5C`). Indirect references, external assets, actual listener
  binding and delivery remain unknown.
- `0x65` `EncounterUIUpdate`: raw QWORD at `+0x28`; a WORD-length-prefixed
  byte blob at `+0x30`; then all remaining bytes in the current input slice
  are copied into the embedded blob at `+0x40`, if any remain. Minimum body
  size is ten bytes.
- On a matching encounter, `0x977750` parses the `0x65` WORD-length blob
  until its length is exhausted. Each record starts with an eight-byte
  key/control value. If its low byte is `0xFF`, the record continues with a
  QWORD, DWORD and chunked tagged-value vector; the low key byte is cleared
  before state insertion. Otherwise a single count byte follows: zero
  removes the unmodified key; nonzero reads exactly that many `[index:u8,
  tagged value]` pairs. In this branch `0xFF` means 255 pairs, **not**
  continuation. The creation vector instead uses `0xFF` continuation and
  terminates on any smaller count (`0x9779D0–0x977CB3`, `0x842F17–0x842FAE`).
  Tagged values use the same tag/payload widths described for `0x64`.
  Short-read and failure outcomes remain unknown.
- `0x66` `EncounterUIScopeOut`: raw QWORD at `+0x28` through the shared
  `0x356F80` reader continuation at raw `0x81F72E`; body size is eight bytes.
  The allocation-failure
  branch targets the shared zero-object block at raw `0x81F72C`; this is
  static control flow only and does not assert runtime consequences.
- `0x67` `DisplayUiNotification`: DWORDs at `+0x28/+0x2C`; a byte-counted
  vector at `+0x30`; then byte at `+0x8C`. Each vector record reads a byte,
  NUL-terminated shared text, DWORD, and float. Records have `0x10`-byte
  native stride; count `0xFF` continues with another count and any smaller
  count ends the vector after its items. Each record reads all four fields,
  regardless of tag (`0x8424DE–0x8425C2`). For text lengths excluding the
  terminator, body length is `9 + count-byte count + sum(10 + text length)`;
  the minimum is ten bytes.
- `0x68` `DisplayMoneyBombBanner`: DWORD at `+0x28`, NUL-terminated shared
  text at `+0x2C`, then DWORD at `+0x30`; minimum body size is nine bytes.
- `0x69` `SetPreloadPosition`: sixteen DWORDs at four-byte intervals from
  `+0x28` through `+0x64` (four groups of four in the reader loops); body
  size is 64 bytes.
- `0x6A` `PlaySoundId`: raw QWORDs at `+0x28` and `+0x30`; body size is
  16 bytes. This is
  distinct from the `Character::AlmostHit` case numbered `0x6A` in a
  different selector table; see `MatrixSecondaryActions.md`. Shared numeric
  type alone does not establish a shared receiver route.
- `0x6B` `PlaySoundIdAtLocation`: raw QWORD at `+0x28`, then DWORDs at
  `+0x30`, `+0x34`, and `+0x38`; body size is 20 bytes.
- `0x6C` `PlayDialogScriptMessage`: DWORD at `+0x28`, then a vector at
  `+0x2C/+0x30/+0x34` of opaque eight-byte wire records stored at eight-byte
  native stride. Count `0xFF` continues; any smaller count terminates after
  its records. Minimum body size is five bytes.
- `0x6D` `StopDialogScriptMessage`: DWORD at `+0x28`, the same eight-byte
  record vector at `+0x2C/+0x30/+0x34`, then one byte at `+0x38`. Minimum
  body size is six bytes.
- `0x6E` `PingMap`: DWORDs at `+0x28`, `+0x2C`, `+0x30`, and `+0x34`;
  body size is 16 bytes.
- `0x6F` `PingMapMarker`: raw QWORD at `+0x28`, then DWORD at `+0x30`;
  body size is 12 bytes.
- `0x70` `EncounterPublicInfo`: raw QWORD at `+0x28`, then the remaining
  input bytes are passed to the embedded object at `+0x30` through virtual
  method `+0x10`. The reader advances and decrements the stream by that
  remaining-byte count. Minimum body size is eight bytes.
- `0x71` `RequestActiveEncounters_Response`: the remaining input bytes are
  passed to the embedded object at `+0x28` through virtual method `+0x10`;
  there are no preceding scalar reads.
- `0x72` `ShoppingListInit`: a byte-counted tree at `+0x28`. Each entry
  consumes two DWORDs; the second is the tree key. Count `0xFF` continues
  with another count byte; any smaller count terminates after its items.
  Minimum body size is one byte.
- `0x73` `SetClientDailyInfo`: DWORD at `+0x28`, then a byte-counted sequence
  at `+0x2C`. Each entry reads one DWORD and passes it to unique-insertion
  helper `0x38EC20`. Count `0xFF` continues; any smaller count terminates
  after its items. Minimum body size is five bytes.
- `0x74` `GlobalCounterUpdate`: NUL-terminated shared text at `+0x28`, then a
  raw QWORD at `+0x30`; minimum body size is nine bytes.
- `0x75` `GlobalCounterMilestoneInfo`: two separately byte-counted
  collections at `+0x28` and `+0x30`. Each first-collection entry reads
  NUL-terminated text followed by a nested byte-counted collection; each
  nested item reads two DWORDs, NUL-terminated text, and a DWORD. Each
  second-collection entry reads NUL-terminated text and a DWORD. The outer and
  nested counts continue on `0xFF`; any smaller count terminates after its
  entries. Minimum body size is two bytes.
- `0x76` `ChatMessageList`: byte-counted vector at `+0x28`, with
  `0x40`-byte native stride. Each item reads a QWORD at record `+0`, shared
  text at `+8/+0xC`, and bytes at `+0x10/+0x11/+0x12`; then readers at
  `+0x14`, `+0x28`, and `+0x38` process a gated WORD-length-prefixed blob, a
  gated optional QWORD, and a gated optional NUL-terminated text. The first
  helper always consumes its gate byte; when set it reads a
  WORD-length-prefixed byte sequence, and when clear it clears an existing
  referenced blob. The QWORD helper consumes an independent gate byte and
  reads/stores eight bytes only when set. Count `0xFF` continues; any smaller
  count terminates after its records. Minimum body size is one byte.
- `0x77` `CurrentLoadoutResponse`: QWORD at `+0x28`, DWORDs at `+0x30/+0x34`,
  shared text at `+0x38/+0x3C`, DWORD at `+0x40`, then a byte-counted vector
  at `+0x44`. Vector records have `0x2E0`-byte native stride; each begins
  with DWORD at record `+0`, text at `+4`, nested readers at `+8/+0x14/+0x20`,
  DWORDs at `+0x2C/+0x30`, and a byte gate at `+0x34`. Before testing the
  gate, a DWORD is read unconditionally at `+0x2D4`. When the gate is
  nonzero, readers then fill `+0x38`, `+0xF8`, `+0x1D8`, `+0x1E4`,
  `+0x1F0`, `+0x2D0`, `+0x2D4`, `+0x2D8`, and finally `+0xF4`; thus
  `+0x2D4` is read both before the gate and on its nonzero path. Count `0xFF`
  continues; any smaller count terminates after its records. Minimum body
  size is 23 bytes.
- For `0x77`, let `C(X)` be byte-counted chunks of `X`: `0xFF` consumes
  255 records and continues, any smaller count ends after its records. An entry
  starts `u32, text, C(u8,u64), C(u32,u8,u32,u32,C(u32)), C(u32), u32,
  u32, u32, gate:u8`. A nonzero gate then reads
  `A, B, C(D), C(u8,u32), B, u32, u32, u8, u32` (`0x5EA1B0–0x5EA29C`),
  with these positional subgrammars:
  - `A = u32,u8,u8,u32,u32,u32,C(u32),G,u32,u32,C(u32,u32),u32,C(u32),u32,u32,u32`
    (`0x5E93A0–0x5E9467`).
  - `B` and `D` each read `u32,u8,flags:u8,u8,[H if flags & 2],C(R),G`.
    `R = u32,u8,flags:u8,u8,[H if flags & 2]`, and
    `H = u64,C(u32,u32),u16,u16,u32,u8,u32,C(u32),u8`
    (`0x601350`, `0x5E9A80`, `0x600CF0`, `0x6004B0`).
  - `G = C(u32,u32,24 raw bytes,u8),C(u32),C(u32),C(u8,u32),`
    `C(u32,u16,u16,u16,u16,u8),C(u32),C(u32),C(u16),`
    `C(u16,3 raw bytes,3 raw bytes,u8)` (`0x604330`, `0x602020`,
    `0x602D40`, `0x604030`).
  Empty nested collections and clear flags yield 103 bytes for the optional
  block; one minimum entry makes the body 44 bytes with gate clear or 147
  bytes with gate set. Text is NUL-terminated bytes; meanings and malformed
  behavior remain unknown.
- `0x78` `VendorProductsResponse`: DWORD at `+0x28`, QWORD at `+0x30`, DWORD
  at `+0x38`, shared NUL-terminated text at `+0x3C`, DWORD at `+0x40`, then
  byte-counted vectors at `+0x44` and `+0x50`. Each `+0x44` item is a DWORD
  followed by a four-byte float payload; its native stride is eight bytes.
  The `+0x50` vector has `0x30`-byte native records. Each record reads a QWORD
  at `+0`, DWORDs at `+8/+0xC/+0x10`, then two nested byte-counted vectors
  at `+0x14/+0x20`, and a trailing byte at `+0x2C` normalized to a boolean.
  The first nested vector has `0x18`-byte native records carrying QWORD, text,
  and two DWORDs; the second has eight-byte records carrying two NUL-terminated
  text fields. All vector levels continue on `0xFF`; any smaller count
  terminates after its records. Minimum body size is 23 bytes.
- `0x79` `VendorPurchaseResponse`: byte at `+0x28`, QWORDs at `+0x30/+0x38`,
  DWORD at `+0x40`, then shared NUL-terminated text at `+0x44`. The reader is
  straight-line and has no field gate or count loop; minimum body size is
  22 bytes.
- `0x7A` `ConductorGlobalAnnouncement`: the reader first processes a nested
  block at `+0x28`: DWORDs at `+0x28/+0x2C/+0x30`, NUL-terminated text at
  `+0x34/+0x38`, gated values at `+0x3C/+0x4C`, text at `+0x80`, then gated
  values at `+0x5C/+0x70`; a final byte is read at `+0x84`. Each `+0x3C/+0x4C`
  gate consumes one byte, then a DWORD and a separately gated optional DWORD.
  The `+0x5C` gate consumes one byte, then NUL-terminated text and a
  byte-chunked DWORD vector. Count `0xFF` continues; any smaller count ends
  that vector after its items. The `+0x70` gate consumes one byte, then two
  DWORDs and NUL-terminated text. Minimum body size is 20 bytes. Field
  semantics and text encoding remain unknown.

These are positional wire layouts only; RTTI class names do not establish the
meaning of any field. None of the `0x58..0x5F` body readers has a count/vector
loop or a field gate. `TrackRecipe` and `SlotTech` reuse the DWORD reader
continuation at `0x8206E3`; `ClearTrackedRecipe` has no body reader. The other
five readers are straight-line scalar reads in the field orders above. Their
primitive helper calls were checked against the one-byte, WORD, DWORD, and
QWORD load/store widths and cursor increments in `FirefallClient.exe.original`.
The `0x60..0x7A` records above likewise remain offset/width observations;
their count framing and tag dispatch are described separately from field
semantics. All nineteen `0x68..0x7A` cases have body-reader calls; none has a
no-reader success epilog.

The shared NUL-terminated text reader used by selectors `0x53..0x55`, `0x68`,
and `0x74..0x7A` reads bytewise through the terminator in repeating 256-byte
chunks; 256 is a chunk size, not a total-string limit. These text fields have
no assigned application semantics or encoding.

Each case in `0x68..0x7A` pushes a descriptor-anchor immediate, a
selector-specific pointer VA, and `0x1E60904` before calling raw `0x3571B0`;
the target bytes are a single `ret`, so no effect for those pushed values is
established. Each derived constructor instead calls its type-specific
base-metadata helper, which stores the descriptor anchor at `+0x0C`, type ID
at `+0x10`, common flag at `+0x08`, parser-context DWORDs at `+0x18/+0x1C`,
and zeroes `+0x20/+0x24` before the derived constructor installs its vtable.
The anchors are opaque metadata pointers, not wire fields.

All eight cases in `0x70..0x77` test the allocation result, branch on null,
and still reach their body reader after either the constructor path or the
zero-object path; static flow alone does not establish the runtime consequence
of the allocation-failure path. Their reader-argument setup differs by case
and is byte-checked; no no-reader success epilog occurs in this batch.
The final cases `0x78..0x7A` likewise test the allocation result and reach their
body readers on both the constructor and zero-object branches. All three have
reader calls and no no-reader success epilog; the allocation-failure
consequence remains a static-flow observation only.

The vectors in selectors `0x6C` and `0x6D` use one-byte chunk counts. Each
count gives the number of eight-byte records in that chunk. The parser processes
the count before checking for continuation, so `0xFF` contributes 255 records
and then causes it to read another count; zero terminates the vector. The parser
grows the native eight-byte-stride vector, and no protocol-level record limit is
established. The shared helper has a vector-growth representational guard at
`0x1FFFFFFF` records; its runtime outcome is not established. Record-field
semantics and malformed-input/error behavior remain unknown. The counted
collections in `0x72`, `0x73`, `0x75`, `0x76`, and `0x77`
also use one-byte counts with `0xFF` continuation and zero termination as directly
observed; their per-entry widths and nested layouts are listed above. Selectors
`0x70` and `0x71` consume the entire remaining input as embedded blob data.
Selectors `0x76` and `0x77` include the explicit conditional gates described
above.
The `0x70` and `0x71` constructors initialize parent members at `+0x30` and
`+0x28`, respectively, with `slBlob` vtable VA `0x1C80CC4`. The same vtable
initializes parent members for the separate Character-protocol selectors
`0x74` (`AbilityActivated`) and `0x75` (`AbilityFailed`) at `+0x30`, and
Character-protocol selector `0x76` (`AbilityCooldowns`) at `+0x28`. Do not
conflate that last case with this table's secondary selector `0x76`
(`ChatMessageList`): constructor raw `0x81A930` zeroes the parent record-vector
fields at `+0x28/+0x2C/+0x30`; it does not store the `slBlob` vtable at parent
`+0x28`. Reader raw `0x83ECF0` processes the `0x40`-stride records in that
parent vector, with its blob-related path at each record's `+0x14`, not at the
parent's `+0x28`.

The shared `slBlob` virtual `+0x10` target is VA `0x16CC5D0` / raw `0x12CB9D0`:
it calls resize helper `0x12CBCB0` with the remaining-byte count and a false
preserve flag, then, when the blob backing handle is non-null, copies that
many bytes from the input pointer into the blob's storage via the `memcpy`
thunk. The separate Character-protocol readers `0x5EF1F0`, `0x5EF090`, and
`0x5EEE60` advance the input pointer and decrement remaining length by that
same count after the virtual call. This establishes raw-byte storage, not the
higher-level meaning or schema of those bytes.

The `0x48..0x4E` body-reader functions are called with the stream in ECX and
the message-object pointer on the stack. Selector `0x4F` instead calls the
DWORD helper with the stream in ECX and the destination pointer
`object+0x28` on the stack. The scalar readers consume 1 or 4 wire bytes as
listed; the `0x5BCFA0` helper consumes one byte and stores its zero-extended
value as a DWORD at `+0x2C`.

The shared `0x12EE170` blob reader consumes a 16-bit little-endian length.
Length zero skips the embedded object's virtual `+0x10` copy method. A
nonzero length is checked against available stream bytes, passed with the
source pointer to that method, and then advances the stream by the payload
length. The embedded object's contents and semantics remain unresolved.
`0x12EE010` reads bytewise through the NUL terminator, using an internal
256-byte temporary chunk and repeating until termination; this is a chunk
size, not a total-string limit. Encoding and malformed-input behavior remain
unresolved. These selectors contain no count-framed item loops; no field
semantics are inferred from the RTTI names.

The cases for `0x40..0x47` push a descriptor-anchor VA, a distinct setup
argument, and `0x1E60904` to `0x3571B0`; that target is a one-byte `ret`
(`nullsub`), so no effect is attributed to the call or its arguments. Each
then allocates the size in the table, writes a separate parser-local DWORD
`0x20..0x27` (role unknown), and calls a constructor whose base helper receives
native type ID `0x40..0x47`. The descriptor anchor is copied to header `+0x0C`;
the common header writes `+0x08=1`, type ID at `+0x10`, parser-input DWORDs at
`+0x18/+0x1C`, and zeros at `+0x20/+0x24`. These parser-local values, constructor
type IDs, and table selectors (`0x40..0x47`) are separate observed values;
their numerical relationship does not establish semantic equivalence. The
derived vtables resolve through section-aware COL/TypeDescriptor reads in the
original image. RTTI class names do not establish the meaning of the wire
fields.

Selectors `0x48..0x4F` follow the same setup-call and allocation sequence, with
distinct per-case setup arguments and descriptor anchors recorded in their
layout classes. They store parser-local DWORDs `0x28..0x2F` separately, call
constructors whose base helpers receive type IDs `0x48..0x4F`, and install
distinct RTTI-resolved vtables. These selectors, parser-local values, metadata
anchors, and constructor type IDs remain separate observed values; their
numerical relationships do not establish semantic meaning. The `0x4F`
allocation-failure path zeroes ESI and then forms the direct DWORD-reader
destination as `[ESI+0x28]`; this records the static path only and does not
assert a runtime consequence.

Selectors `0x50..0x57` also call the one-byte-return setup target, allocate the
sizes in the table, store parser-local DWORD literals `0x30..0x37`, and invoke
constructors whose metadata helpers receive type IDs `0x50..0x57`. The literals,
selectors, constructor type IDs, and descriptor anchors remain separate
observations; their numeric relationships do not establish semantic meaning.
The eight derived vtables resolve through section-aware RTTI and have zero
complete-object offsets. Selector `0x56` uses an extended constructor that
initializes its base metadata, installs the derived vtable, and allocates its
tree sentinel. The allocation-failure routes either enter a local zero-object
block or a shared zero-object continuation before the reader calls; this is
static control flow only and does not assert runtime consequences.

Selectors `0x58..0x5F` use the same setup-call/allocation pattern. Their
parser-local DWORD literals are `0x38..0x3F`; the constructors pass native
type IDs `0x58..0x5F` to the selector-specific metadata helpers and install
distinct RTTI-resolved vtables with zero complete-object offsets.
`TrackRecipe` and `SlotTech` share the `0x8206E3` DWORD-reader continuation;
`ClearTrackedRecipe` has no body reader. The remaining readers consume the
ordered byte/DWORD/QWORD/WORD scalar fields recorded above. The checks verify
each reader's destination address, helper call, primitive width, and cursor
increment. No count loop or field gate occurs in these readers. Allocation
failure for `TrackRecipe` and `SlotTech` joins the shared zero-object
continuation at `0x8206E1`; `ClearTrackedRecipe` returns through the common
zero-return block at `0x8217D9`. Selectors `0x5B..0x5F` use local
zero-object blocks immediately before their readers. These are static paths
only; no runtime consequence is asserted.

Selectors `0x60..0x67` use the same setup-call/allocation pattern. Their
parser-local DWORD literals are `0x40..0x47`; the constructors pass native
type IDs `0x60..0x67` to the selector-specific metadata helpers and install
distinct RTTI-resolved vtables with zero complete-object offsets. Checks pin
the case setup arguments, allocator sizes, constructor/helper calls, metadata
anchors, derived-vtable stores, and reader argument order. Selectors
`0x60..0x65` and `0x67` continue through their readers after a local
zero-object block if allocation fails. Selector `0x66` instead branches to
the shared zero-object block at `0x81F72C` on failure and jumps to the shared
QWORD-reader continuation at `0x81F72E` after successful construction. These
are static control-flow observations only; no runtime consequence is
asserted.

Binary fingerprints include table indexes and targets, case setup arguments,
allocation sizes and failure blocks, constructor type/metadata/vtable order,
reader field arguments, primitive-reader calls, byte-count consumption,
native vector increments, and the count-loop continuation and termination
branches. They cover selector `0x36`'s conditional tail and its `0x70` native
stride as well as selector `0x43`'s byte count, DWORD-plus-byte items, and
eight-byte stride, plus the `0x48..0x4F` scalar/embedded-object/text-reader
argument order, byte/DWORD/WORD widths, zero-length blob gate, and shared-text
NUL/chunk loop. The `0x50..0x57` checks pin the table targets and RTTI,
allocation-failure branches, constructor/header stores, all reader field
arguments, the five-/16-/four-byte counted record shapes, native strides, and
the `0x56` tree-sentinel word initializer and count loop. The `0x58..0x5F`
checks pin the new targets/RTTI, allocation and failure paths, metadata
initializers, scalar field order, and primitive load/store widths. These checks
assert wire framing only; unresolved field, gate, count, predicate, and tag
meanings remain unassigned. The `0x60..0x67` fingerprints additionally cover
the four-vector and variable-record readers, the `0xFF` count continuations,
the shared `0x66` reader path, embedded-blob remainder copies, and the `0x64`
tag-dispatch table and conditional payload paths.

On allocation failure, selectors `0x20..0x25`, `0x27..0x2C`, and `0x2E..0x2F`
set the object register to zero but still fall through to their body-reader
call. Selector `0x2D` branches through selector `0x28`'s zero-object block and
shared reader continuation. Selector `0x26` instead branches directly to the
shared zero-return block. Selector `0x31` also branches directly to the shared
zero-return block; selectors through `0x4E` continue through their readers with
the object register set to zero on allocation failure. Selector `0x4F` instead
continues to its direct DWORD helper after forming the destination from the
zero object register. Selectors `0x50`, `0x53`, `0x54`, `0x56`, and `0x57`
enter local zero-object blocks; `0x51`, `0x52`, and `0x55` reuse the zero-object
continuations at `0x81F72C`, `0x8206E1`, and `0x81FB25`, respectively, before
their readers. These are static control-flow observations only; their
runtime consequence is not asserted.
Selectors `0x58` and `0x5A` also branch to the shared zero-object continuation
at `0x8206E1` before the DWORD reader; `0x59` branches to the common zero-return
block at `0x8217D9`. Selectors `0x5B..0x5F` each branch to a local
zero-object block before their scalar-reader call. These are static
control-flow observations only; their runtime consequence is not asserted.
Selectors `0x60..0x65` and `0x67` likewise branch to local zero-object blocks
before their readers; selector `0x66` branches to `0x81F72C`, then reaches the
shared reader at `0x81F72E`. These are static control-flow observations only;
their runtime consequence is not asserted.
Selectors `0x32` and `0x34` share the zero-object continuation at raw
`0x81FB25` and the text-reader continuation at `0x81FB27`. These are static
control-flow observations only; their runtime consequence is not asserted.
