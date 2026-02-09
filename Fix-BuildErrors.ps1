# ==============================================================================
# CYCLE_ID: PMCRO-BUILD-FIX-20260207-V2
# PURPOSE: Updated Build Remediation - MakerGrpcService + CognitiveFrame fixes
# COPYRIGHT: Tooensure LLC - Proprietary and Confidential
# ==============================================================================

<#
.SYNOPSIS
    Automated remediation script for ProjectName build failures (Updated)
.DESCRIPTION
    This script fixes two critical errors:
    1. CS1739 in MakerGrpcService.cs - RunAsync API usage
    2. CS0117 & CS9035 in CognitiveFrame.cs - Missing FrameId and invalid SeedIntent property
.NOTES
    Run this from the solution root: C:\Users\org.tooensure\Desktop\AIAgentCompany\ProjectName
#>

param(
    [Parameter(Mandatory=$false)]
    [string]$SolutionRoot = "C:\Users\org.tooensure\Desktop\AIAgentCompany\ProjectName"
)

$ErrorActionPreference = "Stop"

Write-Host "=========================================" -ForegroundColor Cyan
Write-Host "PMCR-O BUILD REMEDIATION SCRIPT v2" -ForegroundColor Cyan
Write-Host "Cycle ID: PMCRO-BUILD-FIX-20260207-V2" -ForegroundColor Cyan
Write-Host "=========================================" -ForegroundColor Cyan
Write-Host ""

# Verify solution root exists
if (-not (Test-Path $SolutionRoot)) {
    Write-Error "Solution root not found: $SolutionRoot"
    exit 1
}

Set-Location $SolutionRoot

# Step 1: Backup original files
Write-Host "[STEP 1/7] Backing up original files..." -ForegroundColor Yellow
$timestamp = Get-Date -Format 'yyyyMMdd-HHmmss'

$filesToFix = @(
    @{
        Original = "src\ProjectName.MakerService\Services\MakerGrpcService.cs"
        Backup = "src\ProjectName.MakerService\Services\MakerGrpcService.cs.backup-$timestamp"
    },
    @{
        Original = "src\ProjectName.Domain\ValueObjects\CognitiveFrame.cs"
        Backup = "src\ProjectName.Domain\ValueObjects\CognitiveFrame.cs.backup-$timestamp"
    }
)

foreach ($file in $filesToFix) {
    if (Test-Path $file.Original) {
        Copy-Item $file.Original $file.Backup
        Write-Host "  ✓ Backed up: $($file.Original)" -ForegroundColor Green
    } else {
        Write-Warning "  File not found, skipping: $($file.Original)"
    }
}

# Step 2: Apply MakerGrpcService fix
Write-Host "[STEP 2/7] Applying MakerGrpcService.cs fix..." -ForegroundColor Yellow

$makerServiceFix = @'
// ==============================================================================
// CYCLE_ID: PMCRO-BUILD-FIX-20260207
// PURPOSE: Corrected Maker gRPC Service - Fixed RunAsync tools parameter
// COPYRIGHT: Tooensure LLC - Proprietary and Confidential
// ==============================================================================
using Grpc.Core;
using ProjectName.Contracts;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ProjectName.MakerService.Services
{
    /// <summary>
    /// I AM the Maker Service. I receive plans and execute them using available MCP Tools.
    /// </summary>
    public class MakerGrpcService : MakerAgent.MakerAgentBase
    {
        private readonly AIAgent _agent;
        private readonly IEnumerable<AITool> _tools;

        public MakerGrpcService(AIAgent agent, IEnumerable<AITool> tools)
        {
            _agent = agent;
            _tools = tools;
        }

        public override async Task<MakerResponse> ExecuteTask(MakerRequest request, ServerCallContext context)
        {
            // The Maker's logic is to read the plan and decide which tool to use
            var plan = request.PlanJson;

            // CORRECTED: Pass tools via ChatOptions wrapped in ChatClientAgentRunOptions
            var chatOptions = new ChatOptions
            {
                Tools = _tools.ToList()
            };

            var agentRunOptions = new ChatClientAgentRunOptions(chatOptions);

            // This is the core logic: The agent uses the plan and its tools to act
            var response = await _agent.RunAsync(
                $"Execute the following plan: {plan}",
                options: agentRunOptions);

            // The Maker's output is the result of the tool call (the artifact)
            return new MakerResponse
            {
                ArtifactData = response.Text
            };
        }
    }
}
'@

Set-Content -Path "src\ProjectName.MakerService\Services\MakerGrpcService.cs" -Value $makerServiceFix -Encoding UTF8
Write-Host "  ✓ MakerGrpcService.cs fix applied" -ForegroundColor Green

# Step 3: Apply CognitiveFrame fix
Write-Host "[STEP 3/7] Applying CognitiveFrame.cs fix..." -ForegroundColor Yellow

$cognitiveFrameFix = @'
// ==============================================================================
// CYCLE_ID: PMCRO-DOMAIN-FIX-20260207
// PURPOSE: Corrected CognitiveFrame - Fixed required property initialization
// COPYRIGHT: Tooensure LLC - Proprietary and Confidential
// ==============================================================================
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ProjectName.Domain.ValueObjects;

public sealed record CognitiveFrame
{
    [JsonPropertyName("frame_id")]
    public required string FrameId { get; init; }

    [JsonPropertyName("cycle_id")]
    public required string CycleId { get; init; }

    [JsonPropertyName("identity")]
    public required AgentIdentity Identity { get; init; }

    [JsonPropertyName("context")]
    public required ExecutionContext Context { get; init; }

    [JsonPropertyName("working_memory")]
    public required WorkingMemory WorkingMemory { get; init; }

    [JsonPropertyName("metadata")]
    public required FrameMetadata Metadata { get; init; }

    public static CognitiveFrame Create(
        string agentName,
        string agentRole,
        string agentDomain,
        string coreDirective,
        string cycleId,
        Dictionary<string, object>? initialState = null)
    {
        return new CognitiveFrame
        {
            FrameId = Guid.NewGuid().ToString(),
            CycleId = cycleId,
            Identity = new AgentIdentity
            {
                AgentName = agentName,
                AgentRole = agentRole,
                AgentDomain = agentDomain,
                CoreDirective = coreDirective,
                IdentityStatement = $"I AM {agentName}, {agentRole}. {coreDirective}"
            },
            Context = new ExecutionContext
            {
                CurrentPhase = "initialization",
                IterationNumber = 0,
                StartedAt = DateTimeOffset.UtcNow,
                TokenBudgetRemaining = 50000,
                ExecutionMode = "standard",
                MaxIterations = 3
            },
            WorkingMemory = new WorkingMemory
            {
                CurrentGoal = string.Empty,
                ActiveConstraints = new List<string>(),
                AvailableTools = new List<string>(),
                IntermediateResults = new Dictionary<string, object>(),
                ContextState = initialState ?? new Dictionary<string, object>()
            },
            Metadata = new FrameMetadata
            {
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = "system",
                Version = "1.0.0",
                FrameType = "cognitive_frame",
                Tags = new List<string>()
            }
        };
    }

    public CognitiveFrame WithUpdatedContext(Func<ExecutionContext, ExecutionContext> updateFunc)
    {
        return this with { Context = updateFunc(Context) };
    }

    public CognitiveFrame WithUpdatedMemory(Func<WorkingMemory, WorkingMemory> updateFunc)
    {
        return this with { WorkingMemory = updateFunc(WorkingMemory) };
    }

    public CognitiveFrame ConsumeTokens(int tokensUsed)
    {
        var newBudget = Math.Max(0, Context.TokenBudgetRemaining - tokensUsed);
        return WithUpdatedContext(c => c with
        {
            TokenBudgetRemaining = newBudget,
            TotalTokensUsed = c.TotalTokensUsed + tokensUsed
        });
    }

    public bool IsValid(out List<string> validationErrors)
    {
        validationErrors = new List<string>();
        if (string.IsNullOrWhiteSpace(FrameId)) validationErrors.Add("FrameId is required");
        return validationErrors.Count == 0;
    }

    public string ToJson()
    {
        return JsonSerializer.Serialize(this, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        });
    }

    /// <summary>
    /// Factory method to create a CognitiveFrame from a seed intent
    /// </summary>
    /// <param name="intent">The initial goal or intention for this frame</param>
    /// <param name="cycleId">The unique cycle identifier</param>
    /// <returns>A new CognitiveFrame initialized with seed values</returns>
    public static CognitiveFrame FromSeed(string intent, string cycleId)
    {
        return new CognitiveFrame
        {
            // FIX #1: Added required FrameId property
            FrameId = Guid.NewGuid().ToString(),
            CycleId = cycleId,
            Identity = new AgentIdentity
            {
                AgentName = "System",
                AgentRole = "Factory",
                AgentDomain = "Core",
                CoreDirective = "Bootstrap",
                IdentityStatement = "I AM The System"
            },
            Context = new ExecutionContext
            {
                CurrentPhase = "PLANNING",
                IterationNumber = 1,
                StartedAt = DateTimeOffset.UtcNow,
                TokenBudgetRemaining = 50000,
                ExecutionMode = "STANDARD",
                MaxIterations = 3
            },
            WorkingMemory = new WorkingMemory
            {
                CurrentGoal = intent,
                ActiveConstraints = new List<string>(),
                AvailableTools = new List<string>(),
                IntermediateResults = new Dictionary<string, object>(),
                ContextState = new Dictionary<string, object>()
            },
            Metadata = new FrameMetadata
            {
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = "SYSTEM",
                Version = "1.0",
                FrameType = "SEED",
                Tags = new List<string>()
            }
            // FIX #2: Removed invalid SeedIntent property assignment
            // The intent is now stored in WorkingMemory.CurrentGoal
        };
    }
}
'@

Set-Content -Path "src\ProjectName.Domain\ValueObjects\CognitiveFrame.cs" -Value $cognitiveFrameFix -Encoding UTF8
Write-Host "  ✓ CognitiveFrame.cs fix applied" -ForegroundColor Green

# Step 4: Clean solution
Write-Host "[STEP 4/7] Cleaning solution..." -ForegroundColor Yellow
& dotnet clean --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "  ✓ Solution cleaned" -ForegroundColor Green
} else {
    Write-Warning "  Clean completed with warnings"
}

# Step 5: Restore packages
Write-Host "[STEP 5/7] Restoring NuGet packages..." -ForegroundColor Yellow
& dotnet restore --verbosity quiet
if ($LASTEXITCODE -eq 0) {
    Write-Host "  ✓ Packages restored" -ForegroundColor Green
} else {
    Write-Error "  ✗ Package restore failed"
    exit 1
}

# Step 6: Build in dependency order
Write-Host "[STEP 6/7] Building projects in dependency order..." -ForegroundColor Yellow

$buildOrder = @(
    "src\ProjectName.Domain\ProjectName.Domain.csproj",
    "src\ProjectName.Application\ProjectName.Application.csproj",
    "src\ProjectName.Infrastructure\ProjectName.Infrastructure.csproj",
    "src\ProjectName.Contracts\ProjectName.Contracts.csproj",
    "src\ProjectName.ServiceDefaults\ProjectName.ServiceDefaults.csproj",
    "src\ProjectName.PlannerService\ProjectName.PlannerService.csproj",
    "src\ProjectName.MakerService\ProjectName.MakerService.csproj",
    "src\ProjectName.CheckerService\ProjectName.CheckerService.csproj",
    "src\ProjectName.ReflectorService\ProjectName.ReflectorService.csproj",
    "src\ProjectName.OrchestratorApi\ProjectName.OrchestratorApi.csproj"
)

$buildSuccessful = $true
$failedProject = $null

foreach ($project in $buildOrder) {
    $projectName = [System.IO.Path]::GetFileNameWithoutExtension($project)
    Write-Host "  Building $projectName..." -ForegroundColor Gray
    
    & dotnet build $project --no-incremental --verbosity minimal 2>&1 | Out-Null
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "    ✓ $projectName built successfully" -ForegroundColor Green
    } else {
        Write-Host "    ✗ $projectName build failed" -ForegroundColor Red
        $buildSuccessful = $false
        $failedProject = $projectName
        break
    }
}

# Step 7: Final validation
Write-Host "[STEP 7/7] Running final validation build..." -ForegroundColor Yellow
& dotnet build --no-incremental --verbosity minimal

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "=========================================" -ForegroundColor Green
    Write-Host "REMEDIATION COMPLETE - SUCCESS" -ForegroundColor Green
    Write-Host "=========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Summary of fixes applied:" -ForegroundColor Cyan
    Write-Host "  • CS1739 fixed: MakerGrpcService.cs RunAsync API corrected" -ForegroundColor White
    Write-Host "  • CS0117 fixed: CognitiveFrame.SeedIntent reference removed" -ForegroundColor White
    Write-Host "  • CS9035 fixed: CognitiveFrame.FrameId property initialized" -ForegroundColor White
    Write-Host "  • All dependency chain errors resolved" -ForegroundColor White
    Write-Host "  • Solution is now in buildable state" -ForegroundColor White
    Write-Host ""
    Write-Host "Backups created with timestamp: $timestamp" -ForegroundColor Gray
} else {
    Write-Host ""
    Write-Host "=========================================" -ForegroundColor Red
    Write-Host "REMEDIATION INCOMPLETE" -ForegroundColor Red
    Write-Host "=========================================" -ForegroundColor Red
    Write-Host ""
    if ($failedProject) {
        Write-Host "Build failed at project: $failedProject" -ForegroundColor Yellow
    }
    Write-Host "Please review build output for remaining errors." -ForegroundColor Yellow
    Write-Host "Backups available with timestamp: $timestamp" -ForegroundColor Gray
    exit 1
}