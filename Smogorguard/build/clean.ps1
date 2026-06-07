$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot

Remove-Item -LiteralPath (Join-Path $repoRoot "artifacts") -Recurse -Force -ErrorAction SilentlyContinue

Get-ChildItem -Path $repoRoot -Directory -Recurse -Filter "bin" | Remove-Item -Recurse -Force
Get-ChildItem -Path $repoRoot -Directory -Recurse -Filter "obj" | Remove-Item -Recurse -Force

Write-Host "Removed build artifacts."
