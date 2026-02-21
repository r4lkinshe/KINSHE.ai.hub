namespace Kinshe.AIContentFactory.Models;

public class NewsletterCampaign
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string HtmlContent { get; set; } = string.Empty;
    public string PlainTextContent { get; set; } = string.Empty;
    public DateTime? ScheduledFor { get; set; }
    public DateTime? SentAt { get; set; }
    public NewsletterStatus Status { get; set; } = NewsletterStatus.Draft;
    public int TotalRecipients { get; set; }
    public int DeliveredCount { get; set; }
    public int OpenedCount { get; set; }
    public int ClickedCount { get; set; }
    public int UnsubscribedCount { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;

    public ICollection<NewsletterArticle> FeaturedArticles { get; set; } = new List<NewsletterArticle>();
}

public class NewsletterArticle
{
    public int NewsletterCampaignId { get; set; }
    public NewsletterCampaign NewsletterCampaign { get; set; } = null!;

    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;

    public int DisplayOrder { get; set; }
}

public enum NewsletterStatus
{
    Draft,
    Scheduled,
    Sending,
    Sent,
    Failed
}
