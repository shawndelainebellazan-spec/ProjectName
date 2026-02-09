using System.Text.Json.Serialization;

namespace ProjectName.Domain.ValueObjects;

public sealed record FrameMetadata
{
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("created_by")]
    public required string CreatedBy { get; init; }

    [JsonPropertyName("version")]
    public required string Version { get; init; }

    [JsonPropertyName("frame_type")]
    public required string FrameType { get; init; }

    [JsonPropertyName("tags")]
    public List<string> Tags { get; init; } = new();
}