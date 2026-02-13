namespace Kinshe.AIContentFactory.Models;

public class ContentTopic
{
    public int Id { get; set; }
    public string Topic { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int TrendingScore { get; set; }
    public decimal EstimatedTrafficPotential { get; set; }
    public decimal AffiliateOpportunityScore { get; set; }
    public DateTime DiscoveredAt { get; set; } = DateTime.UtcNow;
    public bool IsProcessed { get; set; }
    public int? GeneratedArticleId { get; set; }
}
