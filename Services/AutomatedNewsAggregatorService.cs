using Kinshe.AIContentFactory.Data;
using Kinshe.AIContentFactory.Models;
using Microsoft.EntityFrameworkCore;

namespace Kinshe.AIContentFactory.Services;

public class AutomatedNewsAggregatorService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<AutomatedNewsAggregatorService> _logger;
    private readonly TimeSpan _fetchInterval = TimeSpan.FromHours(2); // Fetch every 2 hours

    private readonly List<string> _techRssFeeds = new()
    {
        "https://techcrunch.com/feed/",
        "https://www.theverge.com/rss/index.xml",
        "https://feeds.arstechnica.com/arstechnica/index",
        "https://www.wired.com/feed/rss",
        "https://www.cnet.com/rss/news/"
    };

    public AutomatedNewsAggregatorService(
        IServiceProvider serviceProvider,
        ILogger<AutomatedNewsAggregatorService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Automated News Aggregator Service started");

        // Wait 30 seconds before first run
        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessNewsFeedsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in news aggregation cycle");
            }

            _logger.LogInformation("Next news fetch in {Interval}", _fetchInterval);
            await Task.Delay(_fetchInterval, stoppingToken);
        }
    }

    private async Task ProcessNewsFeedsAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ContentFactoryContext>();
        var rssService = scope.ServiceProvider.GetRequiredService<IRssFeedService>();
        var geminiService = scope.ServiceProvider.GetRequiredService<IGeminiService>();

        _logger.LogInformation("Fetching articles from {Count} RSS feeds", _techRssFeeds.Count);

        var allArticles = await rssService.FetchFromMultipleFeedsAsync(_techRssFeeds);

        _logger.LogInformation("Retrieved {Count} articles from RSS feeds", allArticles.Count);

        var processedCount = 0;

        foreach (var rssArticle in allArticles.Take(10)) // Process top 10 per cycle
        {
            try
            {
                // Check if we already processed this URL
                var exists = await context.Articles
                    .AnyAsync(a => a.Slug.Contains(CreateSlug(rssArticle.Title)));

                if (exists)
                {
                    _logger.LogDebug("Article already exists: {Title}", rssArticle.Title);
                    continue;
                }

                // AI Summary
                var summary = await geminiService.SummarizeArticleAsync(
                    rssArticle.Summary,
                    rssArticle.Title
                );

                // AI Headline
                var seoHeadline = await geminiService.GenerateSeoHeadlineAsync(
                    rssArticle.Title,
                    summary
                );

                // AI Bullet Points
                var bulletPoints = await geminiService.GenerateBulletPointsAsync(rssArticle.Summary);
                var whyMatters = string.Join("\n", bulletPoints.Select(b => $"• {b}"));

                // Create full article body
                var body = $@"
<div class='article-summary'>
    <p>{summary}</p>
</div>

<div class='why-matters'>
    <h3>Why This Matters</h3>
    {string.Join("", bulletPoints.Select(b => $"<p>• {b}</p>"))}
</div>

<div class='source'>
    <p><em>Source: <a href='{rssArticle.OriginalUrl}' target='_blank' rel='nofollow'>Read original article</a></em></p>
</div>";

                // Determine category
                var category = DetermineCategory(rssArticle.Categories, rssArticle.Title);

                var article = new Article
                {
                    Title = seoHeadline.Length > 200 ? seoHeadline.Substring(0, 197) + "..." : seoHeadline,
                    Slug = CreateSlug(seoHeadline),
                    Body = body,
                    MetaDescription = summary.Length > 160 ? summary.Substring(0, 157) + "..." : summary,
                    Status = ArticleStatus.PendingReview, // Requires human approval
                    Category = category,
                    CreatedAt = DateTime.UtcNow,
                    GeneratedByModel = "Gemini-2.0-Flash",
                    RequiresHumanReview = true,
                    RiskLevel = ContentRiskLevel.Low
                };

                context.Articles.Add(article);
                processedCount++;

                _logger.LogInformation("Created draft article: {Title}", article.Title);

                // Rate limiting - don't hammer the AI API
                await Task.Delay(2000);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing article: {Title}", rssArticle.Title);
            }
        }

        if (processedCount > 0)
        {
            await context.SaveChangesAsync();
            _logger.LogInformation("Successfully created {Count} new draft articles for review", processedCount);
        }
    }

    private string CreateSlug(string title)
    {
        var slug = title.ToLowerInvariant()
            .Replace(" ", "-")
            .Replace("'", "")
            .Replace("\"", "");

        // Remove special characters
        slug = new string(slug.Where(c => char.IsLetterOrDigit(c) || c == '-').ToArray());

        // Remove consecutive dashes
        while (slug.Contains("--"))
            slug = slug.Replace("--", "-");

        return slug.Trim('-').Substring(0, Math.Min(slug.Length, 200));
    }

    private string DetermineCategory(List<string> rssCategories, string title)
    {
        var titleLower = title.ToLowerInvariant();

        if (titleLower.Contains("ai") || titleLower.Contains("artificial intelligence") || titleLower.Contains("machine learning"))
            return "AI";

        if (titleLower.Contains("software") || titleLower.Contains("programming") || titleLower.Contains("developer"))
            return "Software Development";

        if (titleLower.Contains("hardware") || titleLower.Contains("processor") || titleLower.Contains("gpu") || titleLower.Contains("chip"))
            return "PC Hardware";

        if (titleLower.Contains("cloud") || titleLower.Contains("saas") || titleLower.Contains("platform"))
            return "Cloud & SaaS";

        if (titleLower.Contains("security") || titleLower.Contains("hack") || titleLower.Contains("breach") || titleLower.Contains("cyber"))
            return "Cybersecurity";

        if (rssCategories.Any())
            return rssCategories.First();

        return "General Tech";
    }
}
