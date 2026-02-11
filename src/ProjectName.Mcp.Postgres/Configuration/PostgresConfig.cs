using Microsoft.Extensions.Configuration;

namespace ProjectName.Mcp.Postgres.Configuration;

/// <summary>
/// I AM the Postgres Configuration. I manage the connection to the system's persistent memory.
/// </summary>
public class PostgresConfig
{
    private readonly string _connectionString;

    /// <summary>
    /// Initializes the configuration and retrieves the 'agentdb' connection string.
    /// </summary>
    public PostgresConfig(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("agentdb")
                            ?? throw new InvalidOperationException("I cannot find the 'agentdb' connection string.");
    }

    /// <summary>Gets the validated connection string.</summary>
    public string ConnectionString => _connectionString;
}