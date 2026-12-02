<#
.SYNOPSIS
Builds the add-in for every Inventor version and packs it into one MSI with WiX.

Needs Inventor installed for each version you build, the .NET 10 SDK for 2027, and the WiX
CLI with its UI extension:
    dotnet tool install --global wix
    wix extension add --global WixToolset.UI.wixext

.PARAMETER Version
Product version, e.g. 1.2.0. Goes into the MSI and the add-in assemblies.

.PARAMETER InventorVersions
Inventor versions to build. Versions left out get no files in the MSI.
#>
param(
    [string]$Version = '1.0.0',
    [string[]]$InventorVersions = @('2024', '2025', '2026', '2027')
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$bin = Join-Path $root 'src\MyAddin.Addin\bin'

foreach ($v in $InventorVersions) {
    dotnet build (Join-Path $root 'MyAddin.sln') -c Release -p:InventorVersion=$v -p:Version=$Version -p:DevDeployBundle=false --nologo -v q
    if ($LASTEXITCODE -ne 0) { throw "Build for Inventor $v failed" }
}

# Versioned copies of the installer sources (they hold 0.0.0-dev).
$work = Join-Path $root 'output\installer'
New-Item -ItemType Directory -Path $work -Force | Out-Null
foreach ($file in 'Product.wxs', 'PackageContents.xml') {
    (Get-Content (Join-Path $root "installer\$file") -Raw).Replace('0.0.0-dev', $Version) |
        Set-Content (Join-Path $work $file) -Encoding UTF8
}

# WiX needs every folder Product.wxs names to exist, also for versions that were not built.
$defs = @(
    '-d', "InstallerDir=$(Join-Path $root 'installer')",
    '-d', "PackageContentsXmlPath=$(Join-Path $work 'PackageContents.xml')"
)
foreach ($v in '2024', '2025', '2026', '2027') {
    $dir = Join-Path $bin "$v\Release"
    New-Item -ItemType Directory -Path $dir -Force | Out-Null
    $defs += '-d', "bin$v=$dir"
}
foreach ($pair in @(('binCommonNeutral', 'common\runtime'), ('binCommonNet8', 'common\net8\Release\runtime'), ('binCommonNet10', 'common\net10\Release\runtime'))) {
    $dir = Join-Path $bin $pair[1]
    New-Item -ItemType Directory -Path $dir -Force | Out-Null
    $defs += '-d', "$($pair[0])=$dir"
}

$msi = Join-Path $root "output\MyAddin-$Version.msi"
wix build -arch x64 -ext WixToolset.UI.wixext @defs (Join-Path $work 'Product.wxs') -o $msi
if ($LASTEXITCODE -ne 0) { throw 'wix build failed' }
Write-Host "MSI: $msi" -ForegroundColor Green
