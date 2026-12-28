param([string]$Game, [string]$Core, [string]$Compiler, [string]$Output)
$ErrorActionPreference='Stop'
$refs=Get-ChildItem "$Game/NuclearOption_Data/Managed" -File -Filter *.dll |ForEach-Object {"/reference:$($_.FullName)"}
$sources=Get-ChildItem $PSScriptRoot -Filter *.cs -File |Sort-Object Name|ForEach-Object FullName
& $Compiler /noconfig /nologo /target:library /langversion:latest /nostdlib+ /optimize+ /deterministic+ @refs "/reference:$Core/BepInEx.dll" "/reference:$Core/0Harmony.dll" "/out:$Output" @sources
if($LASTEXITCODE){throw 'FS-41 WSO build failed'}
