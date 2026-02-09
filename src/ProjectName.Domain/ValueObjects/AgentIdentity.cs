using System.Text.Json.Serialization;

namespace ProjectName.Domain.ValueObjects;

public sealed record AgentIdentity
{
    [JsonPropertyName("agent_name")]
    public required string AgentName { get; init; }

    [JsonPropertyName("agent_role")]
    public required string AgentRole { get; init; }

    [JsonPropertyName("agent_domain")]
    public required string AgentDomain { get; init; }

    [JsonPropertyName("core_directive")]
    public required string CoreDirective { get; init; }

    [JsonPropertyName("identity_statement")]
    public required string IdentityStatement { get; init; }
}