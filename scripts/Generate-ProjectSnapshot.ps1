<#
.SYNOPSIS
  Generates a complete project snapshot including:
  - Full source dump (zip + linear text dump)
  - Directory tree
  - Telemetry metadata (JSON)
  - Optional Git info
#>

param(
    [string]$ProjectRoot,
    [string]$OutputDir
)

# ------------------------------------------------------------
# 0. Resolve ProjectRoot and OutputDir safely
# ------------------------------------------------------------

# If ProjectRoot not provided, use script location
if (-not $ProjectRoot) {
    if ($PSScriptRoot) {
        $ProjectRoot = Resolve-Path "$PSScriptRoot\.."
    } else {
        # Fallback: use current working directory
        $ProjectRoot = Resolve-Path "."
    }
}

# If OutputDir not provided, default to artifacts folder
if (-not $OutputDir) {
    $OutputDir = Join-Path $ProjectRoot "artifacts"
}

# Ensure output directory exists
if (!(Test-Path $OutputDir)) {
    New-Item -ItemType Directory -Path $OutputDir | Out-Null
}

$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$snapshotName = "snapshot_$timestamp"
$snapshotPath = Join-Path $OutputDir $snapshotName
New-Item -ItemType Directory -Path $snapshotPath | Out-Null

Write-Host "Creating snapshot at: $snapshotPath"

# Normalize root
$normalizedRoot = (Resolve-Path $ProjectRoot).Path.TrimEnd('\')

# ------------------------------------------------------------
# 1. DIRECTORY TREE
# ------------------------------------------------------------
$treeFile = Join-Path $snapshotPath "project-tree.txt"
tree $normalizedRoot /F /A | Out-File $treeFile

# ------------------------------------------------------------
# 2. TELEMETRY SNAPSHOT
# ------------------------------------------------------------
function Get-CsprojMetadata {
    param ([string]$Path)

    $xml = [xml](Get-Content $Path)
    return [PSCustomObject]@{
        ProjectName     = Split-Path $Path -Leaf
        TargetFramework = $xml.Project.PropertyGroup.TargetFramework
        OutputType      = $xml.Project.PropertyGroup.OutputType
        Nullable        = $xml.Project.PropertyGroup.Nullable
        LangVersion     = $xml.Project.PropertyGroup.LangVersion
        Path            = $Path
    }
}

$csprojFiles = Get-ChildItem -Path $normalizedRoot -Recurse -Filter *.csproj -ErrorAction SilentlyContinue
$projects = $csprojFiles | ForEach-Object { Get-CsprojMetadata $_.FullName }

$telemetry = @{
    Timestamp = (Get-Date).ToString("o")
    Machine   = $env:COMPUTERNAME
    Root      = $normalizedRoot
    Projects  = $projects
}

$telemetryFile = Join-Path $snapshotPath "telemetry.json"
$telemetry | ConvertTo-Json -Depth 6 | Out-File $telemetryFile

# ------------------------------------------------------------
# 3. OPTIONAL GIT SNAPSHOT
# ------------------------------------------------------------
if (Test-Path (Join-Path $normalizedRoot ".git")) {
    $gitInfo = @{
        Branch  = git -C $normalizedRoot rev-parse --abbrev-ref HEAD
        Commit  = git -C $normalizedRoot rev-parse HEAD
        Status  = git -C $normalizedRoot status --short
    }
    $gitFile = Join-Path $snapshotPath "git-info.json"
    $gitInfo | ConvertTo-Json -Depth 4 | Out-File $gitFile
}

# ------------------------------------------------------------
# 4. SOURCE DUMP ZIP (SAFE)
# ------------------------------------------------------------
$zipPath = Join-Path $snapshotPath "source.zip"

$exclude = @(
    ".git", "bin", "obj", ".vs", "artifacts", "node_modules", "packages", "dist", "out", "logs", "temp", "tmp"
)

function Should-Exclude {
    param($path)
    foreach ($ex in $exclude) {
        if ($path -like "*\$ex\*") { return $true }
    }
    return $false
}

$items = Get-ChildItem -Path $normalizedRoot -Recurse -File -Force | Where-Object {
    -not (Should-Exclude $_.FullName)
}

if ($items.Count -eq 0) {
    Write-Warning "No files found to archive after filtering."
} else {
    Compress-Archive -Path $items.FullName -DestinationPath $zipPath -Force
}

# ------------------------------------------------------------
# 5. LINEAR SOURCE DUMP (LLM-READY)
# ------------------------------------------------------------
$dumpFile = Join-Path $snapshotPath "source-dump.txt"

foreach ($file in $items) {
    Add-Content $dumpFile "===== FILE: $($file.FullName.Replace($normalizedRoot,'')) ====="
    Add-Content $dumpFile ""
    Add-Content $dumpFile (Get-Content $file.FullName -Raw)
    Add-Content $dumpFile "`n`n"
}

Write-Host "Snapshot created at: $snapshotPath"
