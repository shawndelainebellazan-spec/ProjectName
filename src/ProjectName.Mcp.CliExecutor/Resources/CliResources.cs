using System.ComponentModel;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using ProjectName.Mcp.CliExecutor.Configuration;

namespace ProjectName.Mcp.CliExecutor.Resources;

/// <summary>
/// I AM the CLI Resource provider. I provide the "Senses" to inspect the execution environment.
/// </summary>
[McpServerResourceType]
public class CliResources
{
    private readonly CliConfig _config;

    public CliResources(CliConfig config) => _config = config;

    /// <summary>
    /// Returns the current path and sandbox configuration.
    /// </summary>
    [McpServerResource(Name = "GetCliInfo", UriTemplate = "cli://system/info")]
    [Description("Get information about the CLI sandbox and environment.")]
    public Task<ResourceContents> GetCliInfo()
    {
        var info = $"Sandbox Root: {_config.BaseDirectory}\nTimeout: {_config.TimeoutSeconds}s\nOS: {Environment.OSVersion}";

        return Task.FromResult<ResourceContents>(new TextResourceContents
        {
            Uri = "cli://system/info",
            Text = info,
            MimeType = "text/plain"
        });
    }
}