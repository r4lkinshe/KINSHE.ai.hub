using System.ServiceModel.Syndication;
using System.Xml;

namespace Kinshe.AIContentFactory.Services;

public interface IRssFeedService
{
    Task<List<RssArticle>> FetchArticlesAsync(string feedUrl);
    Task<List<RssArticle>> FetchFromMultipleFeedsAsync(List<string> feedUrls);
}

public class RssFeedService : IRssFeedService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<RssFeedService> _logger;

    public RssFeedService(HttpClient httpClient, ILogger<RssFeedService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<RssArticle>> FetchArticlesAsync(string feedUrl)
    {
        var articles = new List<RssArticle>();

        try
        {
            var feedContent = await _httpClient.GetStringAsync(feedUrl);
            
            using var xmlReader = XmlReader.Create(new StringReader(feedContent));
            var feed = SyndicationFeed.Load(xmlReader);

            foreach (var item in feed.Items)
            {
                articles.Add(new RssArticle
                {
                    Title = item.Title?.Text ?? "Untitled",
                    Summary = GetSummary(item),
                    OriginalUrl = item.Links.FirstOrDefault()?.Uri.ToString() ?? string.Empty,
                    PublishedDate = item.PublishDate.DateTime,
                    Author = GetAuthor(item),
                    Categories = item.Categories.Select(c => c.Name).ToList(),
                    FeedSource = feedUrl
                });
            }

            _logger.LogInformation("Fetched {Count} articles from {FeedUrl}", articles.Count, feedUrl);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching RSS feed from {FeedUrl}", feedUrl);
        }

        return articles;
    }

    public async Task<List<RssArticle>> FetchFromMultipleFeedsAsync(List<string> feedUrls)
    {
        var allArticles = new List<RssArticle>();
        var tasks = feedUrls.Select(url => FetchArticlesAsync(url));
        var results = await Task.WhenAll(tasks);

        foreach (var articles in results)
        {
            allArticles.AddRange(articles);
        }

        return allArticles
            .OrderByDescending(a => a.PublishedDate)
            .Take(50)
            .ToList();
    }

    private string GetSummary(SyndicationItem item)
    {
        if (item.Summary != null)
            return item.Summary.Text;

        if (item.Content is TextSyndicationContent content)
            return content.Text;

        return string.Empty;
    }

    private string GetAuthor(SyndicationItem item)
    {
        var author = item.Authors.FirstOrDefault();
        return author?.Name ?? author?.Email ?? "Unknown";
    }
}

public class RssArticle
{
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public string OriginalUrl { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public string Author { get; set; } = string.Empty;
    public List<string> Categories { get; set; } = new();
    public string FeedSource { get; set; } = string.Empty;
}
