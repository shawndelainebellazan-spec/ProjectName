using ModelContextProtocol.AspNetCore;
using Microsoft.AspNetCore.Builder;
using ProjectName.ServiceDefaults;
using ProjectName.Mcp.Reflection.Tools;

var builder = WebApplication.CreateBuilder(args);

// 1. I AM the Reflection MCP Service. I provide .NET assembly introspection capabilities.
builder.AddServiceDefaults();

// 2. Register MCP Server and discovery
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly(typeof(ReflectionTools).Assembly);

// 3. Register the ReflectionTools for DI
builder.Services.AddSingleton<ReflectionTools>();

var app = builder.Build();

// 4. Map the protocol endpoint
// The agents will connect to: http://mcp-reflection/mcp/sse
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM ready. Reflection MCP Server started.");

await app.RunAsync();