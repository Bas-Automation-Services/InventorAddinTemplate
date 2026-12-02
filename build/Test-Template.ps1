<#
.SYNOPSIS
Installs the template from this folder, creates an add-in from it, adds the libraries as a
submodule and builds the add-in: the steps in the README.

The template is installed into a private template store (--debug:custom-hive), so your own
`dotnet new` list is not touched. Fails when:
  - a GUID in the repo is missing from template.json (a new project would share its GUID),
  - the generated add-in still contains the placeholder name, the template's own GUIDs or
    the template author's details,
  - the generated add-in does not build, or its unit tests fail.

.PARAMETER InventorVersions
Inventor versions to build the generated add-in for. Inventor must be installed for each.

.PARAMETER WorkDir
Where to generate. Keep it short: the add-in's build output is nested deep.

.PARAMETER Libraries
Git URL or local repo of BasAutomation.Inventor to add as the submodule. Defaults to the
public GitHub repo, which is what users get.
#>
param(
    [string[]]$InventorVersions = @('2026'),
    [string]$WorkDir = (Join-Path $env:TEMP 'iat'),
    [string]$Libraries = 'https://github.com/Bas-Automation-Services/BasAutomation.Inventor'
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$name = 'Contoso.Widgets'
$hive = Join-Path $WorkDir 'hive'
$gen = Join-Path $WorkDir $name

function Invoke-Native([string]$what, [scriptblock]$cmd) {
    Write-Host "== $what" -ForegroundColor Cyan
    $ErrorActionPreference = 'Continue'   # git and dotnet write progress to stderr; the exit code decides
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
$shipped = git -C $repo ls-files -- src installer Directory.Build.props Directory.Packages.props MyAddin.sln |
    Where-Object { $_ -notmatch '\.(png|ico)$' } |
    ForEach-Object { Join-Path $repo $_ }
$unlisted = Get-Guids $shipped | Where-Object { $_ -notin $listed -and $_ -notin $vsTypeIds }
if ($unlisted) { throw "GUIDs missing from template.json 'guids': $($unlisted -join ', ')" }

# 2. Install into a private template store. In the source repo: from the public mirror (what
#    users clone), because dotnet new would also pick up stray template copies under output\.
$source = $repo
$assemble = Join-Path $PSScriptRoot 'Assemble-TemplateMirror.ps1'
if (Test-Path $assemble) {
    $source = Join-Path $WorkDir 'InventorAddinTemplate'
    & $assemble -OutputDir $source
}
Invoke-Native 'Install template' { dotnet new install $source --debug:custom-hive $hive --force | Out-Null }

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

$genFiles = Get-ChildItem $gen -Recurse -File | Where-Object { $_.Extension -notin '.png', '.ico' }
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

# 5. The libraries as a submodule, as the README says. protocol.file.allow lets -Libraries be
#    a local repo.
Invoke-Native 'git init' { git -C $gen init -q }
Invoke-Native 'Add libraries' { git -C $gen -c protocol.file.allow=always submodule add -q $Libraries Inventor }

# 6. Build and test. First as Visual Studio builds: no InventorVersion on the command line, so
#    the default from Directory.Build.props has to reach the library projects too.
Invoke-Native 'Build with defaults' { dotnet build (Join-Path $gen "$name.sln") -c Release -p:DevDeployBundle=false -m:1 --nologo -v q }
foreach ($v in $InventorVersions) {
    Invoke-Native "Build for Inventor $v" { dotnet build (Join-Path $gen "$name.sln") -c Release -p:InventorVersion=$v -p:DevDeployBundle=false -m:1 --nologo -v q }
}
# The libraries must come from the submodule's source, never from a (cached) package.
#    (BasAutomation.Geometry is a real nuget.org package; the libraries may use it.)
$fromPackage = Get-ChildItem (Join-Path $gen 'src') -Recurse -Filter 'project.assets.json' | ForEach-Object {
    (Get-Content $_.FullName -Raw | ConvertFrom-Json).libraries.PSObject.Properties |
        Where-Object { $_.Name -like 'BasAutomation.*' -and $_.Name -notlike 'BasAutomation.Geometry/*' -and $_.Value.type -eq 'package' }
}
$built = Get-ChildItem (Join-Path $gen 'Inventor\src\BasAutomation.Inventor.Core\bin') -Recurse -Filter 'BasAutomation.Inventor.Core.dll' -ErrorAction SilentlyContinue
if ($fromPackage -or -not $built) { throw "BasAutomation libraries came from a package instead of $gen\Inventor." }

# A new add-in must not ship private libraries (licensing) or Syncfusion.
$private = Get-ChildItem $gen -Recurse -File -Include '*Entitlement*.dll', 'Syncfusion*.dll', 'BasAutomation.UI.Syncfusion*.dll'
if ($private) { throw "Private or Syncfusion DLLs in the generated add-in: $($private.Name -join ', ')" }

# .Core must stay free of Inventor: nothing Inventor in its build output's dependency list.
$coreDeps = Get-ChildItem (Join-Path $gen "src\$name.Core\bin") -Recurse -Filter "$name.Core.deps.json" | Select-Object -First 1
if ((Get-Content $coreDeps.FullName -Raw) -match 'Inventor') { throw "$name.Core depends on Inventor; keep it interop-free." }

$tests = Join-Path $gen "src\$name.Core.Tests\$name.Core.Tests.csproj"
Invoke-Native 'Unit tests' { dotnet test $tests -c Release -p:InventorVersion=$($InventorVersions[-1]) --no-build --nologo -v q }

Write-Host "Template OK: $gen" -ForegroundColor Green
