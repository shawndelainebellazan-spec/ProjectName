<#
.SYNOPSIS
    Project Siphon v3.0 - Optimized Cognitive Seed Generator
.DESCRIPTION
    Generates AI-friendly project snapshots with intelligent filtering and size limits.
    
.PARAMETER SourcePath
    Root directory to scan
.PARAMETER OutputPath
    Where to save the seed file
.PARAMETER Priority
    Filtering mode: 'high' (code only), 'medium' (+ docs), 'all' (everything)
.PARAMETER MaxFileSizeKB
    Skip files larger than this (or summarize them)
.PARAMETER MaxTotalSizeMB
    Stop when total size exceeds this limit
#>

param(
    [Parameter(Mandatory=$true)]
    [string]$SourcePath,
    
    [string]$OutputPath = "artifacts/seeds",
    
    [string]$CycleId = "SIPHON-$(Get-Date -Format 'yyyyMMdd-HHmm')",
    
    [ValidateSet('high','medium','all')]
    [string]$Priority = 'high',
    
    [int]$MaxFileSizeKB = 100,
    
    [int]$MaxTotalSizeMB = 2
)

$ErrorActionPreference = "Stop"
$StartTime = Get-Date

# Priority-based file extension filtering
$HighPriority = @("cs", "proto", "csproj", "sln")
$MediumPriority = @("md", "json", "yaml", "yml")
$LowPriority = @("txt", "sql", "sh")

$IncludeExtensions = switch ($Priority) {
    'high'   { $HighPriority }
    'medium' { $HighPriority + $MediumPriority }
    'all'    { $HighPriority + $MediumPriority + $LowPriority }
}

# Expanded exclusion patterns
$ExcludePatterns = @(
    'bin', 'obj', '.git', '.vs', 'artifacts', 
    'node_modules', '_site', 'packages', 'TestResults',
    '.artifacts', 'logs', 'dist', 'build'
)

Write-Host "🌱 PROJECT SIPHON v3.0 - Cognitive Extraction" -ForegroundColor Cyan
Write-Host "   Source: $SourcePath" -ForegroundColor Gray
Write-Host "   Priority: $Priority" -ForegroundColor Gray
Write-Host "   Max File: $MaxFileSizeKB KB | Max Total: $MaxTotalSizeMB MB" -ForegroundColor Gray

# Validate paths
if (!(Test-Path $SourcePath)) { 
    throw "Source path not found: $SourcePath" 
}
$ResolvedSource = (Resolve-Path $SourcePath).Path

# Create output directory
$BaseDir = Get-Location
$FullOutputPath = Join-Path $BaseDir.Path $OutputPath
if (!(Test-Path $FullOutputPath)) { 
    New-Item -ItemType Directory -Path $FullOutputPath -Force | Out-Null 
}

$SeedFile = Join-Path $FullOutputPath "seed-$CycleId.txt"
$ManifestFile = Join-Path $FullOutputPath "manifest-$CycleId.json"

# Initialize buffers
$sb = [System.Text.StringBuilder]::new()
$FileStats = @()
$TotalLines = 0
$TotalSizeMB = 0.0

# Header
[void]$sb.AppendLine("## I AM THE COGNITIVE SEED ##")
[void]$sb.AppendLine("## SOURCE: $ResolvedSource")
[void]$sb.AppendLine("## CYCLE_ID: $CycleId")
[void]$sb.AppendLine("## TIMESTAMP: $($StartTime.ToString('u'))")
[void]$sb.AppendLine("## PRIORITY: $Priority")
[void]$sb.AppendLine("## MISSION: AI Context Grounding")
[void]$sb.AppendLine("=" * 80)

# Helper: Get file content or summary if too large
function Get-OptimizedContent($File) {
    $sizeKB = $File.Length / 1KB
    
    if ($sizeKB -gt $MaxFileSizeKB) {
        $preview = Get-Content $File.FullName -TotalCount 50 -ErrorAction SilentlyContinue
        return @"
[LARGE FILE: $('{0:N2}' -f $sizeKB) KB - Showing first 50 lines only]

$($preview -join "`n")

[... truncated ...]
"@
    }
    
    try {
        return Get-Content $File.FullName -Raw -ErrorAction Stop
    } catch {
        return "[ERROR: Could not read file - $($_.Exception.Message)]"
    }
}

# Discover files
Write-Host "`n🔍 Discovering artifacts..." -ForegroundColor Yellow

$AllFiles = Get-ChildItem -Path $ResolvedSource -Recurse -File -ErrorAction SilentlyContinue | 
    Where-Object {
        $Ext = $_.Extension.TrimStart('.')
        $Path = $_.FullName
        
        # Check exclusions
        $IsExcluded = $false
        foreach ($pattern in $ExcludePatterns) {
            if ($Path -like "*\$pattern\*") { 
                $IsExcluded = $true
                break 
            }
        }
        
        # Include if extension matches priority and not excluded
        -not $IsExcluded -and ($IncludeExtensions -contains $Ext)
    } | 
    Sort-Object Extension, Name # Organize by type

Write-Host "   Found: $($AllFiles.Count) files" -ForegroundColor Gray

if ($null -eq $AllFiles -or $AllFiles.Count -eq 0) {
    Write-Warning "No files matched criteria. Check your source path and priority level."
    return
}

# Process files
$ProcessedCount = 0
$SkippedCount = 0

foreach ($File in $AllFiles) {
    $FileSizeMB = $File.Length / 1MB
    
    # Check total size limit
    if ($TotalSizeMB + $FileSizeMB -gt $MaxTotalSizeMB) {
        Write-Warning "⚠️  Reached max total size ($MaxTotalSizeMB MB). Stopping."
        $SkippedCount = $AllFiles.Count - $ProcessedCount
        break
    }
    
    # Calculate relative path
    $RelativePath = $File.FullName.Substring($ResolvedSource.Length).TrimStart('\')
    
    Write-Host "   Siphoning: $RelativePath" -ForegroundColor DarkGray
    
    # Add to seed
    [void]$sb.AppendLine("`n[ARTIFACT_START: $RelativePath]")
    [void]$sb.AppendLine("[EXTENSION: $($File.Extension)]")
    [void]$sb.AppendLine("[SIZE: $('{0:N2}' -f ($File.Length / 1KB)) KB]")
    
    $Content = Get-OptimizedContent $File
    [void]$sb.AppendLine($Content)
    
    [void]$sb.AppendLine("[ARTIFACT_END: $RelativePath]")
    [void]$sb.AppendLine("-" * 80)
    
    # Track stats
    $LineCount = ($Content -split "`n").Count
    $TotalLines += $LineCount
    $TotalSizeMB += $FileSizeMB
    
    $FileStats += @{
        path = $RelativePath
        extension = $File.Extension
        lines = $LineCount
        size_bytes = $File.Length
        size_kb = [math]::Round($File.Length / 1KB, 2)
    }
    
    $ProcessedCount++
}

# Write seed file
$sb.ToString() | Out-File $SeedFile -Encoding UTF8

# Generate manifest
$Manifest = @{
    identity = "ProjectSiphon"
    version = "3.0"
    cycle_id = $CycleId
    source = $ResolvedSource
    timestamp = $StartTime.ToString('u')
    priority = $Priority
    limits = @{
        max_file_size_kb = $MaxFileSizeKB
        max_total_size_mb = $MaxTotalSizeMB
    }
    stats = @{
        files_processed = $ProcessedCount
        files_skipped = $SkippedCount
        total_lines = $TotalLines
        total_size_mb = [math]::Round($TotalSizeMB, 2)
        duration_seconds = [math]::Round(((Get-Date) - $StartTime).TotalSeconds, 2)
    }
    artifacts = $FileStats
    extensions_included = $IncludeExtensions
    patterns_excluded = $ExcludePatterns
}

$Manifest | ConvertTo-Json -Depth 5 | Out-File $ManifestFile

# Summary
Write-Host "`n✅ COGNITIVE TRANSFER COMPLETE" -ForegroundColor Green
Write-Host "   Seed: $SeedFile" -ForegroundColor Gray
Write-Host "   Manifest: $ManifestFile" -ForegroundColor Gray
Write-Host "   Files: $ProcessedCount processed, $SkippedCount skipped" -ForegroundColor Gray
Write-Host "   Size: $('{0:N2}' -f $TotalSizeMB) MB / $MaxTotalSizeMB MB" -ForegroundColor Gray
Write-Host "   Lines: $TotalLines" -ForegroundColor Gray
Write-Host "   Duration: $('{0:N2}' -f ((Get-Date) - $StartTime).TotalSeconds) seconds" -ForegroundColor Gray

if ($TotalSizeMB -gt 1.5) {
    Write-Warning "`n⚠️  Seed is large ($('{0:N2}' -f $TotalSizeMB) MB). Consider using -Priority 'high' for better AI consumption."
}

Write-Host "`n💡 TIP: Use 'high' priority for code-only seeds, 'medium' to include docs." -ForegroundColor Cyan