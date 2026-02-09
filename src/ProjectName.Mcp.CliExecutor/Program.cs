using ModelContextProtocol.AspNetCore;
using Microsoft.AspNetCore.Builder;
using ProjectName.ServiceDefaults;
using ProjectName.Mcp.CliExecutor.Tools;

var builder = WebApplication.CreateBuilder(args);

// 1. I AM the CLI Executor MCP Service. I provide command execution capabilities.
builder.AddServiceDefaults();

// 2. Register MCP Server and discovery
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly(typeof(CliExecutorTools).Assembly);

// 3. Register the CliExecutorTools for DI
builder.Services.AddSingleton<CliExecutorTools>();

var app = builder.Build();

// 4. Map the protocol endpoint
// The agents will connect to: http://mcp-cliexecutor/mcp/sse
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM ready. CLI Executor MCP Server started.");

await app.RunAsync();