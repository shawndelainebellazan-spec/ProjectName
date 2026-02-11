using System.ComponentModel;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using ProjectName.Mcp.FileSystem.Configuration;

namespace ProjectName.Mcp.FileSystem.Resources;

/// <summary>
/// I AM the FileSystem Resources provider. I provide the "Senses" for the Agentic System.
/// </summary>
/// <remarks>
/// I allow agents to inspect their environment and "see" the existing project structure before they attempt to modify it.
/// </remarks>
[McpServerResourceType]
public class FileSystemResources
{
    private readonly FileSystemConfig _config;

    /// <summary>
    /// Initializes the FileSystem Resources.
    /// </summary>
    public FileSystemResources(FileSystemConfig config) => _config = config;

    /// <summary>
    /// Lists all files and directories in a specific path as a contextual resource.
    /// </summary>
    /// <param name="path">The relative directory path to inspect.</param>
    [McpServerResource(Name = "ListDirectory", UriTemplate = "file-list:///{path}")]
    [Description("I provide a structural view of the files and folders at the requested path.")]
    public Task<ResourceContents> ListDirectory(string path = "")
    {
        var fullPath = _config.ValidatePath(path);

        var dirs = Directory.GetDirectories(fullPath).Select(Path.GetFileName);
        var files = Directory.GetFiles(fullPath).Select(Path.GetFileName);

        var report = $"DIRECTORY STRUCTURE AT [{path}]:\n" +
                     $"Folders: {string.Join(", ", dirs)}\n" +
                     $"Files: {string.Join(", ", files)}";

        return Task.FromResult<ResourceContents>(new TextResourceContents
        {
            Uri = $"file-list:///{path}",
            Text = report,
            MimeType = "text/plain"
        });
    }
}