// Copyright (c) Tooensure LLC. All rights reserved.
// [ARTIFACT_START: src\ProjectName.OrchestratorApi\Middleware\DevUiStateMiddleware.cs]
// MISSION: State Visualization

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ProjectName.OrchestratorApi.Middleware;

/// <summary>
/// I AM the DevUI State Registry.
/// </summary>
public static class DevUiStateExtensions
{
    /// <summary>
    /// I inject the state-aware sidebar decorator into the pipeline.
    /// </summary>
    public static AIAgentBuilder UseDevUiStateSidebar(this AIAgentBuilder builder)
    {
        return builder.Use(innerAgent => new DevUiStateAgent(innerAgent));
    }
}

/// <summary>
/// I AM the DevUI State Agent. I pipe internal state metadata to the DevUI.
/// </summary>
public class DevUiStateAgent : DelegatingAIAgent
{
    public DevUiStateAgent(AIAgent innerAgent) : base(innerAgent) { }
    // Pass-through implementation for now; can be extended for custom state metadata.
}
// [ARTIFACT_END: src\ProjectName.OrchestratorApi\Middleware\DevUiStateMiddleware.cs]