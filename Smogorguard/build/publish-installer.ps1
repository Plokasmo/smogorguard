param(
    [ValidateSet("Release", "Debug")]
    [string] $Configuration = "Release",

    [string] $Runtime = "win-x64"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$issPath = Join-Path $repoRoot "installer\smogorguard.iss"
$artifactsRoot = Join-Path $repoRoot "artifacts"
$payloadRoot = Join-Path $artifactsRoot "installer-payload"
$publishPath = Join-Path $payloadRoot "Smogorguard-$Runtime"
$projectPath = Join-Path $repoRoot "src\Smogorguard.App\Smogorguard.App.csproj"

New-Item -ItemType Directory -Force $artifactsRoot | Out-Null
Remove-Item -LiteralPath $publishPath -Recurse -Force -ErrorAction SilentlyContinue

dotnet publish $projectPath `
    --configuration $Configuration `
    --runtime $Runtime `
    --self-contained true `
    -p:PublishSingleFile=false `
    -p:PublishReadyToRun=true `
    -p:EnableCompressionInSingleFile=false `
    --output $publishPath

$isccCommand = Get-Command "ISCC.exe" -ErrorAction SilentlyContinue
$isccPath = $isccCommand?.Source

if ($null -eq $isccPath) {
    $candidatePaths = @(
        "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
        "$env:ProgramFiles\Inno Setup 6\ISCC.exe"
    )

    foreach ($candidatePath in $candidatePaths) {
        if (Test-Path $candidatePath) {
            $isccPath = $candidatePath
            break
        }
    }
}

if ($null -eq $isccPath) {
    throw "Inno Setup 6 is required to build the installer. Install it, then rerun this script."
}

& $isccPath $issPath
