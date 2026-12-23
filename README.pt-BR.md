![C.E.N.I RELOAD](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/banner.png)

[English](https://github.com/Jaosnake/CENI_Reload/blob/main/README.md) · **Português**

<p align="center">
  <a href="https://thunderstore.io/c/riskofrain2/p/Jaosnake/CENI_RELOAD/"><img src="https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/download_button.png" width="560" alt="Download C.E.N.I RELOAD"></a>
</p>

✨ **Projeto 100% Feito do Zero — Código-Fonte Próprio e Independente**  
O **C.E.N.I RELOAD** (**C**hrono-**E**nhanced **N**exus of **I**teration) é um cofre de checkpoints de fase para **Risk of Rain 2** totalmente original, projetado e escrito **100% do zero** por **Jaosnake** sob a **Licença MIT**.

> Zero código de terceiros • Arquitetura própria em HarmonyX (`Jaosnake.CeniReload`) • Dependência única (`BepInExPack`) • Formato próprio `.cenireload.json` • Interface própria em cards de duas colunas.

## 🎯 Visão Geral

O **C.E.N.I RELOAD** (`Jaosnake-CENI_RELOAD`) grava automaticamente um checkpoint de entrada na fase no início de cada fase jogável **a partir da Fase 2** (pulando a Fase 1 para você testar personagens, mods ou artefatos sem poluir os slots), e outro **ao entrar no Bazar**, e adiciona o **Cofre CENI RELOAD** tanto no **Menu Principal** (`Carregar Jogo`) quanto na tela de **Seleção de Personagem** para você visualizar, inspecionar, carregar ou limpar seus checkpoints quando quiser.

📖 **[Guia completo na Wiki (mods, fases, Bazar)](https://thunderstore.io/c/riskofrain2/p/Jaosnake/CENI_RELOAD/wiki/6999-ceni-reload-guia-guide/)**

<details>
<summary><b>🆕 Novidades da versão 1.0.7</b></summary>

- ⚡ **Atualização do Cofre reescrita: até 99% mais rápida.** Com o Cofre aberto, cada atualização caiu de ~3 ms (com engasgos de 40 ms) para ~0,1 ms, sem nenhum engasgo
- 🌍 Seis novos idiomas no Cofre: português (Portugal), polonês, tcheco, indonésio, grego e vietnamita (esses seis são adicionados pelo P.E.L.E)
- 🧩 Trocar mods gera aviso, sem bloquear a carga; só o sobrevivente precisa existir
- 🖼️ Sobrevivente ausente mantém o retrato, em preto e branco sob um X vermelho
- 🛍️ Novo checkpoint ao entrar no Bazar, com o ouro
- 🗺️ Toda cena jogável salva: fases do Alloyed Collective, Void Fields, Gilded Coast, reinos secretos da DLC4 e mods de mapa
- 🔘 Ícones do controle no rodapé do Cofre
- 🌍 Textos do Cofre nos idiomas do P.E.L.E: latim, esperanto, ucraniano, árabe, hindi e tailandês
- 📕 Os checkpoints guardam o Karma e o N'tormat
- 🗂️ 6 slots por sobrevivente e 6 para co-op
- ✨ Todos os idiomas do jogo base · 🔎 Filtro por qualquer sobrevivente salvo · 💰 A fase retomada começa sem ouro · ↔️ Ações do Inspetor mais claras

</details>

## 📸 Prévia

![C.E.N.I RELOAD — Menu Principal e Cofre de Checkpoints](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-all-survivors-en.jpg)

## 🧭 Como funciona

> 🎮 **Jogue** → 💾 **Salva sozinho** → 🗂️ **Cofre** → 🔎 **Confere** → ▶️ **Carrega e continue jogando**

### 1️⃣ 🎮 Jogue normalmente

Não há nada para apertar. Quando cada fase nova fica jogável, o CENI grava um checkpoint sozinho e avisa no chat: *"Checkpoint salvo no Slot 2 (Aqueduto Abandonado — Fase 2)"*.

- 🚫 **A Fase 1 nunca é salva**, para você testar personagens, mods e artefatos à vontade.
- 🛍️ Ele também salva **ao entrar no Bazar**, com o seu ouro.
- 🗺️ **Toda cena jogável** é salva, inclusive as fases do Alloyed Collective, Void Fields, Gilded Coast, os reinos secretos da DLC4 e fases ou reinos ocultos de **mods de mapa**.
- ⚙️ Cada checkpoint é um pequeno arquivo `.cenireload.json` na sua pasta de configuração. Nada nos arquivos do jogo é alterado.

### 2️⃣ 🗂️ Os checkpoints esperam no Cofre

Cada sobrevivente tem **6 slots**, e o co-op tem **mais 6**. Os novos checkpoints ocupam o primeiro slot vazio; quando todos estão cheios, o **mais antigo que não esteja trancado** é substituído. 🔒 Tranque um slot com o **botão direito** (ou **X** / **Quadrado** no controle) e ele nunca é substituído nem excluído.

![O Cofre: um slot por checkpoint, com os detalhes à direita](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-survivor-slots-en.jpg)
*O Cofre: um slot por checkpoint, com os detalhes à direita*

### 3️⃣ 🔎 Abra o Cofre e escolha um checkpoint

Abra **Carregar Jogo** no menu principal, ou o botão **COFRE CENI RELOAD** na seleção de personagem (canto inferior esquerdo, ou **Y / Triângulo** no controle). Use o **filtro** no topo para ver um sobrevivente ou **todos**, inclusive os de mods. Os cartões são 🟦 azuis no solo, 🟥 vermelhos no co-op e 🟩 verdes no Simulacrum, Evolução e Devoção. Clique em um cartão para ver fase, tempo, dificuldade, moedas do Vazio, itens e aliados.

![Todos os sobreviventes, inclusive um de mod (Ultron)](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-modded-survivor-en.jpg)
*Todos os sobreviventes, inclusive um de mod (Ultron)*

![Filtro por sobrevivente, com os ícones do controle no rodapé](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-survivor-filter-controller-pt.jpg)
*Filtro por sobrevivente, com os ícones do controle no rodapé*

### 4️⃣ ✅ O CENI confere antes de carregar

| O que você vê | O que significa |
| :--- | :--- |
| 🟢 **Perfil de mods compatível** | Os mesmos mods de quando você salvou. |
| 🟡 **A lista de mods mudou… pode alterar o gameplay** | Você instalou, removeu ou atualizou mods. **Ainda dá para carregar.** |
| 🟠 **Carregar com avisos** | Algo opcional sumiu (um item, um aliado, uma fase de mod removido). Ele é pulado ou trocado e o resto volta. |
| 🔴 **X vermelho e *Mod Ausente*** | O **mod do sobrevivente** não está ativo. A mensagem diz qual mod reinstalar ou ativar. Ative e o save volta ao normal. |

![Quando o mod do sobrevivente não existe mais: retrato em preto e branco sob um X vermelho e a etiqueta Mod Ausente](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-missing-mod.jpg)
*Quando o mod do sobrevivente não existe mais: retrato em preto e branco sob um X vermelho e a etiqueta Mod Ausente*

### 5️⃣ ▶️ Carregue e continue jogando

Aperte **CARREGAR CHECKPOINT**. O CENI inicia a partida na fase salva e devolve tudo:

- 🧍 seu sobrevivente, **habilidades e skin** · 🎒 **itens**, itens temporários e **equipamentos**
- 🤖 **aliados e drones** · 📍 sua **posição** e ❤️ vida, escudo e barreira
- ⏱️ **tempo**, **dificuldade**, regras e **artefatos** · 🎲 estado aleatório da partida
- 📕 **Karma** e o **N'tormat** · 🌀 **moedas do Vazio** · ⭐ experiência do time

Um resumo aparece no chat, e o **ÚLTIMO RELATÓRIO DE RESTAURAÇÃO** do Cofre lista o que foi restaurado ou pulado. 🛟 O arquivo substituído em um slot fica guardado como **backup**, que você pode ver e recuperar. 👥 No co-op, **só o host** precisa do CENI; dá para começar com parte do grupo, e amigos salvos podem entrar depois.

### 🌍 No seu idioma

O Cofre segue o idioma do jogo: **os 12 idiomas do jogo base**, mais **latim, esperanto, ucraniano, árabe, hindi, tailandês, português (Portugal), polonês, tcheco, indonésio, grego e vietnamita** (embutidos na DLL; todos aparecem pelo **P.E.L.E**).

![Tailandês, um dos idiomas que o P.E.L.E adiciona](https://raw.githubusercontent.com/Jaosnake/CENI_Reload/main/docs/screenshots/vault-thai-pele.jpg)
*Tailandês, um dos idiomas que o P.E.L.E adiciona*

## 📦 Instalação

**Via Thunderstore Mod Manager / r2modman (Recomendado):**
1. Instale `bbepis-BepInExPack`.
2. Instale `Jaosnake-CENI_RELOAD`.
3. Inicie o Risk of Rain 2 e clique em **COFRE CENI RELOAD** na tela de Seleção de Personagem!

**Instalação Manual:**
1. Copie a pasta `plugins/CENI_RELOAD/` do ZIP para `BepInEx/plugins/` do jogo, deixando a DLL em `BepInEx/plugins/CENI_RELOAD/CENI_RELOAD.dll`.
2. Inicie o Risk of Rain 2.

## 📚 Detalhes

<details>
<summary><b>🚀 Todos os recursos</b></summary>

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

</details>

<details>
<summary><b>💾 Como os slots são preenchidos</b></summary>

- Um checkpoint é salvo no começo de cada fase nova, a partir da Fase 2. Ele **não** sobrescreve o seu save anterior de imediato: vai para o primeiro slot vazio.
- Com os 6 slots cheios, o **mais antigo que não esteja travado** é substituído. Slots **travados** nunca são substituídos; se os 6 estiverem travados, nada é salvo e aparece um aviso.
- Os slots são separados por sobrevivente. Partidas diferentes com o mesmo sobrevivente dividem esses 6 slots. O co-op tem os próprios 6.
- Carregar um checkpoint não salva aquela fase de novo; a próxima é salva pelas mesmas regras.
- O arquivo substituído em um slot fica guardado como um backup que você pode ver e recuperar. Travar ou destravar o slot depois disso substitui esse backup.

</details>

<details>
<summary><b>🧩 Quando seus mods mudam</b></summary>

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

</details>

<details>
<summary><b>🛍️ Bazar</b></summary>

O CENI salva quando você **entra no Bazar Atemporal**. Carregar esse checkpoint leva você de volta ao Bazar com o mesmo **ouro**, os itens e as moedas do Vazio, e a saída leva à fase que viria depois. Nas fases normais o ouro não é restaurado. Com o **BiggerBazaar**, os preços seguem a fase de onde você veio e os limites de compra continuam valendo. Como o checkpoint é gravado na entrada, itens comprados depois não são mantidos (e os limites recomeçam junto); moedas lunares gastas não voltam e as ofertas da loja podem mudar.

</details>

<details>
<summary><b>⚙️ Configuração e armazenamento</b></summary>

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

</details>

## ⚽ O que significa C.E.N.I?

**C.E.N.I** é a sigla de:

- **C** — **C**hrono
- **E** — **E**nhanced
- **N** — **N**exus of
- **I** — **I**teration

E também é um mnemônico em homenagem ao lendário goleiro brasileiro **Rogério Ceni**, eterno ídolo do **São Paulo FC** — famoso por sempre **"salvar"** o time nos momentos mais difíceis! 🧤🇧🇷  
Assim como o Rogério Ceni salvava o São Paulo em campo, o **C.E.N.I RELOAD** salva as suas runs em Petrichor V! *(É por isso que o ícone traz a capa da bandeira do Brasil e a taça dourada!)* 🏆

## 📜 Código-Fonte e Licença

- 💻 **Repositório Oficial**: [https://github.com/Jaosnake/CENI_Reload](https://github.com/Jaosnake/CENI_Reload)
- ⚖️ **Licença**: **Licença MIT** — Copyright (c) 2026 **Jaosnake**. Consulte [LICENSE](https://github.com/Jaosnake/CENI_Reload/blob/main/LICENSE).

<p align="center"><strong>💡 IDEIAS NÃO TÊM COPYRIGHT 💡</strong></p>

## 🐍 Mais mods do Jaosnake

Gostou deste mod? [Veja meus outros mods na Thunderstore](https://thunderstore.io/c/riskofrain2/?section=01a18fb6-adbb-bfd0-ec3e-c83e3a3e9137&search=Jaosnake).

🚀 **Cansou de instalar na mão? Fizemos um instalador.** [Clique aqui](https://github.com/Jaosnake/ror2-multi-language-pack/tree/main/PELE/Source/Installer#readme)
