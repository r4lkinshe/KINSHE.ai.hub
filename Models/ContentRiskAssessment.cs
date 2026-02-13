namespace Kinshe.AIContentFactory.Models;

public class ContentRiskAssessment
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    
    public ContentCategory Category { get; set; }
    public ContentRiskLevel OverallRiskLevel { get; set; }
    public LegalRiskLevel LegalRisk { get; set; }
    public ReputationalRiskLevel ReputationalRisk { get; set; }
    
    public bool CanAutoPublish { get; set; }
    public bool RequiresLegalReview { get; set; }
    public bool RequiresFactCheck { get; set; }
    public bool RequiresDisclaimer { get; set; }
    public string? RequiredDisclaimerText { get; set; }
    
    public int FactCheckScore { get; set; }
    public int PlagiarismScore { get; set; }
    public int PolicyComplianceScore { get; set; }
    
    public decimal OverallConfidenceScore { get; set; }
    
    public DateTime AssessedAt { get; set; } = DateTime.UtcNow;
    public string AssessedByModel { get; set; } = string.Empty;
    
    public DateTime? HumanReviewedAt { get; set; }
    public string? HumanReviewedBy { get; set; }
    public PublishDecision? PublishDecision { get; set; }
    public string? ReviewNotes { get; set; }
    
    public string RiskFactorsJson { get; set; } = "[]";
    public string MitigationStepsJson { get; set; } = "[]";
}

public enum ContentCategory
{
    General,
    Technology,
    Business,
    Marketing,
    Education,
    Entertainment,
    News,
    Opinion,
    
    Health,
    Medical,
    MentalHealth,
    Nutrition,
    
    Finance,
    Investment,
    Cryptocurrency,
    PersonalFinance,
    
    Legal,
    RegulatoryCompliance,
    
    Sensitive,
    Political,
    Religious,
    AdultContent,
    
    Other
}

public enum LegalRiskLevel
{
    None,
    VeryLow,
    Low,
    Medium,
    High,
    VeryHigh,
    Critical
}

public enum ReputationalRiskLevel
{
    None,
    Low,
    Medium,
    High,
    Severe
}

public enum PublishDecision
{
    Approved,
    ApprovedWithEdits,
    ApprovedWithDisclaimer,
    Rejected,
    RequiresRewrite,
    Deferred
}

public class RiskFactor
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Mitigation { get; set; } = string.Empty;
}

public class MitigationStep
{
    public string Action { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
}
