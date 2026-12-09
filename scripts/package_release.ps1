param(
    [string]$Configuration = "Release",
    [string]$OutputDir = "dist",
    [switch]$SkipBuild
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$csprojPath = Join-Path $repoRoot "ShogunShowdown.Archipelago\ShogunShowdown.Archipelago.csproj"

if (-not (Test-Path $csprojPath)) {
    throw "Could not find csproj at $csprojPath"
}

[xml]$csproj = Get-Content -Path $csprojPath -Raw
$version = ($csproj.Project.PropertyGroup | ForEach-Object { $_.Version } | Where-Object { $_ } | Select-Object -First 1)
if ([string]::IsNullOrWhiteSpace($version)) {
    $version = "0.1.0"
}

if (-not $SkipBuild) {
    Write-Host "Building ShogunShowdown.Archipelago ($Configuration)..."
    & dotnet build $csprojPath -c $Configuration -p:SkipDeploy=true --no-restore
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet build failed with exit code $LASTEXITCODE"
    }
}

$outDirFull = if ([System.IO.Path]::IsPathRooted($OutputDir)) {
    $OutputDir
} else {
    Join-Path $repoRoot $OutputDir
}

if (-not (Test-Path $outDirFull)) {
    New-Item -ItemType Directory -Path $outDirFull -Force | Out-Null
}

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Add-ZipEntryFromFile {
    param(
        [System.IO.Compression.ZipArchive]$Archive,
        [string]$SourceFile,
        [string]$EntryName
    )
    $normalizedEntry = $EntryName -replace '\\', '/'
    [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile(
        $Archive,
        $SourceFile,
        $normalizedEntry,
        [System.IO.Compression.CompressionLevel]::Optimal
    ) | Out-Null
}

# 1. Package shogun_showdown.apworld
$apworldSourceDir = Join-Path $repoRoot "shogun_showdown"
if (-not (Test-Path $apworldSourceDir)) {
    throw "Could not find shogun_showdown directory at $apworldSourceDir"
}

$apworldPath = Join-Path $outDirFull "shogun_showdown.apworld"
if (Test-Path $apworldPath) {
    Remove-Item $apworldPath -Force
}

$apworldEntries = New-Object System.Collections.Generic.List[string]
$apworldZip = [System.IO.Compression.ZipFile]::Open($apworldPath, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    $allFiles = Get-ChildItem -Path $apworldSourceDir -Recurse -File
    foreach ($file in $allFiles) {
        $relPath = $file.FullName.Substring($apworldSourceDir.Length).TrimStart('\', '/')
        $relPosix = $relPath -replace '\\', '/'
        $segments = $relPosix.Split('/')

        if ($segments -contains '__pycache__' -or $segments -contains '.ruff_cache' -or $segments -contains 'test') {
            continue
        }
        if ($file.Name -eq '.apignore' -or $file.Name -eq 'ruff.toml' -or $file.Extension -eq '.pyc' -or $file.Extension -eq '.pyo') {
            continue
        }

        $entryName = "shogun_showdown/$relPosix"
        Add-ZipEntryFromFile -Archive $apworldZip -SourceFile $file.FullName -EntryName $entryName
        $apworldEntries.Add($entryName)
    }
}
finally {
    $apworldZip.Dispose()
}

# 2. Package BepInEx plugin zip
$binDir = Join-Path $repoRoot "ShogunShowdown.Archipelago\bin\$Configuration\netstandard2.1"
$pluginDll = Join-Path $binDir "ShogunShowdown.Archipelago.dll"
$apClientDll = Join-Path $binDir "Archipelago.MultiClient.Net.dll"

if (-not (Test-Path $pluginDll)) {
    throw "Missing built plugin DLL at $pluginDll"
}
if (-not (Test-Path $apClientDll)) {
    throw "Missing Archipelago.MultiClient.Net.dll at $apClientDll"
}

$pluginZipPath = Join-Path $outDirFull "ShogunShowdown.Archipelago-v$version.zip"
if (Test-Path $pluginZipPath) {
    Remove-Item $pluginZipPath -Force
}

$pluginEntries = New-Object System.Collections.Generic.List[string]
$pluginZip = [System.IO.Compression.ZipFile]::Open($pluginZipPath, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    $pluginPrefix = "BepInEx/plugins/ShogunShowdown.Archipelago"
    $pluginDllEntry = "$pluginPrefix/ShogunShowdown.Archipelago.dll"
    $apClientDllEntry = "$pluginPrefix/Archipelago.MultiClient.Net.dll"

    Add-ZipEntryFromFile -Archive $pluginZip -SourceFile $pluginDll -EntryName $pluginDllEntry
    $pluginEntries.Add($pluginDllEntry)

    Add-ZipEntryFromFile -Archive $pluginZip -SourceFile $apClientDll -EntryName $apClientDllEntry
    $pluginEntries.Add($apClientDllEntry)

    $licensePath = Join-Path $repoRoot "LICENSE"
    if (Test-Path $licensePath) {
        Add-ZipEntryFromFile -Archive $pluginZip -SourceFile $licensePath -EntryName "LICENSE"
        $pluginEntries.Add("LICENSE")
    }
}
finally {
    $pluginZip.Dispose()
}

Write-Host ""
Write-Host "=== Release Packaging Complete ==="
$apworldInfo = Get-Item $apworldPath
Write-Host "APWorld: $($apworldInfo.FullName) ($($apworldInfo.Length) bytes)"
foreach ($entry in ($apworldEntries | Sort-Object)) {
    Write-Host "  $entry"
}

Write-Host ""
$pluginZipInfo = Get-Item $pluginZipPath
Write-Host "Plugin Zip: $($pluginZipInfo.FullName) ($($pluginZipInfo.Length) bytes)"
foreach ($entry in ($pluginEntries | Sort-Object)) {
    Write-Host "  $entry"
}
