using System.ComponentModel;
using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using ProjectName.Mcp.Reflection.Configuration;

namespace ProjectName.Mcp.Reflection.Tools;

/// <summary>
/// I AM the Reflection Toolset. I provide the "Hands" for complex metadata analysis and dynamic invocation.
/// </summary>
[McpServerToolType]
public class ReflectionTools
{
    private readonly ILogger<ReflectionTools> _logger;
    private readonly ReflectionConfig _config;

    /// <summary>
    /// Initializes the Reflection tools.
    /// </summary>
    public ReflectionTools(ILogger<ReflectionTools> logger, ReflectionConfig config)
    {
        _logger = logger;
        _config = config;
    }

    /// <summary>
    /// Analyzes a compiled assembly and returns a JSON summary of its contents.
    /// </summary>
    /// <param name="assemblyPath">The relative path to the .dll.</param>
    [McpServerTool(Name = "AnalyzeAssembly")]
    [Description("Load a .NET assembly and extract a high-level summary of exported types and references.")]
    public async Task<string> AnalyzeAssembly(
        [System.ComponentModel.Description("Relative path to the assembly file")] string assemblyPath)
    {
        try
        {
            var fullPath = _config.ValidatePath(assemblyPath);
            _logger.LogInformation("Analyzing assembly: {Path}", fullPath);

            var assembly = Assembly.LoadFrom(fullPath);
            var analysis = new
            {
                FullName = assembly.FullName,
                TypesCount = assembly.GetExportedTypes().Length,
                References = assembly.GetReferencedAssemblies().Select(r => r.Name).ToList(),
                ExportedTypes = assembly.GetExportedTypes().Select(t => t.FullName).Take(50).ToList()
            };

            return JsonSerializer.Serialize(analysis, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Assembly analysis failed.");
            return $"[ERROR] {ex.Message}";
        }
    }

    /// <summary>
    /// Dynamically invokes a static method on a type.
    /// </summary>
    [McpServerTool(Name = "InvokeStaticMethod")]
    [Description("Dynamically invoke a static method on a loaded type for verification.")]
    public Task<string> InvokeStaticMethod(
        [System.ComponentModel.Description("Path to assembly")] string assemblyPath,
        [System.ComponentModel.Description("Full type name")] string typeName,
        [System.ComponentModel.Description("Method name")] string methodName)
    {
        try
        {
            var fullPath = _config.ValidatePath(assemblyPath);
            var assembly = Assembly.LoadFrom(fullPath);
            var type = assembly.GetType(typeName);
            var method = type?.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static);

            if (method == null) return Task.FromResult($"[ERROR] Static method '{methodName}' not found on type '{typeName}'.");

            var result = method.Invoke(null, null);
            return Task.FromResult($"[SUCCESS] Invocation result: {result}");
        }
        catch (Exception ex)
        {
            return Task.FromResult($"[ERROR] Invocation failed: {ex.Message}");
        }
    }
}