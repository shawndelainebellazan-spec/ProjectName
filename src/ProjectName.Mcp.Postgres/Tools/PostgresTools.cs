using ModelContextProtocol.Server;
using Npgsql;
using ProjectName.Mcp.Postgres.Configuration;
using System.ComponentModel;
using System.Text.Json;

namespace ProjectName.Mcp.Postgres.Tools;

/// <summary>
/// I AM the Postgres Toolset. I provide the "Hands" for data manipulation.
/// </summary>
[McpServerToolType]
public class PostgresTools
{
    private readonly ILogger<PostgresTools> _logger;
    private readonly PostgresConfig _config;

    public PostgresTools(ILogger<PostgresTools> logger, PostgresConfig config)
    {
        _logger = logger;
        _config = config;
    }

    /// <summary>
    /// Executes a SQL SELECT query and returns the results as a JSON string.
    /// </summary>
    [McpServerTool(Name = "ExecuteQuery")]
    [Description("I execute a SQL SELECT query to retrieve data. I return a JSON array of rows.")]
    public async Task<string> ExecuteQuery([Description("The SQL SELECT statement")] string sql)
    {
        try
        {
            _logger.LogInformation("ACTOR [PostgresTools]: Querying data...");
            using var conn = new NpgsqlConnection(_config.ConnectionString);
            await conn.OpenAsync();

            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            var results = new List<Dictionary<string, object>>();
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[reader.GetName(i)] = reader.GetValue(i);
                }
                results.Add(row);
            }

            return JsonSerializer.Serialize(results, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            return $"[ERROR] Data retrieval failed: {ex.Message}";
        }
    }

    /// <summary>
    /// Executes a non-query SQL command (INSERT, UPDATE, DELETE).
    /// </summary>
    [McpServerTool(Name = "ExecuteCommand")]
    [Description("I execute a command that modifies data state. I return the number of affected rows.")]
    public async Task<string> ExecuteCommand([Description("The SQL command")] string sql)
    {
        try
        {
            using var conn = new NpgsqlConnection(_config.ConnectionString);
            await conn.OpenAsync();
            using var cmd = new NpgsqlCommand(sql, conn);
            var affected = await cmd.ExecuteNonQueryAsync();
            return $"[SUCCESS] Affected rows: {affected}";
        }
        catch (Exception ex)
        {
            return $"[ERROR] Command failed: {ex.Message}";
        }
    }
}