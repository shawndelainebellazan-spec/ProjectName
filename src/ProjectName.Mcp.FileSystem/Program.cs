using ModelContextProtocol.AspNetCore;
using Microsoft.AspNetCore.Builder;
using ProjectName.ServiceDefaults;
using ProjectName.Mcp.FileSystem.Tools;

var builder = WebApplication.CreateBuilder(args);

// 1. I AM the FileSystem MCP Service. I provide the physical hands.
builder.AddServiceDefaults();

// 2. Register MCP Server and discovery
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly(typeof(FileSystemTools).Assembly);

// 3. Register the FileSystemTools for DI
builder.Services.AddSingleton<FileSystemTools>();

var app = builder.Build();

// 4. Map the protocol endpoint
// The agents will connect to: http://mcp-filesystem/mcp/sse
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM ready. FileSystem MCP Server started.");

await app.RunAsync();