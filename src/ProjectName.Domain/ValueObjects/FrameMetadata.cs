using System.Text.Json.Serialization;

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// Audit metadata for the Cognitive Frame.
/// </summary>
public sealed record FrameMetadata
{
    /// <summary>UTC Timestamp of frame creation.</summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>The entity (System or Agent) that created this frame.</summary>
    [JsonPropertyName("created_by")]
    public required string CreatedBy { get; init; }

    /// <summary>Schema version of the frame structure.</summary>
    [JsonPropertyName("version")]
    public required string Version { get; init; }

    /// <summary>Classification of the frame (e.g., "Thought", "Action", "Result").</summary>
    [JsonPropertyName("frame_type")]
    public required string FrameType { get; init; }

    /// <summary>Searchable tags for indexing.</summary>
    [JsonPropertyName("tags")]
    public List<string> Tags { get; init; } = [];
}