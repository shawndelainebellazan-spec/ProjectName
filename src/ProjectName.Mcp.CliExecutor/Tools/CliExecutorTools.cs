using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace ProjectName.Mcp.CliExecutor.Tools;

/// <summary>
/// I AM the CLI Executor Toolset. I provide the Maker Agent with hands to execute commands and build projects.
/// </summary>
[McpServerToolType]
public class CliExecutorTools
{
    private readonly ILogger<CliExecutorTools> _logger;
    private readonly string _baseDirectory;
    private readonly int _commandTimeoutSeconds;
    private readonly HashSet<string> _allowedCommands;

    public CliExecutorTools(ILogger<CliExecutorTools> logger, IConfiguration configuration)
    {
        _logger = logger;
        _baseDirectory = configuration["CliExecutor:BaseDirectory"]
                         ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..");
        _commandTimeoutSeconds = configuration.GetValue<int>("CliExecutor:TimeoutSeconds", 300); // 5 min default

        // Safety: Only allow whitelisted commands
        var allowedCommandsConfig = configuration.GetSection("CliExecutor:AllowedCommands").Get<string[]>();
        _allowedCommands = allowedCommandsConfig != null
            ? new HashSet<string>(allowedCommandsConfig, StringComparer.OrdinalIgnoreCase)
            : new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "dotnet", "git", "npm", "node", "docfx", "nuget", "msbuild", "pwsh", "powershell"
            };

        _logger.LogInformation("I AM the CLI Executor. Base: {BaseDirectory}, Timeout: {Timeout}s",
            _baseDirectory, _commandTimeoutSeconds);
    }

    [McpServerTool]
    [Description("Execute a shell command in the project directory. Returns stdout, stderr, and exit code.")]
    public async Task<string> ExecuteCommand(
        [Description("Command to execute (e.g., 'dotnet', 'git')")] string command,
        [Description("Command arguments (e.g., 'build', 'status')")] string arguments = "",
        [Description("Working directory relative to project root (empty for root)")] string workingDirectory = "")
    {
        try
        {
            // Security: Validate command is in allowlist
            if (!_allowedCommands.Contains(command))
            {
                _logger.LogWarning("I blocked disallowed command: {Command}", command);
                return JsonSerializer.Serialize(new
                {
                    success = false,
                    error = $"Command '{command}' is not in the allowed list",
                    allowed_commands = _allowedCommands,
                    exit_code = -1
                }, new JsonSerializerOptions { WriteIndented = true });
            }

            _logger.LogInformation("I am executing: {Command} {Arguments}", command, arguments);

            var fullWorkingDir = string.IsNullOrEmpty(workingDirectory)
                ? _baseDirectory
                : Path.GetFullPath(Path.Combine(_baseDirectory, workingDirectory));

            // Security: Prevent directory traversal
            if (!fullWorkingDir.StartsWith(_baseDirectory, StringComparison.OrdinalIgnoreCase))
            {
                return JsonSerializer.Serialize(new
                {
                    success = false,
                    error = "Working directory must be within project root",
                    exit_code = -1
                }, new JsonSerializerOptions { WriteIndented = true });
            }

            var startInfo = new ProcessStartInfo
            {
                FileName = command,
                Arguments = arguments,
                WorkingDirectory = fullWorkingDir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            var stdout = new StringBuilder();
            var stderr = new StringBuilder();

            using var process = new Process { StartInfo = startInfo };

            process.OutputDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {
                    stdout.AppendLine(e.Data);
                    _logger.LogDebug("[STDOUT] {Line}", e.Data);
                }
            };

            process.ErrorDataReceived += (sender, e) =>
            {
                if (e.Data != null)
                {
                    stderr.AppendLine(e.Data);
                    _logger.LogDebug("[STDERR] {Line}", e.Data);
                }
            };

            var stopwatch = Stopwatch.StartNew();
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            var completed = await Task.Run(() =>
                process.WaitForExit(_commandTimeoutSeconds * 1000));

            stopwatch.Stop();

            if (!completed)
            {
                process.Kill(entireProcessTree: true);
                _logger.LogWarning("I killed command after timeout: {Command}", command);

                return JsonSerializer.Serialize(new
                {
                    success = false,
                    command,
                    arguments,
                    working_directory = fullWorkingDir,
                    error = $"Command timed out after {_commandTimeoutSeconds} seconds",
                    stdout = stdout.ToString(),
                    stderr = stderr.ToString(),
                    exit_code = -1,
                    execution_time_seconds = stopwatch.Elapsed.TotalSeconds
                }, new JsonSerializerOptions { WriteIndented = true });
            }

            var exitCode = process.ExitCode;
            var success = exitCode == 0;

            _logger.LogInformation("I completed: {Command} (exit: {ExitCode}, time: {Time}s)",
                command, exitCode, stopwatch.Elapsed.TotalSeconds);

            return JsonSerializer.Serialize(new
            {
                success,
                command,
                arguments,
                working_directory = fullWorkingDir,
                exit_code = exitCode,
                stdout = stdout.ToString(),
                stderr = stderr.ToString(),
                execution_time_seconds = stopwatch.Elapsed.TotalSeconds,
                executed_at = DateTimeOffset.UtcNow
            }, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Command execution failed: {Command}", command);
            return JsonSerializer.Serialize(new
            {
                success = false,
                command,
                arguments,
                error = ex.Message,
                exit_code = -1
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    [McpServerTool]
    [Description("Build a .NET solution or project using 'dotnet build'.")]
    public async Task<string> DotnetBuild(
        [Description("Path to .sln or .csproj file (relative to project root)")] string projectPath = "",
        [Description("Build configuration (Debug or Release)")] string configuration = "Debug")
    {
        var args = string.IsNullOrEmpty(projectPath)
            ? $"build -c {configuration}"
            : $"build \"{projectPath}\" -c {configuration}";

        return await ExecuteCommand("dotnet", args);
    }

    [McpServerTool]
    [Description("Restore NuGet packages for a .NET project.")]
    public async Task<string> DotnetRestore(
        [Description("Path to .sln or .csproj file (relative to project root)")] string projectPath = "")
    {
        var args = string.IsNullOrEmpty(projectPath)
            ? "restore"
            : $"restore \"{projectPath}\"";

        return await ExecuteCommand("dotnet", args);
    }

    [McpServerTool]
    [Description("Run tests for a .NET project using 'dotnet test'.")]
    public async Task<string> DotnetTest(
        [Description("Path to test project (relative to project root)")] string projectPath = "",
        [Description("Test filter expression")] string filter = "")
    {
        var args = string.IsNullOrEmpty(projectPath) ? "test" : $"test \"{projectPath}\"";

        if (!string.IsNullOrEmpty(filter))
        {
            args += $" --filter \"{filter}\"";
        }

        return await ExecuteCommand("dotnet", args);
    }

    [McpServerTool]
    [Description("Create a new .NET project from a template.")]
    public async Task<string> DotnetNew(
        [Description("Template name (e.g., 'web', 'console', 'classlib')")] string template,
        [Description("Project name")] string name,
        [Description("Output directory (relative to project root)")] string outputDirectory = "")
    {
        var args = $"new {template} -n {name}";

        if (!string.IsNullOrEmpty(outputDirectory))
        {
            args += $" -o \"{outputDirectory}\"";
        }

        return await ExecuteCommand("dotnet", args);
    }

    [McpServerTool]
    [Description("Get the current Git status of the repository.")]
    public async Task<string> GitStatus(
        [Description("Working directory (relative to project root)")] string workingDirectory = "")
    {
        return await ExecuteCommand("git", "status", workingDirectory);
    }

    [McpServerTool]
    [Description("Execute an npm command (install, build, test, etc.).")]
    public async Task<string> NpmCommand(
        [Description("npm command (e.g., 'install', 'build', 'test')")] string command,
        [Description("Working directory (relative to project root)")] string workingDirectory = "")
    {
        return await ExecuteCommand("npm", command, workingDirectory);
    }

    [McpServerTool]
    [Description("Build DocFX documentation site.")]
    public async Task<string> DocFxBuild(
        [Description("Path to docfx.json (relative to project root)")] string configPath = "docs/docfx.json")
    {
        return await ExecuteCommand("docfx", $"build \"{configPath}\"");
    }

    [McpServerTool]
    [Description("List all allowed commands that can be executed.")]
    public Task<string> GetAllowedCommands()
    {
        var result = JsonSerializer.Serialize(new
        {
            allowed_commands = _allowedCommands.OrderBy(c => c).ToList(),
            base_directory = _baseDirectory,
            timeout_seconds = _commandTimeoutSeconds
        }, new JsonSerializerOptions { WriteIndented = true });

        return Task.FromResult(result);
    }
}