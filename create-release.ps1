# Packs the template as a dotnet new / Visual Studio template package into releases\.
#
# Usage:
#   .\create-release.ps1 -Version 1.0.0
#
# Install with:
#   dotnet new install releases\BasAutomation.Inventor.Templates.1.0.0.nupkg
#   dotnet new inventor-addin -n MyProject

param(
    [string]$Version = "1.0.0"
)

$ErrorActionPreference = "Stop"

dotnet pack "$PSScriptRoot\pack\BasAutomation.Inventor.Templates.csproj" -p:Version=$Version -o "$PSScriptRoot\releases" --nologo
if ($LASTEXITCODE -ne 0) { throw "dotnet pack failed (exit $LASTEXITCODE)" }
