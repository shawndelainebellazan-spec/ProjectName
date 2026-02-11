using System.ComponentModel;
using System.Text;
using Mono.Cecil;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using ProjectName.Mcp.Cecil.Configuration;

namespace ProjectName.Mcp.Cecil.Resources;

/// <summary>
/// I AM the Cecil Resources provider. I provide the "Senses" for reading binary metadata and IL code.
/// </summary>
[McpServerResourceType]
public class CecilResources
{
    private readonly CecilConfig _config;

    /// <summary>
    /// Initializes the Cecil resources.
    /// </summary>
    public CecilResources(CecilConfig config) => _config = config;

    /// <summary>
    /// Extracts the IL (Intermediate Language) instructions for a specific method.
    /// </summary>
    /// <param name="path">Path to the assembly.</param>
    /// <param name="typeName">The full name of the type.</param>
    /// <param name="methodName">The name of the method.</param>
    [McpServerResource(Name = "GetILCode", UriTemplate = "il-code://{path}/{typeName}/{methodName}")]
    [Description("Get the raw IL instructions for a specific method in a compiled assembly.")]
    public async Task<ResourceContents> GetILCode(string path, string typeName, string methodName)
    {
        var fullPath = _config.ValidatePath(path);
        using var assembly = AssemblyDefinition.ReadAssembly(fullPath);

        var type = assembly.MainModule.Types.FirstOrDefault(t => t.FullName == typeName);
        var method = type?.Methods.FirstOrDefault(m => m.Name == methodName);

        var sb = new StringBuilder();
        if (method?.Body != null)
        {
            foreach (var instr in method.Body.Instructions)
            {
                sb.AppendLine(instr.ToString());
            }
        }

        return new TextResourceContents
        {
            Uri = $"il-code://{path}/{typeName}/{methodName}",
            Text = sb.Length > 0 ? sb.ToString() : "[ERROR] Method body or method not found.",
            MimeType = "text/plain"
        };
    }

    /// <summary>
    /// Lists all assembly references (dependencies) for a target file.
    /// </summary>
    /// <param name="path">Path to the assembly.</param>
    [McpServerResource(Name = "GetDependencies", UriTemplate = "dependencies://{path}")]
    [Description("List all external assembly references and dependencies.")]
    public async Task<ResourceContents> GetDependencies(string path)
    {
        var fullPath = _config.ValidatePath(path);
        using var assembly = AssemblyDefinition.ReadAssembly(fullPath);

        var deps = assembly.MainModule.AssemblyReferences.Select(r => r.FullName);

        return new TextResourceContents
        {
            Uri = $"dependencies://{path}",
            Text = string.Join(Environment.NewLine, deps),
            MimeType = "text/plain"
        };
    }
}