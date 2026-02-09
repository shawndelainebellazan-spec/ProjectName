using ModelContextProtocol.AspNetCore;
using Microsoft.AspNetCore.Builder;
using ProjectName.ServiceDefaults;
using ProjectName.Mcp.Cecil.Tools;

var builder = WebApplication.CreateBuilder(args);

// 1. I AM the Cecil MCP Service. I provide IL manipulation and assembly editing capabilities.
builder.AddServiceDefaults();

// 2. Register MCP Server and discovery
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly(typeof(CecilTools).Assembly);

// 3. Register the CecilTools for DI
builder.Services.AddSingleton<CecilTools>();

var app = builder.Build();

// 4. Map the protocol endpoint
// The agents will connect to: http://mcp-cecil/mcp/sse
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM ready. Cecil MCP Server started.");

await app.RunAsync();