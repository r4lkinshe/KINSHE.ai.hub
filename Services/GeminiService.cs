using System.Text;
using System.Text.Json;

namespace Kinshe.AIContentFactory.Services;

public interface IGeminiService
{
    Task<string> SummarizeArticleAsync(string articleText, string title);
    Task<List<string>> GenerateBulletPointsAsync(string articleText);
    Task<string> GenerateSeoHeadlineAsync(string title, string summary);
    Task<string> GenerateWeeklyNewsletterAsync(List<string> articleSummaries);
}

public class GeminiService : IGeminiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<GeminiService> _logger;
    private readonly string _apiKey;
    private const string GeminiApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.0-flash-exp:generateContent";

    public GeminiService(HttpClient httpClient, IConfiguration configuration, ILogger<GeminiService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
        _apiKey = _configuration["Gemini:ApiKey"] ?? throw new InvalidOperationException("Gemini API key not configured");
    }

    public async Task<string> SummarizeArticleAsync(string articleText, string title)
    {
        var prompt = $@"You are a professional tech journalist. Rewrite the following news story in exactly 250 words. 
Use a professional but accessible tone. Do not use the original author's exact phrasing.
Focus on the most important facts and implications.

Original Title: {title}

Original Article:
{articleText}

Write your 250-word summary now:";

        return await CallGeminiApiAsync(prompt);
    }

    public async Task<List<string>> GenerateBulletPointsAsync(string articleText)
    {
        var prompt = $@"Analyze this tech article and extract the THREE most important takeaways.
Format your response as a JSON array of strings, nothing else. Each point should be concise (under 15 words).

Article:
{articleText}

Return only a JSON array like: [""point 1"", ""point 2"", ""point 3""]";

        var response = await CallGeminiApiAsync(prompt);
        
        try
        {
            var points = JsonSerializer.Deserialize<List<string>>(response.Trim());
            return points ?? new List<string>();
        }
        catch
        {
            var lines = response.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Take(3)
                .ToList();
            return lines;
        }
    }

    public async Task<string> GenerateSeoHeadlineAsync(string title, string summary)
    {
        var prompt = $@"Create a catchy, SEO-optimized headline for this tech article. 
Requirements:
- Maximum 60 characters
- Include power words (Breaking, New, How, Why, etc.)
- Make it click-worthy but accurate

Original Title: {title}
Summary: {summary.Substring(0, Math.Min(200, summary.Length))}...

Write only the headline, nothing else:";

        var headline = await CallGeminiApiAsync(prompt);
        return headline.Trim().TrimEnd('.');
    }

    public async Task<string> GenerateWeeklyNewsletterAsync(List<string> articleSummaries)
    {
        var combinedSummaries = string.Join("\n\n---\n\n", articleSummaries.Take(3));

        var prompt = $@"You are writing the weekly 'Fresh Take' newsletter for Kinshe AI Hub - a tech and AI news platform.

Synthesize these three tech events from this week into a cohesive, conversational 400-word newsletter that:
- Connects the stories to show bigger industry trends
- Uses an engaging, insider tone (like you're talking to a tech-savvy friend)
- Ends with a forward-looking perspective on where the industry is heading
- Include ONE natural transition phrase between stories

This week's top stories:

{combinedSummaries}

Write the newsletter now (400 words):";

        return await CallGeminiApiAsync(prompt);
    }

    private async Task<string> CallGeminiApiAsync(string prompt)
    {
        try
        {
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.7,
                    topK = 40,
                    topP = 0.95,
                    maxOutputTokens = 1024
                }
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{GeminiApiUrl}?key={_apiKey}", content);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("Gemini API error: {StatusCode} - {Error}", response.StatusCode, errorContent);
                throw new HttpRequestException($"Gemini API failed: {response.StatusCode}");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonDocument.Parse(responseBody);

            var text = result.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return text ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Gemini API");
            throw;
        }
    }
}
