namespace Kinshe.AIContentFactory.Models;

public class ArticleReviewMetadata
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    
    public double SimilarityScore { get; set; }
    public bool RequiresRewrite => SimilarityScore > 0.30;
    public bool IsHighSimilarity => SimilarityScore > 0.50;
    
    public int TotalFactChecks { get; set; }
    public int VerifiedClaims { get; set; }
    public int UnclearClaims { get; set; }
    public int ContradictedClaims { get; set; }
    public decimal AverageConfidenceScore { get; set; }
    
    public int PolicyViolationCount { get; set; }
    public int CriticalViolations { get; set; }
    public int HighViolations { get; set; }
    
    public bool HasRequiredDisclaimer { get; set; }
    public string? DisclaimerText { get; set; }
    
    public DateTime LastReviewedAt { get; set; } = DateTime.UtcNow;
    public string? ReviewedBy { get; set; }
    public string? Notes { get; set; }
    
    public bool PassesFactCheckThreshold => 
        ContradictedClaims == 0 && 
        UnclearClaims <= 3 && 
        AverageConfidenceScore >= 0.80m;
    
    public bool PassesPlagiarismCheck => SimilarityScore <= 0.30;
    
    public bool PassesPolicyCheck => 
        CriticalViolations == 0 && 
        HighViolations == 0;
    
    public bool IsSafeToPublish => 
        PassesFactCheckThreshold && 
        PassesPlagiarismCheck && 
        PassesPolicyCheck;
}
