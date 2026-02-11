using ModelContextProtocol.AspNetCore;
using ProjectName.Mcp.Reflection.Tools;
using ProjectName.Mcp.Reflection.Resources;
using ProjectName.Mcp.Reflection.Prompts;
using ProjectName.Mcp.Reflection.Configuration;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// 1. Service Discovery & Telemetry
builder.AddServiceDefaults();

// 2. Register Reflection Sandbox Configuration
builder.Services.AddSingleton<ReflectionConfig>();

// 3. Register the 3 Pillars using the High-Level SDK
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<ReflectionTools>()
    .WithResources<ReflectionResources>()
    .WithPrompts<ReflectionPrompts>();

var app = builder.Build();

// 4. Map the standard MCP endpoint
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM THE REFLECTION MCP. METADATA IS VISION.");

await app.RunAsync();