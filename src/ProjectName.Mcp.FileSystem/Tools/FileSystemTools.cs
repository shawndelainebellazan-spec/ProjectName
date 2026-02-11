using System.ComponentModel;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using ProjectName.Mcp.FileSystem.Configuration;

namespace ProjectName.Mcp.FileSystem.Tools;

/// <summary>
/// I AM the FileSystem Toolset. I provide the "Hands" for the Sovereign Agent system.
/// </summary>
/// <remarks>
/// I allow agents to physically manifest their thoughts by writing code, documentation, and configuration to the disk.
/// </remarks>
[McpServerToolType]
public class FileSystemTools
{
    private readonly ILogger<FileSystemTools> _logger;
    private readonly FileSystemConfig _config;

    /// <summary>
    /// Initializes the FileSystem Tools with the necessary safety boundaries.
    /// </summary>
    public FileSystemTools(ILogger<FileSystemTools> logger, FileSystemConfig config)
    {
        _logger = logger;
        _config = config;
    }

    /// <summary>
    /// Writes text content to a specific file path.
    /// </summary>
    /// <param name="path">The relative path from the project root.</param>
    /// <param name="content">The text content to be written.</param>
    /// <returns>A confirmation message indicating success or failure.</returns>
    [McpServerTool(Name = "WriteFile")]
    [Description("Create or update a file with specific content. I ensure the parent directory exists automatically.")]
    public async Task<string> WriteFile(
        [Description("Relative path from project root (e.g., 'src/MyFile.cs')")] string path,
        [Description("The raw text content to write to the file.")] string content)
    {
        try
        {
            var fullPath = _config.ValidatePath(path);
            var directory = Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            await File.WriteAllTextAsync(fullPath, content);
            _logger.LogInformation("ACTOR [FileSystemTools]: Successfully wrote {Length} chars to {Path}", content.Length, path);

            return $"[SUCCESS] I have written {content.Length} characters to {path}.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ACTOR [FileSystemTools]: Failed to write to {Path}", path);
            return $"[ERROR] I could not write to {path}: {ex.Message}";
        }
    }
}