using Microsoft.Extensions.Configuration;

namespace ProjectName.Mcp.CliExecutor.Configuration;

/// <summary>
/// I AM the CLI Configuration. I ground the agent's command execution in a secure sandbox.
/// </summary>
public class CliConfig
{
    private readonly string _baseDirectory;
    private readonly int _timeoutSeconds;
    private readonly HashSet<string> _allowedCommands;

    /// <summary>
    /// Initializes the configuration and establishes safety boundaries.
    /// </summary>
    /// <param name="configuration">The system configuration provider.</param>
    public CliConfig(IConfiguration configuration)
    {
        _baseDirectory = configuration["CliExecutor:BaseDirectory"]
                         ?? Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", ".."));

        _timeoutSeconds = configuration.GetValue<int>("CliExecutor:TimeoutSeconds", 300);

        var allowed = configuration.GetSection("CliExecutor:AllowedCommands").Get<string[]>();
        _allowedCommands = allowed != null
            ? new HashSet<string>(allowed, StringComparer.OrdinalIgnoreCase)
            : new HashSet<string>(StringComparer.OrdinalIgnoreCase)
              { "dotnet", "git", "npm", "node", "nuget" };
    }

    /// <summary>
    /// Validates that a requested command is in the security allow-list.
    /// </summary>
    public bool IsCommandAllowed(string command) => _allowedCommands.Contains(command);

    /// <summary>
    /// Gets the root directory for command execution.
    /// </summary>
    public string BaseDirectory => _baseDirectory;

    /// <summary>
    /// Gets the execution timeout in seconds.
    /// </summary>
    public int TimeoutSeconds => _timeoutSeconds;
}