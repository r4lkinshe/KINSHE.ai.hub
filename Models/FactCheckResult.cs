namespace Kinshe.AIContentFactory.Models;

public class FactCheckResult
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    public string FactualClaim { get; set; } = string.Empty;
    public VerificationStatus Status { get; set; }
    public string SourceUrls { get; set; } = string.Empty;
    public string VerificationDetails { get; set; } = string.Empty;
    public decimal ConfidenceScore { get; set; }
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;
    public string CheckedByModel { get; set; } = string.Empty;
    public bool RequiresHumanReview { get; set; }

    public string ClaimContext { get; set; } = string.Empty;
    public int SourceCount { get; set; }
    public int ConflictingSourceCount { get; set; }
    public DateTime? HumanReviewedAt { get; set; }
    public string? HumanReviewedBy { get; set; }
    public string? HumanReviewNotes { get; set; }
    public HumanReviewDecision? ReviewDecision { get; set; }
    public string? CorrectionSuggestion { get; set; }
    public bool IsBlocking { get; set; }

    public ICollection<SourceVerification> SourceVerifications { get; set; } = new List<SourceVerification>();
}

public class SourceVerification
{
    public int Id { get; set; }
    public int FactCheckResultId { get; set; }
    public FactCheckResult FactCheckResult { get; set; } = null!;
    public string SourceUrl { get; set; } = string.Empty;
    public string SourceTitle { get; set; } = string.Empty;
    public string SourceDomain { get; set; } = string.Empty;
    public SourceReliabilityLevel ReliabilityLevel { get; set; }
    public DateTime SourcePublishedDate { get; set; }
    public bool SupportsClai { get; set; }
    public string ExcerptText { get; set; } = string.Empty;
    public DateTime VerifiedAt { get; set; } = DateTime.UtcNow;
}

public enum VerificationStatus
{
    Verified,
    Unclear,
    Contradicted,
    PendingReview,
    HumanApproved,
    HumanRejected
}

public enum HumanReviewDecision
{
    Approved,
    RejectedRequiresCorrection,
    RejectedRemoveClaim,
    ApprovedWithDisclaimer
}

public enum SourceReliabilityLevel
{
    Unknown,
    Low,
    Medium,
    High,
    VeryHigh,
    AuthoritativeGovernment,
    AuthoritativeAcademic
}
