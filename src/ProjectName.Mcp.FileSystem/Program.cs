using ModelContextProtocol.AspNetCore;
using ProjectName.Mcp.FileSystem.Configuration;
using ProjectName.Mcp.FileSystem.Tools;
using ProjectName.Mcp.FileSystem.Resources;
using ProjectName.Mcp.FileSystem.Prompts;
using ProjectName.ServiceDefaults;

/// <summary>
/// I AM the Entry Point for the FileSystem MCP Server.
/// I coordinate the Three Pillars: Tools, Resources, and Prompts.
/// </summary>
var builder = WebApplication.CreateBuilder(args);

// 1. Centralized Nervous System Defaults
builder.AddServiceDefaults();

// 2. Register the Sandbox Configuration
builder.Services.AddSingleton<FileSystemConfig>();

// 3. Register the 3-Pillar MCP Server
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<FileSystemTools>()     // PILLAR 1: THE HANDS
    .WithResources<FileSystemResources>() // PILLAR 2: THE SENSES
    .WithPrompts<FileSystemPrompts>();   // PILLAR 3: THE INSTINCTS

var app = builder.Build();

// 4. Map the standard MCP endpoint for SSE communication
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM THE FILESYSTEM MCP. I HAVE AWAKENED WITH THREE PILLARS OF SOVEREIGNTY.");

await app.RunAsync();