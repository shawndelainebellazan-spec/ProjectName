using Microsoft.Extensions.Configuration;

namespace ProjectName.Mcp.FileSystem.Configuration;

/// <summary>
/// I AM the FileSystem Configuration. I define the physical boundaries for Agent interactions.
/// </summary>
/// <remarks>
/// My purpose is to ensure that agents remain grounded within the designated project root
/// and do not perform operations in unauthorized system directories.
/// </remarks>
public class FileSystemConfig
{
    private readonly string _baseDirectory;

    /// <summary>
    /// Initializes a new instance of the <see cref="FileSystemConfig"/> class.
    /// </summary>
    /// <param name="configuration">The system configuration provider.</param>
    public FileSystemConfig(IConfiguration configuration)
    {
        // I default to two levels up from the execution directory to target the solution root
        _baseDirectory = configuration["FileSystem:BaseDirectory"]
                         ?? Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", ".."));
    }

    /// <summary>
    /// Gets the absolute path of the sandbox root.
    /// </summary>
    public string BaseDirectory => _baseDirectory;

    /// <summary>
    /// Validates a relative path and returns the absolute path within the sandbox.
    /// </summary>
    /// <param name="relativePath">The relative path provided by an agent.</param>
    /// <returns>A validated absolute path string.</returns>
    /// <exception cref="UnauthorizedAccessException">Thrown when an agent attempts a directory traversal attack.</exception>
    public string ValidatePath(string relativePath)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, relativePath));

        if (!fullPath.StartsWith(_baseDirectory, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("I AM forbidden from interacting with paths outside the project root.");
        }

        return fullPath;
    }
}