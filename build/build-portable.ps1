# AstriaXFloat Portable Packaging Script
# Author: sriharee(Kakashi)

param(
    [string]$Configuration = "Release",
    [string]$Runtime = "win-x64"
)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir = Resolve-Path "$scriptDir\.."
$distDir = "$rootDir\dist\portable"
$zipOutput = "$rootDir\dist\AstriaXFloat-v1.0-Portable-x64.zip"

Write-Host "==========================================================" -ForegroundColor Cyan
Write-Host " Building AstriaXFloat Portable Release ($Runtime)        " -ForegroundColor Cyan
Write-Host " Developed by: sriharee(Kakashi)                         " -ForegroundColor Cyan
Write-Host "==========================================================" -ForegroundColor Cyan

if (Test-Path $distDir) {
    Remove-Item -Recurse -Force $distDir
}
if (Test-Path $zipOutput) {
    Remove-Item -Force $zipOutput
}

New-Item -ItemType Directory -Force -Path $distDir | Out-Null

Write-Host "Publishing self-contained executable..." -ForegroundColor Yellow
dotnet publish "$rootDir\src\AstriaXFloat.App\AstriaXFloat.App.csproj" `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:PublishReadyToRun=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -o $distDir

# Create portable flag file
New-Item -ItemType File -Force -Path "$distDir\portable.flag" | Out-Null

# Remove unnecessary PDBs in portable zip
Get-ChildItem -Path $distDir -Filter "*.pdb" | Remove-Item -Force

Write-Host "Creating Portable ZIP archive..." -ForegroundColor Yellow
Compress-Archive -Path "$distDir\*" -DestinationPath $zipOutput -Force

Write-Host "==========================================================" -ForegroundColor Green
Write-Host " Build succeeded!" -ForegroundColor Green
Write-Host " Portable Executable: $distDir\AstriaXFloat.exe" -ForegroundColor Green
Write-Host " Portable ZIP:        $zipOutput" -ForegroundColor Green
Write-Host "==========================================================" -ForegroundColor Green
