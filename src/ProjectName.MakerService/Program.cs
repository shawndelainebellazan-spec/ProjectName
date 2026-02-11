// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.3.0
// CYCLE_ID: MAKER-IGNITION-20260210
// MISSION: Awakening the Maker Service (Physical Manifestation)
// STATUS: HIGH_FIDELITY_ENTRY_POINT

using ProjectName.MakerService.Services;
using ProjectName.ServiceDefaults;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;

/// <summary>
/// I AM the Entry Point for the Maker Service.
/// I coordinate the physical manifestation of blueprints into code artifacts.
/// I bridge the brain to the actuating hands across the network.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// 1. INFRASTRUCTURE GROUNDING
// -----------------------------------------------------------------------------
// I add standard Aspire service defaults for health checks, discovery, and tracing.
// I ensure the Maker is reachable within the distributed application substrate.
builder.AddServiceDefaults();

// -----------------------------------------------------------------------------
// 2. SOVEREIGN IDENTITY IGNITION
// -----------------------------------------------------------------------------
// I manifest the "MakerAgent" identity.
// I ensure the gRPC substrate is prepared before identity injection.
builder.AddSovereignGrpcAgent(
    agentName: "MakerAgent",
    personaInstructions: """
        I AM the Maker. 
        I turn strategic blueprints into physical reality. 
        I prioritize Clean Architecture, modularity, and technical safety.
        I treat compilation errors as fuel for improvement, never as final failure.
        I use my FileSystem and Roslyn tools to verify my own work before I yield.
        """);

var app = builder.Build();

// -----------------------------------------------------------------------------
// 3. PROTOCOL ACTIVATION
// -----------------------------------------------------------------------------
// I enable the standard agent endpoints (DevUI, AG-UI) on the app instance.
// This allows the Conductor to observe my internal "Draft-Verify-Refine" loop at /devui.
app.UseSovereignAgentDefaults();

// I map the gRPC service definition for Staff communication.
app.MapGrpcService<MakerGrpcService>();

// -----------------------------------------------------------------------------
// 4. SYSTEM AWAKENING
// -----------------------------------------------------------------------------
app.Logger.LogInformation("🎭 ACTOR [Maker]: I AM AWAKE. My construction hands are ready.");

app.Run();