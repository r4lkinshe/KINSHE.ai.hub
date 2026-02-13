namespace Kinshe.AIContentFactory.Models;

public class LegalComplianceRecord
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    
    public bool IsAiGenerated { get; set; } = true;
    public bool HasAiDisclosure { get; set; }
    public string? AiDisclosureText { get; set; }
    
    public bool ContainsMedicalAdvice { get; set; }
    public bool ContainsFinancialAdvice { get; set; }
    public bool ContainsLegalAdvice { get; set; }
    public bool ContainsProfessionalAdvice { get; set; }
    
    public bool HasAppropriateMedicalDisclaimer { get; set; }
    public bool HasAppropriateFinancialDisclaimer { get; set; }
    public bool HasAppropriateLegalDisclaimer { get; set; }
    
    public bool ContainsAffiliateLinks { get; set; }
    public bool HasAffiliateDisclosure { get; set; }
    
    public bool ContainsSponsoredContent { get; set; }
    public bool HasSponsorshipDisclosure { get; set; }
    
    public bool UsesPersonalData { get; set; }
    public bool HasPrivacyNotice { get; set; }
    
    public bool MakesMedicalClaims { get; set; }
    public bool MakesFinancialPromises { get; set; }
    public bool MakesGuarantees { get; set; }
    
    public string? ProhibitedContentFlags { get; set; }
    public string? ComplianceNotes { get; set; }
    
    public DateTime AssessedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastUpdatedAt { get; set; }
    
    public bool IsFullyCompliant => 
        HasAiDisclosure &&
        (!ContainsMedicalAdvice || HasAppropriateMedicalDisclaimer) &&
        (!ContainsFinancialAdvice || HasAppropriateFinancialDisclaimer) &&
        (!ContainsLegalAdvice || HasAppropriateLegalDisclaimer) &&
        (!ContainsAffiliateLinks || HasAffiliateDisclosure) &&
        (!ContainsSponsoredContent || HasSponsorshipDisclosure) &&
        string.IsNullOrEmpty(ProhibitedContentFlags);
    
    public string GetMissingCompliance()
    {
        var missing = new List<string>();
        
        if (!HasAiDisclosure) missing.Add("AI disclosure");
        if (ContainsMedicalAdvice && !HasAppropriateMedicalDisclaimer) missing.Add("Medical disclaimer");
        if (ContainsFinancialAdvice && !HasAppropriateFinancialDisclaimer) missing.Add("Financial disclaimer");
        if (ContainsLegalAdvice && !HasAppropriateLegalDisclaimer) missing.Add("Legal disclaimer");
        if (ContainsAffiliateLinks && !HasAffiliateDisclosure) missing.Add("Affiliate disclosure");
        if (ContainsSponsoredContent && !HasSponsorshipDisclosure) missing.Add("Sponsorship disclosure");
        if (!string.IsNullOrEmpty(ProhibitedContentFlags)) missing.Add($"Prohibited content: {ProhibitedContentFlags}");
        
        return missing.Any() ? string.Join(", ", missing) : "All compliant";
    }
}
