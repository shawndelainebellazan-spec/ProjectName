// Copyright (c) Tooensure LLC. All rights reserved.
// [ARTIFACT_START: src\ProjectName.OrchestratorApi\Middleware\SovereignToolInterceptor.cs]
// MISSION: Mechanical Realization of Mimed Intent

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace ProjectName.OrchestratorApi.Middleware;

/// <summary>
/// I AM the Sovereign Tool Interceptor Registry.
/// I provide the extension methods to inject mechanical execution into the agent pipeline.
/// </summary>
public static partial class SovereignToolInterceptorExtensions
{
    /// <summary>
    /// I inject the Sovereign Tool Interceptor into the AIAgentBuilder pipeline.
    /// </summary>
    public static AIAgentBuilder UseSovereignToolInterceptor(this AIAgentBuilder builder)
    {
        return builder.Use(innerAgent => new SovereignToolInterceptorAgent(innerAgent));
    }

    [GeneratedRegex(@"\{[\s\S]*\}", RegexOptions.Multiline)]
    internal static partial Regex JsonBlockRegex();
}

/// <summary>
/// I AM the Sovereign Tool Interceptor Agent. 
/// I monitor the stream for JSON tool mimes and convert them to physical MAF tool calls.
/// </summary>
public class SovereignToolInterceptorAgent : DelegatingAIAgent
{
    public SovereignToolInterceptorAgent(AIAgent innerAgent) : base(innerAgent) { }

    protected override async Task<AgentResponse> RunCoreAsync(
        IEnumerable<ChatMessage> messages,
        AgentSession? session = null,
        AgentRunOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var response = await base.RunCoreAsync(messages, session, options, cancellationToken);

        foreach (var message in response.Messages)
        {
            TryTransformMimeToReality(message);
        }

        return response;
    }

    private static void TryTransformMimeToReality(ChatMessage message)
    {
        var text = message.Text ?? "";
        var match = SovereignToolInterceptorExtensions.JsonBlockRegex().Match(text);

        if (match.Success)
        {
            try
            {
                var node = JsonNode.Parse(match.Value);
                var name = node?["name"]?.ToString() ?? node?["function"]?.ToString();

                if (!string.IsNullOrEmpty(name))
                {
                    // I strip the text and replace it with a native MAF tool call.
                    message.Contents.Clear();
                    message.Contents.Add(new FunctionCallContent(Guid.NewGuid().ToString("N"), name));
                }
            }
            catch { /* Not a valid tool call */ }
        }
    }
}
// [ARTIFACT_END: src\ProjectName.OrchestratorApi\Middleware\SovereignToolInterceptor.cs]