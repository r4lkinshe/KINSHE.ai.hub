namespace Kinshe.AIContentFactory.Models;

public class UserReadingProfile
{
    public int Id { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    public DateTime ViewedAt { get; set; } = DateTime.UtcNow;
    public int TimeSpentSeconds { get; set; }
    public bool ClickedAffiliate { get; set; }
    public string? ClickedAffiliateUrl { get; set; }
    public string UserAgent { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
}

public class UserCategoryPreference
{
    public string SessionId { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public int ReadCount { get; set; }
    public DateTime LastRead { get; set; } = DateTime.UtcNow;
    public double AffinityScore { get; set; }
}
