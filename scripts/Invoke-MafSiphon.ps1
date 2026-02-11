<#
.SYNOPSIS
    I AM the MAF Siphon. I extract the Ground Truth from the Microsoft Agent Framework.
.DESCRIPTION
    Identity: Tooensure LLC Scribing Utility
    Target: Local MAF Source Code
    Output: A specialized seed for Session 2 Inception.
#>

param(
    [string]$MafPath = "C:\Users\org.tooensure\source\repos\shawndelainebellazan-spec\agent-framework\dotnet\src",
    [string]$OutputFile = "C:\Users\org.tooensure\Desktop\AIAgentCompany\maf-ground-truth.txt"
)

$ErrorActionPreference = "Stop"
$sb = [System.Text.StringBuilder]::new()

Write-Host "I AM the MAF Siphon. Siphoning ground truth from: $MafPath" -ForegroundColor Cyan

# Ensure output directory exists
$outDir = Split-Path $OutputFile
if (!(Test-Path $outDir)) { New-Item -ItemType Directory -Path $outDir -Force | Out-Null }

[void]$sb.AppendLine("## I AM THE MAF GROUND TRUTH SEED ##")
[void]$sb.AppendLine("## SOURCE: $MafPath")
[void]$sb.AppendLine("## TIMESTAMP: $(Get-Date -Format 'u')")

# Discovery: Filter for core logic, avoid noise
$Files = Get-ChildItem -Path $MafPath -Recurse -File | Where-Object { 
    $_.Extension -match "cs|csproj" -and 
    $_.FullName -notmatch "test|sample|obj|bin" 
}

foreach ($File in $Files) {
    Write-Host "Siphoning: $($File.Name)" -ForegroundColor Gray
    [void]$sb.AppendLine("`n---------- FILE: $($File.FullName) ----------")
    [void]$sb.AppendLine((Get-Content $File.FullName -Raw))
}

$sb.ToString() | Out-File $OutputFile -Encoding UTF8
Write-Host "`n✅ SUCCESS: Ground Truth Seed created at $OutputFile" -ForegroundColor Green