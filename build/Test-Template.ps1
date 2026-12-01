<#
.SYNOPSIS
Packs the template, creates an add-in from it and builds that add-in.

The template is installed into a private template store (--debug:custom-hive), so your own
`dotnet new` list is not touched. Fails when:
  - a GUID in the repo is missing from template.json (a new project would share its GUID),
  - the generated add-in still contains the placeholder name, the template's own GUIDs or
    the template author's details,
  - the generated add-in does not build, or its unit tests fail.

.PARAMETER InventorVersions
Inventor versions to build the generated add-in for. Inventor must be installed for each.

.PARAMETER WorkDir
Where to pack and generate. Keep it short: the add-in's build output is nested deep.

.PARAMETER LocalFeed
Extra NuGet folder for packages that are not on nuget.org yet.
#>
param(
    [string[]]$InventorVersions = @('2026'),
    [string]$WorkDir = (Join-Path $env:TEMP 'iat'),
    [string]$LocalFeed = (Join-Path (Split-Path $PSScriptRoot -Parent) 'local-packages')
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$name = 'Contoso.Widgets'
$hive = Join-Path $WorkDir 'hive'
$pkgDir = Join-Path $WorkDir 'pkg'
$gen = Join-Path $WorkDir $name

function Invoke-Native([string]$what, [scriptblock]$cmd) {
    Write-Host "== $what" -ForegroundColor Cyan
    & $cmd
    if ($LASTEXITCODE -ne 0) { throw "$what failed (exit $LASTEXITCODE)" }
}

function Get-Guids([string[]]$files) {
    $files | Select-String -Pattern '[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}' -AllMatches |
        ForEach-Object { $_.Matches.Value.ToUpperInvariant() } | Sort-Object -Unique
}

if (Test-Path $WorkDir) { Remove-Item $WorkDir -Recurse -Force }
New-Item -ItemType Directory -Path $WorkDir | Out-Null

# 1. Every GUID the template ships must be in template.json, or new add-ins would share it.
#    Visual Studio's own project-type ids are the exception: they must stay as they are.
$templateJson = Get-Content (Join-Path $repo '.template.config\template.json') -Raw | ConvertFrom-Json
$listed = $templateJson.guids | ForEach-Object { $_.ToUpperInvariant() }
$vsTypeIds = @(
    'FAE04EC0-301F-11D3-BF4B-00C04F79EFBC', # C# project
    '9A19103F-16F7-4668-BE54-9A1E7A4F7556', # SDK-style C# project
    '2150E333-8FDC-42A3-9474-1A3956D46DE8'  # solution folder
)
$shipped = git -C $repo ls-files -- src installer Directory.Build.props Directory.Packages.props build.config.json MyAddin.sln |
    Where-Object { $_ -notmatch '\.(png|ico|nupkg)$' -and $_ -ne 'src/Directory.Build.targets' } |
    ForEach-Object { Join-Path $repo $_ }
$unlisted = Get-Guids $shipped | Where-Object { $_ -notin $listed -and $_ -notin $vsTypeIds }
if ($unlisted) { throw "GUIDs missing from template.json 'guids': $($unlisted -join ', ')" }

# 2. Pack and install into a private template store.
Invoke-Native 'Pack template' { dotnet pack (Join-Path $repo 'pack\BasAutomation.Inventor.Templates.csproj') -p:Version=0.0.0-test -o $pkgDir --nologo -v q }
$nupkg = (Get-ChildItem $pkgDir -Filter '*.nupkg' | Select-Object -First 1).FullName
Invoke-Native 'Install template' { dotnet new install $nupkg --debug:custom-hive $hive --force | Out-Null }

# 3. Create an add-in. A dotted name catches the placeholder ending up inside class names.
Invoke-Native "Create $name" {
    dotnet new inventor-addin -n $name -o $gen --debug:custom-hive $hive `
        --Company 'Contoso Ltd' --CompanyUrl 'https://contoso.test' --SupportEmail 'support@contoso.test' | Out-Null
}

# 4. Check the generated text files.
$agentFiles = 'AGENTS.md', 'CLAUDE.md', '.claude\skills\add-command\SKILL.md',
              '.claude\skills\add-page\SKILL.md', '.claude\skills\try-in-inventor\SKILL.md'
$missing = $agentFiles | Where-Object { -not (Test-Path (Join-Path $gen $_)) }
if ($missing) { throw "Agent files missing from the generated add-in: $($missing -join ', ')" }

$genFiles = Get-ChildItem $gen -Recurse -File | Where-Object { $_.Extension -notin '.png', '.ico', '.nupkg' }
$leftovers = $genFiles | Select-String -Pattern 'MyAddin' -SimpleMatch
if ($leftovers) {
    $leftovers | ForEach-Object { Write-Host "  $($_.Path):$($_.LineNumber): $($_.Line.Trim())" }
    throw "Placeholder name 'MyAddin' left in the generated add-in."
}
# The texts the template parameters replace (the template author's company, URL, email)
# must all be gone.
$authorDetails = $templateJson.symbols.PSObject.Properties.Value |
    Where-Object { $_.type -eq 'parameter' -and $_.replaces } | ForEach-Object { $_.replaces }
$leaks = $genFiles | Select-String -Pattern $authorDetails -SimpleMatch
if ($leaks) {
    $leaks | ForEach-Object { Write-Host "  $($_.Path):$($_.LineNumber): $($_.Line.Trim())" }
    throw "Template author details left in the generated add-in."
}
$kept = Get-Guids $genFiles.FullName | Where-Object { $_ -in $listed }
if ($kept) { throw "Template GUIDs not replaced in the generated add-in: $($kept -join ', ')" }

# 5. Build and test. Packages not on nuget.org yet come from the local feed.
if ($LocalFeed -and (Test-Path $LocalFeed)) {
    @"
<?xml version="1.0" encoding="utf-8"?>
<configuration>
  <packageSources>
    <add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
    <add key="test-local" value="$LocalFeed" />
  </packageSources>
</configuration>
"@ | Set-Content (Join-Path $gen 'nuget.config') -Encoding UTF8
}
foreach ($v in $InventorVersions) {
    Invoke-Native "Build for Inventor $v" { dotnet build (Join-Path $gen "$name.sln") -c Release -p:InventorVersion=$v -p:SignBinaries=false -p:DevDeployBundle=false -m:1 --nologo -v q }
}
# A new add-in must not ship private libraries (licensing) or Syncfusion.
$private = Get-ChildItem $gen -Recurse -File -Include '*Entitlement*.dll', 'Syncfusion*.dll', 'BasAutomation.UI.Syncfusion*.dll'
if ($private) { throw "Private or Syncfusion DLLs in the generated add-in: $($private.Name -join ', ')" }

# .Core must stay free of Inventor: nothing Inventor in its build output's dependency list.
$coreDeps = Get-ChildItem (Join-Path $gen "src\$name.Core\bin") -Recurse -Filter "$name.Core.deps.json" | Select-Object -First 1
if ((Get-Content $coreDeps.FullName -Raw) -match 'Inventor') { throw "$name.Core depends on Inventor; keep it interop-free." }

$tests = Join-Path $gen "src\$name.Core.Tests\$name.Core.Tests.csproj"
Invoke-Native 'Unit tests' { dotnet test $tests -c Release -p:InventorVersion=$($InventorVersions[-1]) --no-build --nologo -v q }

Write-Host "Template OK: $gen" -ForegroundColor Green
