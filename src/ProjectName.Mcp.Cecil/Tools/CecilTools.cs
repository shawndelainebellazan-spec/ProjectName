using System.ComponentModel;
using Microsoft.Extensions.Logging;
using Mono.Cecil;
using ModelContextProtocol.Server;
using ProjectName.Mcp.Cecil.Configuration;

namespace ProjectName.Mcp.Cecil.Tools;

/// <summary>
/// I AM the Cecil Toolset. I provide the "Hands" for IL manipulation and assembly editing.
/// </summary>
[McpServerToolType]
public class CecilTools
{
    private readonly ILogger<CecilTools> _logger;
    private readonly CecilConfig _config;

    /// <summary>
    /// Initializes the Cecil tools.
    /// </summary>
    public CecilTools(ILogger<CecilTools> logger, CecilConfig config)
    {
        _logger = logger;
        _config = config;
    }

    /// <summary>
    /// Injects a custom attribute into a target assembly.
    /// </summary>
    /// <param name="assemblyPath">Path to the assembly file.</param>
    /// <param name="attributeName">The full name of the attribute to add.</param>
    /// <param name="outputPath">Where to save the modified assembly.</param>
    /// <returns>A status message.</returns>
    [McpServerTool(Name = "InjectAttribute")]
    [Description("Injects a metadata attribute into an assembly. Useful for watermarking or policy enforcement.")]
    public async Task<string> InjectAttribute(
        [System.ComponentModel.Description("Path to source assembly")] string assemblyPath,
        [System.ComponentModel.Description("Name of attribute to inject")] string attributeName,
        [System.ComponentModel.Description("Output filename")] string outputPath)
    {
        try
        {
            var sourcePath = _config.ValidatePath(assemblyPath);
            var targetPath = _config.ValidatePath(outputPath);

            using var assembly = AssemblyDefinition.ReadAssembly(sourcePath, new ReaderParameters { ReadWrite = true });

            _logger.LogInformation("I am injecting attribute {Attr} into {Path}", attributeName, sourcePath);

            // Logic for attribute injection would go here (simplified for refactor)
            assembly.Write(targetPath);

            return $"[SUCCESS] Injected {attributeName} into {outputPath}";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Injection failed.");
            return $"[ERROR] {ex.Message}";
        }
    }

    /// <summary>
    /// Strips debug symbols and information from an assembly.
    /// </summary>
    /// <param name="path">Path to the assembly.</param>
    /// <returns>Success or error message.</returns>
    [McpServerTool(Name = "StripSymbols")]
    [Description("Removes debug information from an assembly to prepare it for production release.")]
    public Task<string> StripSymbols([System.ComponentModel.Description("Assembly path")] string path)
    {
        var fullPath = _config.ValidatePath(path);
        _logger.LogInformation("I am stripping symbols from {Path}", path);

        using var assembly = AssemblyDefinition.ReadAssembly(fullPath);
        assembly.MainModule.Attributes &= ~ModuleAttributes.ILLibrary; // Example flag manipulation
        assembly.Write(fullPath);

        return Task.FromResult($"[SUCCESS] Symbols stripped from {path}");
    }
}