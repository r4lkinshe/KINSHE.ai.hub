namespace Kinshe.AIContentFactory.Models;

public class AdCampaign
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string AffiliateLink { get; set; } = string.Empty;
    public string CallToActionText { get; set; } = "Learn More";
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
    public bool IsActive { get; set; } = true;
    public AdType AdType { get; set; } = AdType.Banner;
    public AdPlacement Placement { get; set; } = AdPlacement.Sidebar;
    public decimal CommissionRate { get; set; }
    public DateTime StartDate { get; set; } = DateTime.UtcNow;
    public DateTime? EndDate { get; set; }
    public int Impressions { get; set; }
    public int Clicks { get; set; }
    public decimal Revenue { get; set; }
    public int Priority { get; set; } = 5;
    public string? TargetAudience { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum AdType
{
    Banner,
    InArticle,
    Sidebar,
    Newsletter,
    PopupModal
}

public enum AdPlacement
{
    TopBanner,
    Sidebar,
    InArticleTop,
    InArticleMiddle,
    InArticleBottom,
    Footer,
    NewsletterHeader,
    NewsletterFooter
}
