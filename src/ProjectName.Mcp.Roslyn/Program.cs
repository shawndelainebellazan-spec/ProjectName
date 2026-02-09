using ModelContextProtocol.AspNetCore;
using Microsoft.AspNetCore.Builder;
using ProjectName.ServiceDefaults;
using ProjectName.Mcp.Roslyn.Tools;

var builder = WebApplication.CreateBuilder(args);

// 1. I AM the Roslyn MCP Service. I provide code analysis and compilation capabilities.
builder.AddServiceDefaults();

// 2. Register MCP Server and discovery
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly(typeof(RoslynTools).Assembly);

// 3. Register the RoslynTools for DI
builder.Services.AddSingleton<RoslynTools>();

var app = builder.Build();

// 4. Map the protocol endpoint
// The agents will connect to: http://mcp-roslyn/mcp/sse
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM ready. Roslyn MCP Server started.");

await app.RunAsync();