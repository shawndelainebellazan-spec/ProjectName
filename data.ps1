# TARGET: The specific MAF DevUI project
$TargetDir = "C:\Users\org.tooensure\source\repos\shawndelainebellazan-spec\agent-framework\dotnet\src\Microsoft.Agents.AI.DevUI"
$OutputFile = "C:\Users\org.tooensure\Desktop\AIAgentCompany\ProjectName\knowledge\seeds\maf-devui-seed.txt"

Write-Host "🌱 Extracting DevUI Seed..." -ForegroundColor Cyan

$sb = [System.Text.StringBuilder]::new()
[void]$sb.AppendLine("I AM the DevUI Source Code. I contain the ground truth of the MAF visualization engine.")

Get-ChildItem -Path $TargetDir -Recurse -File | Where-Object { $_.Extension -match "cs|csproj|md" -and $_.FullName -notmatch "bin|obj" } | ForEach-Object {
    [void]$sb.AppendLine("`n---------- FILE: $($_.Name) ----------")
    [void]$sb.AppendLine((Get-Content $_.FullName -Raw))
}

$sb.ToString() | Out-File $OutputFile -Encoding UTF8
Write-Host "✅ Seed Created: $OutputFile" -ForegroundColor Green