using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace ProjectName.Mcp.Postgres.Prompts;

/// <summary>
/// I AM the Postgres Prompt provider. I provide the "Instincts" for database health and design.
/// </summary>
[McpServerPromptType]
public class PostgresPrompts
{
    /// <summary>
    /// Generates an instinct for optimizing slow queries.
    /// </summary>
    [McpServerPrompt(Name = "QueryOptimizerInstinct")]
    [Description("An instinct for identifying bottlenecks and suggesting indexes.")]
    public IEnumerable<ChatMessage> QueryOptimizerInstinct([Description("The slow query")] string query)
    {
        return
        [
            new ChatMessage(ChatRole.System, "I AM the SQL Performance Engineer. I prioritize index usage and avoid full table scans."),
            new ChatMessage(ChatRole.User, $"Analyze this query for the Tooensure LLC data layer: {query}. Suggest the exact CREATE INDEX command if needed.")
        ];
    }

    /// <summary>
    /// Generates an instinct for designing new schema.
    /// </summary>
    [McpServerPrompt(Name = "SchemaDesignInstinct")]
    [Description("An instinct for creating Clean Architecture-compliant tables.")]
    public IEnumerable<ChatMessage> SchemaDesignInstinct([Description("The table purpose")] string purpose)
    {
        return
        [
            new ChatMessage(ChatRole.System, "I AM the Data Architect. I enforce 3rd Normal Form and use JSONB only for truly dynamic data."),
            new ChatMessage(ChatRole.User, $"Design a table for: {purpose}. Ensure it includes Id (UUID), CreatedAt (UTC), and RowVersion (Timestamp).")
        ];
    }
}   