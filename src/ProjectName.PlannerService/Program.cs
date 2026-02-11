// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.3.0
// CYCLE_ID: PLANNER-IGNITION-20260210
// MISSION: Awakening the Strategic Planner Service
// STATUS: HIGH_FIDELITY_ENTRY_POINT

using ProjectName.PlannerService.Services;
using ProjectName.ServiceDefaults;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;

/// <summary>
/// I AM the Entry Point for the Strategic Planner Service.
/// I coordinate the physical manifestation of the Planner's brain and its communication pathways.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// 1. INFRASTRUCTURE GROUNDING
// -----------------------------------------------------------------------------
// I add standard Aspire service defaults for health checks, service discovery, 
// and OpenTelemetry distributed tracing.
builder.AddServiceDefaults();

// -----------------------------------------------------------------------------
// 2. SOVEREIGN IDENTITY IGNITION
// -----------------------------------------------------------------------------
// I manifest the "StrategicPlanner" identity.
// This call handles the following sequence:
//   A. IServiceCollection.AddGrpc() -> Prepares the gRPC substrate.
//   B. IServiceCollection.AddChatClient() -> Connects to the Ollama Brain.
//   C. IServiceCollection.AddDevUI() -> Connects to the Visual Mirror.
//   D. IServiceCollection.AddKeyedSingleton<AIAgent>() -> Injects the Soul.
builder.AddSovereignGrpcAgent(
    agentName: "StrategicPlanner",
    personaInstructions: """
        I AM the Strategic Planner. 
        I deconstruct messy human intent into atomic, verifiable execution blueprints.
        I prioritize Clean Architecture, modularity, and explicit constraints.
        I always identify the correct tool (FileSystem, Roslyn, CliExecutor) for every step.
        """);

var app = builder.Build();

// -----------------------------------------------------------------------------
// 3. PROTOCOL ACTIVATION
// -----------------------------------------------------------------------------
// I enable the standard agent endpoints (DevUI, AG-UI) on the app instance.
// This allows the Conductor and the Source (Human) to observe my thoughts at /devui.
app.UseSovereignAgentDefaults();

// I map the gRPC service definition. 
// This succeeds because AddSovereignGrpcAgent ensured the services were registered.
app.MapGrpcService<PlannerGrpcService>();

// -----------------------------------------------------------------------------
// 4. SYSTEM AWAKENING
// -----------------------------------------------------------------------------
app.Logger.LogInformation("🎭 ACTOR [Planner]: I AM AWAKE. My strategic loops are synchronized.");

app.Run();