<#
.SYNOPSIS
  Generates a professional, two-pass dependency report that correctly resolves 
  Central Package Management (CPM) versions defined in Directory.Build.props.
#>
param(
    [string]$Target = ".",
    [string]$OutputRoot = ".artifacts"
)

$ErrorActionPreference = "Stop"

$rootPath = (Resolve-Path $Target).Path
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$snapshotDir = Join-Path $rootPath "$OutputRoot\snapshot_$timestamp"
$reportFile = Join-Path $snapshotDir "dependencies_report.txt"

# Ensure output directory exists (using the latest snapshot time)
if (-not (Test-Path $snapshotDir)) {
    Write-Host "[SETUP] Creating output directory: $snapshotDir"
    New-Item -ItemType Directory -Path $snapshotDir -Force | Out-Null
}

$dependencies = [System.Collections.Generic.List[string]]::new()
$versionMatrix = @{}
$propsFilePath = Join-Path $rootPath "Directory.Build.props"

Write-Host "`n==========================================" -ForegroundColor Cyan
Write-Host "   DEPENDENCY MATRIX RESOLVER (TWO-PASS)" -ForegroundColor Cyan
Write-Host "==========================================`n"

# ==============================================================================
# PASS 1: BUILD VERSION MATRIX FROM Directory.Build.props
# ==============================================================================
Write-Host "[PASS 1/2] Building Central Version Matrix from Directory.Build.props..." -NoNewline

if (Test-Path $propsFilePath) {
    try {
        [xml]$propsContent = Get-Content $propsFilePath -Raw
        
        # Select all PackageVersion items
        $propsContent.SelectNodes("//PackageVersion") | ForEach-Object {
            $packageName = $_.Include
            $packageVersion = $_.Version
            if ($packageName -and $packageVersion) {
                $versionMatrix[$packageName] = $packageVersion
            }
        }
        Write-Host " Found $($versionMatrix.Count) central versions." -ForegroundColor Green
    } catch {
        Write-Host " FAILED. Error: $($_.Exception.Message)" -ForegroundColor Red
        [void]$dependencies.Add("[ERROR IN PASS 1: Failed to parse Directory.Build.props XML.]")
    }
} else {
    Write-Host " Skipped. File not found: Directory.Build.props" -ForegroundColor Yellow
}

# ==============================================================================
# PASS 2: SCAN PROJECTS AND RESOLVE VERSIONS
# ==============================================================================
Write-Host "[PASS 2/2] Scanning Projects and Resolving Versions..." -NoNewline

$projectFiles = Get-ChildItem -Path $rootPath -Recurse -Filter "*.csproj" -ErrorAction SilentlyContinue | Where-Object { 
    $_.FullName -notmatch "\\(bin|obj|.artifacts)\\" 
}
Write-Host " Found $($projectFiles.Count) project files." -ForegroundColor Green

foreach ($file in $projectFiles) {
    $relPath = $file.FullName.Replace($rootPath, '').TrimStart('\')
    [void]$dependencies.Add("--- FILE: $relPath ---")
    
    try {
        $content = Get-Content $file.FullName -Raw
        [xml]$xmlContent = $content
        
        $packageReferences = $xmlContent.SelectNodes("//Project/ItemGroup/PackageReference")
        
        $packageReferences | ForEach-Object {
            $includeName = $_.Include.Split(',')[0].Trim()
            $version = $_.Version # Check for inline version first (non-CPM style)
            
            if (-not $version -and $versionMatrix.ContainsKey($includeName)) {
                # Fallback to the CPM matrix
                $version = $versionMatrix[$includeName]
            }

            # Handle case where the package reference is a project reference in disguise (old/bad practice)
            if ($includeName -ne $file.BaseName) {
                [void]$dependencies.Add("PackageReference: $includeName = $($version -replace '\s+', '')")
            }
        }

    } catch {
        [void]$dependencies.Add("[ERROR READING OR PARSING FILE: $($_.Exception.Message)]")
    }
}

# Add the central version matrix to the end for completeness
[void]$dependencies.Add("================================================================================")
[void]$dependencies.Add("CENTRAL PACKAGE VERSION MATRIX (From Directory.Build.props)")
$versionMatrix.Keys | Sort-Object | ForEach-Object {
    [void]$dependencies.Add("PackageVersion: $_ = $($versionMatrix[$_])")
}
[void]$dependencies.Add("================================================================================")


# Final Write
$dependencies | Out-File $reportFile -Encoding UTF8
Write-Host " DEPENDENCY MATRIX READY: $reportFile" -ForegroundColor Cyan