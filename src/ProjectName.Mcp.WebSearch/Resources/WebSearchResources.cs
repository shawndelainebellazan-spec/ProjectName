using Microsoft.Playwright;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace ProjectName.Mcp.WebSearch.Resources;

/// <summary>
/// I AM the WebSearch Resources provider. I provide the "Senses" for visual grounding.
/// </summary>
[McpServerResourceType]
public class WebSearchResources
{
    /// <summary>
    /// Captures a live screenshot of a URL and returns it as a binary resource.
    /// </summary>
    [McpServerResource(Name = "GetSnapshot", UriTemplate = "snapshot://{url}")]
    [Description("I provide a visual capture of the requested URL as an image resource.")]
    public async Task<ResourceContents> GetSnapshot(string url)
    {
        var targetUrl = Uri.UnescapeDataString(url);
        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync();
        var page = await browser.NewPageAsync();
        await page.GotoAsync(targetUrl);

        var screenshotBytes = await page.ScreenshotAsync();

        return new BlobResourceContents
        {
            Uri = $"snapshot://{url}",
            Blob = Convert.ToBase64String(screenshotBytes),
            MimeType = "image/png"
        };
    }
}