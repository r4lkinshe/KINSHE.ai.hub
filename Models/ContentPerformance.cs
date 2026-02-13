namespace Kinshe.AIContentFactory.Models;

public class ContentPerformance
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    public DateTime Date { get; set; }
    public int PageViews { get; set; }
    public int UniqueVisitors { get; set; }
    public int AvgTimeOnPageSeconds { get; set; }
    public decimal BounceRate { get; set; }
    public int ClickThroughsToAffiliate { get; set; }
    public decimal AffiliateConversionRate { get; set; }
    public decimal RevenueGenerated { get; set; }
    public int GoogleSearchImpressions { get; set; }
    public int GoogleSearchClicks { get; set; }
    public decimal GoogleSearchCTR { get; set; }
    public decimal GoogleSearchAvgPosition { get; set; }
    public int SocialShares { get; set; }
    public int BacklinksCount { get; set; }
}
