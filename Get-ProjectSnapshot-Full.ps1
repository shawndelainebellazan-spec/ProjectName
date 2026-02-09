<#
.SYNOPSIS
  Generates a professional project snapshot optimized for the PMCR-O / MAF Code Upgrade Agent.
.DESCRIPTION
  Creates a timestamped artifact folder containing the three files required for ingestion:
  1. project_tree.txt: Visual directory structure.
  2. source_dump.txt: All source code in one file (filtered & size-guarded).
  3. dependencies_report.txt: Consolidated list of packages and versions.
.PARAMETER Target
  The root folder of the project. Defaults to current directory.
.PARAMETER MaxFileSizeMB
  Files larger than this (in MB) will be summarized rather than printed in the text dump. 
  Default is 0.5 MB.
#>

param(
    [string]$Target = ".",
    [string]$OutputRoot = "artifacts",
    [double]$MaxFileSizeMB = 0.5
)

$ErrorActionPreference = "Stop"

# ==============================================================================
# 1. CONFIGURATION: THE "IGNORE" LISTS
# ==============================================================================

# A. Folders to COMPLETELY ignore (will not appear in Tree, Zip, or Dump)
$ignoredFolders = @(
    ".git", ".vs", ".vscode", ".idea", ".gradle", ".dart_tool",
    "bin", "obj", "build", "dist", "out", "target", "packages", 
    "node_modules", "bower_components", "jspm_packages", 
    "artifacts", "logs", "coverage", "TestResults", 
    "__pycache__", "env", "venv", ".next", ".nuxt"
)

# B. File extensions to treat as BINARY (Skip in Text Dump)
$binaryExtensions = @(
    ".exe", ".dll", ".so", ".dylib", ".pdb", ".lib", ".a", ".suo", ".oct",
    ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".ico", ".svg", ".tiff", ".webp",
    ".mp3", ".mp4", ".wav", ".avi", ".mov", ".mkv",
    ".zip", ".tar", ".gz", ".7z", ".rar", ".jar", ".war", ".ear", ".nupkg",
    ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".ttf", ".woff", ".woff2", ".eot"
)

# C. "Noise" Files (Skip in Text Dump because they waste tokens)
$noiseFiles = @(
    "package-lock.json", "yarn.lock", "pnpm-lock.yaml", "composer.lock", 
    "Gemfile.lock", "Cargo.lock", "poetry.lock", "mix.lock"
)
$noiseExtensions = @(".map", ".min.js", ".min.css", ".d.ts")

# ==============================================================================
# 2. SETUP & HELPERS
# ==============================================================================

$rootPath = (Resolve-Path $Target).Path
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$snapshotName = "snapshot_$timestamp"
$snapshotDir = Join-Path $rootPath "$OutputRoot\$snapshotName"

# Create output dir
if (-not (Test-Path $snapshotDir)) {
    New-Item -ItemType Directory -Path $snapshotDir -Force | Out-Null
}

Write-Host "`n==========================================" -ForegroundColor Cyan
Write-Host "   PMCR-O / MAF PROJECT SNAPSHOT (FULL)" -ForegroundColor Cyan
Write-Host "=========================================="
Write-Host " Source:   $rootPath"
Write-Host " Output:   $snapshotDir"
Write-Host " Size Lim: ${MaxFileSizeMB} MB per file"
Write-Host "==========================================`n"

# Helper: Should we traverse this directory?
function Is-IgnoredFolder {
    param($DirName)
    return $ignoredFolders -contains $DirName
}

# Helper: Should we include text content?
function Should-SkipTextContent {
    param($FileObj)
    
    # 1. Binary Extension?
    if ($binaryExtensions -contains $FileObj.Extension.ToLower()) { return "Binary" }
    
    # 2. Specific Noise File (Lock files)?
    if ($noiseFiles -contains $FileObj.Name) { return "LockFile" }

    # 3. Noise Extension (.map, .min.js)?
    foreach ($ext in $noiseExtensions) {
        if ($FileObj.Name.ToLower().EndsWith($ext)) { return "Minified/Map" }
    }

    # 4. File Too Big?
    $sizeMB = $FileObj.Length / 1MB
    if ($sizeMB -gt $MaxFileSizeMB) { return "TooLarge ($($sizeMB.ToString("N2")) MB)" }

    return $false
}

# ==============================================================================
# 3. DISCOVERY (Using Queue for robustness)
# ==============================================================================
Write-Host "[1/4] Indexing Project Files..." -NoNewline

$filesToProcess = [System.Collections.Generic.List[PSObject]]::new()
$queue = [System.Collections.Generic.Queue[string]]::new()
$queue.Enqueue($rootPath)

while ($queue.Count -gt 0) {
    $currentPath = $queue.Dequeue()
    
    try {
        $items = Get-ChildItem -Path $currentPath -Force -ErrorAction SilentlyContinue
        
        foreach ($item in $items) {
            if ($item.PSIsContainer) {
                if (-not (Is-IgnoredFolder $item.Name)) {
                    $queue.Enqueue($item.FullName)
                }
            } else {
                # It's a file
                $filesToProcess.Add($item)
            }
        }
    } catch {
        Write-Warning "Access denied: $currentPath"
    }
}

$totalFiles = $filesToProcess.Count
Write-Host " Found $totalFiles files." -ForegroundColor Green

if ($totalFiles -eq 0) {
    Write-Warning "No files found. Exiting."
    exit
}

# ==============================================================================
# 4. GENERATE 1/3: TREE (project_tree.txt)
# ==============================================================================
Write-Host "[2/4] Generating Directory Tree..." -NoNewline
$treeFile = Join-Path $snapshotDir "project_tree.txt"

# Custom Tree Function to handle the global ignores properly
function Write-Tree {
    param($Path, $Indent, $Sb)
    
    $items = Get-ChildItem -Path $Path -Force -ErrorAction SilentlyContinue | 
             Where-Object { $null -ne $_.Name -and -not (Is-IgnoredFolder $_.Name) } |
             Sort-Object { $_.PSIsContainer } -Descending # Folders first

    $count = $items.Count
    $i = 0

    foreach ($item in $items) {
        $i++
        $isLast = ($i -eq $count)
        $prefix = if ($isLast) { "└── " } else { "├── " }
        
        [void]$Sb.AppendLine("$Indent$prefix$($item.Name)")
        
        if ($item.PSIsContainer) {
            $childIndent = if ($isLast) { "$Indent    " } else { "$Indent│   " }
            Write-Tree $item.FullName $childIndent $Sb
        }
    }
}

$sbTree = [System.Text.StringBuilder]::new()
[void]$sbTree.AppendLine("ROOT: $rootPath")
Write-Tree $rootPath "" $sbTree
$sbTree.ToString() | Out-File $treeFile -Encoding UTF8
Write-Host " Done." -ForegroundColor Green


# ==============================================================================
# 5. GENERATE 2/3: TEXT DUMP (source_dump.txt)
# ==============================================================================
Write-Host "[3/4] Creating Linear Text Dump..." 
$dumpFile = Join-Path $snapshotDir "source_dump.txt"
$sw = [System.IO.StreamWriter]::new($dumpFile)

$sw.WriteLine("PROJECT SOURCE DUMP: $timestamp")
$sw.WriteLine("ROOT: $rootPath")
$sw.WriteLine("NOTE: Binary files, lock files, and files > $MaxFileSizeMB MB are summarized.")
$sw.WriteLine("================================================================================")
$sw.WriteLine("")

$processedCount = 0
$skippedCount = 0

foreach ($file in $filesToProcess) {
    $processedCount++
    if ($processedCount % 50 -eq 0) {
        Write-Progress -Activity "Writing text dump" -Status "$processedCount / $totalFiles files processed" -PercentComplete (($processedCount / $totalFiles) * 100)
    }

    $relPath = $file.FullName.Replace($rootPath, "").TrimStart('\')
    $skipReason = Should-SkipTextContent $file

    $sw.WriteLine("---------- FILE: $relPath ----------")

    if ($skipReason) {
        $sw.WriteLine("[SKIPPED CONTENT: $skipReason]")
        $skippedCount++
    } else {
        try {
            # Read as text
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
    $sw.WriteLine("") # Spacer
}
$sw.Close()
Write-Progress -Activity "Writing text dump" -Completed
Write-Host "      -> Processed $processedCount files ($skippedCount skipped due to rules)." -ForegroundColor Green


# ==============================================================================
# 6. GENERATE 3/3: DEPENDENCIES (dependencies_report.txt)
# ==============================================================================
Write-Host "[4/4] Creating Dependency Report..." -NoNewline
$reportFile = Join-Path $snapshotDir "dependencies_report.txt"
$dependencies = [System.Collections.Generic.List[string]]::new()
$dependencyFiles = @()

# Discover Dependency Files
$dependencyFiles += $filesToProcess | Where-Object { 
    $_.Name -eq "packages.config" -or 
    $_.Name -eq "global.json" -or 
    $_.Name -eq "package.json" -or
    $_.Extension -eq ".csproj" -or
    $_.Extension -eq ".fsproj" -or
    $_.Extension -eq ".vbproj"
}

# Process Dependencies
foreach ($file in $dependencyFiles) {
    $relPath = $file.FullName.Replace($rootPath, '').TrimStart('\')
    [void]$dependencies.Add("--- FILE: $relPath ---")
    
    try {
        $content = Get-Content $file.FullName | Out-String
        
        if ($file.Extension -match "proj" -or $file.Name -eq "packages.config") {
            # XML/Project files
            $xmlContent = [xml]$content
            
            # .csproj - PackageReference (modern)
            $xmlContent.Project.ItemGroup | ForEach-Object {
                $_.PackageReference | ForEach-Object {
                    $version = $_.Version
                    if (-not $version) {
                         $match = [regex]::Match($_.Include, 'Version=([\d\.]+)')
                         if ($match.Success) { $version = $match.Groups[1].Value }
                    }
                    $includeName = $_.Include.Split(',')[0].Trim()
                    [void]$dependencies.Add("PackageReference: $includeName = $version")
                }
            }

            # packages.config (old-school)
            $xmlContent.packages.package | ForEach-Object {
                [void]$dependencies.Add("Package: $($_.id) = $($_.version)")
            }

        } elseif ($file.Name -eq "global.json") {
            # global.json
            $jsonContent = $content | ConvertFrom-Json
            $sdkVersion = $jsonContent.sdk.version
            if ($sdkVersion) {
                [void]$dependencies.Add("DotNetSDK: $sdkVersion")
            }
        } elseif ($file.Name -eq "package.json") {
            # package.json
            $jsonContent = $content | ConvertFrom-Json
            @("dependencies", "devDependencies", "peerDependencies") | ForEach-Object {
                $type = $_
                $deps = $jsonContent.$type
                if ($deps) {
                    $deps.psobject.properties | ForEach-Object {
                        [void]$dependencies.Add("$type/$($_.Name): $($_.Value)")
                    }
                }
            }
        }

    } catch {
        [void]$dependencies.Add("[ERROR READING OR PARSING FILE: $($_.Exception.Message)]")
    }
}
$dependencies | Out-File $reportFile -Encoding UTF8
Write-Host " Done." -ForegroundColor Green

Write-Host "`n------------------------------------------"
Write-Host " SUCCESS! ALL 3 ARTIFACTS GENERATED." -ForegroundColor Cyan
Write-Host " Folder: $snapshotDir"
Write-Host " 1. project_tree.txt"
Write-Host " 2. source_dump.txt"
Write-Host " 3. dependencies_report.txt"
Write-Host "------------------------------------------"