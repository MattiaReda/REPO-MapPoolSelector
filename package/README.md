# Map Pool Selector for R.E.P.O.

[English](#english) · [Italiano](#italiano) · [Download ZIP](https://github.com/MattiaReda/REPO-MapPoolSelector/releases/latest)

## English

Want to play a specific map? **Select just that one.** Prefer a surprise? Pick your favorites and let R.E.P.O. choose randomly among them.

Play solo or choose the maps when you host a lobby. All extraction maps start selected. Shops, arenas and the tutorial stay unchanged.

**Custom maps** — Map Pool Selector automatically includes maps added by any mod that registers them in R.E.P.O.’s standard extraction map list. Mods that force their own map choice can override your selection.

![Map selection / Selezione mappe](https://raw.githubusercontent.com/MattiaReda/REPO-MapPoolSelector/main/docs/maps.png)

[View all maps selected / Vedi tutte le mappe selezionate](https://raw.githubusercontent.com/MattiaReda/REPO-MapPoolSelector/main/docs/all-maps.png)

### Install on Windows

1. Close R.E.P.O. and leave Steam open. Get [r2modman](https://thunderstore.io/c/repo/p/ebkr/r2modman/) via **Manual Download**. Extract the manager ZIP and run **r2modman Setup**.
2. Open r2modman, select **R.E.P.O.** and choose Steam if asked. Pick a profile or create one with **Create new**, then click **Select profile**.
3. In **Online**, install [BepInExPack](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/) by BepInEx and [MenuLib](https://thunderstore.io/c/repo/p/REPOModding/MenuLib/) by REPOModding. Accept their dependencies.
4. Get the [mod ZIP from GitHub Releases](https://github.com/MattiaReda/REPO-MapPoolSelector/releases/latest). Under **Assets**, choose the file starting with `MattiaReda-Map_Pool_Selector-`. Skip the **Source code** files. **Keep the mod ZIP compressed.**
5. In r2modman, open **Settings → Profile → Import local mod** and select that ZIP. Check **Installed** for all three enabled items, then click **Start modded**.

Local imports need manual updates. To update, close the game, import the new ZIP and keep only one copy active.

### Choose your maps

1. In single player, open **Maps** at the top right of the saved games screen. Hosts can also look for **Maps** in the lobby near **Invite** or in the pause menu.
2. Click **Deselect All**, then click one or more map names. A check mark **[X]** shows each selected map. **Apply** becomes available when at least one is selected.
3. Press **Apply**. Reopen **Maps** to check your selection. Changes start at the next draw. **Cancel** discards edits. **Select All → Apply** restores all maps.

Your selection is shared across saves in the same profile. New maps start enabled. Map names follow the game language when translations exist.

### Help

- **Missing button?** Check the profile and enabled mods, then launch through **Start modded**. In multiplayer, the host controls the selection.
- **Unexpected map?** Disable Almo’s Map Selector or set it to **Random**.
- **Playing with friends?** Use compatible custom maps on all PCs. Tested in single player on R.E.P.O. v0.5.4. Lobby, pause menu, individual map packs and multiplayer clients still need in-game verification.
- **Want to play without mods?** Choose **Start vanilla**. To disable only this mod, close the game and switch it off under **Installed**.

[Report a bug](https://github.com/MattiaReda/REPO-MapPoolSelector/issues) · [MIT license](https://github.com/MattiaReda/REPO-MapPoolSelector/blob/main/LICENSE)

---

## Italiano

Vuoi giocare una mappa specifica? **Seleziona solo quella.** Preferisci una sorpresa? Scegli le tue preferite e lascia che R.E.P.O. sorteggi tra quelle selezionate.

Puoi scegliere le mappe in giocatore singolo o quando crei la lobby. All’inizio tutte le mappe di estrazione sono attive. Negozio, arena e tutorial restano invariati.

**Mappe personalizzate** Map Pool Selector include automaticamente le mappe di tutte le mod che le aggiungono all’elenco standard delle mappe di estrazione di R.E.P.O. Le mod che impongono una mappa possono ignorare la selezione.

### Installazione su Windows

1. Chiudi R.E.P.O. e lascia Steam aperto. Scarica [r2modman](https://thunderstore.io/c/repo/p/ebkr/r2modman/) con **Manual Download**. Estrai lo ZIP del programma e avvia **r2modman Setup**.
2. Apri r2modman, seleziona **R.E.P.O.** e scegli Steam se richiesto. Scegli un profilo o creane uno con **Create new**, poi premi **Select profile**.
3. In **Online**, installa [BepInExPack](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/) di BepInEx e [MenuLib](https://thunderstore.io/c/repo/p/REPOModding/MenuLib/) di REPOModding. Accetta anche le dipendenze proposte.
4. Scarica lo [ZIP della mod da GitHub Releases](https://github.com/MattiaReda/REPO-MapPoolSelector/releases/latest). Sotto **Assets**, scegli il file che inizia con `MattiaReda-Map_Pool_Selector-`. Ignora i file **Source code**. **Lascia lo ZIP della mod compresso.**
5. In r2modman apri **Settings → Profile → Import local mod** e scegli quello ZIP. Controlla in **Installed** che tutte e tre le voci siano attive, poi premi **Start modded**.

Gli aggiornamenti delle mod importate vanno installati a mano. Chiudi il gioco, importa il nuovo ZIP e lascia attiva una sola copia.

### Scegli le mappe

1. In giocatore singolo apri **Mappe** in alto a destra nella schermata **Partite salvate**. Se ospiti la partita, cerca **Mappe** anche in lobby vicino a **Invita** o nel menu di pausa.
2. Premi **Deseleziona tutte**, poi clicca sul nome di una o più mappe. Una **[X]** indica ogni mappa selezionata. **Applica** si attiva quando ne scegli almeno una.
3. Premi **Applica**. Riapri **Mappe** per controllare la selezione. Le modifiche valgono dal prossimo sorteggio. **Annulla** scarta le modifiche. **Seleziona tutte → Applica** ripristina tutte le mappe.

La selezione vale per tutti i salvataggi dello stesso profilo. Le nuove mappe vengono incluse automaticamente. I nomi seguono la lingua del gioco quando la traduzione è disponibile.

### Assistenza

- **Pulsante assente?** Verifica profilo e mod attive, poi avvia con **Start modded**. In multiplayer sceglie chi ospita la partita.
- **È uscita una mappa esclusa?** Disattiva Map Selector di Almo oppure impostalo su **Random**.
- **Giochi con amici?** Usate mappe personalizzate compatibili su tutti i PC. Mod provata in giocatore singolo su R.E.P.O. v0.5.4. Lobby, pausa, singoli pacchetti di mappe e client multiplayer restano da verificare in gioco.
- **Vuoi giocare senza mod?** Scegli **Start vanilla**. Per disattivare solo questa mod, chiudi il gioco e spegnila in **Installed**.

[Segnala un problema](https://github.com/MattiaReda/REPO-MapPoolSelector/issues) · [Licenza MIT](https://github.com/MattiaReda/REPO-MapPoolSelector/blob/main/LICENSE)
