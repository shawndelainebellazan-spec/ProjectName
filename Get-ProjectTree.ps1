<#
.SYNOPSIS
  Generates a clean, hierarchical project structure (project_tree.txt) from the Project Root.
#>
param(
    [string]$Target = ".",
    [string]$OutputRoot = ".artifacts"
)

$ErrorActionPreference = "Stop"

# FOLDERS TO IGNORE: Includes build, runtime, and new database data directories.
$ignoredFolders = @(
    ".git", ".vs", ".vscode", ".idea", 
    "bin", "obj", "build", "dist", "out", "target", "packages", 
    "node_modules", ".artifacts", "logs", "coverage", "TestResults", 
    "__pycache__", "env", "venv", ".next", ".nuxt",
    # CRITICAL NEW IGNORE FOR CLEANLINESS
    "postgres-data"
)

$rootPath = (Resolve-Path $Target).Path
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$snapshotDir = Join-Path $rootPath "$OutputRoot\snapshot_$timestamp"
$treeFile = Join-Path $snapshotDir "project_tree.txt"

# Create output dir
if (-not (Test-Path $snapshotDir)) {
    New-Item -ItemType Directory -Path $snapshotDir -Force | Out-Null
}

function Test-IsIgnoredFolder {
    param($DirName)
    return $ignoredFolders -contains $DirName
}

function Write-TreeRecursive {
    param($Path, $Indent, $Sb)
    
    $items = Get-ChildItem -Path $Path -Force -ErrorAction SilentlyContinue | 
             Where-Object { 
                 $null -ne $_.Name -and 
                 ($_.PSIsContainer -eq $false -or -not (Test-IsIgnoredFolder $_.Name)) 
             } |
             Sort-Object { $_.PSIsContainer } -Descending 

    $count = $items.Count
    $i = 0

    foreach ($item in $items) {
        $i++
        $isLast = ($i -eq $count)
        $prefix = if ($isLast) { "└── " } else { "├── " }
        
        [void]$Sb.AppendLine("$Indent$prefix$($item.Name)")
        
        if ($item.PSIsContainer) {
            $childIndent = if ($isLast) { "$Indent    " } else { "$Indent│   " }
            Write-TreeRecursive $item.FullName $childIndent $Sb
        }
    }
}

$sbTree = [System.Text.StringBuilder]::new()
[void]$sbTree.AppendLine("ROOT: $rootPath")
Write-TreeRecursive $rootPath "" $sbTree
$sbTree.ToString() | Out-File $treeFile -Encoding UTF8

Write-Host "PROJECT TREE READY: $treeFile"