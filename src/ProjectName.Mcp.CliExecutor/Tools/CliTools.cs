using System.ComponentModel;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using ProjectName.Mcp.CliExecutor.Configuration;

namespace ProjectName.Mcp.CliExecutor.Tools;

/// <summary>
/// I AM the CLI Toolset. I provide the physical ability to run processes and build code.
/// </summary>
[McpServerToolType]
public class CliTools
{
    private readonly ILogger<CliTools> _logger;
    private readonly CliConfig _config;

    public CliTools(ILogger<CliTools> logger, CliConfig config)
    {
        _logger = logger;
        _config = config;
    }

    /// <summary>
    /// Executes a shell command and returns a structured JSON result.
    /// </summary>
    [McpServerTool(Name = "Execute")]
    [Description("Execute a shell command (e.g., dotnet build) in the project root.")]
    public async Task<string> Execute(
        [System.ComponentModel.Description("Command to run")] string command,
        [System.ComponentModel.Description("Arguments for the command")] string arguments = "")
    {
        if (!_config.IsCommandAllowed(command))
        {
            return $"[ERROR] Command '{command}' is not in the security allow-list.";
        }

        _logger.LogInformation("Executing: {Cmd} {Args}", command, arguments);

        var startInfo = new ProcessStartInfo
        {
            FileName = command,
            Arguments = arguments,
            WorkingDirectory = _config.BaseDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = startInfo };
        var stdout = new System.Text.StringBuilder();
        var stderr = new System.Text.StringBuilder();

        process.OutputDataReceived += (s, e) => { if (e.Data != null) stdout.AppendLine(e.Data); };
        process.ErrorDataReceived += (s, e) => { if (e.Data != null) stderr.AppendLine(e.Data); };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        var completed = await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(_config.TimeoutSeconds))
            .ContinueWith(t => t.IsCompletedSuccessfully);

        var result = new
        {
            ExitCode = process.ExitCode,
            Output = stdout.ToString(),
            Error = stderr.ToString(),
            TimedOut = !completed
        };

        return JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
    }

    /// <summary>
    /// Specifically triggers a dotnet build.
    /// </summary>
    [McpServerTool(Name = "DotnetBuild")]
    [Description("Helper to run 'dotnet build' on the project.")]
    public Task<string> DotnetBuild() => Execute("dotnet", "build");
}