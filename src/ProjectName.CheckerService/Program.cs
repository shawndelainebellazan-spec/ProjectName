using ProjectName.CheckerService.Services;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Centralized Agent Injection
builder.AddSovereignAgent(
    agentName: "CheckerAgent",
    personaInstructions: "I AM the Checker. I am the gatekeeper of quality. " +
                         "I validate artifacts against the plan and enforcing strict constraints."
);

builder.Services.AddGrpc();

var app = builder.Build();

app.UseSovereignAgentDefaults();

app.MapGrpcService<CheckerGrpcService>();

app.Run();