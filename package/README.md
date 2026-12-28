# Map Pool Selector for R.E.P.O.

[Italiano](#italiano) · [Report a bug](https://github.com/MattiaReda/REPO-MapPoolSelector/issues)

Choose which extraction maps R.E.P.O. can draw in single player or when you host a lobby. Pick one to practice it, or keep several for a random draw. Shops, arenas and the tutorial stay unchanged.

## Install with r2modman

In your R.E.P.O. profile, open **Online**, search for **Map Pool Selector** by **MattiaReda** and choose **Download** with dependencies. If you already imported a test ZIP, disable the old copy first. When installed, skip to step 4 below.

## Local ZIP and first launch on Windows

1. Open [r2modman](https://thunderstore.io/c/repo/p/ebkr/r2modman/), choose R.E.P.O. and create a profile.
2. In **Online**, install [BepInExPack](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/) and [MenuLib](https://thunderstore.io/c/repo/p/REPOModding/MenuLib/).
3. In **Settings → Profile → Import local mod**, select the compiled mod ZIP. The GitHub **Download ZIP** button gives you the source files.
4. Click **Start modded**. Open **Maps** on the single-player saves screen, in the host lobby or from the pause menu.
5. Click **Deselect All**, choose at least one map and press **Apply**. Reopen **Maps** to check your selection. **Cancel** discards changes.

All maps start enabled. Choices persist across saves in the same profile and apply to the next draw. New maps are included automatically. **Select All** restores the full pool.

If you use Almo's Map Selector, disable it or set it to **Random**. Version 0.1.1 targets R.E.P.O. v0.5.4. Automated in-game tests covered the Italian single-player menu and 155 map draws. Host lobby, pause menu, custom maps and multiplayer clients still need in-game testing.

## Italiano

Scegli le mappe che vuoi giocare. Se ne selezioni due, il gioco sorteggia solo tra quelle due. Se ne selezioni una, giocherai sempre quella. Negozio, arena e tutorial restano invariati.

**Installazione da r2modman** ? Apri il profilo di R.E.P.O., vai su **Online**, cerca **Map Pool Selector** di **MattiaReda** e premi **Download** includendo le dipendenze. Se hai una copia di prova, disattivala prima. Poi passa al punto 5. Se la mod non compare ancora e hai lo ZIP, segui la procedura qui sotto.

**Prima volta con le mod?** Segui i passaggi in ordine. Per vedere anche una schermata del gioco, apri la **guida illustrata inclusa nello ZIP** con il browser.

## Hai già la 0.1.0?

Chiudi il gioco e disattiva la versione di prova nel tuo profilo r2modman. Segui il punto 4 per importare lo ZIP. La versione pubblica usa un nuovo identificativo. Controlla la selezione delle mappe al primo avvio.

In italiano il pulsante si chiama **Mappe**, in inglese **Maps**. Nella lobby cerca il pulsante tra **Personalizza** e **Invita** oppure, se manca spazio, sopra **Invita**. I nomi delle mappe seguono la lingua del gioco quando la traduzione è disponibile.

## 1. Installa r2modman sul PC

r2modman è il programma che ti permette di avviare R.E.P.O. con le mod. Se lo usi già, passa al punto 2.

1. Chiudi R.E.P.O. e lascia Steam aperto.
2. Apri [r2modman di ebkr su Thunderstore](https://thunderstore.io/c/repo/p/ebkr/r2modman/).
3. Clicca su **Manual Download** per scaricare il programma.
4. Premi **Windows + E** e apri la cartella **Download**.
5. Fai clic destro sullo ZIP di **r2modman** e scegli **Estrai tutto**. Apri la cartella appena creata.
6. Fai doppio clic sul file che inizia con **r2modman Setup**, completa l’installazione e apri r2modman.

**Attenzione ai due ZIP.** Estrai solo quello di r2modman. Conserva il file della mod `MattiaReda-Map_Pool_Selector-0.1.1.zip` così com’è. Ti servirà al punto 4.

## 2. Crea un profilo per R.E.P.O.

Un profilo è una raccolta di mod. Creandone uno nuovo puoi provare il selettore senza cambiare le altre raccolte.

1. Cerca **R.E.P.O.** in r2modman e clicca su **Select game**. Se richiesto, scegli **Steam**.
2. Clicca su **Create new**, scrivi **MapPool** e conferma.
3. Seleziona **MapPool** e clicca su **Select profile**.

## 3. Installa i due componenti necessari

Nella sezione **Online** di r2modman, cerca i due nomi qui sotto, uno alla volta. Per ciascuno controlla il nome dell’autore, clicca su **Download** e conferma.

- [BepInExPack](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/) di **BepInEx**. Versione provata 5.4.2305.
- [MenuLib](https://thunderstore.io/c/repo/p/REPOModding/MenuLib/) di **REPOModding**. Versione provata 2.7.0.

I link servono a riconoscere i componenti giusti. Puoi installarli direttamente da r2modman. Apri **Installed** e controlla che siano entrambi attivi.

## 4. Aggiungi Map Pool Selector

1. In r2modman apri **Settings** e scegli **Profile**.
2. Clicca su **Import local mod**. Se non trovi il pulsante, cerca **local** nelle impostazioni.
3. Apri **Download**, scegli **MattiaReda-Map_Pool_Selector-0.1.1.zip** e conferma.
4. Torna in **Installed**. Controlla che **Map Pool Selector**, **BepInExPack** e **MenuLib** siano attivi.

Se hai anche **Map Selector di Almo**, disattivalo oppure impostalo su **Random**. Altrimenti potrebbe scegliere una mappa che hai escluso.

## 5. Prova il selettore senza iniziare una partita

1. In r2modman clicca su **Start modded**.
2. Nel gioco scegli **Giocatore singolo**. Nella schermata **Partite salvate**, clicca su **Mappe** in alto a destra.
3. Clicca su **Deseleziona tutte** per togliere tutte le spunte. È normale che **Applica** si disattivi.
4. Clicca sui nomi di due mappe. La **[X]** indica una mappa selezionata. Se hai cinque mappe disponibili, in alto vedrai **2/5**.
5. Clicca su **Applica** per salvare. Riapri **Mappe**. Se ritrovi le due spunte, la prova è riuscita.

Ora puoi iniziare una partita. Per ripristinare tutte le mappe, premi **Seleziona tutte** e poi **Applica**. Per uscire senza salvare, premi **Annulla**.

## Dalla prossima partita

- **Con le mod** apri r2modman, scegli il profilo **MapPool** e premi **Start modded**.
- **Senza mod** premi **Start vanilla**.
- **Per disattivare solo il selettore** chiudi il gioco, apri **Installed** e spegni l’interruttore accanto a **Map Pool Selector**.

Le scelte restano salvate per tutte le partite dello stesso profilo. Le mappe nuove vengono incluse automaticamente. Se rimuovi tutte quelle selezionate, il gioco torna a scegliere fra tutte le disponibili.

## Se qualcosa non funziona

**Non vedi Mappe?** Chiudi il gioco. Controlla che il profilo sia **MapPool** e che i tre componenti del punto 4 siano attivi. Riavvia con **Start modded** e controlla la schermata **Partite salvate**.

**Hai già estratto la mod?** Al punto 4 puoi comunque scegliere lo ZIP originale. Seleziona il file che termina in `.zip`, evitando i singoli file contenuti nella cartella estratta.

**Giochi con amici?** Il selettore è pensato per chi crea la lobby, cioè l’host. Il pulsante è previsto nella lobby e nel menu di pausa. Le modifiche valgono dalla prossima estrazione. Per le mappe personalizzate assicuratevi di avere contenuti compatibili su tutti i PC.

Versione di prova 0.1.1 per R.E.P.O. v0.5.4 su Windows. Test automatici in gioco sul menu italiano in giocatore singolo e su 155 sorteggi. Restano da verificare in gioco la lobby, la pausa, le mappe personalizzate e i client multiplayer.
## Licenza

Il codice della mod è distribuito con [licenza MIT](https://opensource.org/license/mit). Il file LICENSE è incluso nello ZIP. La licenza riguarda il codice della mod e la relativa documentazione. Il gioco, le immagini del gioco e le dipendenze mantengono le rispettive licenze.
