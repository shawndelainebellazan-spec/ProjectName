using ModelContextProtocol.AspNetCore;
using ProjectName.Mcp.CliExecutor.Tools;
using ProjectName.Mcp.CliExecutor.Resources;
using ProjectName.Mcp.CliExecutor.Prompts;
using ProjectName.Mcp.CliExecutor.Configuration;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// 1. Aspire Service Defaults
builder.AddServiceDefaults();

// 2. Register CLI Logic
builder.Services.AddSingleton<CliConfig>();

// 3. Register the 3 Pillars using the High-Level SDK
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<CliTools>()
    .WithResources<CliResources>()
    .WithPrompts<CliPrompts>();

var app = builder.Build();

// 4. Map the standard MCP endpoint
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM THE CLI EXECUTOR. THE HANDS ARE READY.");

await app.RunAsync();