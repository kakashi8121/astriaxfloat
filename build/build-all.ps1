# Complete Build and Verification Script for AstriaXFloat
# Developer: sriharee(Kakashi)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$rootDir = Resolve-Path "$scriptDir\.."

Write-Host ">>> Running Unit & Resilience Test Suite..." -ForegroundColor Cyan
dotnet test "$rootDir\tests\AstriaXFloat.Tests.Unit\AstriaXFloat.Tests.Unit.csproj" -c Release

Write-Host ">>> Executing Portable Release Build..." -ForegroundColor Cyan
& "$scriptDir\build-portable.ps1" -Configuration Release -Runtime win-x64

Write-Host ">>> AstriaXFloat Build and Test Suite Completed Successfully!" -ForegroundColor Green
