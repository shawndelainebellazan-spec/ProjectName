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
