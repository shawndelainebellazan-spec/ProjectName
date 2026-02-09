using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Reflection;
using System.Text.Json;

namespace ProjectName.Mcp.Reflection.Tools;

/// <summary>
/// I AM the Reflection Toolset. I provide .NET assembly introspection and metadata analysis.
/// </summary>
[McpServerToolType]
public class ReflectionTools
{
    private readonly ILogger<ReflectionTools> _logger;
    private readonly string _baseDirectory;

    public ReflectionTools(ILogger<ReflectionTools> logger, IConfiguration configuration)
    {
        _logger = logger;
        _baseDirectory = configuration["Reflection:BaseDirectory"]
                         ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..");

        _logger.LogInformation("I AM the Reflection Toolset. Initialized at: {BaseDirectory}", _baseDirectory);
    }

    [McpServerTool]
    [Description("Load and analyze a .NET assembly (.dll or .exe) to extract its metadata.")]
    public async Task<string> AnalyzeAssembly(
        [Description("Path to assembly file (relative to project root)")] string assemblyPath)
    {
        try
        {
            var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, assemblyPath));

            if (!File.Exists(fullPath))
            {
                return JsonSerializer.Serialize(new
                {
                    success = false,
                    error = $"Assembly not found: {assemblyPath}"
                }, new JsonSerializerOptions { WriteIndented = true });
            }

            _logger.LogInformation("I am analyzing assembly: {Path}", fullPath);

            var assembly = Assembly.LoadFrom(fullPath);

            var analysis = new
            {
                success = true,
                assembly_info = new
                {
                    full_name = assembly.FullName,
                    location = assembly.Location,
                    image_runtime_version = assembly.ImageRuntimeVersion,
                    entry_point = assembly.EntryPoint?.DeclaringType?.FullName,
                    is_dynamic = assembly.IsDynamic,
                    is_fully_trusted = assembly.IsFullyTrusted
                },
                attributes = assembly.GetCustomAttributes().Select(a => new
                {
                    type = a.GetType().Name,
                    value = a.ToString()
                }).ToList(),
                referenced_assemblies = assembly.GetReferencedAssemblies().Select(a => new
                {
                    name = a.Name,
                    version = a.Version?.ToString(),
                    culture = a.CultureName,
                    public_key_token = BitConverter.ToString(a.GetPublicKeyToken() ?? Array.Empty<byte>())
                }).ToList(),
                exported_types = assembly.GetExportedTypes().Select(t => new
                {
                    name = t.FullName,
                    namespace_name = t.Namespace,
                    is_class = t.IsClass,
                    is_interface = t.IsInterface,
                    is_enum = t.IsEnum,
                    is_abstract = t.IsAbstract,
                    is_sealed = t.IsSealed,
                    is_public = t.IsPublic
                }).ToList(),
                modules = assembly.GetModules().Select(m => new
                {
                    name = m.Name,
                    fully_qualified_name = m.FullyQualifiedName
                }).ToList()
            };

            return await Task.FromResult(JsonSerializer.Serialize(analysis, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to analyze assembly: {Path}", assemblyPath);
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = ex.Message
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    [McpServerTool]
    [Description("Get detailed information about a specific type in an assembly.")]
    public async Task<string> InspectType(
        [Description("Path to assembly file")] string assemblyPath,
        [Description("Full type name (e.g., 'MyNamespace.MyClass')")] string typeName)
    {
        try
        {
            var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, assemblyPath));
            var assembly = Assembly.LoadFrom(fullPath);
            var type = assembly.GetType(typeName);

            if (type == null)
            {
                return JsonSerializer.Serialize(new
                {
                    success = false,
                    error = $"Type '{typeName}' not found in assembly"
                }, new JsonSerializerOptions { WriteIndented = true });
            }

            _logger.LogInformation("I am inspecting type: {TypeName}", typeName);

            var typeInfo = new
            {
                success = true,
                type_name = type.FullName,
                namespace_name = type.Namespace,
                assembly_name = type.Assembly.GetName().Name,
                is_class = type.IsClass,
                is_interface = type.IsInterface,
                is_enum = type.IsEnum,
                is_abstract = type.IsAbstract,
                is_sealed = type.IsSealed,
                is_public = type.IsPublic,
                is_generic = type.IsGenericType,
                base_type = type.BaseType?.FullName,
                interfaces = type.GetInterfaces().Select(i => i.FullName).ToList(),

                constructors = type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                    .Select(c => new
                    {
                        is_public = c.IsPublic,
                        is_static = c.IsStatic,
                        parameters = c.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}").ToList()
                    }).ToList(),

                properties = type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
                    .Select(p => new
                    {
                        name = p.Name,
                        type = p.PropertyType.Name,
                        can_read = p.CanRead,
                        can_write = p.CanWrite,
                        is_static = p.GetMethod?.IsStatic ?? p.SetMethod?.IsStatic ?? false,
                        is_public = p.GetMethod?.IsPublic ?? p.SetMethod?.IsPublic ?? false
                    }).ToList(),

                methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                    .Where(m => !m.IsSpecialName) // Exclude property getters/setters
                    .Select(m => new
                    {
                        name = m.Name,
                        return_type = m.ReturnType.Name,
                        is_static = m.IsStatic,
                        is_public = m.IsPublic,
                        is_virtual = m.IsVirtual,
                        is_abstract = m.IsAbstract,
                        parameters = m.GetParameters().Select(p => new
                        {
                            name = p.Name,
                            type = p.ParameterType.Name,
                            has_default_value = p.HasDefaultValue,
                            default_value = p.HasDefaultValue ? p.DefaultValue?.ToString() : null
                        }).ToList()
                    }).ToList(),

                fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
                    .Select(f => new
                    {
                        name = f.Name,
                        type = f.FieldType.Name,
                        is_static = f.IsStatic,
                        is_public = f.IsPublic,
                        is_readonly = f.IsInitOnly,
                        is_literal = f.IsLiteral
                    }).ToList(),

                events = type.GetEvents(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
                    .Select(e => new
                    {
                        name = e.Name,
                        event_handler_type = e.EventHandlerType?.Name
                    }).ToList(),

                custom_attributes = type.GetCustomAttributes().Select(a => new
                {
                    type = a.GetType().Name,
                    value = a.ToString()
                }).ToList()
            };

            return await Task.FromResult(JsonSerializer.Serialize(typeInfo, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to inspect type: {TypeName}", typeName);
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = ex.Message
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    [McpServerTool]
    [Description("List all types in an assembly, optionally filtered by namespace.")]
    public async Task<string> ListTypes(
        [Description("Path to assembly file")] string assemblyPath,
        [Description("Namespace filter (optional)")] string? namespaceFilter = null)
    {
        try
        {
            var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, assemblyPath));
            var assembly = Assembly.LoadFrom(fullPath);

            _logger.LogInformation("I am listing types in: {Path}", fullPath);

            var types = assembly.GetTypes();

            if (!string.IsNullOrEmpty(namespaceFilter))
            {
                types = types.Where(t => t.Namespace?.StartsWith(namespaceFilter) ?? false).ToArray();
            }

            var typeList = types.Select(t => new
            {
                name = t.Name,
                full_name = t.FullName,
                namespace_name = t.Namespace,
                is_public = t.IsPublic,
                is_class = t.IsClass,
                is_interface = t.IsInterface,
                is_enum = t.IsEnum,
                is_abstract = t.IsAbstract
            }).ToList();

            return await Task.FromResult(JsonSerializer.Serialize(new
            {
                success = true,
                assembly_name = assembly.GetName().Name,
                namespace_filter = namespaceFilter,
                total_types = typeList.Count,
                types = typeList
            }, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to list types: {Path}", assemblyPath);
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = ex.Message
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    [McpServerTool]
    [Description("Dynamically invoke a method on a type in an assembly.")]
    public async Task<string> InvokeMethod(
        [Description("Path to assembly file")] string assemblyPath,
        [Description("Full type name")] string typeName,
        [Description("Method name")] string methodName,
        [Description("JSON array of method arguments")] string? argumentsJson = null)
    {
        try
        {
            var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, assemblyPath));
            var assembly = Assembly.LoadFrom(fullPath);
            var type = assembly.GetType(typeName);

            if (type == null)
            {
                return JsonSerializer.Serialize(new
                {
                    success = false,
                    error = $"Type '{typeName}' not found"
                }, new JsonSerializerOptions { WriteIndented = true });
            }

            var method = type.GetMethod(methodName, BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance);

            if (method == null)
            {
                return JsonSerializer.Serialize(new
                {
                    success = false,
                    error = $"Method '{methodName}' not found on type '{typeName}'"
                }, new JsonSerializerOptions { WriteIndented = true });
            }

            _logger.LogInformation("I am invoking method: {TypeName}.{MethodName}", typeName, methodName);

            object? instance = null;
            if (!method.IsStatic)
            {
                instance = Activator.CreateInstance(type);
            }

            object?[]? arguments = null;
            if (!string.IsNullOrEmpty(argumentsJson))
            {
                arguments = JsonSerializer.Deserialize<object?[]>(argumentsJson);
            }

            var result = method.Invoke(instance, arguments);

            return await Task.FromResult(JsonSerializer.Serialize(new
            {
                success = true,
                method_name = methodName,
                type_name = typeName,
                is_static = method.IsStatic,
                return_type = method.ReturnType.Name,
                result = result?.ToString(),
                invoked_at = DateTimeOffset.UtcNow
            }, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Method invocation failed: {TypeName}.{MethodName}", typeName, methodName);
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = ex.Message
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    [McpServerTool]
    [Description("Get information about all NuGet packages referenced by a .csproj file.")]
    public async Task<string> AnalyzeProjectReferences(
        [Description("Path to .csproj file")] string projectPath)
    {
        try
        {
            var fullPath = Path.GetFullPath(Path.Combine(_baseDirectory, projectPath));

            if (!File.Exists(fullPath))
            {
                return JsonSerializer.Serialize(new
                {
                    success = false,
                    error = $"Project file not found: {projectPath}"
                }, new JsonSerializerOptions { WriteIndented = true });
            }

            _logger.LogInformation("I am analyzing project references: {Path}", fullPath);

            var projectContent = await File.ReadAllTextAsync(fullPath);

            // Simple XML parsing for PackageReference elements
            var packageReferences = new List<object>();
            var lines = projectContent.Split('\n');

            foreach (var line in lines)
            {
                if (line.Contains("<PackageReference"))
                {
                    var includeMatch = System.Text.RegularExpressions.Regex.Match(line, @"Include=""([^""]+)""");
                    var versionMatch = System.Text.RegularExpressions.Regex.Match(line, @"Version=""([^""]+)""");

                    if (includeMatch.Success)
                    {
                        packageReferences.Add(new
                        {
                            package = includeMatch.Groups[1].Value,
                            version = versionMatch.Success ? versionMatch.Groups[1].Value : "Not specified"
                        });
                    }
                }
            }

            return JsonSerializer.Serialize(new
            {
                success = true,
                project_path = projectPath,
                package_references = packageReferences,
                total_packages = packageReferences.Count
            }, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to analyze project references: {Path}", projectPath);
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = ex.Message
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }
}