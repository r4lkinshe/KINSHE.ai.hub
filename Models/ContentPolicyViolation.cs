namespace Kinshe.AIContentFactory.Models;

public class ContentPolicyViolation
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    public ViolationType Type { get; set; }
    public SeverityLevel Severity { get; set; }
    public string Description { get; set; } = string.Empty;
    public string DetectedContent { get; set; } = string.Empty;
    public DateTime DetectedAt { get; set; } = DateTime.UtcNow;
    public string DetectedBy { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? ResolvedBy { get; set; }
    public string? ResolutionNotes { get; set; }
}

public enum ViolationType
{
    MedicalAdvice,
    FinancialAdvice,
    LegalAdvice,
    HateSpeech,
    ExplicitContent,
    MisinformationRisk,
    CopyrightConcern,
    OtherPolicyViolation
}

public enum SeverityLevel
{
    Low,
    Medium,
    High,
    Critical
}
