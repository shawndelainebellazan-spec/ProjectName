using ModelContextProtocol.AspNetCore;
using ProjectName.Mcp.WebSearch.Configuration;
using ProjectName.Mcp.WebSearch.Tools;
using ProjectName.Mcp.WebSearch.Resources;
using ProjectName.Mcp.WebSearch.Prompts;
using ProjectName.ServiceDefaults;

/// <summary>
/// I AM the Entry Point for the WebSearch MCP Server.
/// I provide the eyes and research instincts for the Sovereign Agent system.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// 1. Centralized Nervous System
builder.AddServiceDefaults();

// 2. Configuration & HTTP Client
builder.Services.AddSingleton<WebSearchConfig>();
builder.Services.AddHttpClient();

// 3. Register the 3-Pillar MCP Server
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<WebSearchTools>()
    .WithResources<WebSearchResources>()
    .WithPrompts<WebSearchPrompts>();

var app = builder.Build();

// 4. Map the endpoint
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM THE WEBSEARCH MCP. VISION AND RESEARCH PILLARS ARE ACTIVE.");

await app.RunAsync();