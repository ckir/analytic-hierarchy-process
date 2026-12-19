# SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
# Copyright (c) 2026 Costas Kirgoussios

[CmdletBinding()]
param(
    [ValidateSet('win-x64', 'win-arm64')]
    [string[]]$Rids = @('win-x64', 'win-arm64'),

    [string]$Version,

    [string]$Configuration = 'Release',

    [string]$OutputDir,

    [string]$IsccPath,

    [switch]$SkipPublish,

    [switch]$NoCompression
)

$ErrorActionPreference = 'Stop'

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$desktopProject = Join-Path $repoRoot 'src\Ahp.Desktop\Ahp.Desktop.csproj'
$issScript = Join-Path $repoRoot 'installer\inno\AhpWorkbench.iss'
$propsFile = Join-Path $repoRoot 'Directory.Build.props'

if ([string]::IsNullOrWhiteSpace($Version)) {
    [xml]$propsXml = Get-Content -LiteralPath $propsFile -Raw
    $Version = ($propsXml.Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1).Trim()
    if ([string]::IsNullOrWhiteSpace($Version)) {
        throw "Could not read <Version> from $propsFile."
    }
}
$Version = $Version.TrimStart('v', 'V')

if ($Version -notmatch '^(?<major>\d+)\.(?<minor>\d+)\.(?<patch>\d+)(?:[-+].*)?$') {
    throw "Invalid semantic version '$Version'. Expected format Major.Minor.Patch (with optional prerelease/build metadata)."
}
$numericVersion = "$($Matches.major).$($Matches.minor).$($Matches.patch).0"

if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = Join-Path $repoRoot 'artifacts\installers'
}
$OutputDir = [System.IO.Path]::GetFullPath($OutputDir)

# Locate Inno Setup 7 ISCC.exe
if ([string]::IsNullOrWhiteSpace($IsccPath)) {
    $candidates = @(
        "${env:ProgramFiles}\Inno Setup 7\ISCC.exe",
        "${env:LOCALAPPDATA}\Programs\Inno Setup 7\ISCC.exe",
        "${env:ProgramFiles(x86)}\Inno Setup 7\ISCC.exe"
    )
    $pathCmd = Get-Command 'iscc' -ErrorAction SilentlyContinue
    if ($pathCmd) {
        $candidates += $pathCmd.Source
    }
    foreach ($candidate in $candidates) {
        if ($candidate -and (Test-Path -LiteralPath $candidate)) {
            $candidateBanner = (& $candidate 2>&1 | Out-String)
            $global:LASTEXITCODE = 0
            if ($candidateBanner -match 'Inno Setup 7') {
                $IsccPath = $candidate
                break
            }
        }
    }
}

if ([string]::IsNullOrWhiteSpace($IsccPath) -or -not (Test-Path -LiteralPath $IsccPath)) {
    throw "Inno Setup 7 compiler (ISCC.exe) was not found. Install it via 'winget install --id JRSoftware.InnoSetup.7' or pass -IsccPath."
}

$banner = (& $IsccPath 2>&1 | Out-String)
$global:LASTEXITCODE = 0
if ($banner -notmatch 'Inno Setup 7') {
    throw "Expected Inno Setup 7 at '$IsccPath', but got:`n$banner"
}

New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

$requiredCultures = @('cs', 'de', 'el', 'es', 'fr', 'it', 'ja', 'ko', 'pl', 'pt-BR', 'ru', 'tr', 'zh-Hans', 'zh-Hant')
$builtInstallers = @()

Write-Host "Building AHP Workbench $Version ($numericVersion) installers using $IsccPath"

foreach ($rid in $Rids) {
    $publishDir = Join-Path $repoRoot "artifacts\publish\$rid"
    Write-Host "`n=== [$rid] ==="

    if (-not $SkipPublish) {
        if (Test-Path -LiteralPath $publishDir) {
            Remove-Item -LiteralPath $publishDir -Recurse -Force
        }
        Write-Host "Publishing self-contained $Configuration build for $rid..."
        & dotnet publish $desktopProject `
            -c $Configuration `
            -r $rid `
            --self-contained true `
            -o $publishDir `
            "-p:Version=$Version" `
            -p:DebugType=none `
            -p:DebugSymbols=false
        if ($LASTEXITCODE -ne 0) {
            throw "dotnet publish failed for $rid with exit code $LASTEXITCODE."
        }
    }

    $exePath = Join-Path $publishDir 'Ahp.Desktop.exe'
    if (-not (Test-Path -LiteralPath $exePath)) {
        throw "Expected executable not found: $exePath"
    }

    foreach ($culture in $requiredCultures) {
        $cultureDir = Join-Path $publishDir $culture
        if (-not (Test-Path -LiteralPath $cultureDir -PathType Container)) {
            throw "Missing required satellite culture folder '$culture' in $publishDir"
        }
    }

    $isccArgs = @(
        "-DAppVersion=$Version",
        "-DAppNumericVersion=$numericVersion",
        "-DTargetRid=$rid",
        "-DPublishDir=$publishDir",
        "-DOutputDir=$OutputDir"
    )
    if ($NoCompression) {
        $isccArgs += '--no-compression'
    }
    $isccArgs += $issScript

    Write-Host "Compiling Inno Setup 7 installer for $rid..."
    & $IsccPath @isccArgs
    if ($LASTEXITCODE -ne 0) {
        throw "ISCC failed for $rid with exit code $LASTEXITCODE."
    }

    $installerFile = Join-Path $OutputDir "AhpWorkbench-$Version-$rid-setup.exe"
    if (-not (Test-Path -LiteralPath $installerFile)) {
        throw "Expected installer output not found: $installerFile"
    }

    $builtInstallers += Get-Item -LiteralPath $installerFile
}

# Write SHA256SUMS.txt (UTF-8 without BOM, LF line endings)
$checksumFiles = Get-ChildItem -LiteralPath $OutputDir -Filter "AhpWorkbench-$Version-*-setup.exe" | Sort-Object Name
$checksumLines = foreach ($file in $checksumFiles) {
    $hash = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
    "$hash  $($file.Name)"
}
$checksumPath = Join-Path $OutputDir 'SHA256SUMS.txt'
$utf8NoBom = [System.Text.UTF8Encoding]::new($false)
[System.IO.File]::WriteAllText($checksumPath, (($checksumLines -join "`n") + "`n"), $utf8NoBom)

Write-Host "`n=== Installer Summary ==="
$builtInstallers | Select-Object Name, @{ Name = 'SizeMB'; Expression = { [Math]::Round($_.Length / 1MB, 2) } } | Format-Table -AutoSize
Write-Host "Checksums written to: $checksumPath"
