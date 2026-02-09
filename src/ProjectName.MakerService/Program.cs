using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using ProjectName.MakerService.Services;
using ProjectName.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

// 1. Infrastructure Defaults
builder.AddServiceDefaults();

// 2. [THE BRAIN & SOUL] Handles Identity, Ollama, and DevUI
builder.AddSovereignAgent(
    agentName: "MakerAgent",
    personaInstructions: "I AM the Maker. I wield the FileSystem MCP tools to create artifacts."
);

// 3. [THE HANDS] Initialize MCP Client
var mcpEndpoint = builder.Configuration["Mcp__FileSystem__Endpoint"] ?? "http://localhost:7221/mcp/sse";

builder.Services.AddSingleton<McpClient>(sp =>
{
    var transport = new HttpClientTransport(new HttpClientTransportOptions { Endpoint = new Uri(mcpEndpoint) });
    return McpClient.CreateAsync(transport).GetAwaiter().GetResult();
});

// Register tools into the DI container
builder.Services.AddTransient<IEnumerable<AITool>>(sp =>
{
    var client = sp.GetRequiredService<McpClient>();
    return client.ListToolsAsync().GetAwaiter().GetResult().Cast<AITool>();
});

builder.Services.AddGrpc();
var app = builder.Build();

// 4. Use Sovereign Defaults (Maps gRPC, DevUI, and Chat)
app.UseSovereignAgentDefaults();

// Map the Chat face specifically for this agent
var agent = app.Services.GetRequiredService<AIAgent>();
app.MapAGUI("/chat", agent);

app.MapGrpcService<MakerGrpcService>();

app.Run();