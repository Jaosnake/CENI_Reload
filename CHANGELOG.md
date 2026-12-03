# Changelog

## 1.0.7

### Performance
- **The Vault refresh was rewritten: up to 99% faster, and no more hitches.** While the Vault is open, its right panel refreshes every half second. Before, each refresh read and parsed up to 13 checkpoint files from disk again, which took about 3 ms and spiked to 40 ms (more than two whole frames at 60 fps) as it piled up garbage for the game to collect.
- Now CENI keeps a light summary of each file and only rereads one when its size or date changes. Measured in game with up to 48 saves:

  | While the Vault is open | 1.0.6 | 1.0.7 |
  |---|---|---|
  | Typical refresh | ~3 ms | **~0.1 ms (30× faster)** |
  | Worst hitch | 40 ms | **0.25 ms (99% lower)** |
  | Garbage collections | yes | **none** |

- Same answers as before, checked case by case (locked slots, damaged saves, missing backups). Loading, saving and backup recovery still always read the disk. Steam Cloud storage keeps the previous behavior.

## 1.0.6

### Saves
- **Every playable scene now saves, including map mods.** Scenes the game marks as intermissions were skipped, so the last checkpoint stayed on the stage before: the Alloyed Collective stages (Solutional Haunt, Computational Exchange, Solus Web), Void Fields, Gilded Coast, the DLC4 hidden realms (such as the one the N'tormat's Reincarnation leads to) and hidden realms added by map mods. They now get a checkpoint like the Bazaar, and the next stage is saved with it so a reload leads to the right place.
- The log now says when and why a stage is not saved.

### Languages
- Added the Vault texts in six more languages that P.E.L.E adds: Portuguese (Portugal), Polish, Czech, Indonesian, Greek and Vietnamese, built into the DLL.

## 1.0.5

### Mods and saves
- **Changing mods never blocks a load.** Install, remove or update mods as you like: you get a warning that the mod list changed since the save and that gameplay may change, and you can load anyway.
- **The survivor is the only thing that must exist.** If its mod is missing or disabled, the card and the right panel show the survivor's portrait **in black and white under a thin red X**, a **Missing Mod** badge and a message such as *"Survivor 'Ultron' is not installed in this profile. Reinstall or enable the mod UltronSurvivor to unlock this save with this character."* Loading stays blocked until the mod is back. Enable it again and the save works as before. Saves made with this version record which mod adds the survivor; older saves list the mods that are gone.
- The popup that opens when you try to load now shows that same message with the mod name (before, it only showed the internal body name).
- CENI keeps a copy of each portrait (in `BepInEx/config/Jaosnake.CENI_RELOAD/Portraits`) the first time it sees the survivor installed, so the picture is still there after the mod is removed. A survivor CENI never saw installed shows the default "?".
- **A stage from a removed mod no longer blocks the load.** A base game stage of the same step is used instead (always the same one for the same save), with a warning. Saved positions of the player and allies are dropped, since they only fit the original stage.
- **Match rules are saved by name.** Installing or removing mods used to shift the saved rules and made old saves unreadable ("invalid checkpoint data: match rules"). New checkpoints record each rule by name, so they survive mod changes. In an older save whose rules can no longer be read, the saved difficulty is kept and the other rules follow the lobby, with a warning.
- Other things that no longer block a load, only warn: a saved artifact or difficulty that no longer exists (the artifact stays off; the lobby difficulty applies) and saved skills/skins that cannot be read (your current choices apply).
- Still blocked: a missing survivor, a missing game mode, and corrupt or unknown-version data.

### Bazaar
- CENI now also saves **when you enter the Bazaar Between Time**, with your gold, items and Void Coins. Loading it returns you to the Bazaar with the same gold, and its exit leads to the stage that was coming next. On normal stages gold is still not restored.
- With **BiggerBazaar** (which carries the previous stage's gold into the Bazaar), prices follow the stage you came from and the purchase limits per chest and per player keep working after loading. Items bought after the checkpoint are not kept, the limits restart with it, spent Lunar Coins are not refunded and the shop offers may change.

### Fixes and polish
- With a controller, the Vault footer now shows the button icons for select/load, lock and close, not just for lock.

### Languages
- Added the Vault texts in the languages P.E.L.E adds: Latin, Esperanto, Ukrainian, Arabic, Hindi and Thai, built into the DLL. Arabic, Hindi and Thai need P.E.L.E to be displayed correctly.

### Art
- New icon and cover art.

## 1.0.4

- Fixed loading a checkpoint upgrading your items a second time when you carry a Benthic Bloom. The loaded stage now starts with the same items you had.
- Moved the lobby Vault button to the lower-left corner, so it no longer covers the menus when playing with a controller.

## 1.0.3

- The Vault now has 6 slots per survivor, and 6 for co-op, instead of 5. Your existing saves stay where they are.
- Checkpoints now keep your Karma and your key item (the N'tormat), including the order of its pages. Saves made with older versions do not have this data.
- Fixed the main menu Load Game button being invisible with menu mods such as CombinedMenu.
- The Vault now speaks every base game language, adding German, Spanish (Latin America and Spain), French, Italian, Japanese, Korean, Russian, Turkish and Simplified Chinese.
- Loading a checkpoint starts the stage with no gold, like any new stage; Void Coins are still restored. Skills temporarily locked or replaced by items no longer raise warnings.
- Vault fixes: every survivor with a save is reachable from the filter, updating CENI RELOAD no longer reports a mod list change, and the right-side buttons are no longer cramped.

## 1.0.2

- Browse and recover the previous checkpoint backup, check missing content before loading, and inspect a report of restored or skipped data.
- Prepare a co-op lobby and start with 3/4, 2/4 or only the host. Saved friends can join later once each, while new players start fresh; late joins use the current stage spawn.
- New saves retain more run random-generator state, health, shield, barrier and local skill charges/cooldowns. Remote skill state remains native in this version; older saves cannot recover data they never recorded.

## 1.0.1

- New checkpoints record player and ally positions and stage generation state. Loading reuses existing allies, leaves DroneTech skill drones to the game, and uses safe placement for allies in older saves; older saves cannot recover positions they never recorded.
- Loading resumes the saved loop and restores item quantities without retaining extra starting items. Missing survivor mods belonging only to absent co-op players no longer block the players present in the lobby.
- Local checkpoint updates preserve the previous file until replacement succeeds and retain a `.bak` copy, including when changing a slot's lock.

## 1.0.0 — Initial Release of CENI_RELOAD

- **100% written from scratch** by Jaosnake under the **MIT License** — brand-new standalone project, codebase (`Jaosnake.CeniReload`), repository (`Jaosnake/CENI_Reload`), and package (`Jaosnake-CENI_RELOAD`).
- Standalone HarmonyX architecture with a single dependency (`bbepis-BepInExPack-5.4.2121`).
- Two-column **Checkpoint Vault** card UI accessible from both the **Main Menu** and the **Character Select lobby**, featuring **survivor portraits**, survivor/all filter, live slot inspector, auto-scrolling card list, and inline delete confirmation.
- **Missing Survivor Protection**: automatically detects checkpoints whose modded survivor is no longer installed, displays a clear warning badge, and disables loading to prevent broken runs.
- Full controller support with a quick lobby **Vault shortcut (`Y` / `Triangle`)**, dynamic controller glyphs (Xbox, PS4, PS5, Switch), dedicated modal `UILayerKey` focus isolation, and instant close via `ESC` / `B` / `Circle`.
- Independent `.cenireload.json` checkpoint format with name-based permanent & **DLC3 temporary item** serialization, equipment slots/sets, **loop counters & run event flags**, allies/drones, and **5 rotating slots per survivor** (plus **5 dedicated Multiplayer Co-op slots**).
- **Stage 2+ Auto-Save with Loop Protection**: skips initial Stage 1 so testing survivors, mods, or artifacts never clutters your slots, while always auto-saving from Stage 2 onward and across all Loops (Stage 6+).
- **Slot Lock Padlock (`X` / `Square` / Right-Click)**: lock any checkpoint with a glowing golden RoR2-style 2D padlock icon to prevent overwrite or deletion, with an explicit Vault & chat warning if all 5 slots are locked.
- **Host-Only Multiplayer Co-op & Optional Cloud Storage**: matches co-op players by SteamID/EOS identity (absent players are skipped safely, new players start fresh, Inspector shows live lobby presence), plus opt-in **Steam / Epic Cloud Storage** (`UseCloudStorage` & `CloudStorageSubDirectory`).
- **Extra Modes, Artifacts & Color-Coded Vault UI**: saves and restores **Simulacrum** waves/enemy inventory, **Artifact of Evolution** monster items, and **Artifact of Devotion** minion inventory; Vault list and cards automatically color-code runs (**Blue** = Singleplayer, **Red** = Multiplayer, **Green** = Simulacrum / Evolution / Devotion).
- Built-in English (`en`) and Brazilian Portuguese (`pt-BR`) localization (`CENIRELOAD_*` keys) with optional external JSON overrides (`ceni_reload.json`).
