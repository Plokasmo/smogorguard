param(
    [ValidateSet("Release", "Debug")]
    [string] $Configuration = "Release",

    [string] $Runtime = "win-x64"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$artifactsRoot = Join-Path $repoRoot "artifacts"
$publishRoot = Join-Path $artifactsRoot "portable"
$publishPath = Join-Path $publishRoot "Smogorguard-$Runtime"
$zipPath = Join-Path $artifactsRoot "Smogorguard-portable-$Runtime.zip"
$projectPath = Join-Path $repoRoot "src\Smogorguard.App\Smogorguard.App.csproj"

New-Item -ItemType Directory -Force $artifactsRoot | Out-Null
Remove-Item -LiteralPath $publishPath -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item -LiteralPath $zipPath -Force -ErrorAction SilentlyContinue

dotnet publish $projectPath `
    --configuration $Configuration `
    --runtime $Runtime `
    --self-contained true `
    -p:PublishSingleFile=false `
    -p:PublishReadyToRun=true `
    -p:EnableCompressionInSingleFile=false `
    --output $publishPath

Compress-Archive -Path (Join-Path $publishPath "*") -DestinationPath $zipPath -Force

Write-Host "Portable self-contained build: $publishPath"
Write-Host "Portable ZIP: $zipPath"
