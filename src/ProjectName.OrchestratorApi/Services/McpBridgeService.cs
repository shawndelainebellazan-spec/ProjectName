// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.2.0
// MISSION: Bridging Native MCP Senses to the MAF Substrate
// STATUS: HIGH_FIDELITY_SENSORY_CONTROLLER

#pragma warning disable MEAI001 // Suppression: HostedMcpServerTool is required for MAF-Native integration.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectName.OrchestratorApi.Services;

/// <summary>
/// I AM the MAF-MCP Bridge Service. 
/// I transform Native MCP Server endpoints into MAF-compliant AIFunctions.
/// I act as the "Nervous System" connector, allowing agents to "Sense" and "Act" 
/// through remote pillars of sovereignty.
/// </summary>
/// <remarks>
/// <strong>MY ARCHITECTURAL LAWS:</strong>
/// 1. <strong>NATIVE BRIDGING:</strong> I MUST use <see cref="HostedMcpServerTool"/> to satisfy the MAF Ground Truth.
/// 2. <strong>SOVEREIGNTY:</strong> I enforce the <see cref="HostedMcpServerToolApprovalMode.AlwaysRequire"/> 
/// constraint to ensure the Human Source remains the ultimate authority for tool execution.
/// 3. <strong>IDENTIFICATION:</strong> I provide descriptive metadata so the Conductor understands the purpose of its Hands.
/// </remarks>
public class McpBridgeService
{
    private readonly ILogger<McpBridgeService> _logger;

    /// <summary>
    /// I initialize the bridge to facilitate sensory manifestation.
    /// </summary>
    /// <param name="logger">The telemetry provider for recording sensory connections.</param>
    public McpBridgeService(ILogger<McpBridgeService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// <strong>Sensory Manifestation.</strong>
    /// <br/>
    /// I create a MAF-integrated tool definition for a remote native MCP server.
    /// </summary>
    /// <param name="serverName">The logical name of the server (e.g., "FileSystem", "Roslyn").</param>
    /// <param name="endpointUrl">The base URL of the native MCP server (SSE endpoint).</param>
    /// <returns>A collection of AITools ready for identity injection into an AIAgent.</returns>
    /// <remarks>
    /// This method is synchronous to ensure perfect alignment with .NET Dependency Injection 
    /// registration patterns, preventing race conditions during Conductor ignition.
    /// </remarks>
    public IEnumerable<AITool> CreateIntegratedTool(string serverName, string endpointUrl)
    {
        _logger.LogInformation("I AM bridging Native MCP Server: {Server} at {Url}.", serverName, endpointUrl);

        // [MAF GROUND TRUTH] 
        // I utilize the HostedMcpServerTool. This is the native MAF mechanism 
        // for consuming standard MCP servers over the SSE (Server-Sent Events) transport.
        // This eliminates the need for custom gRPC or REST wrappers for tool execution.
        var hostedMcpTool = new HostedMcpServerTool(serverName, endpointUrl)
        {
            // I provide a clear technical description for the Brain's prompt context.
            // This helps the LLM decide which "Hand" to use for a specific step.
            ServerDescription = $"I AM the MAF-Integrated connection to the {serverName} pillar. " +
                                $"I provide high-fidelity {serverName} capabilities to the Sovereign Staff.",

            // [NORTH FACE STARS CONSTRAINT]
            // I enforce human-in-the-loop validation for all external tool executions.
            // This ensures that an agent cannot write to the file system or execute 
            // CLI commands without explicit Source verification.
            ApprovalMode = HostedMcpServerToolApprovalMode.AlwaysRequire
        };

        // I yield the tool as a collection to allow for future multi-tool sensory expansion.
        return new List<AITool> { hostedMcpTool };
    }
}