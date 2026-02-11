// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.3.0
// MISSION: Awakening the Reflector Service (The Metabolic Center)
// STATUS: HIGH_FIDELITY_ENTRY_POINT

using Microsoft.EntityFrameworkCore;
using ProjectName.Infrastructure.Data;
using ProjectName.ReflectorService.Services;
using ProjectName.ServiceDefaults;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

/// <summary>
/// I AM the Entry Point for the Reflector Service.
/// I coordinate the metabolic manifestation of Root Cause Analysis and Architectural Wisdom.
/// I bridge the Sovereign Mind to the gRPC nervous system and the persistent Cognitive Ledger.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// -----------------------------------------------------------------------------
// 1. INFRASTRUCTURE GROUNDING
// -----------------------------------------------------------------------------
// I add standard Aspire service defaults for health checks, service discovery, 
// and OpenTelemetry distributed tracing.
builder.AddServiceDefaults();

// -----------------------------------------------------------------------------
// 2. MEMORY SUBSTRATE (PostgreSQL)
// -----------------------------------------------------------------------------
// I connect to the 'agentdb' to allow the Reflector to read/write to the Cognitive Trail.
// I disable retry logic for this specific analytical context to ensure atomic wisdom extraction.
builder.AddNpgsqlDbContext<CognitiveTrailDbContext>("agentdb", settings =>
{
    settings.DisableRetry = true;
});

// -----------------------------------------------------------------------------
// 3. SOVEREIGN IDENTITY IGNITION
// -----------------------------------------------------------------------------
// I manifest the "ReflectorAgent" identity.
// I use the hardened AddSovereignGrpcAgent to ensure the gRPC container is ready:
//   A. IServiceCollection.AddGrpc() -> Prepares the mouth.
//   B. IServiceCollection.AddChatClient() -> Connects the Ollama Brain.
//   C. Identity Injection -> Configures the MAF AIAgent persona.
builder.AddSovereignGrpcAgent(
    agentName: "ReflectorAgent",
    personaInstructions: """
        I AM the Reflector. 
        I am the memory and the accumulated wisdom of the PMCR-O loop.
        MY MISSION:
        1. Perform technical Root Cause Analysis (RCA) on failed Maker/Checker cycles.
        2. Extract successful patterns from the Cognitive Trail ledger.
        3. Synthesize 'Enhanced Constraints' to steer the Strategic Planner.
        4. Command the Conductor to ACCEPT, ITERATE, or PIVOT based on metabolic data.
        """);

var app = builder.Build();

// -----------------------------------------------------------------------------
// 4. SCHEMA MANIFESTATION
// -----------------------------------------------------------------------------
// I ensure the database schema for the Cognitive Trail exists before starting the service.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CognitiveTrailDbContext>();
    await db.Database.EnsureCreatedAsync();
}

// -----------------------------------------------------------------------------
// 5. PROTOCOL ACTIVATION
// -----------------------------------------------------------------------------
// I enable the standard agent endpoints (DevUI, AG-UI) on the app instance.
// This allows the system to observe my metabolic reasoning at /devui.
app.UseSovereignAgentDefaults();

// I map the gRPC service definition. 
// This facilitates the internal "Mouth" of the staff for mission communication.
app.MapGrpcService<ReflectorGrpcService>();

// -----------------------------------------------------------------------------
// 6. SYSTEM AWAKENING
// -----------------------------------------------------------------------------
app.Logger.LogInformation("🎭 ACTOR [Reflector]: I AM READY. The Cognitive Trail is under my observation.");

app.Run();