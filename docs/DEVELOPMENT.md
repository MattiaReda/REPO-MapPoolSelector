# Building on Windows

Install the .NET 8 SDK (8.0.401 or later in the 8.0 series) and R.E.P.O. Run from the repository root in PowerShell.

    .\scripts\build.ps1 -GameDir (Read-Host "R.E.P.O. folder")

Alternatively set REPO_GAME_DIR. The script downloads BepInExPack and MenuLib to .dev, runs tests, builds the plugin and writes the installable ZIP to dist. It reads the game assemblies without modifying the game folder.

After game updates check the first temporary FindAll in RunManager.SetRunLevel against src/Plugin.cs. Test the saves screen, host lobby, pause menu and client behavior in game. Check that Apply saves a nonempty selection and Cancel preserves the previous one.

Keep the version in the manifest, plugin and project aligned. Update the changelog and check both languages in the README and offline guide. Keep game files, logs, local profiles and .dev private.
