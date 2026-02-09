// ==============================================================================
// CYCLE_ID: PMCRO-BUILD-FIX-20260209
// PURPOSE: Fixed Orchestrator Program.cs - Removed duplicate Swagger configuration
// COPYRIGHT: Tooensure LLC - Proprietary and Confidential
// ==============================================================================
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using ProjectName.Contracts;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// ==============================================================================
// SERVICE REGISTRATION
// ==============================================================================

// 1. Add Service Defaults (includes telemetry, health checks, service discovery)
builder.AddServiceDefaults();

// 2. Register gRPC Clients for all PMCR-O agents
builder.Services.AddGrpcClient<PlannerAgent.PlannerAgentClient>(o =>
    o.Address = new Uri("http://plannerservice"));

builder.Services.AddGrpcClient<MakerAgent.MakerAgentClient>(o =>
    o.Address = new Uri("http://makerservice"));

builder.Services.AddGrpcClient<CheckerAgent.CheckerAgentClient>(o =>
    o.Address = new Uri("http://checkerservice"));

builder.Services.AddGrpcClient<ReflectorAgent.ReflectorAgentClient>(o =>
    o.Address = new Uri("http://reflectorservice"));

// 3. Register Meta-Orchestrator Sovereign Agent Identity
// This handles AI agent configuration, DevUI, and OpenAPI documentation
builder.AddSovereignAgent(
    agentName: "MetaOrchestrator",
    personaInstructions: @"I AM the Meta-Orchestrator. I conduct the symphony of PMCR-O agents.

MY RESPONSIBILITIES:
- Initiate and manage the cognitive cycle
- Route information between Planner, Maker, Checker, and Reflector
- Enforce iteration limits and make strategic decisions
- Decide when to ITERATE, ACCEPT, PIVOT, or COMPLETE

MY DECISION FRAMEWORK:
- ITERATE: When validation fails but root cause is addressable
- ACCEPT: When validation passes and goals are met
- PIVOT: When fundamental approach needs to change
- COMPLETE: When max iterations reached or critical failure

I maintain the cognitive trail and ensure auditability of all decisions."
);

// 4. Register Controllers for REST API endpoints
builder.Services.AddControllers();

// NOTE: AddSovereignAgent already configures Swagger/OpenAPI via AddOpenApiDocumentation
// DO NOT add AddSwaggerGen here to avoid duplicate "v1" document registration

// ==============================================================================
// APPLICATION PIPELINE
// ==============================================================================

var app = builder.Build();

// 5. Use Sovereign Agent Defaults
// This maps: DevUI, OpenAPI endpoints, health checks, and telemetry
app.UseSovereignAgentDefaults();

// 6. Configure Swagger UI (AddSovereignAgent already registered the document)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PMCR-O Meta-Orchestrator API v1");
        c.RoutePrefix = "swagger"; // Access at /swagger
    });
}

// 7. Map REST API Controllers (OrchestrationController, etc.)
app.MapControllers();

// 8. Map AGUI Chat Interface for direct interaction with Meta-Orchestrator
var orchestratorAgent = app.Services.GetRequiredService<AIAgent>();
app.MapAGUI("/chat", orchestratorAgent);

// ==============================================================================
// STARTUP LOGGING
// ==============================================================================

app.Logger.LogInformation("🎭 I AM the Meta-Orchestrator. Ready to conduct the PMCR-O symphony.");
app.Logger.LogInformation("📡 API Documentation: /swagger");
app.Logger.LogInformation("💬 Chat Interface: /chat");
app.Logger.LogInformation("🔍 DevUI X-Ray: /devui (Development only)");
app.Logger.LogInformation("❤️  Health Check: /health");

app.Run();