using System.ComponentModel;
using System.Reflection;
using System.Text;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using ProjectName.Mcp.Reflection.Configuration;

namespace ProjectName.Mcp.Reflection.Resources;

/// <summary>
/// I AM the Reflection Resource provider. I provide the "Senses" for reading metadata structures.
/// </summary>
[McpServerResourceType]
public class ReflectionResources
{
    private readonly ReflectionConfig _config;

    public ReflectionResources(ReflectionConfig config) => _config = config;

    /// <summary>
    /// Provides detailed introspection of a specific type.
    /// </summary>
    /// <param name="path">Path to the assembly.</param>
    /// <param name="typeName">The full name of the type.</param>
    [McpServerResource(Name = "GetTypeInfo", UriTemplate = "type://{path}/{typeName}")]
    [Description("Get detailed metadata (properties, methods, attributes) for a specific .NET type.")]
    public async Task<ResourceContents> GetTypeInfo(string path, string typeName)
    {
        try
        {
            var fullPath = _config.ValidatePath(path);
            var assembly = Assembly.LoadFrom(fullPath);
            var type = assembly.GetType(typeName);

            if (type == null) throw new Exception($"Type '{typeName}' not found.");

            var sb = new StringBuilder();
            sb.AppendLine($"TYPE: {type.FullName}");
            sb.AppendLine($"BASE: {type.BaseType?.Name}");
            sb.AppendLine("PROPERTIES:");
            foreach (var prop in type.GetProperties()) sb.AppendLine($"- {prop.PropertyType.Name} {prop.Name}");
            sb.AppendLine("METHODS:");
            foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
                sb.AppendLine($"- {method.ReturnType.Name} {method.Name}");

            return new TextResourceContents
            {
                Uri = $"type://{path}/{typeName}",
                Text = sb.ToString(),
                MimeType = "text/plain"
            };
        }
        catch (Exception ex)
        {
            return new TextResourceContents
            {
                Uri = $"type://{path}/{typeName}",
                Text = $"[ERROR] {ex.Message}",
                MimeType = "text/plain"
            };
        }
    }
}