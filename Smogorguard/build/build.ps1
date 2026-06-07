param(
    [ValidateSet("Debug", "Release")]
    [string] $Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot

dotnet restore "$repoRoot\Smogorguard.sln"
dotnet build "$repoRoot\Smogorguard.sln" --configuration $Configuration --no-restore
dotnet test "$repoRoot\Smogorguard.sln" --configuration $Configuration --no-build
