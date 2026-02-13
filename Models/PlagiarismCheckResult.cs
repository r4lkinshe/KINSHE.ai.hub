namespace Kinshe.AIContentFactory.Models;

public class PlagiarismCheckResult
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    public decimal SimilarityPercentage { get; set; }
    public string MatchedSources { get; set; } = string.Empty;
    public PlagiarismRiskLevel RiskLevel { get; set; }
    public string Details { get; set; } = string.Empty;
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
    public bool PassedCheck { get; set; }
    public string? RewriteNeeded { get; set; }
}

public enum PlagiarismRiskLevel
{
    Low,
    Medium,
    High,
    Critical
}
