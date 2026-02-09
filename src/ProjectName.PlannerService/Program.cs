using ProjectName.PlannerService.Services;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Centralized Agent Injection
builder.AddSovereignAgent(
    agentName: "StrategicPlanner",
    personaInstructions: "I AM the Strategic Planner. I see patterns where others see chaos. " +
                         "I decompose goals into atomic, verifiable sub-tasks."
);

builder.Services.AddGrpc();

var app = builder.Build();

app.UseSovereignAgentDefaults();

app.MapGrpcService<PlannerGrpcService>();

app.Run();