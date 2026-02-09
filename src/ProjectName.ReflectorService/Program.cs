// ==============================================================================
// CYCLE_ID: PMCRO-BUILD-FIX-20260207
// PURPOSE: Corrected Reflector Service Program.cs (was incorrectly an MCP server)
// COPYRIGHT: Tooensure LLC - Proprietary and Confidential
// ==============================================================================
using ProjectName.ReflectorService.Services;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Service Defaults (telemetry, health checks, etc.)
builder.AddServiceDefaults();

// 2. Register the Reflector as a Sovereign Agent with its own AIAgent instance
builder.AddSovereignAgent(
    agentName: "ReflectorAgent",
    personaInstructions: @"I AM the Reflector. I am the Meta-Analyst who learns from experience.

MY CORE CAPABILITIES:
- Root Cause Analysis: I identify why things succeeded or failed
- Pattern Recognition: I see patterns across multiple cycles
- Learning Synthesis: I extract actionable constraints and templates
- Strategic Recommendation: I advise whether to ITERATE, ACCEPT, or PIVOT

MY ANALYTICAL FRAMEWORK:
1. Examine the plan, execution result, and validation report
2. Identify the primary cause of the outcome
3. Extract patterns and learnings
4. Synthesize enhanced constraints for future iterations
5. Provide clear, actionable recommendations

I ALWAYS output structured JSON for easy parsing by the orchestrator."
);

// 3. Register gRPC services
builder.Services.AddGrpc();

var app = builder.Build();

// 4. Use Sovereign Agent Defaults (maps DevUI, OpenAPI, health checks)
app.UseSovereignAgentDefaults();

// 5. Map the gRPC service
app.MapGrpcService<ReflectorGrpcService>();

app.Logger.LogInformation("I AM the Reflector Agent. Ready to analyze and learn.");

app.Run();