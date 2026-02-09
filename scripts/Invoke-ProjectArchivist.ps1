<#
.SYNOPSIS
    I AM the Project Archivist. I generate the structured Cognitive Seed for North Face Stars.
.DESCRIPTION
    Version: 2.0 (Bleeding Edge)
    Output: JSON + Text Dump
    Adherence: Self-Documenting Header Verified
#>

param(
    [string]$CycleId = "SEED-$(Get-Date -Format 'yyyyMMdd')",
    [string]$TargetDir = "src",
    [string]$OutputFile = "artifacts/seeds/project-seed.txt"
)

$ErrorActionPreference = "Stop"
$StartTime = Get-Date

Write-Host "I AM the Archivist. Beginning extraction for Cycle: $CycleId" -ForegroundColor Cyan

# Ensure Output Directory
$OutputDir = Split-Path $OutputFile
if (!(Test-Path $OutputDir)) { New-Item -ItemType Directory -Path $OutputDir | Out-Null }

$sb = [System.Text.StringBuilder]::new()
[void]$sb.AppendLine("## CYCLE_ID: $CycleId")
[void]$sb.AppendLine("## TIMESTAMP: $($StartTime.ToString('u'))")
[void]$sb.AppendLine("## MISSION: North Face Stars Agent Seed")

# Core Logic: Extracting Source with Enterprise Rigor
$Files = Get-ChildItem -Path $TargetDir -Recurse -File | Where-Object { 
    $_.Extension -match "cs|csproj|md|yaml|json" -and 
    $_.FullName -notmatch "bin|obj|artifacts" 
}

foreach ($File in $Files) {
    $RelativePath = $File.FullName.Replace((Get-Location).Path, "")
    [void]$sb.AppendLine("`n---------- FILE: $RelativePath ----------")
    [void]$sb.AppendLine((Get-Content $File.FullName -Raw))
}

# Generate JSON Manifest for Agent Consumption
$Manifest = @{
    cycle_id = $CycleId
    timestamp = $StartTime
    file_count = $Files.Count
    target = $TargetDir
    status = "READY_FOR_INCEPTION"
}

$sb.ToString() | Out-File $OutputFile -Encoding UTF8
$Manifest | ConvertTo-Json | Out-File "$OutputDir/manifest.json"

$Duration = (Get-Date) - $StartTime
Write-Host "✅ SEED GENERATED in $($Duration.TotalSeconds)s. File count: $($Files.Count)" -ForegroundColor Green