using Microsoft.Extensions.Configuration;

namespace ProjectName.Mcp.WebSearch.Configuration;

/// <summary>
/// I AM the WebSearch Configuration. I manage the API keys and browser parameters for reality grounding.
/// </summary>
public class WebSearchConfig
{
    /// <summary>
    /// Initializes the configuration provider.
    /// </summary>
    public WebSearchConfig(IConfiguration configuration)
    {
        ApiKey = configuration["WebSearch:ApiKey"];
        Engine = configuration["WebSearch:Engine"] ?? "duckduckgo";
        ScreenshotWidth = configuration.GetValue<int>("WebSearch:ScreenshotWidth", 1280);
        ScreenshotHeight = configuration.GetValue<int>("WebSearch:ScreenshotHeight", 720);
    }

    /// <summary>Gets the optional API key for premium search providers.</summary>
    public string? ApiKey { get; }

    /// <summary>Gets the search engine identifier.</summary>
    public string Engine { get; }

    /// <summary>Gets the default width for visual snapshots.</summary>
    public int ScreenshotWidth { get; }

    /// <summary>Gets the default height for visual snapshots.</summary>
    public int ScreenshotHeight { get; }
}