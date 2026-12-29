param([string]$GameDir=$env:REPO_GAME_DIR)
$ErrorActionPreference='Stop'
Set-Location (Split-Path -Parent $PSScriptRoot)
$dotnet = (Get-Command dotnet.exe -ErrorAction SilentlyContinue).Source
if (!$dotnet) { $dotnet = "$env:ProgramFiles\dotnet\dotnet.exe" }
if (!$GameDir -or !(Test-Path -LiteralPath "$GameDir/REPO_Data/Managed/Assembly-CSharp.dll")) { throw 'Set -GameDir to the R.E.P.O. installation' }
New-Item -ItemType Directory .dev,dist -Force | Out-Null
foreach ($pkg in 'BepInEx/BepInExPack/5.4.2305','REPOModding/MenuLib/2.7.0') {
    $name = $pkg.Split('/')[1]
    if (!(Test-Path ".dev/$name/manifest.json")) {
        Invoke-WebRequest "https://thunderstore.io/package/download/$pkg/" -UseBasicParsing -OutFile ".dev/$name.zip"
        Expand-Archive ".dev/$name.zip" ".dev/$name" -Force
    }
}
& $dotnet run --project tests -c Release
if ($LASTEXITCODE) {throw 'Tests failed'}
& $dotnet build MapPoolSelector.csproj -c Release "-p:GameDir=$GameDir"
if ($LASTEXITCODE) {throw 'Build failed'}
$manifest = Get-Content package/manifest.json -Raw | ConvertFrom-Json
$zip = "dist/MattiaReda-$($manifest.name)-$($manifest.version_number).zip"
$files = @('LICENSE','package/manifest.json','package/README.md','package/CHANGELOG.md','package/icon.png','package/Map Pool Selector - Guida installazione.html','bin/Release/netstandard2.1/MapPoolSelector.dll')
Compress-Archive -LiteralPath $files -DestinationPath $zip -Force
Get-FileHash $zip | Format-List Path,Hash
