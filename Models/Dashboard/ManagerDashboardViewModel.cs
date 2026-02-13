namespace Kinshe.AIContentFactory.Models.Dashboard;

public class ManagerDashboardViewModel
{
    public DashboardStats Stats { get; set; } = new();
    public List<ArticleRiskSummary> ArticlesRequiringReview { get; set; } = new();
    public List<FactCheckAlert> PendingFactChecks { get; set; } = new();
    public List<PolicyViolationAlert> ActiveViolations { get; set; } = new();
    public RevenueOverview RevenueOverview { get; set; } = new();
    public List<ContentPerformanceSummary> TopPerformingContent { get; set; } = new();
    public List<AIOperationCostSummary> AISpending { get; set; } = new();
}

public class DashboardStats
{
    public int TotalArticles { get; set; }
    public int ArticlesPendingApproval { get; set; }
    public int ArticlesRequiringHumanReview { get; set; }
    public int PublishedArticlesThisMonth { get; set; }
    public decimal TotalRevenueThisMonth { get; set; }
    public decimal TotalAICostThisMonth { get; set; }
    public int ActiveTopics { get; set; }
    public int HighRiskArticles { get; set; }
}

public class ArticleRiskSummary
{
    public int ArticleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public ContentRiskLevel RiskLevel { get; set; }
    public ArticleStatus Status { get; set; }
    public int FailedFactChecks { get; set; }
    public int PolicyViolations { get; set; }
    public decimal PlagiarismScore { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class FactCheckAlert
{
    public int ArticleId { get; set; }
    public string ArticleTitle { get; set; } = string.Empty;
    public int TotalClaims { get; set; }
    public int VerifiedClaims { get; set; }
    public int UnclearClaims { get; set; }
    public int ContradictedClaims { get; set; }
    public DateTime CheckedAt { get; set; }
}

public class PolicyViolationAlert
{
    public int ViolationId { get; set; }
    public int ArticleId { get; set; }
    public string ArticleTitle { get; set; } = string.Empty;
    public ViolationType Type { get; set; }
    public SeverityLevel Severity { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime DetectedAt { get; set; }
}

public class RevenueOverview
{
    public decimal TotalRevenue { get; set; }
    public decimal AdRevenue { get; set; }
    public decimal AffiliateRevenue { get; set; }
    public decimal RevenueVsAICost { get; set; }
    public int TotalViews { get; set; }
    public int TotalClicks { get; set; }
}

public class ContentPerformanceSummary
{
    public int ArticleId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Views { get; set; }
    public decimal RevenueGenerated { get; set; }
    public decimal ConversionRate { get; set; }
    public decimal GoogleSearchPosition { get; set; }
}

public class AIOperationCostSummary
{
    public string ModelUsed { get; set; } = string.Empty;
    public int OperationCount { get; set; }
    public int TotalTokens { get; set; }
    public decimal TotalCost { get; set; }
    public DateTime Period { get; set; }
}
