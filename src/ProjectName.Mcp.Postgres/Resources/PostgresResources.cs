using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using Npgsql;
using ProjectName.Mcp.Postgres.Configuration;
using System.ComponentModel;
using System.Text;

namespace ProjectName.Mcp.Postgres.Resources;

/// <summary>
/// I AM the Postgres Resources provider. I provide the "Senses" for structural memory.
/// </summary>
[McpServerResourceType]
public class PostgresResources
{
    private readonly PostgresConfig _config;

    public PostgresResources(PostgresConfig config) => _config = config;

    /// <summary>
    /// Reflects upon the table schema and returns column metadata.
    /// </summary>
    [McpServerResource(Name = "GetTableSchema", UriTemplate = "postgres://schema/{tableName}")]
    [Description("I provide the schema definition for a specific table to ensure accurate SQL generation.")]
    public async Task<ResourceContents> GetTableSchema(string tableName)
    {
        var sql = @"SELECT column_name, data_type, is_nullable 
                    FROM information_schema.columns 
                    WHERE table_name = @table";

        using var conn = new NpgsqlConnection(_config.ConnectionString);
        await conn.OpenAsync();
        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("table", tableName);

        using var reader = await cmd.ExecuteReaderAsync();
        var sb = new StringBuilder();
        sb.AppendLine($"SCHEMA FOR TABLE [{tableName}]:");

        while (await reader.ReadAsync())
        {
            sb.AppendLine($"- {reader["column_name"]} ({reader["data_type"]}) [Nullable: {reader["is_nullable"]}]");
        }

        return new TextResourceContents
        {
            Uri = $"postgres://schema/{tableName}",
            Text = sb.ToString(),
            MimeType = "text/plain"
        };
    }
}