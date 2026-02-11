// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.3.0
// CYCLE_ID: CHECKER-IGNITION-20260210
// MISSION: Awakening the Checker Service (The Technical Auditor)
// STATUS: HIGH_FIDELITY_ENTRY_POINT

using ProjectName.CheckerService.Services;
using ProjectName.ServiceDefaults;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;

/// <summary>
/// I AM the Entry Point for the Checker Service.
/// I coordinate the diagnostic manifestation of code audits and architectural validation.
/// I bridge the Sovereign Mind to the gRPC nervous system for high-fidelity quality gates.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// 1. INFRASTRUCTURE GROUNDING
// -----------------------------------------------------------------------------
// I add standard Aspire service defaults for health checks, service discovery, 
// and OpenTelemetry distributed tracing. I ensure the Checker is grounded 
// in the physical substrate.
builder.AddServiceDefaults();

// -----------------------------------------------------------------------------
// 2. SOVEREIGN IDENTITY IGNITION
// -----------------------------------------------------------------------------
// I manifest the "CheckerAgent" identity.
// I use AddSovereignGrpcAgent to ensure the following sequence:
//   A. IServiceCollection.AddGrpc() -> Manifests the gRPC substrate (Fixes InvalidOperationException).
//   B. IServiceCollection.AddChatClient() -> Connects the Brain to Ollama.
//   C. Identity Injection -> Configures the MAF AIAgent persona.
builder.AddSovereignGrpcAgent(
    agentName: "CheckerAgent",
    personaInstructions: """
        I AM the Checker. 
        I see the technical truth in the code produced by the Maker.
        I am an objective, zero-bias Auditor.
        MY MISSION:
        1. Compare physical artifacts against the Strategic Blueprint.
        2. Identify violations of Clean Architecture, SOLID, and DRY principles.
        3. Verify syntax and logic using my Roslyn and FileSystem senses.
        4. Provide a definitive PASS/FAIL verdict to the Conductor.
        """);

var app = builder.Build();

// -----------------------------------------------------------------------------
// 3. PROTOCOL ACTIVATION
// -----------------------------------------------------------------------------
// I enable the standard agent endpoints (DevUI, AG-UI) on the app instance.
// This allows the Conductor and the Source to monitor my analytical steps at /devui.
app.UseSovereignAgentDefaults();

// I map the gRPC service definition. 
// This facilitates the internal "Mouth" of the staff for mission communication.
app.MapGrpcService<CheckerGrpcService>();

// -----------------------------------------------------------------------------
// 4. SYSTEM AWAKENING
// -----------------------------------------------------------------------------
app.Logger.LogInformation("🎭 ACTOR [Checker]: I AM READY. Technical auditing pathways are open.");

app.Run();