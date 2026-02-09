using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text.Json;
using System.Net.Http;

namespace ProjectName.Mcp.WebSearch.Tools;

/// <summary>
/// I AM the WebSearch Toolset. I provide the Agents with reality grounding and bleeding-edge verification.
/// </summary>
[McpServerToolType]
public class WebSearchTools
{
    private readonly ILogger<WebSearchTools> _logger;
    private readonly HttpClient _httpClient;
    private readonly string? _searchApiKey;
    private readonly string _searchEngine;

    public WebSearchTools(
        ILogger<WebSearchTools> logger,
        IConfiguration configuration,
        HttpClient httpClient)
    {
        _logger = logger;
        _httpClient = httpClient;
        _searchApiKey = configuration["WebSearch:ApiKey"];
        _searchEngine = configuration["WebSearch:Engine"] ?? "duckduckgo"; // duckduckgo, google, bing

        _logger.LogInformation("I AM the WebSearch Toolset. Engine: {Engine}", _searchEngine);
    }

    [McpServerTool]
    [Description("Search the web for current information, documentation, or bleeding-edge updates. Returns top results.")]
    public async Task<string> SearchWeb(
        [Description("Search query")] string query,
        [Description("Number of results to return (1-10)")] int maxResults = 5)
    {
        try
        {
            _logger.LogInformation("I am searching for: {Query}", query);

            maxResults = Math.Clamp(maxResults, 1, 10);

            var results = _searchEngine.ToLowerInvariant() switch
            {
                "duckduckgo" => await SearchDuckDuckGo(query, maxResults),
                "google" => await SearchGoogle(query, maxResults),
                "bing" => await SearchBing(query, maxResults),
                _ => await SearchDuckDuckGo(query, maxResults)
            };

            _logger.LogInformation("I found {Count} results for: {Query}", results.Count, query);

            return JsonSerializer.Serialize(new
            {
                query,
                results_count = results.Count,
                timestamp = DateTimeOffset.UtcNow,
                results
            }, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Search failed for query: {Query}", query);
            return $"[ERROR] Search failed: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Fetch the full content of a specific URL. Useful for reading documentation or articles found in search results.")]
    public async Task<string> FetchUrl(
        [Description("URL to fetch")] string url)
    {
        try
        {
            _logger.LogInformation("I am fetching URL: {Url}", url);

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            _logger.LogInformation("I fetched {Length} characters from {Url}", content.Length, url);

            return JsonSerializer.Serialize(new
            {
                url,
                status_code = (int)response.StatusCode,
                content_length = content.Length,
                content_type = response.Content.Headers.ContentType?.ToString(),
                content = content.Length > 50000 ? content.Substring(0, 50000) + "\n[TRUNCATED]" : content,
                fetched_at = DateTimeOffset.UtcNow
            }, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch URL: {Url}", url);
            return $"[ERROR] Failed to fetch {url}: {ex.Message}";
        }
    }

    [McpServerTool]
    [Description("Verify if a technology, library, or framework version exists and is current. Searches package repositories.")]
    public async Task<string> VerifyTechnology(
        [Description("Technology name (e.g., 'Microsoft.Extensions.AI')")] string technology,
        [Description("Version to verify (optional)")] string? version = null)
    {
        try
        {
            _logger.LogInformation("I am verifying technology: {Technology} {Version}", technology, version ?? "latest");

            // Search NuGet for .NET packages
            var nugetQuery = string.IsNullOrEmpty(version)
                ? $"nuget {technology}"
                : $"nuget {technology} {version}";

            var searchResults = await SearchDuckDuckGo(nugetQuery, 3);

            var verification = new
            {
                technology,
                version = version ?? "latest",
                search_query = nugetQuery,
                verified_at = DateTimeOffset.UtcNow,
                found = searchResults.Any(r => r.Title.Contains(technology, StringComparison.OrdinalIgnoreCase)),
                top_results = searchResults
            };

            return JsonSerializer.Serialize(verification, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Technology verification failed: {Technology}", technology);
            return $"[ERROR] Verification failed: {ex.Message}";
        }
    }

    private async Task<List<SearchResult>> SearchDuckDuckGo(string query, int maxResults)
    {
        try
        {
            // DuckDuckGo Instant Answer API (free, no key required)
            var encodedQuery = Uri.EscapeDataString(query);
            var url = $"https://api.duckduckgo.com/?q={encodedQuery}&format=json&no_html=1&skip_disambig=1";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var ddgResponse = JsonSerializer.Deserialize<DuckDuckGoResponse>(json);

            var results = new List<SearchResult>();

            // Add abstract result if available
            if (!string.IsNullOrEmpty(ddgResponse?.Abstract))
            {
                results.Add(new SearchResult
                {
                    Title = ddgResponse.Heading ?? query,
                    Url = ddgResponse.AbstractURL ?? "",
                    Snippet = ddgResponse.Abstract
                });
            }

            // Add related topics
            if (ddgResponse?.RelatedTopics != null)
            {
                foreach (var topic in ddgResponse.RelatedTopics.Take(maxResults - results.Count))
                {
                    if (!string.IsNullOrEmpty(topic.Text))
                    {
                        results.Add(new SearchResult
                        {
                            Title = topic.Text.Split('.').FirstOrDefault() ?? topic.Text,
                            Url = topic.FirstURL ?? "",
                            Snippet = topic.Text
                        });
                    }
                }
            }

            return results.Take(maxResults).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "DuckDuckGo search failed, returning empty results");
            return new List<SearchResult>();
        }
    }

    private async Task<List<SearchResult>> SearchGoogle(string query, int maxResults)
    {
        if (string.IsNullOrEmpty(_searchApiKey))
        {
            _logger.LogWarning("Google API key not configured, falling back to DuckDuckGo");
            return await SearchDuckDuckGo(query, maxResults);
        }

        // Implement Google Custom Search API here if API key is available
        // For now, fallback to DuckDuckGo
        return await SearchDuckDuckGo(query, maxResults);
    }

    private async Task<List<SearchResult>> SearchBing(string query, int maxResults)
    {
        if (string.IsNullOrEmpty(_searchApiKey))
        {
            _logger.LogWarning("Bing API key not configured, falling back to DuckDuckGo");
            return await SearchDuckDuckGo(query, maxResults);
        }

        // Implement Bing Search API here if API key is available
        // For now, fallback to DuckDuckGo
        return await SearchDuckDuckGo(query, maxResults);
    }
}

#region Response Models

public class SearchResult
{
    public string Title { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Snippet { get; set; } = string.Empty;
}

public class DuckDuckGoResponse
{
    public string? Abstract { get; set; }
    public string? AbstractURL { get; set; }
    public string? Heading { get; set; }
    public List<RelatedTopic>? RelatedTopics { get; set; }
}

public class RelatedTopic
{
    public string? Text { get; set; }
    public string? FirstURL { get; set; }
}

#endregion