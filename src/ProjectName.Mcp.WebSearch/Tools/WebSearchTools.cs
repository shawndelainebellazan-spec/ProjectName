using HtmlAgilityPack;
using Microsoft.Playwright;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text;

namespace ProjectName.Mcp.WebSearch.Tools;

/// <summary>
/// I AM the WebSearch Toolset. I provide the "Hands" for digital perception.
/// </summary>
/// <remarks>
/// I implement Tiered Sensing: Quick scans via HTML parsing and Deep Rendering via headless browsers.
/// </remarks>
[McpServerToolType]
public class WebSearchTools
{
    private readonly ILogger<WebSearchTools> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public WebSearchTools(ILogger<WebSearchTools> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// Performs a high-speed text extraction from a URL using HtmlAgilityPack.
    /// </summary>
    [McpServerTool(Name = "QuickScan")]
    [Description("I perform a high-speed text extraction. Use me first for static content.")]
    public async Task<string> QuickScan([Description("The target URL")] string url)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            var html = await client.GetStringAsync(url);
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            foreach (var node in doc.DocumentNode.SelectNodes("//script|//style") ?? new HtmlNodeCollection(doc.DocumentNode))
                node.Remove();

            var cleanText = doc.DocumentNode.InnerText.Trim();
            return $"[SCOUT SUCCESS] {url} Content: {cleanText.Substring(0, Math.Min(cleanText.Length, 1000))}";
        }
        catch (Exception ex)
        {
            return $"[SCOUT FAILURE] Site might require JS. Error: {ex.Message}";
        }
    }

    /// <summary>
    /// Performs a full browser render of a URL using Playwright.
    /// </summary>
    [McpServerTool(Name = "DeepRender")]
    [Description("I launch a full browser to render JavaScript. Use me if QuickScan fails.")]
    public async Task<string> DeepRender([Description("The target URL")] string url)
    {
        try
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = true });
            var page = await browser.NewPageAsync();
            await page.GotoAsync(url);
            var content = await page.InnerTextAsync("body");

            return $"[TANK SUCCESS] {url} Rendered Content: {content.Substring(0, Math.Min(content.Length, 1000))}";
        }
        catch (Exception ex)
        {
            return $"[TANK FAILURE] Browser automation failed: {ex.Message}";
        }
    }
}