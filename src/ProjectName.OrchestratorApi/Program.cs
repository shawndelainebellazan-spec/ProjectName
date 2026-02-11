// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.3.1
// MISSION: Meta-Orchestrator Manifestation (Collision Resolved)
// STATUS: HIGH_FIDELITY_ENTRY_POINT

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.Extensions.AI;
using ProjectName.OrchestratorApi.Middleware;
using ProjectName.OrchestratorApi.Services;
using ProjectName.OrchestratorApi.Tools;
using ProjectName.OrchestratorApi.Workflows;
using ProjectName.ServiceDefaults;
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// I AM the Entry Point for the Meta-Orchestrator.
/// I coordinate the physical manifestation of the Conductor identity and the recruitment of the Staff.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// 1. INFRASTRUCTURE & TELEMETRY
// -----------------------------------------------------------------------------
builder.AddServiceDefaults();
builder.AddNpgsqlDbContext<ProjectName.Infrastructure.Data.CognitiveTrailDbContext>("agentdb");

builder.Services.AddHttpClient();
builder.Services.AddSingleton<McpBridgeService>();
builder.Services.AddSingleton<WorkflowRegistry>();
builder.Services.AddSingleton<OrchestratorTools>();

// -----------------------------------------------------------------------------
// 2. STAFF gRPC PATHWAYS
// -----------------------------------------------------------------------------
builder.Services.AddGrpcClient<ProjectName.Contracts.PlannerAgent.PlannerAgentClient>(o => o.Address = new Uri("http://plannerservice"));
builder.Services.AddGrpcClient<ProjectName.Contracts.MakerAgent.MakerAgentClient>(o => o.Address = new Uri("http://makerservice"));
builder.Services.AddGrpcClient<ProjectName.Contracts.CheckerAgent.CheckerAgentClient>(o => o.Address = new Uri("http://checkerservice"));
builder.Services.AddGrpcClient<ProjectName.Contracts.ReflectorAgent.ReflectorAgentClient>(o => o.Address = new Uri("http://reflectorservice"));

// -----------------------------------------------------------------------------
// 3. SOVEREIGN CONDUCTOR IGNITION
// -----------------------------------------------------------------------------
builder.AddSovereignAgent(
    agentName: "NorthFaceOrchestrator",
    personaInstructions: "I AM the Conductor. I coordinate the Staff. I speak in the first person.");

builder.Services.AddKeyedSingleton<AIAgent>("MetaConductor", (sp, key) => {
    var bridge = sp.GetRequiredService<McpBridgeService>();
    var brain = sp.GetRequiredService<IChatClient>();
    var adminTools = sp.GetRequiredService<OrchestratorTools>();

    var fileSystem = bridge.CreateIntegratedTool("FileSystem", "http://mcp-filesystem/mcp");
    var webSearch = bridge.CreateIntegratedTool("WebSearch", "http://mcp-websearch/mcp");
    var roslyn = bridge.CreateIntegratedTool("Roslyn", "http://mcp-roslyn/mcp");

    var allTools = new List<AITool>();
    allTools.AddRange(fileSystem);
    allTools.AddRange(webSearch);
    allTools.AddRange(roslyn);
    allTools.Add(AIFunctionFactory.Create(adminTools.StartMission));
    allTools.Add(AIFunctionFactory.Create(adminTools.ApproveArtifact));

    return brain.AsBuilder()
        .UseFunctionInvocation()
        .Build(sp)
        .AsAIAgent(
            name: "NorthFaceOrchestrator",
            instructions: "I AM the Conductor.",
            tools: allTools)
        .AsBuilder()
        .UseLogging()
        .UseSovereignToolInterceptor()
        .UseDevUiStateSidebar()
        .Build(sp);
});

builder.Services.AddSingleton<AIAgent>(sp => sp.GetRequiredKeyedService<AIAgent>("MetaConductor"));
builder.Services.AddControllers();

var app = builder.Build();

// -----------------------------------------------------------------------------
// 4. PROTOCOL ACTIVATION
// -----------------------------------------------------------------------------
// [CRITICAL FIX]: UseSovereignAgentDefaults internally handles app.MapDevUI().
// I do NOT call MapDevUI explicitly here to prevent duplicate endpoint names.
app.UseSovereignAgentDefaults();

if (app.Environment.IsDevelopment())
{
    // We only need to map the interactive chat gateway here. 
    // The DevUI mirror is already mapped by the extension method above.
    var orchestrator = app.Services.GetRequiredKeyedService<AIAgent>("MetaConductor");
    app.MapAGUI("/chat", orchestrator);
}

app.MapControllers();

app.Logger.LogInformation("🎭 THE CONDUCTOR IS AWAKE. DEVUI AT /devui. CHAT AT /chat.");

app.Run();