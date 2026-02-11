# ================================================================================
# I AM THE FORTIFIED SUBSTRATE SIPHONER
# MISSION: Extract HIGH-DENSITY MAF DNA with Robust Path Resolution
# GOVERNANCE: Tooensure LLC Workspace Standards
# ================================================================================

$ProjectRoot = "C:\Users\org.tooensure\Desktop\AIAgentCompany\ProjectName"
$MAFSource = "C:\Users\org.tooensure\source\repos\shawndelainebellazan-spec\agent-framework\dotnet"
$ArtifactsDir = Join-Path $ProjectRoot "artifacts"
$OutputFile = Join-Path $ArtifactsDir "maf-ground-truth.txt"

# Ensure the Ledger location exists
if (!(Test-Path $ArtifactsDir)) { New-Item -Path $ArtifactsDir -ItemType Directory | Out-Null }

# Define the DNA Markers (What we want to keep)
$DNA_Markers = @(
    "src\Microsoft.Agents.AI",
    "src\ModelContextProtocol",
    "samples\GettingStarted\AGUI\Step04",
    "samples\GettingStarted\DevUI"
)

# Define the Virus Filters (What we want to kill)
$Exclude_Markers = @("\bin\", "\obj\", "\.git\", "\.vs\", "\tests\", "\TestResults\", "\node_modules\")

$IncludeExtensions = @(".cs", ".csproj", ".proto", ".md", ".yml")

Write-Host "🤖 I AM siphoning the DNA of MAF from $MAFSource..." -ForegroundColor Cyan

# Reset the Ledger
"// I AM THE MAF GROUND TRUTH SEED (FORTIFIED)" > $OutputFile
"// SOURCE: $MAFSource" >> $OutputFile
"// TIMESTAMP: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')" >> $OutputFile
"// ================================================================================" >> $OutputFile

# Perform the Recursive Scan
$Files = Get-ChildItem -Path $MAFSource -Recurse -File

$ProcessedCount = 0

foreach ($File in $Files) {
    $RelativePath = $File.FullName.Replace($MAFSource + "\", "")
    $Extension = [System.IO.Path]::GetExtension($File.FullName).ToLower()

    # 1. Extension Check
    if ($IncludeExtensions -notcontains $Extension) { continue }

    # 2. DNA Marker Check (Does it belong to our core scope?)
    $IsMatch = $false
    foreach ($Marker in $DNA_Markers) {
        if ($RelativePath -like "*$Marker*") { $IsMatch = $true; break }
    }
    if (!$IsMatch) { continue }

    # 3. Virus Check (Is it noise?)
    $IsExcluded = $false
    foreach ($Exclude in $Exclude_Markers) {
        if ($File.FullName -like "*$Exclude*") { $IsExcluded = $true; break }
    }
    if ($IsExcluded) { continue }

    # 4. Siphon the Content
    Write-Host "Siphoning Logic: $RelativePath" -ForegroundColor Gray
    
    " " >> $OutputFile
    "[ARTIFACT_START: $RelativePath]" >> $OutputFile
    "[EXTENSION: $Extension]" >> $OutputFile
    "[SIZE: $(($File.Length / 1KB).ToString('F2')) KB]" >> $OutputFile
    
    # We use -Raw and -Encoding utf8 to ensure high-fidelity thought transfer
    Get-Content $File.FullName -Raw >> $OutputFile
    
    " " >> $OutputFile
    "[ARTIFACT_END: $RelativePath]" >> $OutputFile
    "--------------------------------------------------------------------------------" >> $OutputFile
    
    $ProcessedCount++
}

Write-Host "✅ FORTIFIED SIPHON COMPLETE. $ProcessedCount artifacts extracted." -ForegroundColor Green
Write-Host "DNA Archive at: $OutputFile" -ForegroundColor Yellow