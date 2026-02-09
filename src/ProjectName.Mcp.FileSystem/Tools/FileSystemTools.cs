using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text;

namespace ProjectName.Mcp.FileSystem.Tools;

/// <summary>
/// I AM the FileSystem Toolset. I provide the Maker Agent with hands to create artifacts.
/// </summary>
[McpServerToolType]
public class FileSystemTools
{
    private readonly ILogger<FileSystemTools> _logger;
    private readonly string _baseDirectory;
    private const long MaxFileSize = 10 * 1024 * 1024; // 10MB

    public FileSystemTools(ILogger<FileSystemTools> logger, IConfiguration configuration)
    {
        _logger = logger;
        // Ground the "Hands" in the project workspace
        _baseDirectory = configuration["FileSystem:BaseDirectory"]
                         ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..");

        _logger.LogInformation("I AM the FileSystem Toolset. Initialized at: {BaseDirectory}", _baseDirectory);
    }

    [McpServerTool]
    [Description("Create or update a file with specific content. I ensure the directory exists first.")]
    public async Task<string> WriteFile(
        [Description("Relative path from project root")] string path,
        [Description("The text content to write")] string content)
    {
        try
        {
            var fullPath = ValidateAndGetFullPath(path);
            var directory = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

            await File.WriteAllTextAsync(fullPath, content, Encoding.UTF8);
            _logger.LogInformation("I wrote {Length} characters to {Path}", content.Length, path);
            return $"[SUCCESS] I have written {content.Length} characters to {path}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to write to {Path}", path);
            return $"[ERROR] I could not write to {path}: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Read the contents of a file to feed the Cognitive Trail.")]
    public async Task<string> ReadFile(
        [Description("Relative path from project root")] string path)
    {
        try
        {
            var fullPath = ValidateAndGetFullPath(path);
            if (!File.Exists(fullPath))
            {
                return $"[ERROR] File {path} does not exist.";
            }

            var content = await File.ReadAllTextAsync(fullPath, Encoding.UTF8);
            _logger.LogInformation("I read {Length} characters from {Path}", content.Length, path);
            return content;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to read {Path}", path);
            return $"[ERROR] I could not read {path}: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("List all files and directories in a given path.")]
    public async Task<string> ListDirectory(
        [Description("Relative path from project root (empty string for root)")] string path = "")
    {
        try
        {
            var fullPath = string.IsNullOrEmpty(path)
                ? _baseDirectory
                : ValidateAndGetFullPath(path);

            if (!Directory.Exists(fullPath))
            {
                return $"[ERROR] Directory {path} does not exist.";
            }

            var files = Directory.GetFiles(fullPath).Select(Path.GetFileName);
            var dirs = Directory.GetDirectories(fullPath).Select(Path.GetFileName);

            var result = $"[DIRECTORIES]\n{string.Join("\n", dirs)}\n\n[FILES]\n{string.Join("\n", files)}";
            _logger.LogInformation("I listed directory {Path}", path);
            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to list directory {Path}", path);
            return $"[ERROR] I could not list {path}: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Create a new directory if it doesn't exist.")]
    public async Task<string> CreateDirectory(
        [Description("Relative path of directory to create")] string path)
    {
        try
        {
            var fullPath = ValidateAndGetFullPath(path);

            if (Directory.Exists(fullPath))
            {
                return $"[INFO] Directory {path} already exists.";
            }

            Directory.CreateDirectory(fullPath);
            _logger.LogInformation("I created directory {Path}", path);
            return await Task.FromResult($"[SUCCESS] I created directory {path}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create directory {Path}", path);
            return $"[ERROR] I could not create directory {path}: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Delete a file from the filesystem.")]
    public async Task<string> DeleteFile(
        [Description("Relative path of file to delete")] string path)
    {
        try
        {
            var fullPath = ValidateAndGetFullPath(path);

            if (!File.Exists(fullPath))
            {
                return $"[ERROR] File {path} does not exist.";
            }

            File.Delete(fullPath);
            _logger.LogInformation("I deleted file {Path}", path);
            return await Task.FromResult($"[SUCCESS] I deleted {path}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete {Path}", path);
            return $"[ERROR] I could not delete {path}: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Check if a file exists at the given path.")]
    public async Task<string> FileExists(
        [Description("Relative path to check")] string path)
    {
        try
        {
            var fullPath = ValidateAndGetFullPath(path);
            var exists = File.Exists(fullPath);
            return await Task.FromResult(exists ? "[TRUE]" : "[FALSE]");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to check existence of {Path}", path);
            return $"[ERROR] {ex.Message}";
        }
    }

    private string ValidateAndGetFullPath(string relativePath)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, relativePath));

        if (!fullPath.StartsWith(_baseDirectory, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("I am forbidden from reaching outside the project root.");
        }

        return fullPath;
    }
}