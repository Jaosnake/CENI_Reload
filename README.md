# 🧤 C.E.N.I RELOAD (`CENI_RELOAD`) — Checkpoint Vault

![C.E.N.I RELOAD — Risk of Rain 2](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/cover.jpg)

> ✨ **100% Written From Scratch — Original Standalone Project**  
> **C.E.N.I RELOAD** (**C**hrono-**E**nhanced **N**exus of **I**teration) is a completely original stage checkpoint vault for **Risk of Rain 2**, designed and built **100% from scratch** by **Jaosnake** under the **MIT License**.  
> Zero third-party mod code • Standalone HarmonyX (`Jaosnake.CeniReload`) • Single dependency (`BepInExPack`) • Custom `.cenireload.json` format • Redesigned two-column Card Vault UI.

> 🆕 **Version 1.0.7 is here!**
>
> - ⚡ **Vault refresh rewritten: up to 99% faster.** While the Vault is open, each refresh went from ~3 ms (with 40 ms hitches) to ~0.1 ms, with no hitches at all
> - 🌍 Six new Vault languages: Portuguese (Portugal), Polish, Czech, Indonesian, Greek and Vietnamese (these six are added by P.E.L.E)
> - 🧩 Changing mods warns instead of blocking the load; only the survivor must exist
> - 🖼️ A missing survivor keeps its portrait, in black and white under a red X
> - 🛍️ New checkpoint when you enter the Bazaar, with your gold
> - 🗺️ Every playable scene saves: Alloyed Collective stages, Void Fields, Gilded Coast, DLC4 hidden realms and map mods
> - 🔘 Controller icons in the Vault footer
> - 🌍 Vault texts for the P.E.L.E languages: Latin, Esperanto, Ukrainian, Arabic, Hindi and Thai
> - 📕 Checkpoints keep Karma and the N'tormat
> - 🗂️ 6 slots per survivor and 6 for co-op
> - ✨ Every base game language · 🔎 Filter by any saved survivor · 💰 Stages resume with no gold · ↔️ Clearer Inspector actions
>
> 🆕 **A versão 1.0.7 chegou!**
>
> - ⚡ **Atualização do Cofre reescrita: até 99% mais rápida.** Com o Cofre aberto, cada atualização caiu de ~3 ms (com engasgos de 40 ms) para ~0,1 ms, sem nenhum engasgo
> - 🌍 Seis novos idiomas no Cofre: português (Portugal), polonês, tcheco, indonésio, grego e vietnamita (esses seis são adicionados pelo P.E.L.E)
> - 🧩 Trocar mods gera aviso, sem bloquear a carga; só o sobrevivente precisa existir
> - 🖼️ Sobrevivente ausente mantém o retrato, em preto e branco sob um X vermelho
> - 🛍️ Novo checkpoint ao entrar no Bazar, com o ouro
> - 🗺️ Toda cena jogável salva: fases do Alloyed Collective, Void Fields, Gilded Coast, reinos secretos da DLC4 e mods de mapa
> - 🔘 Ícones do controle no rodapé do Cofre
> - 🌍 Textos do Cofre nos idiomas do P.E.L.E: latim, esperanto, ucraniano, árabe, hindi e tailandês
> - 📕 Os checkpoints guardam o Karma e o N'tormat
> - 🗂️ 6 slots por sobrevivente e 6 para co-op
> - ✨ Todos os idiomas do jogo base · 🔎 Filtro por qualquer sobrevivente salvo · 💰 A fase retomada começa sem ouro · ↔️ Ações do Inspetor mais claras
>
> 📖 **[Read the guide in the Wiki (mods, stages, Bazaar) / Veja o guia na WIKI (mods, fases, Bazar)](https://thunderstore.io/c/riskofrain2/p/Jaosnake/CENI_RELOAD/wiki/6999-ceni-reload-guia-guide/)**

🇺🇸 **English** • 🇧🇷 **Português (Brasil)**

**⚽ What does C.E.N.I mean? / O que significa C.E.N.I?**

**C**hrono-**E**nhanced **N**exus of **I**teration. 🧤 A tribute to **Rogério Ceni**, the legendary **São Paulo FC** goalkeeper: just as he saved his team, C.E.N.I RELOAD saves your runs on Petrichor V!

Uma homenagem a **Rogério Ceni**, lendário goleiro do **São Paulo FC**: assim como ele salvava o time em campo, o C.E.N.I RELOAD salva suas runs em Petrichor V! 🏆🇧🇷

---

## 🇺🇸 English

### 🎯 Overview

**C.E.N.I RELOAD** (`Jaosnake-CENI_RELOAD`) automatically records a stage-entry checkpoint at the start of every playable stage **from Stage 2 onward** (skipping Stage 1 so you can freely test survivors, mods, or artifacts), plus one **when you enter the Bazaar**, and adds a sleek **Checkpoint Vault** directly in both the **Main Menu** (`Load Game`) and the **Character Select lobby** so you can browse, inspect, load, or clear your saved runs anytime.

### 📸 Preview

![C.E.N.I RELOAD — Main Menu & Checkpoint Vault](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-all-survivors-en.jpg)

### 🧭 How it works

> 🎮 **Play** → 💾 **Auto-save** → 🗂️ **Vault** → 🔎 **Check** → ▶️ **Load and keep playing**

#### 1️⃣ 🎮 Play as usual

Nothing to press. When each new stage becomes playable, CENI saves a checkpoint by itself and tells you in the chat: *"Checkpoint saved to Slot 2 (Abandoned Aqueduct — Stage 2)"*.

- 🚫 **Stage 1 is never saved**, so you can test survivors, mods and artifacts freely.
- 🛍️ It also saves **when you enter the Bazaar**, with your gold.
- 🗺️ **Every playable scene** is saved, including the Alloyed Collective stages, Void Fields, Gilded Coast, the DLC4 hidden realms and stages or hidden realms from **map mods**.
- ⚙️ Every checkpoint is a small `.cenireload.json` file in your config folder. Nothing is changed in your game files.

#### 2️⃣ 🗂️ Your checkpoints wait in the Vault

Each survivor has **6 slots**, and co-op has **6 more**. New checkpoints take the first empty slot; when all are full, the **oldest unlocked** one is replaced. 🔒 Lock a slot with a **right-click** (or **X** / **Square** on a controller) and it is never replaced or deleted.

![The Vault: one slot per checkpoint, with the details on the right](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-survivor-slots-en.jpg)
*The Vault: one slot per checkpoint, with the details on the right*

#### 3️⃣ 🔎 Open the Vault and pick a checkpoint

Open **Load Game** in the main menu, or the **CENI RELOAD VAULT** button in the character select lobby (lower-left corner, or **Y / Triangle** on a controller). Use the **filter** on top to see one survivor or **all survivors**, even ones added by mods. Cards are 🟦 blue for solo, 🟥 red for co-op and 🟩 green for Simulacrum, Evolution and Devotion. Click a card to see its stage, time, difficulty, Void Coins, items and allies.

![All survivors, including a modded one (Ultron)](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-modded-survivor-en.jpg)
*All survivors, including a modded one (Ultron)*

![Filter by survivor, with controller button icons in the footer](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-survivor-filter-controller-pt.jpg)
*Filter by survivor, with controller button icons in the footer*

#### 4️⃣ ✅ CENI checks before it loads

| You see | It means |
| :--- | :--- |
| 🟢 **Mod profile matches** | Same mods as when you saved. |
| 🟡 **Mod list changed… may change gameplay** | You installed, removed or updated mods. **You can still load.** |
| 🟠 **Load with warnings** | Something optional is gone (an item, an ally, a stage from a removed mod). It is skipped or replaced and the rest comes back. |
| 🔴 **Red X and *Missing Mod*** | The **survivor's mod** is not active. The message names the mod to reinstall or enable. Enable it and the save is back to normal. |

![When the survivor’s mod is gone: black and white portrait under a red X and a Missing Mod tag](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-missing-mod.jpg)
*When the survivor’s mod is gone: black and white portrait under a red X and a Missing Mod tag*

#### 5️⃣ ▶️ Load and keep playing

Press **LOAD CHECKPOINT**. CENI starts the run on the saved stage and puts everything back:

- 🧍 your survivor, **skills and skin** · 🎒 **items**, temporary items and **equipment**
- 🤖 **allies and drones** · 📍 your **position** and ❤️ health, shield and barrier
- ⏱️ **time**, **difficulty**, rules and **artifacts** · 🎲 random state of the run
- 📕 **Karma** and the **N'tormat** · 🌀 **Void Coins** · ⭐ team experience

A summary appears in the chat, and **LAST RESTORATION REPORT** in the Vault lists what was restored or skipped. 🛟 The file replaced in a slot is kept as a **backup** you can view and recover. 👥 In co-op, **only the host** needs CENI; you can start with part of the group and saved friends can join later.

#### 🌍 In your language

The Vault follows the game language: **all 12 base game languages**, plus **Latin, Esperanto, Ukrainian, Arabic, Hindi, Thai, Portuguese (Portugal), Polish, Czech, Indonesian, Greek and Vietnamese** (built into the DLL; all of them are displayed through **P.E.L.E**).

![Thai, one of the languages P.E.L.E adds](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-thai-pele.jpg)
*Thai, one of the languages P.E.L.E adds*


### ⚽ What does C.E.N.I mean?

**C.E.N.I** stands for:

- **C** — **C**hrono
- **E** — **E**nhanced
- **N** — **N**exus of
- **I** — **I**teration

And it's also a clever mnemonic tribute to legendary Brazilian goalkeeper **Rogério Ceni**, iconic captain of **São Paulo FC** — famous for always **"saving"** his team with miraculous stops when it mattered most! 🧤🇧🇷  
Just like Rogério Ceni saved São Paulo on the pitch, **C.E.N.I RELOAD** saves your runs on Petrichor V! *(That's why the icon features the Brazilian flag cape and the golden trophy!)* 🏆

### 🚀 Key Features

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

### 📦 Installation

**Via Thunderstore Mod Manager / r2modman (Recommended):**
1. Install `bbepis-BepInExPack`.
2. Install `Jaosnake-CENI_RELOAD`.
3. Launch Risk of Rain 2 and open **CENI RELOAD VAULT** in the Character Select lobby!

**Manual Installation:**
1. Copy the ZIP’s `plugins/CENI_RELOAD/` folder into your game’s `BepInEx/plugins/` folder, so the DLL is at `BepInEx/plugins/CENI_RELOAD/CENI_RELOAD.dll`.
2. Launch Risk of Rain 2.

### 💾 How the slots are filled

- A checkpoint is saved when each new stage starts, from Stage 2 onward. It does **not** overwrite your previous save right away: it goes into the first empty slot.
- When all 6 slots are full, the **oldest unlocked** one is replaced. **Locked** slots are never replaced; if all 6 are locked, nothing is saved and a warning appears.
- Slots are separated by survivor. Different runs with the same survivor share those 6 slots. Co-op has its own 6.
- Loading a checkpoint does not save that stage again; the next one is saved by the same rules.
- The file replaced in a slot is kept as one backup that you can view and recover. Locking or unlocking that slot afterwards replaces this backup.

### 🧩 When your mods change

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

### 🛍️ Bazaar

CENI saves when you **enter the Bazaar Between Time**. Loading that checkpoint returns you to the Bazaar with the same **gold**, items and Void Coins, and the exit leads to the stage that was coming next. On normal stages gold is not restored. With **BiggerBazaar**, prices follow the stage you came from and the purchase limits still apply. Because the checkpoint is written on entry, items bought afterwards are not kept (and the limits restart with it); spent Lunar Coins are not refunded and the shop offers may change.

### ⚙️ Configuration & Storage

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

### 📜 Source Code & License

- 💻 **Official Repository**: [https://github.com/Jaosnake/CENI_Reload](https://github.com/Jaosnake/CENI_Reload)
- ⚖️ **License**: **MIT License** — Copyright (c) 2026 **Jaosnake**. See [LICENSE](https://github.com/Jaosnake/CENI_Reload/blob/main/LICENSE).

---

## 🇧🇷 Português (Brasil)

> ✨ **Projeto 100% Feito do Zero — Código-Fonte Próprio e Independente**  
> O **C.E.N.I RELOAD** (**C**hrono-**E**nhanced **N**exus of **I**teration) é um cofre de checkpoints de fase para **Risk of Rain 2** totalmente original, projetado e escrito **100% do zero** por **Jaosnake** sob a **Licença MIT**.  
> Zero código de terceiros • Arquitetura própria em HarmonyX (`Jaosnake.CeniReload`) • Dependência única (`BepInExPack`) • Formato próprio `.cenireload.json` • Interface própria em cards de duas colunas.

### 🎯 Visão Geral

O **C.E.N.I RELOAD** (`Jaosnake-CENI_RELOAD`) grava automaticamente um checkpoint de entrada na fase no início de cada fase jogável **a partir da Fase 2** (pulando a Fase 1 para você testar personagens, mods ou artefatos sem poluir os slots), e outro **ao entrar no Bazar**, e adiciona o **Cofre CENI RELOAD** tanto no **Menu Principal** (`Carregar Jogo`) quanto na tela de **Seleção de Personagem** para você visualizar, inspecionar, carregar ou limpar seus checkpoints quando quiser.

### 📸 Prévia

![C.E.N.I RELOAD — Menu Principal e Cofre de Checkpoints](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-all-survivors-en.jpg)

### 🧭 Como funciona

> 🎮 **Jogue** → 💾 **Salva sozinho** → 🗂️ **Cofre** → 🔎 **Confere** → ▶️ **Carrega e continue jogando**

#### 1️⃣ 🎮 Jogue normalmente

Não há nada para apertar. Quando cada fase nova fica jogável, o CENI grava um checkpoint sozinho e avisa no chat: *"Checkpoint salvo no Slot 2 (Aqueduto Abandonado — Fase 2)"*.

- 🚫 **A Fase 1 nunca é salva**, para você testar personagens, mods e artefatos à vontade.
- 🛍️ Ele também salva **ao entrar no Bazar**, com o seu ouro.
- 🗺️ **Toda cena jogável** é salva, inclusive as fases do Alloyed Collective, Void Fields, Gilded Coast, os reinos secretos da DLC4 e fases ou reinos ocultos de **mods de mapa**.
- ⚙️ Cada checkpoint é um pequeno arquivo `.cenireload.json` na sua pasta de configuração. Nada nos arquivos do jogo é alterado.

#### 2️⃣ 🗂️ Os checkpoints esperam no Cofre

Cada sobrevivente tem **6 slots**, e o co-op tem **mais 6**. Os novos checkpoints ocupam o primeiro slot vazio; quando todos estão cheios, o **mais antigo que não esteja trancado** é substituído. 🔒 Tranque um slot com o **botão direito** (ou **X** / **Quadrado** no controle) e ele nunca é substituído nem excluído.

![O Cofre: um slot por checkpoint, com os detalhes à direita](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-survivor-slots-en.jpg)
*O Cofre: um slot por checkpoint, com os detalhes à direita*

#### 3️⃣ 🔎 Abra o Cofre e escolha um checkpoint

Abra **Carregar Jogo** no menu principal, ou o botão **COFRE CENI RELOAD** na seleção de personagem (canto inferior esquerdo, ou **Y / Triângulo** no controle). Use o **filtro** no topo para ver um sobrevivente ou **todos**, inclusive os de mods. Os cartões são 🟦 azuis no solo, 🟥 vermelhos no co-op e 🟩 verdes no Simulacrum, Evolução e Devoção. Clique em um cartão para ver fase, tempo, dificuldade, moedas do Vazio, itens e aliados.

![Todos os sobreviventes, inclusive um de mod (Ultron)](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-modded-survivor-en.jpg)
*Todos os sobreviventes, inclusive um de mod (Ultron)*

![Filtro por sobrevivente, com os ícones do controle no rodapé](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-survivor-filter-controller-pt.jpg)
*Filtro por sobrevivente, com os ícones do controle no rodapé*

#### 4️⃣ ✅ O CENI confere antes de carregar

| O que você vê | O que significa |
| :--- | :--- |
| 🟢 **Perfil de mods compatível** | Os mesmos mods de quando você salvou. |
| 🟡 **A lista de mods mudou… pode alterar o gameplay** | Você instalou, removeu ou atualizou mods. **Ainda dá para carregar.** |
| 🟠 **Carregar com avisos** | Algo opcional sumiu (um item, um aliado, uma fase de mod removido). Ele é pulado ou trocado e o resto volta. |
| 🔴 **X vermelho e *Mod Ausente*** | O **mod do sobrevivente** não está ativo. A mensagem diz qual mod reinstalar ou ativar. Ative e o save volta ao normal. |

![Quando o mod do sobrevivente não existe mais: retrato em preto e branco sob um X vermelho e a etiqueta Mod Ausente](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-missing-mod.jpg)
*Quando o mod do sobrevivente não existe mais: retrato em preto e branco sob um X vermelho e a etiqueta Mod Ausente*

#### 5️⃣ ▶️ Carregue e continue jogando

Aperte **CARREGAR CHECKPOINT**. O CENI inicia a partida na fase salva e devolve tudo:

- 🧍 seu sobrevivente, **habilidades e skin** · 🎒 **itens**, itens temporários e **equipamentos**
- 🤖 **aliados e drones** · 📍 sua **posição** e ❤️ vida, escudo e barreira
- ⏱️ **tempo**, **dificuldade**, regras e **artefatos** · 🎲 estado aleatório da partida
- 📕 **Karma** e o **N'tormat** · 🌀 **moedas do Vazio** · ⭐ experiência do time

Um resumo aparece no chat, e o **ÚLTIMO RELATÓRIO DE RESTAURAÇÃO** do Cofre lista o que foi restaurado ou pulado. 🛟 O arquivo substituído em um slot fica guardado como **backup**, que você pode ver e recuperar. 👥 No co-op, **só o host** precisa do CENI; dá para começar com parte do grupo, e amigos salvos podem entrar depois.

#### 🌍 No seu idioma

O Cofre segue o idioma do jogo: **os 12 idiomas do jogo base**, mais **latim, esperanto, ucraniano, árabe, hindi, tailandês, português (Portugal), polonês, tcheco, indonésio, grego e vietnamita** (embutidos na DLL; todos aparecem pelo **P.E.L.E**).

![Tailandês, um dos idiomas que o P.E.L.E adiciona](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-thai-pele.jpg)
*Tailandês, um dos idiomas que o P.E.L.E adiciona*


### ⚽ O que significa C.E.N.I?

**C.E.N.I** é a sigla de:

- **C** — **C**hrono
- **E** — **E**nhanced
- **N** — **N**exus of
- **I** — **I**teration

E também é um mnemônico em homenagem ao lendário goleiro brasileiro **Rogério Ceni**, eterno ídolo do **São Paulo FC** — famoso por sempre **"salvar"** o time nos momentos mais difíceis! 🧤🇧🇷  
Assim como o Rogério Ceni salvava o São Paulo em campo, o **C.E.N.I RELOAD** salva as suas runs em Petrichor V! *(É por isso que o ícone traz a capa da bandeira do Brasil e a taça dourada!)* 🏆

### 🚀 Recursos Principais

| Recurso | Descrição |
| :--- | :--- |
| 🛠️ **Arquitetura 100% Autoral** | Escrito do zero em C# (`netstandard2.1`) em `Jaosnake.CeniReload` usando apenas HarmonyX — dependência única (`bbepis-BepInExPack-5.4.2121`). |
| 💾 **Checkpoints Automáticos por Fase** | Registra automaticamente um checkpoint de entrada na fase no início de cada fase jogável **a partir da Fase 2** (a Fase 1 nunca é salva, evitando poluir seus slots ao testar mods, personagens ou artefatos) e **ao entrar no Bazar**. |
| 🗂️ **6 Slots por Sobrevivente + 6 Slots Co-op + Cadeado (Lock)** | Armazena até **6 slots independentes em `.cenireload.json`** por sobrevivente **e mais 6 slots dedicados para Multiplayer Co-op**, substituindo o slot desbloqueado mais antigo quando cheio. Tranque qualquer save (**Botão Direito** no card com mouse, **`X`** no Xbox ou **`Quadrado`** no PlayStation) com ícone dourado de cadeado brilhante para impedir sobrescrita ou exclusão; se os 6 slots estiverem trancados, o Cofre e o chat avisam que não há espaço até você destrancar um slot. |
| 👥 **Multiplayer Co-op (Apenas o Host)** | Somente o **Host** precisa ter o `CENI_RELOAD` instalado. Cada jogador é casado pelo **SteamID / EOS**: amigos presentes recebem de volta seus personagens, loadouts, itens, moedas do vazio e drones (o ouro começa zerado). Na 1.0.2 você pode começar com parte do grupo; ausentes do save mantêm a build reservada para a primeira entrada posterior. Jogadores novos entram sem herdar builds de terceiros. O inspetor mostra quem está presente. Consulte o guia cooperativo e os limites na Wiki. |
| ☁️ **Armazenamento Local ou Nuvem (Steam / Epic Cloud)** | Salva localmente em `BepInEx/config` por padrão, ou ative a **Nuvem da Steam / Epic** (`UseCloudStorage = true`, com `CloudStorageSubDirectory` configurável para isolar perfis de mods). |
| 🎨 **Cores por Modo na Lista de Slots** | O fundo da lista e dos cards muda automaticamente conforme o tipo da partida: **Azul** para Singleplayer padrão, **Vermelho** para **Multiplayer** e **Verde** para **Simulacrum**, **Artifact of Evolution** ou **Artifact of Devotion**. |
| 🃏 **Interface de Cofre em Duas Colunas** | Abra o **COFRE CENI RELOAD** direto no **Menu Principal** ou no **lobby de Seleção de Personagem** para navegar pelos cards visuais com **retratos dos sobreviventes** (filtro *Sobrevivente Atual* / *Todos*; o CENI guarda uma cópia de cada retrato, que continua aparecendo depois que o mod sai), ver os detalhes completos no painel direito, carregar checkpoints ou excluir slots com confirmação integrada. |
| 🛡️ **Estado da Partida e Modos Extras** | Salva seed, fase, **contadores de loop e flags de evento**, cronômetro, dificuldade, artefatos/regras (`RuleBook`), experiência do time, loadout, **Karma**, o **N'tormat** com a ordem das páginas, moedas do vazio (o ouro não é levado: a fase retomada começa zerada, como qualquer fase nova), itens permanentes e **itens temporários da DLC3** (salvos pelo **nome do item** para segurança entre mods), equipamentos, drones/aliados, além de ondas e inventário inimigo do **Simulacrum**, itens de monstros do **Artifact of Evolution** e inventário do **Artifact of Devotion**. |
| 🧩 **Mods Podem Mudar à Vontade** | Instalar, remover ou atualizar mods **nunca bloqueia o carregamento**: aparece um aviso de que a lista de mods mudou e o gameplay pode mudar. O único item que precisa existir é o **sobrevivente**. Se o mod dele sumiu, o cartão mostra o **retrato em preto e branco com um X vermelho**, a etiqueta **Mod Ausente** e uma mensagem com o nome do mod a reinstalar ou ativar; ative de novo e o save volta ao normal. Uma fase de um mod removido é trocada por uma fase do jogo base da mesma etapa. Veja *Quando seus mods mudam* abaixo. |
| 🛍️ **Checkpoint do Bazar** | Entrar no Bazar Atemporal salva um checkpoint com o seu **ouro**, os itens e as moedas do Vazio. Carregar leva você de volta ao Bazar com o mesmo ouro; com o **BiggerBazaar**, preços e limites de compra continuam funcionando. |
| 🎮 **Mouse, Teclado e Controle** | Navegação padrão completa com **auto-scroll na lista de cards**, atalho rápido no lobby (`Y` no Xbox / `Triângulo` no PlayStation) com ícone dinâmico do controle e fechamento rápido com `ESC` ou `B` / `Círculo`. |
| 🌐 **Todos os Idiomas do Jogo + Idiomas do P.E.L.E** | Inglês, alemão, espanhol (América Latina e Espanha), francês, italiano, japonês, coreano, português (Brasil), russo, turco e chinês simplificado, mais latim, esperanto, ucraniano, árabe, hindi, tailandês, português (Portugal), polonês, tcheco, indonésio, grego e vietnamita (embutidos na DLL; precisam do P.E.L.E para aparecer), seguindo automaticamente o idioma do jogo (chaves `CENIRELOAD_*`), com suporte opcional a JSON externo em `BepInEx/plugins/CENI_RELOAD/Language/<idioma>/ceni_reload.json`. |

### 📦 Instalação

**Via Thunderstore Mod Manager / r2modman (Recomendado):**
1. Instale `bbepis-BepInExPack`.
2. Instale `Jaosnake-CENI_RELOAD`.
3. Inicie o Risk of Rain 2 e clique em **COFRE CENI RELOAD** na tela de Seleção de Personagem!

**Instalação Manual:**
1. Copie a pasta `plugins/CENI_RELOAD/` do ZIP para `BepInEx/plugins/` do jogo, deixando a DLL em `BepInEx/plugins/CENI_RELOAD/CENI_RELOAD.dll`.
2. Inicie o Risk of Rain 2.

### 💾 Como os slots são preenchidos

- Um checkpoint é salvo no começo de cada fase nova, a partir da Fase 2. Ele **não** sobrescreve o seu save anterior de imediato: vai para o primeiro slot vazio.
- Com os 6 slots cheios, o **mais antigo que não esteja travado** é substituído. Slots **travados** nunca são substituídos; se os 6 estiverem travados, nada é salvo e aparece um aviso.
- Os slots são separados por sobrevivente. Partidas diferentes com o mesmo sobrevivente dividem esses 6 slots. O co-op tem os próprios 6.
- Carregar um checkpoint não salva aquela fase de novo; a próxima é salva pelas mesmas regras.
- O arquivo substituído em um slot fica guardado como um backup que você pode ver e recuperar. Travar ou destravar o slot depois disso substitui esse backup.

### 🧩 Quando seus mods mudam

Você pode instalar, remover ou atualizar mods à vontade entre salvar e carregar. **Só bloqueia o carregamento um sobrevivente ausente** (ou modo de jogo ausente / arquivo corrompido).

| O que mudou desde o save | O que o CENI faz |
| :--- | :--- |
| A lista de mods mudou | Aviso amarelo: **pode alterar o gameplay**. Você ainda pode carregar. |
| **O mod do sobrevivente sumiu ou foi desativado** | Retrato em preto e branco com X vermelho, etiqueta **Mod Ausente**, mensagem com o nome do mod, e o carregamento fica bloqueado. **Ative o mod de novo e o save funciona como antes.** |
| Itens, equipamentos ou aliados de um mod ausente | Carrega com avisos; essas entradas são ignoradas e o resto é restaurado. |
| **A fase do save vem de um mod de fase removido** | Carrega com aviso em uma **fase do jogo base da mesma etapa**. As posições salvas são descartadas (só valem na fase original). |
| Um mod de fases foi instalado depois | Nada muda: o save mantém a própria fase. |
| Um artefato ou a dificuldade salva não existe mais | Carrega com aviso (o artefato fica desligado; vale a dificuldade do lobby). |
| Habilidades/skins salvas não podem ser lidas | Carrega com aviso; valem as suas escolhas atuais. |

Checkpoints novos gravam as regras da partida **pelo nome**, então mudar mods não as embaralha mais. Em saves antigos, se a lista de regras mudou, o CENI mantém a dificuldade salva e as outras regras seguem o lobby. O retrato é guardado na primeira vez em que o CENI vê o sobrevivente instalado (ao abrir o Cofre ou salvar); um save de um sobrevivente que ele nunca viu mostra o "?" padrão.

### 🛍️ Bazar

O CENI salva quando você **entra no Bazar Atemporal**. Carregar esse checkpoint leva você de volta ao Bazar com o mesmo **ouro**, os itens e as moedas do Vazio, e a saída leva à fase que viria depois. Nas fases normais o ouro não é restaurado. Com o **BiggerBazaar**, os preços seguem a fase de onde você veio e os limites de compra continuam valendo. Como o checkpoint é gravado na entrada, itens comprados depois não são mantidos (e os limites recomeçam junto); moedas lunares gastas não voltam e as ofertas da loja podem mudar.

### ⚙️ Configuração e Armazenamento

**Compatibilidade dos checkpoints:** Novos checkpoints registram as posições do jogador/aliados e o estado do gerador usado para criar a fase. Checkpoints antigos continuam legíveis, mas suas posições originais não foram registradas e não podem ser recuperadas; o jogo escolhe o ponto do jogador e os aliados usam posicionamento seguro. A substituição local conserva o checkpoint anterior em `.bak`. A nuvem usa seu backend separado já existente.

- **Arquivo de configuração**: `BepInEx/config/com.Jaosnake.CENI_RELOAD.cfg`
  - `AutoSaveOnStageStart` *(padrão: `true`)* — Salva automaticamente um checkpoint no início de cada fase jogável a partir da Fase 2 e ao entrar no Bazar.
  - `ShowChatMessages` *(padrão: `true`)* — Controla as notificações rotineiras de checkpoint no chat. Relatórios de restauração continuam visíveis.
  - `UseCloudStorage` *(padrão: `false`)* — Solicita a Nuvem da Steam / Epic (`RoR2Application.cloudStorage`); se indisponível, o CENI pode usar armazenamento local com um aviso.
  - `CloudStorageSubDirectory` *(padrão: `CENI_RELOAD`)* — Subpasta dentro da nuvem para separar cofres entre diferentes perfis de mods.
- **Pasta do Cofre de Checkpoints**:
  ```text
  BepInEx/config/Jaosnake.CENI_RELOAD/Vault/<perfil>/<sobrevivente>/slot_<1..6>.cenireload.json
  ```
- **Cópias dos retratos** (para um sobrevivente removido continuar com a imagem): `BepInEx/config/Jaosnake.CENI_RELOAD/Portraits/<sobrevivente>.png`

### 📜 Código-Fonte e Licença

- 💻 **Repositório Oficial**: [https://github.com/Jaosnake/CENI_Reload](https://github.com/Jaosnake/CENI_Reload)
- ⚖️ **Licença**: **Licença MIT** — Copyright (c) 2026 **Jaosnake**. Consulte [LICENSE](https://github.com/Jaosnake/CENI_Reload/blob/main/LICENSE).

---

<p align="center"><strong>💡 IDEAS HAVE NO COPYRIGHT • IDEIAS NÃO TÊM COPYRIGHT 💡</strong></p>

## 🐍 More mods by Jaosnake · Mais mods do Jaosnake
🇺🇸 Enjoyed this mod? [See my other mods on Thunderstore](https://thunderstore.io/c/riskofrain2/?section=01a18fb6-adbb-bfd0-ec3e-c83e3a3e9137&search=Jaosnake).

🇧🇷 Gostou deste mod? [Veja meus outros mods na Thunderstore](https://thunderstore.io/c/riskofrain2/?section=01a18fb6-adbb-bfd0-ec3e-c83e3a3e9137&search=Jaosnake).
