using Microsoft.Extensions.Configuration;

namespace ProjectName.Mcp.Roslyn.Configuration;

/// <summary>
/// I AM the Roslyn Configuration. I define the boundaries for code analysis and compilation.
/// </summary>
public class RoslynConfig
{
    private readonly string _baseDirectory;

    /// <summary>
    /// Initializes the Roslyn configuration.
    /// </summary>
    /// <param name="configuration">The system configuration provider.</param>
    public RoslynConfig(IConfiguration configuration)
    {
        _baseDirectory = configuration["Roslyn:BaseDirectory"]
                         ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..");
    }

    /// <summary>
    /// Validates a file path for code analysis.
    /// </summary>
    /// <param name="path">The relative path to a .cs file.</param>
    /// <returns>The absolute path.</returns>
    public string ValidatePath(string path)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, path));
        if (!fullPath.StartsWith(_baseDirectory, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("I AM forbidden from analyzing code outside the project root.");
        }
        return fullPath;
    }

    /// <summary>
    /// Gets the root path of the project.
    /// </summary>
    public string BaseDirectory => _baseDirectory;
}