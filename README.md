![C.E.N.I RELOAD](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/banner.png)

**English** · [Português](https://github.com/Jaosnake/CENI_Reload/blob/main/README.pt-BR.md)

<p align="center">
  <a href="https://thunderstore.io/c/riskofrain2/p/Jaosnake/CENI_RELOAD/"><img src="https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/download_button.png" width="560" alt="Download C.E.N.I RELOAD"></a>
</p>

✨ **100% Written From Scratch — Original Standalone Project**  
**C.E.N.I RELOAD** (**C**hrono-**E**nhanced **N**exus of **I**teration) is a completely original stage checkpoint vault for **Risk of Rain 2**, designed and built **100% from scratch** by **Jaosnake** under the **MIT License**.

> Zero third-party mod code • Standalone HarmonyX (`Jaosnake.CeniReload`) • Single dependency (`BepInExPack`) • Custom `.cenireload.json` format • Redesigned two-column Card Vault UI.

## 🎯 Overview

**C.E.N.I RELOAD** (`Jaosnake-CENI_RELOAD`) automatically records a stage-entry checkpoint at the start of every playable stage **from Stage 2 onward** (skipping Stage 1 so you can freely test survivors, mods, or artifacts), plus one **when you enter the Bazaar**, and adds a sleek **Checkpoint Vault** directly in both the **Main Menu** (`Load Game`) and the **Character Select lobby** so you can browse, inspect, load, or clear your saved runs anytime.

📖 **[Full guide in the Wiki (mods, stages, Bazaar)](https://thunderstore.io/c/riskofrain2/p/Jaosnake/CENI_RELOAD/wiki/6999-ceni-reload-guia-guide/)**

<details>
<summary><b>🆕 What's new in 1.0.7</b></summary>

- ⚡ **Vault refresh rewritten: up to 99% faster.** While the Vault is open, each refresh went from ~3 ms (with 40 ms hitches) to ~0.1 ms, with no hitches at all
- 🌍 Six new Vault languages: Portuguese (Portugal), Polish, Czech, Indonesian, Greek and Vietnamese (these six are added by P.E.L.E)
- 🧩 Changing mods warns instead of blocking the load; only the survivor must exist
- 🖼️ A missing survivor keeps its portrait, in black and white under a red X
- 🛍️ New checkpoint when you enter the Bazaar, with your gold
- 🗺️ Every playable scene saves: Alloyed Collective stages, Void Fields, Gilded Coast, DLC4 hidden realms and map mods
- 🔘 Controller icons in the Vault footer
- 🌍 Vault texts for the P.E.L.E languages: Latin, Esperanto, Ukrainian, Arabic, Hindi and Thai
- 📕 Checkpoints keep Karma and the N'tormat
- 🗂️ 6 slots per survivor and 6 for co-op
- ✨ Every base game language · 🔎 Filter by any saved survivor · 💰 Stages resume with no gold · ↔️ Clearer Inspector actions

</details>

## 📸 Preview

![C.E.N.I RELOAD — Main Menu & Checkpoint Vault](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-all-survivors-en.jpg)

## 🧭 How it works

> 🎮 **Play** → 💾 **Auto-save** → 🗂️ **Vault** → 🔎 **Check** → ▶️ **Load and keep playing**

### 1️⃣ 🎮 Play as usual

Nothing to press. When each new stage becomes playable, CENI saves a checkpoint by itself and tells you in the chat: *"Checkpoint saved to Slot 2 (Abandoned Aqueduct — Stage 2)"*.

- 🚫 **Stage 1 is never saved**, so you can test survivors, mods and artifacts freely.
- 🛍️ It also saves **when you enter the Bazaar**, with your gold.
- 🗺️ **Every playable scene** is saved, including the Alloyed Collective stages, Void Fields, Gilded Coast, the DLC4 hidden realms and stages or hidden realms from **map mods**.
- ⚙️ Every checkpoint is a small `.cenireload.json` file in your config folder. Nothing is changed in your game files.

### 2️⃣ 🗂️ Your checkpoints wait in the Vault

Each survivor has **6 slots**, and co-op has **6 more**. New checkpoints take the first empty slot; when all are full, the **oldest unlocked** one is replaced. 🔒 Lock a slot with a **right-click** (or **X** / **Square** on a controller) and it is never replaced or deleted.

![The Vault: one slot per checkpoint, with the details on the right](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-survivor-slots-en.jpg)
*The Vault: one slot per checkpoint, with the details on the right*

### 3️⃣ 🔎 Open the Vault and pick a checkpoint

Open **Load Game** in the main menu, or the **CENI RELOAD VAULT** button in the character select lobby (lower-left corner, or **Y / Triangle** on a controller). Use the **filter** on top to see one survivor or **all survivors**, even ones added by mods. Cards are 🟦 blue for solo, 🟥 red for co-op and 🟩 green for Simulacrum, Evolution and Devotion. Click a card to see its stage, time, difficulty, Void Coins, items and allies.

![All survivors, including a modded one (Ultron)](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-modded-survivor-en.jpg)
*All survivors, including a modded one (Ultron)*

![Filter by survivor, with controller button icons in the footer](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-survivor-filter-controller-pt.jpg)
*Filter by survivor, with controller button icons in the footer*

### 4️⃣ ✅ CENI checks before it loads

| You see | It means |
| :--- | :--- |
| 🟢 **Mod profile matches** | Same mods as when you saved. |
| 🟡 **Mod list changed… may change gameplay** | You installed, removed or updated mods. **You can still load.** |
| 🟠 **Load with warnings** | Something optional is gone (an item, an ally, a stage from a removed mod). It is skipped or replaced and the rest comes back. |
| 🔴 **Red X and *Missing Mod*** | The **survivor's mod** is not active. The message names the mod to reinstall or enable. Enable it and the save is back to normal. |

![When the survivor’s mod is gone: black and white portrait under a red X and a Missing Mod tag](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-missing-mod.jpg)
*When the survivor’s mod is gone: black and white portrait under a red X and a Missing Mod tag*

### 5️⃣ ▶️ Load and keep playing

Press **LOAD CHECKPOINT**. CENI starts the run on the saved stage and puts everything back:

- 🧍 your survivor, **skills and skin** · 🎒 **items**, temporary items and **equipment**
- 🤖 **allies and drones** · 📍 your **position** and ❤️ health, shield and barrier
- ⏱️ **time**, **difficulty**, rules and **artifacts** · 🎲 random state of the run
- 📕 **Karma** and the **N'tormat** · 🌀 **Void Coins** · ⭐ team experience

A summary appears in the chat, and **LAST RESTORATION REPORT** in the Vault lists what was restored or skipped. 🛟 The file replaced in a slot is kept as a **backup** you can view and recover. 👥 In co-op, **only the host** needs CENI; you can start with part of the group and saved friends can join later.

### 🌍 In your language

The Vault follows the game language: **all 12 base game languages**, plus **Latin, Esperanto, Ukrainian, Arabic, Hindi, Thai, Portuguese (Portugal), Polish, Czech, Indonesian, Greek and Vietnamese** (built into the DLL; all of them are displayed through **P.E.L.E**).

![Thai, one of the languages P.E.L.E adds](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-thai-pele.jpg)
*Thai, one of the languages P.E.L.E adds*

## 📦 Installation

**Via Thunderstore Mod Manager / r2modman (Recommended):**
1. Install `bbepis-BepInExPack`.
2. Install `Jaosnake-CENI_RELOAD`.
3. Launch Risk of Rain 2 and open **CENI RELOAD VAULT** in the Character Select lobby!

**Manual Installation:**
1. Copy the ZIP’s `plugins/CENI_RELOAD/` folder into your game’s `BepInEx/plugins/` folder, so the DLL is at `BepInEx/plugins/CENI_RELOAD/CENI_RELOAD.dll`.
2. Launch Risk of Rain 2.

## 📚 Details

<details>
<summary><b>🚀 All features</b></summary>

| Feature | Description |
| :--- | :--- |
| 🛠️ **100% Original Architecture** | Built from the ground up in C# (`netstandard2.1`) under `Jaosnake.CeniReload` using HarmonyX only — single dependency (`bbepis-BepInExPack-5.4.2121`). |
| 💾 **Automatic Stage Checkpoints** | Automatically captures a stage-entry checkpoint at the start of every gameplay stage **from Stage 2 onward** (Stage 1 is intentionally skipped so testing builds/mods won't clutter your slots) and **when you enter the Bazaar**. |
| 🗂️ **6 Rotating Slots per Survivor + 6 Co-op Slots + Slot Lock** | Stores up to **6 independent `.cenireload.json` slots** per survivor **plus 6 dedicated Multiplayer Co-op slots**, rotating the oldest unlocked slot when full. Lock any save (`Right-Click` on card with KB+M, `X` on Xbox, `Square` on PlayStation) with a glowing golden padlock badge to prevent overwrite or deletion; if all 6 slots are locked, the Vault warns you so you can unlock a slot before the next checkpoint. |
| 👥 **Multiplayer Co-op (Host-Only)** | Only the **Host** needs `CENI_RELOAD` installed. Matches each player by **SteamID / EOS identity**: present friends restore their saved survivor, loadout, items, void coins, and drones (gold starts at zero). In 1.0.2 you can start with part of the group; absent saved players keep their build reserved for their first later join. New players start fresh without inheriting another player’s build. The Inspector shows live lobby presence. See the Wiki for the full co-op guide and limitations. |
| ☁️ **Local or Steam / Epic Cloud Storage** | Saves locally in `BepInEx/config` by default, or opt in to **Steam / Epic Cloud Storage** (`UseCloudStorage = true`, configurable `CloudStorageSubDirectory` to isolate mod profiles). |
| 🎨 **Color-Coded Vault List** | The slot list & cards automatically adapt their background color by run type: **Blue** for standard Singleplayer runs, **Red** for Multiplayer runs, and **Green** for **Simulacrum**, **Artifact of Evolution**, or **Artifact of Devotion** runs. |
| 🃏 **Redesigned Two-Column Vault UI** | Open **CENI RELOAD VAULT** directly from the **Main Menu** or the **Character Select lobby** to browse visual slot cards with **survivor portraits** (*Current Survivor* / *All Survivors* filter; CENI keeps a copy of each portrait, so it still shows after its mod is removed), inspect detailed stats on the right, load checkpoints, or delete slots with inline confirmation. |
| 🛡️ **Run State & Extra Modes** | Saves run seed, stage, **loop counters & event flags**, stopwatch, difficulty, artifacts/rules (`RuleBook`), team experience, survivor loadout, **Karma**, the **N'tormat** with its page order, void coins (gold is not carried over to a stage: a resumed stage starts with none; only a Bazaar checkpoint gives it back), permanent items and **DLC3 temporary items** (stored by **item name** for mod-order safety), equipment slots/sets, owned drones/allies, plus **Simulacrum** waves/enemy inventory, **Artifact of Evolution** monster items, and **Artifact of Devotion** minion inventory. |
| 🧩 **Mods Can Change Freely** | Installing, removing or updating mods **never blocks a load**: you get a warning that the mod list changed and gameplay may change. The only thing that must exist is the **survivor**. If its mod is missing, the card shows the survivor's **portrait in black and white under a red X**, a **Missing Mod** badge and a message naming the mod to reinstall or enable; enable it again and the save is back to normal. A stage from a removed mod is replaced by a base game stage of the same step. See *When your mods change* below. |
| 🛍️ **Bazaar Checkpoint** | Entering the Bazaar Between Time saves a checkpoint with your **gold**, items and Void Coins. Loading it puts you back in the Bazaar with the same gold; with **BiggerBazaar**, prices and purchase limits keep working. |
| 🎮 **Mouse, Keyboard & Controller** | Full standard UI navigation with **auto-scrolling slot cards**, quick lobby shortcut (`Y` on Xbox / `Triangle` on PlayStation) with controller-aware glyphs, and instant close via `ESC` or `B` / `Circle`. |
| 🌐 **Every Base Game Language + P.E.L.E Languages** | English, German, Spanish (Latin America and Spain), French, Italian, Japanese, Korean, Portuguese (Brazil), Russian, Turkish and Simplified Chinese, plus Latin, Esperanto, Ukrainian, Arabic, Hindi, Thai, Portuguese (Portugal), Polish, Czech, Indonesian, Greek and Vietnamese (built into the DLL; they need P.E.L.E to be displayed), following the game language automatically (`CENIRELOAD_*` keys), with optional external JSON overrides in `BepInEx/plugins/CENI_RELOAD/Language/<lang>/ceni_reload.json`. |

</details>

<details>
<summary><b>💾 How the slots are filled</b></summary>

- A checkpoint is saved when each new stage starts, from Stage 2 onward. It does **not** overwrite your previous save right away: it goes into the first empty slot.
- When all 6 slots are full, the **oldest unlocked** one is replaced. **Locked** slots are never replaced; if all 6 are locked, nothing is saved and a warning appears.
- Slots are separated by survivor. Different runs with the same survivor share those 6 slots. Co-op has its own 6.
- Loading a checkpoint does not save that stage again; the next one is saved by the same rules.
- The file replaced in a slot is kept as one backup that you can view and recover. Locking or unlocking that slot afterwards replaces this backup.

</details>

<details>
<summary><b>🧩 When your mods change</b></summary>

You can install, remove or update mods freely between saving and loading. **The only thing that blocks a load is a missing survivor** (or a missing game mode / corrupt file).

| What changed since the save | What CENI does |
| :--- | :--- |
| The mod list changed | Yellow warning: it **may change gameplay**. You can still load. |
| **The survivor's mod is missing or disabled** | Black and white portrait with a red X, **Missing Mod** badge, a message naming the mod, and loading is blocked. **Enable the mod again and the save works as before.** |
| Items, equipment or allies from a missing mod | Loads with warnings; those entries are skipped, everything else is restored. |
| **The saved stage comes from a removed stage mod** | Loads with a warning on a **base game stage of the same step**. Saved positions are dropped (they only fit the original stage). |
| A stage mod was installed later | Nothing changes: the save keeps its own stage. |
| A saved artifact or difficulty no longer exists | Loads with a warning (the artifact stays off; the lobby difficulty applies). |
| Saved skills/skins cannot be read | Loads with a warning; your current choices apply. |

New checkpoints record the match rules **by name**, so mod changes no longer scramble them. In older saves, if the rule list changed, CENI keeps the saved difficulty and the other rules follow the lobby. A portrait is kept the first time CENI sees the survivor installed (opening the Vault or saving); a save from a survivor it never saw shows the default "?".

</details>

<details>
<summary><b>🛍️ Bazaar</b></summary>

CENI saves when you **enter the Bazaar Between Time**. Loading that checkpoint returns you to the Bazaar with the same **gold**, items and Void Coins, and the exit leads to the stage that was coming next. On normal stages gold is not restored. With **BiggerBazaar**, prices follow the stage you came from and the purchase limits still apply. Because the checkpoint is written on entry, items bought afterwards are not kept (and the limits restart with it); spent Lunar Coins are not refunded and the shop offers may change.

</details>

<details>
<summary><b>⚙️ Configuration and storage</b></summary>

**Checkpoint compatibility:** New checkpoints record player/ally positions and the generator state used to create the stage. Older checkpoints remain readable, but their original positions were never recorded and cannot be recovered; the game chooses the player spawn and allies use safe placement. Local file replacement retains the previous checkpoint as `.bak`. Cloud storage uses its separate existing backend.

- **Config file**: `BepInEx/config/com.Jaosnake.CENI_RELOAD.cfg`
  - `AutoSaveOnStageStart` *(default: `true`)* — Automatically saves a checkpoint at the start of every playable stage from Stage 2 onward, and when you enter the Bazaar.
  - `ShowChatMessages` *(default: `true`)* — Controls routine checkpoint chat notifications. Restoration reports remain visible.
  - `UseCloudStorage` *(default: `false`)* — Requests Steam / Epic Games Cloud Storage (`RoR2Application.cloudStorage`); if unavailable, CENI can fall back to local storage with a warning.
  - `CloudStorageSubDirectory` *(default: `CENI_RELOAD`)* — Subdirectory inside Cloud Storage to keep separate vaults per mod profile.
- **Checkpoint Vault directory**:
  ```text
  BepInEx/config/Jaosnake.CENI_RELOAD/Vault/<profile>/<survivor>/slot_<1..6>.cenireload.json
  ```
- **Portrait copies** (so a removed survivor still shows its picture): `BepInEx/config/Jaosnake.CENI_RELOAD/Portraits/<survivor>.png`

</details>

## ⚽ What does C.E.N.I mean?

**C.E.N.I** stands for:

- **C** — **C**hrono
- **E** — **E**nhanced
- **N** — **N**exus of
- **I** — **I**teration

And it's also a clever mnemonic tribute to legendary Brazilian goalkeeper **Rogério Ceni**, iconic captain of **São Paulo FC** — famous for always **"saving"** his team with miraculous stops when it mattered most! 🧤🇧🇷  
Just like Rogério Ceni saved São Paulo on the pitch, **C.E.N.I RELOAD** saves your runs on Petrichor V! *(That's why the icon features the Brazilian flag cape and the golden trophy!)* 🏆

## 📜 Source Code & License

- 💻 **Official Repository**: [https://github.com/Jaosnake/CENI_Reload](https://github.com/Jaosnake/CENI_Reload)
- ⚖️ **License**: **MIT License** — Copyright (c) 2026 **Jaosnake**. See [LICENSE](https://github.com/Jaosnake/CENI_Reload/blob/main/LICENSE).

<p align="center"><strong>💡 IDEAS HAVE NO COPYRIGHT 💡</strong></p>

## 🐍 More mods by Jaosnake

Enjoyed this mod? [See my other mods on Thunderstore](https://thunderstore.io/c/riskofrain2/?section=01a18fb6-adbb-bfd0-ec3e-c83e3a3e9137&search=Jaosnake).

🚀 **Tired of installing by hand? We built an installer.** [Click here](https://github.com/Jaosnake/ror2-multi-language-pack/tree/main/PELE/Source/Installer#readme)
