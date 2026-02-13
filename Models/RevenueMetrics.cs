namespace Kinshe.AIContentFactory.Models;

public class RevenueMetrics
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public decimal AdRevenue { get; set; }
    public decimal AffiliateRevenue { get; set; }
    public int TotalViews { get; set; }
    public int TotalClicks { get; set; }
    public decimal ClickThroughRate { get; set; }
}
