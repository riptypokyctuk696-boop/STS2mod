# STS2mod - Windows build/install using .NET 9 and PckPacker.
# Usage: .\build-and-install.ps1 -GameDir "D:\SteamLibrary\steamapps\common\Slay the Spire 2"
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [string]$GameDir
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$projectRoot = $PSScriptRoot
$GameDir = (Resolve-Path -LiteralPath $GameDir -ErrorAction Stop).Path
$gameDll = Join-Path $GameDir 'data_sts2_windows_x86_64\sts2.dll'
if (-not (Test-Path -LiteralPath $gameDll -PathType Leaf)) {
    throw "Slay the Spire 2 assembly not found: $gameDll"
}

$userDotnet = Join-Path ([Environment]::GetFolderPath('LocalApplicationData')) 'Microsoft\dotnet\dotnet.exe'
$dotnet = $null
if (Test-Path -LiteralPath $userDotnet -PathType Leaf) {
    $dotnet = $userDotnet
} else {
    $command = Get-Command 'dotnet.exe' -ErrorAction SilentlyContinue
    if ($null -ne $command) { $dotnet = $command.Source }
}
if ([string]::IsNullOrWhiteSpace($dotnet)) {
    throw 'dotnet.exe not found. Install .NET 9 SDK before building.'
}

$dotnetDir = Split-Path -Path $dotnet -Parent
$previousPath = $env:PATH
$previousRoot = $env:DOTNET_ROOT
try {
    $env:PATH = "$dotnetDir;$previousPath"
    $env:DOTNET_ROOT = $dotnetDir
    $sdks = @(& $dotnet --list-sdks)
    if ($LASTEXITCODE -ne 0 -or -not ($sdks | Where-Object { $_ -match '^9\.' })) {
        throw "dotnet 9 SDK not found. Executable: $dotnet"
    }

    $cache = Join-Path $projectRoot '.sts2mod-build-cache'
    $staging = Join-Path $cache 'staging'
    New-Item -ItemType Directory -Path $staging -Force | Out-Null
    Set-Content -LiteralPath (Join-Path $cache '.gdignore') -Value '' -Encoding ascii

    $pck = Join-Path $staging 'STS2mod.pck'
    if (Test-Path -LiteralPath $pck) { Remove-Item -LiteralPath $pck -Force }

    Write-Host "Using .NET SDK: $($sdks -join '; ')"
    Write-Host '1/3 Build DLL and PCK...'
    & $dotnet build (Join-Path $projectRoot 'STS2mod.csproj') -c Release "-p:Sts2Path=$GameDir" "-p:PckPackerOutputPath=$pck" '-p:PckPackerEnabled=true'
    if ($LASTEXITCODE -ne 0) {
        throw 'dotnet build failed. Please capture the entire PowerShell output.'
    }

    Write-Host '2/3 Verify all build outputs...'
    $dll = Join-Path $projectRoot '.godot\mono\temp\bin\Release\STS2mod.dll'
    if (-not (Test-Path -LiteralPath $dll -PathType Leaf)) {
        $matches = @(Get-ChildItem -LiteralPath $projectRoot -Recurse -File -Filter 'STS2mod.dll' |
            Where-Object { $_.FullName -match '[\\/]Release[\\/]' } |
            Sort-Object LastWriteTimeUtc -Descending)
        if ($matches.Count -eq 0) { throw 'Release STS2mod.dll missing after build.' }
        $dll = $matches[0].FullName
    }
    $manifest = Join-Path $projectRoot 'STS2mod.json'
    foreach ($file in @($dll, $pck, $manifest)) {
        if (-not (Test-Path -LiteralPath $file -PathType Leaf)) {
            throw "Required output missing: $file"
        }
        if ((Get-Item -LiteralPath $file).Length -le 128) {
            throw "Required output unexpectedly small: $file"
        }
    }
    $pckBytes = [System.IO.File]::ReadAllBytes($pck)
    $magic = [System.Text.Encoding]::ASCII.GetString($pckBytes, 0, 4)
    if ($magic -ne 'GDPC') { throw "Invalid PCK magic: $magic" }

    $pckText = [System.Text.Encoding]::UTF8.GetString($pckBytes)
    foreach ($asset in @(
        'STS2mod/localization/zhs/cards.json',
        'STS2mod/localization/eng/cards.json',
        'STS2mod/localization/zhs/powers.json',
        'STS2mod/localization/eng/powers.json',
        'STS2mod/localization/zhs/relics.json',
        'STS2mod/localization/eng/relics.json'
    )) {
        if (-not $pckText.Contains($asset)) {
            throw "Missing PCK localization asset: $asset"
        }
    }

    Write-Host '3/3 Backup old files and install...'
    $modDir = Join-Path $GameDir 'mods\STS2mod'
    if (Test-Path -LiteralPath $modDir -PathType Container) {
        $existing = @('STS2mod.dll', 'STS2mod.pck', 'STS2mod.json') |
            Where-Object { Test-Path -LiteralPath (Join-Path $modDir $_) -PathType Leaf }
        if ($existing.Count -gt 0) {
            $stamp = Get-Date -Format 'yyyyMMdd-HHmmss-fff'
            $backup = Join-Path $GameDir "STS2mod-backups\$stamp"
            New-Item -ItemType Directory -Path $backup -Force | Out-Null
            foreach ($name in $existing) {
                Copy-Item -LiteralPath (Join-Path $modDir $name) -Destination (Join-Path $backup $name) -Force
            }
            Write-Host "Backup: $backup"
        }
    }
    New-Item -ItemType Directory -Path $modDir -Force | Out-Null
    Copy-Item -LiteralPath $dll -Destination (Join-Path $modDir 'STS2mod.dll') -Force
    Copy-Item -LiteralPath $pck -Destination (Join-Path $modDir 'STS2mod.pck') -Force
    Copy-Item -LiteralPath $manifest -Destination (Join-Path $modDir 'STS2mod.json') -Force

    $oldMod = Join-Path $GameDir 'mods\HuaxueMod\HuaxueMod.json'
    if (Test-Path -LiteralPath $oldMod) {
        Write-Warning 'HuaxueMod is still installed. Disable it to avoid duplicate Huaxue cards; it has NOT been changed automatically.'
    }
    Write-Host "SUCCESS: installed to $modDir"
    Write-Host 'Restart the game, enable BaseLib, and complete the in-game tests.'
}
finally {
    $env:PATH = $previousPath
    $env:DOTNET_ROOT = $previousRoot
}
