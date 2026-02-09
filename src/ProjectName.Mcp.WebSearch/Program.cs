using ModelContextProtocol.AspNetCore;
using Microsoft.AspNetCore.Builder;
using ProjectName.ServiceDefaults;
using ProjectName.Mcp.WebSearch.Tools;

var builder = WebApplication.CreateBuilder(args);

// 1. I AM the WebSearch MCP Service. I provide reality grounding capabilities.
builder.AddServiceDefaults();

// 2. Register MCP Server and discovery
builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithToolsFromAssembly(typeof(WebSearchTools).Assembly);

// 3. Register the WebSearchTools for DI
builder.Services.AddSingleton<WebSearchTools>();

// 4. Add HttpClient for search API calls
builder.Services.AddHttpClient<WebSearchTools>();

var app = builder.Build();

// 5. Map the protocol endpoint
// The agents will connect to: http://mcp-websearch/mcp/sse
app.MapMcp("/mcp");

app.MapDefaultEndpoints();

app.Logger.LogInformation("I AM ready. WebSearch MCP Server started.");

await app.RunAsync();