using ModelContextProtocol.AspNetCore;
using ProjectName.Mcp.Cecil.Tools;
using ProjectName.Mcp.Cecil.Resources;
using ProjectName.Mcp.Cecil.Prompts;
using ProjectName.Mcp.Cecil.Configuration;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// 1. Service Discovery & Telemetry
builder.AddServiceDefaults();

// 2. Configuration for Sandbox Security
builder.Services.AddSingleton<CecilConfig>();

// 3. Register the 3 Pillars of Cecil
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<CecilTools>()
    .WithResources<CecilResources>()
    .WithPrompts<CecilPrompts>();

var app = builder.Build();

// 4. Map MCP Route
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM THE CECIL MCP. THE BYTECODE OBSERVER IS ACTIVE.");

await app.RunAsync();