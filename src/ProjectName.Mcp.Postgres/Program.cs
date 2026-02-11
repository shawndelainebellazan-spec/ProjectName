using ModelContextProtocol.AspNetCore;
using ProjectName.Mcp.Postgres.Configuration;
using ProjectName.Mcp.Postgres.Tools;
using ProjectName.Mcp.Postgres.Resources;
using ProjectName.Mcp.Postgres.Prompts;
using ProjectName.ServiceDefaults;

/// <summary>
/// I AM the Entry Point for the Postgres MCP Server.
/// I provide the persistent memory interface for the Sovereign Agent system.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// 1. Centralized Nervous System
builder.AddServiceDefaults();

// 2. Configuration
builder.Services.AddSingleton<PostgresConfig>();

// 3. Register the 3-Pillar MCP Server
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<PostgresTools>()
    .WithResources<PostgresResources>()
    .WithPrompts<PostgresPrompts>();

var app = builder.Build();

// 4. Map the endpoint
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM THE POSTGRES MCP. DATABASE SENSES AND TOOLS ARE ACTIVE.");

await app.RunAsync();