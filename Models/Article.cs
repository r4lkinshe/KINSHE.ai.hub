namespace Kinshe.AIContentFactory.Models;

public class Article
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string MetaDescription { get; set; } = string.Empty;
    public string Keywords { get; set; } = string.Empty;
    public ArticleStatus Status { get; set; } = ArticleStatus.Draft;
    public decimal ProjectedRevenueScore { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PublishedAt { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? ApprovedBy { get; set; }
    public int ViewCount { get; set; }
    public int ClickCount { get; set; }
    public string Category { get; set; } = string.Empty;
    public string FeaturedImageUrl { get; set; } = string.Empty;
    public List<string> AffiliateLinks { get; set; } = new();

    public string GeneratedByModel { get; set; } = string.Empty;
    public string? SourceTopicId { get; set; }
    public ContentRiskLevel RiskLevel { get; set; } = ContentRiskLevel.Low;
    public bool RequiresHumanReview { get; set; }
    public string? ReviewNotes { get; set; }
    public DateTime? LastEditedAt { get; set; }
    public string? LastEditedBy { get; set; }

    public ICollection<FactCheckResult> FactCheckResults { get; set; } = new List<FactCheckResult>();
    public ICollection<PlagiarismCheckResult> PlagiarismChecks { get; set; } = new List<PlagiarismCheckResult>();
    public ICollection<ContentAuditLog> AuditLogs { get; set; } = new List<ContentAuditLog>();
    public ICollection<AIOperationLog> AIOperations { get; set; } = new List<AIOperationLog>();
    public ICollection<ContentPolicyViolation> PolicyViolations { get; set; } = new List<ContentPolicyViolation>();
    public ICollection<ContentPerformance> PerformanceMetrics { get; set; } = new List<ContentPerformance>();
    public SEOMetadata? SEOMetadata { get; set; }
}

public enum ContentRiskLevel
{
    Low,
    Medium,
    High,
    Critical
}

public enum ArticleStatus
{
    Draft,
    PendingReview,
    PendingApproval,
    Approved,
    Published,
    Rejected,
    Archived
}
