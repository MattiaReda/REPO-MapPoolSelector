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

## Build and test

Install the .NET 8 SDK (8.0.401 or later in the 8.0 series) and R.E.P.O. Run this command in PowerShell and paste the game folder path when prompted. You can also set REPO_GAME_DIR and run `.\build.ps1`.

    .\build.ps1 -GameDir (Read-Host "R.E.P.O. folder")

The script downloads dependencies into `.dev`, runs tests and writes the installable ZIP to `dist`. It leaves the game folder unchanged.

Code and documentation are available under the [MIT license](LICENSE). Game assets and dependencies retain their own licenses.

## Italiano

Mod BepInEx per R.E.P.O. v0.5.4. Guida utente in [package/README.md](package/README.md).

## Compilazione Windows
Richiede .NET SDK 8.0.401 o successivo della serie 8 e una copia del gioco. Esegui il comando in PowerShell e incolla il percorso della cartella del gioco quando richiesto.

    .\build.ps1 -GameDir (Read-Host "R.E.P.O. folder")

Lo script scarica le dipendenze in .dev, esegue i test, compila e crea lo ZIP in dist. Il gioco rimane invariato. Usare solo lo ZIP per installare la mod.

## Manutenzione
- src/Pool.cs gestisce gli ID esclusi. I test in tests sono indipendenti da Unity.
- src/Plugin.cs aggiunge un filtro dopo il primo List<Level>.FindAll di RunManager.SetRunLevel. Ricontrollare la struttura IL dopo aggiornamenti del gioco.
- src/Panel.cs crea un popup MenuLib per ogni apertura e applica le preferenze solo alla conferma.
- Non distribuire .dev, file del gioco, profili, log o test di sviluppo.

## Licenza

Il codice della mod è distribuito con [licenza MIT](https://opensource.org/license/mit). Il file LICENSE è incluso nello ZIP. La licenza riguarda il codice della mod e la relativa documentazione. Il gioco, le immagini del gioco e le dipendenze mantengono le rispettive licenze.
