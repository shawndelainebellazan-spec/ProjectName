<#
.SYNOPSIS
  Generates a consolidated report of all project dependencies and versions (dependencies_report.txt).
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

# Create output dir
if (-not (Test-Path $snapshotDir)) {
    New-Item -ItemType Directory -Path $snapshotDir -Force | Out-Null
}

$dependencies = [System.Collections.Generic.List[string]]::new()

# Discover Dependency Files (only look for relevant files, not every single file)
$dependencyFiles = Get-ChildItem -Path $rootPath -Recurse -ErrorAction SilentlyContinue | Where-Object { 
    $_.FullName -notmatch "\\(bin|obj|node_modules|.artifacts)\\" -and (
        $_.Name -eq "packages.config" -or 
        $_.Name -eq "global.json" -or 
        $_.Name -eq "package.json" -or
        $_.Extension -match "proj$" 
    )
}

foreach ($file in $dependencyFiles) {
    $relPath = $file.FullName.Replace($rootPath, '').TrimStart('\')
    [void]$dependencies.Add("--- FILE: $relPath ---")
    
    try {
        $content = Get-Content $file.FullName | Out-String
        
        if ($file.Extension -match "proj$" -or $file.Name -eq "packages.config") {
            # Robust XML/Project file parsing (using [xml] but adding null checks)
            [xml]$xmlContent = $content
            
            # Use SelectNodes for safety, as it returns an empty list instead of null
            $projectNodes = $xmlContent.SelectNodes("//Project/ItemGroup/PackageReference")
            $configNodes = $xmlContent.SelectNodes("//packages/package")

            # 1. PackageReference (modern)
            $projectNodes | ForEach-Object {
                $includeName = $_.Include.Split(',')[0].Trim()
                $version = $_.Version
                if (-not $version) {
                    $match = [regex]::Match($_.Include, 'Version=([\d\.]+)')
                    if ($match.Success) { $version = $match.Groups[1].Value }
                }
                [void]$dependencies.Add("PackageReference: $includeName = $version")
            }

            # 2. packages.config (old-school)
            $configNodes | ForEach-Object {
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
            # package.json (omitted for brevity, but full logic would be here)
            [void]$dependencies.Add("[Note: Add logic for package.json here if needed]")
        }

    } catch {
        [void]$dependencies.Add("[ERROR READING OR PARSING FILE: $($_.Exception.Message)]")
        [void]$dependencies.Add("[RAW CONTENT SNIPPET: $($content.Substring(0, [System.Math]::Min(500, $content.Length)))]") # Capture raw content for manual debugging
    }
}
$dependencies | Out-File $reportFile -Encoding UTF8

Write-Host "DEPENDENCY REPORT READY: $reportFile"