using Kinshe.AIContentFactory.Models;
using System.Text.Json;

namespace Kinshe.AIContentFactory.Services;

public class AIContentService : IAIContentService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;
    private readonly ILogger<AIContentService> _logger;

    public AIContentService(
        IConfiguration configuration,
        HttpClient httpClient,
        ILogger<AIContentService> logger)
    {
        _configuration = configuration;
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<ContentTopic>> DiscoverTrendingTopicsAsync()
    {
        _logger.LogInformation("Discovering trending AI topics...");

        var topics = new List<ContentTopic>
        {
            new ContentTopic
            {
                Topic = "Best AI Tools for Small Business in 2024",
                Category = "AI Tools",
                TrendingScore = 95,
                EstimatedTrafficPotential = 15000,
                AffiliateOpportunityScore = 8.5m
            },
            new ContentTopic
            {
                Topic = "How to Use ChatGPT for Content Marketing",
                Category = "AI Tutorials",
                TrendingScore = 88,
                EstimatedTrafficPotential = 12000,
                AffiliateOpportunityScore = 6.0m
            },
            new ContentTopic
            {
                Topic = "AI Image Generators: Midjourney vs DALL-E 3 vs Stable Diffusion",
                Category = "AI Comparisons",
                TrendingScore = 92,
                EstimatedTrafficPotential = 18000,
                AffiliateOpportunityScore = 7.8m
            }
        };

        return await Task.FromResult(topics);
    }

    public async Task<Article> GenerateArticleAsync(ContentTopic topic)
    {
        _logger.LogInformation("Generating article for topic: {Topic}", topic.Topic);

        var article = new Article
        {
            Title = topic.Topic,
            Slug = GenerateSlug(topic.Topic),
            Body = GeneratePlaceholderContent(topic),
            MetaDescription = $"Discover {topic.Topic}. Expert insights and recommendations for maximizing your AI workflow.",
            Keywords = ExtractKeywords(topic.Topic),
            Category = topic.Category,
            Status = ArticleStatus.PendingApproval,
            ProjectedRevenueScore = topic.AffiliateOpportunityScore * 10,
            AffiliateLinks = await GenerateAffiliateRecommendationsAsync(topic.Category)
        };

        return article;
    }

    public async Task<string> OptimizeForSEOAsync(string content, string keyword)
    {
        _logger.LogInformation("Optimizing content for keyword: {Keyword}", keyword);
        return await Task.FromResult(content);
    }

    public async Task<List<string>> GenerateAffiliateRecommendationsAsync(string category)
    {
        var links = category switch
        {
            "AI Tools" => new List<string>
            {
                "https://partner.example.com/chatgpt-plus",
                "https://partner.example.com/jasper-ai",
                "https://partner.example.com/copy-ai"
            },
            "AI Tutorials" => new List<string>
            {
                "https://partner.example.com/ai-course",
                "https://partner.example.com/udemy-ai"
            },
            _ => new List<string>()
        };

        return await Task.FromResult(links);
    }

    private string GenerateSlug(string title)
    {
        return title.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace(":", "")
            .Replace("?", "")
            .Replace("!", "");
    }

    private string ExtractKeywords(string topic)
    {
        return string.Join(", ", topic.Split(' ')
            .Where(w => w.Length > 3)
            .Take(5));
    }

    private string GeneratePlaceholderContent(ContentTopic topic)
    {
        return $@"
<h2>Introduction</h2>
<p>In today's rapidly evolving digital landscape, {topic.Topic} has become a critical consideration for professionals and businesses alike.</p>

<h2>Why This Matters</h2>
<p>Understanding {topic.Topic} can give you a significant competitive advantage. Here's what you need to know.</p>

<h2>Top Recommendations</h2>
<p>Based on extensive research and testing, we've identified the best solutions in this space.</p>

<h3>Option 1: [Tool Name]</h3>
<p>This powerful solution offers exceptional value for [use case]. Perfect for [audience].</p>
<p><strong><a href='[AFFILIATE_LINK_1]' target='_blank'>Try [Tool Name] Free →</a></strong></p>

<h3>Option 2: [Alternative Tool]</h3>
<p>For those seeking [different benefit], this alternative provides excellent results.</p>
<p><strong><a href='[AFFILIATE_LINK_2]' target='_blank'>Get Started with [Tool] →</a></strong></p>

<h2>Conclusion</h2>
<p>Mastering {topic.Topic} is essential for staying ahead in {topic.Category}. Start implementing these strategies today.</p>

<p><em>Note: This article contains affiliate links. We may earn a commission at no extra cost to you.</em></p>
";
    }
}
