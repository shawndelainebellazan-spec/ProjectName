using Microsoft.Extensions.Configuration;

namespace ProjectName.Mcp.Cecil.Configuration;

/// <summary>
/// I AM the Cecil Configuration. I manage the boundaries for assembly manipulation and IL inspection.
/// </summary>
public class CecilConfig
{
    private readonly string _baseDirectory;

    /// <summary>
    /// Initializes the Cecil configuration.
    /// </summary>
    /// <param name="configuration">The system configuration provider.</param>
    public CecilConfig(IConfiguration configuration)
    {
        _baseDirectory = configuration["Cecil:BaseDirectory"]
                         ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..");
    }

    /// <summary>
    /// Validates an assembly path to ensure it resides within the sandbox.
    /// </summary>
    /// <param name="path">The relative path to a .dll or .exe.</param>
    /// <returns>The absolute path.</returns>
    /// <exception cref="UnauthorizedAccessException">Thrown if the path is outside the project root.</exception>
    public string ValidatePath(string path)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, path));
        if (!fullPath.StartsWith(_baseDirectory, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("I AM forbidden from manipulating assemblies outside the project root.");
        }
        return fullPath;
    }

    /// <summary>
    /// Gets the root path of the project.
    /// </summary>
    public string BaseDirectory => _baseDirectory;
}