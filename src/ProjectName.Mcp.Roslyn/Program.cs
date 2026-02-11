using ModelContextProtocol.AspNetCore;
using ProjectName.Mcp.Roslyn.Tools;
using ProjectName.Mcp.Roslyn.Resources;
using ProjectName.Mcp.Roslyn.Prompts;
using ProjectName.Mcp.Roslyn.Configuration;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// 1. Service Discovery & Telemetry
builder.AddServiceDefaults();

// 2. Configuration & Roslyn Workspace setup
builder.Services.AddSingleton<RoslynConfig>();

// 3. Register the 3 Pillars
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<RoslynTools>()
    .WithResources<RoslynResources>()
    .WithPrompts<RoslynPrompts>();

var app = builder.Build();

// 4. Map MCP Route
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM THE ROSLYN MCP. THE SYNTAX ARCHITECT IS WATCHING.");

await app.RunAsync();