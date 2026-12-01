# VFXEditor Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/0ceal0t/Dalamud-VFXEditor> (remote `upstream`, default branch `main`). The fork is remote `origin`.
- Base: `c320f08c981f3bf7353157c3d2faebcb00cba511` ("small tweaks", committed 2025-09-26). No tag. At this commit `VFXEditor/VFXEditor.csproj` uses `Dalamud.NET.Sdk/13.0.0` and `AssemblyVersion` 1.9.2.8; `VFXEditor/VFXEditor.json` sets `DalamudApiLevel` 13.
- Evidence: the next upstream commit moving `Dalamud.NET.Sdk` is `fbbfedb4c639da43a3f0f50863104f38121f5735` ("initial 7.4 changes (still need to fix selectors)", 2025-12-26), whose first parent is the base. It moves the SDK from `13.0.0` to `14.0.1` and `DalamudApiLevel` from 13 to 14.
- Submodule: `Penumbra.String` pinned at `c8611a0c546b6b2ec29214ab319fc2c38fe74793`, unmodified.
- Other remotes compared: `tw` (<https://github.com/cycleapple/Dalamud-VFXEditor-API13>), a Traditional Chinese fork. Its default branch `api13-zh-tw` (`e33fe0026779c413c6e20fbc76a94335f3f79d36`) branches from upstream at this same base (`git merge-base tw/api13-zh-tw upstream/main` is `c320f08c`) and adds two commits: `004cdd9d` ("Add API 13 Traditional Chinese VFXEditor 1.9.2.9", localization across 222 files) and `e33fe002` ("Fix TC resource manager signature on API 13 (1.9.2.10)"). `api13` was created from `c320f08c`, not from `tw`, and contains neither commit. Only the `Constants.cs` change below matches `tw`.
- Local commits on `api13`: `059bb99` (the changes below) and the record commits.

## Changes

- `VFXEditor/Interop/Constants.cs` (`059bb99`): replaces `GetFileManager2Sig`, which matched a call site (`E8 ?? ?? ?? ?? 48 8B 1D ...`), with a pattern for the file-manager singleton accessor itself. Why, per the added comment: the caller's instructions differ on the Taiwan client. The new pattern is the one upstream adopted in `fbbfedb4`, and the hunk is identical to `tw` commit `e33fe002` (resulting blob `5fb670ad` in both).
- `VFXEditor/Formats/ScdFormat/ScdFile.cs` (`059bb99`): wraps `ScdFile.Import` in a try/catch that logs `Could not import <path> (.ogg must be Vorbis, not Opus)` through `Dalamud.Error`. Why, per the added comment: `Import` is `async void`, so an escaping exception kills the game process. Not specific to API 13 or the Taiwan client; neither upstream `main` nor `tw/api13-zh-tw` has this guard.

- Traditional Chinese (Taiwan) interface, first pass (P0 and the most visible P1): added `VFXEditor/Loc.cs`, embedded `VFXEditor/Localization/zh-TW.json` (catalog, 375 entries) in `VFXEditor/VFXEditor.csproj`, called `Loc.Init`/`Loc.Dispose` in `VFXEditor/Plugin.cs`, recorded the string audit in `docs/zh-TW-inventory.tsv`, and wrapped 643 literals with `Loc.T`/`Loc.F` across 176 files: the command help, notifications, the main File/Export/Help menus, the Edit menu, the settings window, the file browser, the file select and replace windows with their game tabs, the library, the tools window, the Penumbra export dialog, editor and select window titles, and the top-level tabs, buttons and tooltips of each editor. The catalog applies only while Dalamud's `UiLanguage` is `tw`; any other language shows the original English. File-format structure and field names (AVFX, TMB, PAP, SCD, MDL, SHPK, PHYB and the rest), TMB entry names, Lua variable names, game paths and workspace or export JSON values stay English. The settings window title stays English because `Configuration` is the serialized config object. 139 P1 rows remain untranslated (select tab sub-lists, the hard-coded common VFX action names, racial data labels, some editor help texts). Hard-coded: `Punchline` and `Description` in `VFXEditor/VFXEditor.json`.
- Traditional Chinese (Taiwan) interface, remaining P1 rows: wrapped 106 more literals with `Loc.T`/`Loc.F` in 48 files (catalog now 463 entries): the file select window's sub-lists (Idle, Move A/B, `Pose {0}`, `Face {0}`, `Seat {0}`, `Variant: {0}` and similar), the common VFX action names in `Select/Tabs/Common/CommonTabVfx.cs` and the racial labels in `Select/SelectDataUtils.cs` (names from the game's Action, Race and Tribe sheets), `[NONE]`/`[UNKNOWN]` placeholders, editor help texts (AVFX export and main, PAP, SCD, TMB, SHPK, ULD), and the Lua tool's pool labels. 30 rows the first pass had queued were reclassified `internal-id` instead: AVFX tags and node default texts (`Data`, `Item`), split-view and select-dialog IDs (`Parameters`, `Animation`, `Textures`, `Option`, `TextureManager.GetId`), TMB entry names `Animation` and `Color`, and file-format field and column names (`Type`, `Name`, `Index`, `Unknown`, `Color`); the settings window title stays English (`preserve`) for the reason above. No P0 or P1 row remains untranslated.
- Traditional Chinese (Taiwan) interface, gap round: the file select window's path labels that were dictionary keys or call arguments now go through `Loc.T`: `Start`/`End`/`Hit`/`Weapon`/`Cast`/`Loop`/`Icon`/`HD Icon` in the Action, Job, Character, Status and Mount tabs, `Day`/`Night`/`Battle`/`Daybreak` for zone BGM situations, `Face`/`Body`/`Hair`/`Ear`/`Tail` for character parts, `Ground Start`, `Chair Sit Default` and the like, the Mount `Bgm` label, and the Job tab's job names (`JobRow.GetName`, `EmoteTabPap`) and the Voice tab's race names (`VoiceRow.GetName`) from the ClassJob, Race and Tribe sheets; the dictionaries keep their English keys for lookups (catalog now 511 entries).
- Traditional Chinese, review fixes: path labels, path headers and race names are English data again, as upstream wrote them (the code part of `765fdd73` is reverted, and the first round's `Loc.T`/`Loc.F` data keys in `CharacterTabPap`, `JobTab`, `ItemTabMdl`, `MountTabPap`, `SkeletonTabWeapon`, `StatusTabTex`, `StatusTabVfx` and `SelectDataUtils.CharacterRaces`, and the `{0} Body`/`{0} Mount` result names, are upstream's literals), because they become favourite names, source/replacement names, the favourites' equality check and ImGui IDs, and data translated while loading stayed Chinese after a language switch. `SelectDialog.Paths.cs` translates them where they are drawn (`DisplayLabel`: the whole label, a numbered `Pose 3` through `Pose {0}`, a suffixed `{0} (Right)`, or a leading catalog word such as `Face 3`); headers keep the English as ID (`text###English`). The Job, Voice and Character tab item lists draw the row's own name, which is also its search text and result name, so they show English (listed in `.local/zh_tw/kept/Dalamud-VFXEditor.tsv`). Review suggestions applied: `Ear` 「耳朵」 (Lobby 211), `Ground Sit Default` 「預設席地坐姿」, `Chair Sit Default` 「預設椅子坐姿」.
- Kept-English decisions: added `Loc.Label` to `Loc.cs`; the Settings window title goes through `Loc.Label` (ID unchanged); the job, race (voice) and race-gender (character) names in the selection lists are translated where `SelectTab` draws them (`Loc.T` text, `Loc.Label` selectable), while search, results and favourites keep the English names; the default names `New Group`, `New Option`, `New Folder`, `New Exclude List` and the exported mod description `Exported from VFXEditor` go through `Loc.T`, so they are created in the UI language. The Penumbra export's group type is again written as upstream's `Single`/`Multi` (the first pass had assigned `Loc.T("Single")`, so a `tw` export wrote 單選/多選 into the mod) and is translated only in its combo.

## Build and package

Build command, run from the repository root:

```bash
dotnet restore VFXEditor/VFXEditor.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build VFXEditor/VFXEditor.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `059bb99ca`:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.9.2.8.
- Package: `VFXEditor/bin/Release/VFXEditor/latest.zip`.
- `latest.zip` SHA-256: `61088db5c37257a397d2be16a6d16aee0537c91f5626663473add869423a09bb`.

The `AssemblyVersion` is the base's version; `tw/api13-zh-tw` is 1.9.2.10.

Deployed on 2026-11-27 to `<deployRoot>/VFXEditor`, every file verified by SHA-256 against the Release output, with the package subfolder excluded. `<deployRoot>` is the machine's plugin collection folder, recorded in the home repo's gitignored `.local/dalamud.json`.

## Runtime verification

Confirmed in game: Not recorded.

Pending in the Taiwan client:

- Plugin load, with `GetFileManager2Sig` resolving.
- Importing an Opus `.ogg` into an `.scd` logs an error instead of crashing the game.
- With Dalamud language `tw`, in the file select window: the Action tab's Start/End/Hit/Weapon labels, the Job tab's job list and Start/Loop rows, the Character tab's Face/Body/Hair entries and Ground Sit/Chair Sit rows, the Voice tab's race list and the Zone BGM Day/Night rows show Traditional Chinese, and selecting one still loads the file; in English they show English.
- With Dalamud language `tw`, open `/vfxedit` and check that the File, Export and Help menus, the settings window, the file browser, the file select window (Game Items tabs such as 技能, 坐騎, NPC), the library, the tools window and the Penumbra export dialog show Traditional Chinese, and that a VFX loads, spawns and saves as before; then switch Dalamud to English, reload the plugin, and check the same windows show English.
- With Dalamud language `tw`, open a file select window and check the Game Items tabs' sub-lists (a job's 待機/移動 A, a character's 姿勢 {0}, a mount's 座位 {0}, Common VFX names such as 武裝戍衛, race labels such as 中原之民 男) and that choosing one still loads its path; check `[無]` in an AVFX node selector and a bone selector; then switch Dalamud to English, reload the plugin, and check the same lists show English.
- File select after the review fixes: in English the path tables, headers, favourites and source names read exactly as upstream; a favourite added under `tw` is stored with the English name and stays a favourite after switching the language either way; under `tw` the Start/Loop labels, pose and seat headers, race headers and `(Right)`/`(Left)` labels show translated, and they switch to English without reopening the dialog.
- Kept-English decisions: under `tw`, the Settings window title reads 設定 and keeps its position; the Job, Voice and Character selection tabs list 占星術師/敖龍族/敖龍族 女 …, and typing an English job or race name still finds them; a Penumbra export shows 單選 in the group type combo but the exported `group_*.json` says `"Type": "Single"` (and `Multi`), with 新群組/新選項 and the description 由 VFXEditor 匯出; with English all of these are upstream's text.

## Rebase policy

The base is the first parent of the API 14 transition `fbbfedb4`, so no newer upstream `main` revision stays on API 13. Take a later upstream fix only as an individual cherry-pick that keeps `Dalamud.NET.Sdk/13.0.0` and `DalamudApiLevel` 13. Before porting a Taiwan fix, compare `tw/api13-zh-tw`, which shares the base. Carry the changes above across any rebuild of the branch. Before replacing or rebasing, list local commits with `git log --oneline HEAD --not --remotes`.
