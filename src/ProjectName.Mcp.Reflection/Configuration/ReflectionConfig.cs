using Microsoft.Extensions.Configuration;

namespace ProjectName.Mcp.Reflection.Configuration;

/// <summary>
/// I AM the Reflection Configuration. I manage the safety boundaries for metadata introspection.
/// </summary>
public class ReflectionConfig
{
    private readonly string _baseDirectory;

    /// <summary>
    /// Initializes the Reflection configuration.
    /// </summary>
    /// <param name="configuration">The system configuration provider.</param>
    public ReflectionConfig(IConfiguration configuration)
    {
        _baseDirectory = configuration["Reflection:BaseDirectory"]
                         ?? Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", ".."));
    }

    /// <summary>
    /// Validates an assembly path to ensure it is within the project root.
    /// </summary>
    /// <param name="path">The relative path to the .dll.</param>
    /// <returns>The absolute path.</returns>
    /// <exception cref="UnauthorizedAccessException">Thrown if the path is outside the sandbox.</exception>
    public string ValidatePath(string path)
    {
        var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, path));
        if (!fullPath.StartsWith(_baseDirectory, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("I AM forbidden from reflecting on assemblies outside the project root.");
        }
        return fullPath;
    }

    /// <summary>
    /// Gets the root directory of the sandbox.
    /// </summary>
    public string BaseDirectory => _baseDirectory;
}