<#
.SYNOPSIS
  Generates an LLM-optimized source code dump (source_dump.txt) from the Project Root.
#>
param(
    [string]$Target = ".",
    [string]$OutputRoot = ".artifacts",
    [double]$MaxFileSizeMB = 0.5
)

$ErrorActionPreference = "Stop"

# FOLDERS TO IGNORE (Must match Get-ProjectTree.ps1)
$ignoredFolders = @(
    ".git", ".vs", ".vscode", ".idea", 
    "bin", "obj", "build", "dist", "out", "target", "packages", 
    "node_modules", ".artifacts", "logs", "coverage", "TestResults", 
    "__pycache__", "env", "venv", ".next", ".nuxt",
    "postgres-data"
)

# FILES TO IGNORE (Binary/Noise)
$binaryExtensions = @(".exe", ".dll", ".pdb", ".png", ".jpg", ".zip", ".pdf", ".nupkg", ".suo")
$noiseFiles = @("package-lock.json", "yarn.lock")
$noiseExtensions = @(".map", ".min.js", ".min.css", ".d.ts")


$rootPath = (Resolve-Path $Target).Path
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$snapshotDir = Join-Path $rootPath "$OutputRoot\snapshot_$timestamp"
$dumpFile = Join-Path $snapshotDir "source_dump.txt"

# Create output dir (assuming Get-ProjectTree ran first, but safe to repeat)
if (-not (Test-Path $snapshotDir)) {
    New-Item -ItemType Directory -Path $snapshotDir -Force | Out-Null
}

function Is-IgnoredFolder {
    param($DirName)
    return $ignoredFolders -contains $DirName
}

function Should-SkipTextContent {
    param($FileObj)
    $sizeMB = $FileObj.Length / 1MB
    if ($binaryExtensions -contains $FileObj.Extension.ToLower()) { return "Binary" }
    if ($noiseFiles -contains $FileObj.Name) { return "LockFile" }
    foreach ($ext in $noiseExtensions) {
        if ($FileObj.Name.ToLower().EndsWith($ext)) { return "Minified/Map" }
    }
    if ($sizeMB -gt $MaxFileSizeMB) { return "TooLarge ($($sizeMB.ToString("N2")) MB)" }
    return $false
}

# Discovery: Use the same logic to index files for consistency
$filesToProcess = [System.Collections.Generic.List[PSObject]]::new()
$queue = [System.Collections.Generic.Queue[string]]::new()
$queue.Enqueue($rootPath)
while ($queue.Count -gt 0) {
    $currentPath = $queue.Dequeue()
    try {
        $items = Get-ChildItem -Path $currentPath -Force -ErrorAction SilentlyContinue
        foreach ($item in $items) {
            if ($item.PSIsContainer) {
                if (-not (Is-IgnoredFolder $item.Name)) { $queue.Enqueue($item.FullName) }
            } else {
                $filesToProcess.Add($item)
            }
        }
    } catch {}
}

# Generate Text Dump
$sw = [System.IO.StreamWriter]::new($dumpFile)
$sw.WriteLine("PROJECT SOURCE DUMP: $timestamp")
$sw.WriteLine("NOTE: Binary files, lock files, and files > $MaxFileSizeMB MB are summarized.")
$sw.WriteLine("================================================================================")
$sw.WriteLine("")

foreach ($file in $filesToProcess) {
    $relPath = $file.FullName.Replace($rootPath, "").TrimStart('\')
    $skipReason = Should-SkipTextContent $file
    $sw.WriteLine("---------- FILE: $relPath ----------")
    if ($skipReason) {
        $sw.WriteLine("[SKIPPED CONTENT: $skipReason]")
    } else {
        try {
            $content = [System.IO.File]::ReadAllText($file.FullName)
            if ([string]::IsNullOrWhiteSpace($content)) {
                $sw.WriteLine("[EMPTY]")
            } else {
                $sw.WriteLine($content)
            }
        } catch {
            $sw.WriteLine("[ERROR READING FILE]")
        }
    }
    $sw.WriteLine("") 
}
$sw.Close()
Write-Host "SOURCE DUMP READY: $dumpFile"