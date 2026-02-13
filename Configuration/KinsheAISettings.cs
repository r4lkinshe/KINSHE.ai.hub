namespace Kinshe.AIContentFactory.Configuration;

public class ContentPolicySettings
{
    public List<string> HighRiskCategories { get; set; } = new()
    {
        "Health", "Medical", "MentalHealth", "Nutrition",
        "Finance", "Investment", "Cryptocurrency", "PersonalFinance",
        "Legal", "ReguatoryCompliance",
        "Sensitive", "Political", "Religious"
    };

    public List<string> ProhibitedTopics { get; set; } = new()
    {
        "How to make illegal drugs",
        "How to hack systems illegally",
        "Extreme violence instructions",
        "Self-harm instructions",
        "Dangerous medical procedures without qualification"
    };

    public double PlagiarismThreshold { get; set; } = 0.30;

    public double HighSimilarityThreshold { get; set; } = 0.50;

    public int MinimumFactCheckConfidence { get; set; } = 80;

    public int MaxContradictedClaims { get; set; } = 0;

    public int MaxUnclearClaims { get; set; } = 3;

    public bool RequireHumanReviewForHighRisk { get; set; } = true;

    public bool BlockPublishOnCriticalViolations { get; set; } = true;

    public bool RequireLegalReviewForAdvice { get; set; } = true;

    public Dictionary<string, string> DisclaimerTemplates { get; set; } = new()
    {
        ["AI"] = "This content was generated with the assistance of artificial intelligence and reviewed by human editors. While we strive for accuracy, the information is provided for general informational purposes only.",

        ["Health"] = "⚠️ MEDICAL DISCLAIMER: This content is AI-generated for informational purposes only and should not be considered medical advice. The information provided is not intended to diagnose, treat, cure, or prevent any disease. Always consult a qualified healthcare professional before making any health-related decisions or changes to your medical treatment.",

        ["Finance"] = "⚠️ FINANCIAL DISCLAIMER: This content is AI-generated for informational purposes only and should not be considered financial, investment, or tax advice. Financial markets involve risk, and past performance does not guarantee future results. Always consult a licensed financial advisor or certified accountant before making investment decisions or financial commitments.",

        ["Legal"] = "⚠️ LEGAL DISCLAIMER: This content is AI-generated for informational purposes only and should not be considered legal advice. Laws vary by jurisdiction and change over time. Always consult a licensed attorney in your jurisdiction for legal guidance specific to your situation.",

        ["Affiliate"] = "🔗 AFFILIATE DISCLOSURE: This article contains affiliate links. If you make a purchase through these links, we may earn a commission at no additional cost to you. We only recommend products and services we believe provide value.",

        ["Sponsored"] = "💼 SPONSORED CONTENT: This content is sponsored by [Brand Name]. While we maintain editorial independence, we were compensated for creating this content."
    };

    public int MinSourcesForVerification { get; set; } = 3;

    public List<string> TrustedSourceDomains { get; set; } = new()
    {
        "cdc.gov", "who.int", "nih.gov", "fda.gov",
        "sec.gov", "federalreserve.gov", "treasury.gov",
        "justice.gov", "supremecourt.gov",
        "scholar.google.com", "pubmed.gov",
        "reuters.com", "apnews.com", "bbc.com"
    };
}

public class AIServiceSettings
{
    public string PrimaryModel { get; set; } = "gpt-4";
    public string FactCheckModel { get; set; } = "gpt-4";
    public string EditorModel { get; set; } = "gpt-4";
    public string ClassificationModel { get; set; } = "gpt-4";
    public string ComplianceModel { get; set; } = "gpt-4";

    public int MaxTokensPerGeneration { get; set; } = 4000;
    public int MaxTokensFactCheck { get; set; } = 2000;
    public int MaxTokensClassification { get; set; } = 1000;

    public decimal CostPerToken { get; set; } = 0.00003m;
    public int MaxRetries { get; set; } = 3;
    public int TimeoutSeconds { get; set; } = 120;

    public double Temperature { get; set; } = 0.7;
    public double FactCheckTemperature { get; set; } = 0.3;
}

public class SEOSettings
{
    public int MinWordCount { get; set; } = 800;
    public int MaxWordCount { get; set; } = 3000;
    public int OptimalWordCount { get; set; } = 1500;
    public int MetaDescriptionMaxLength { get; set; } = 160;
    public int TitleMaxLength { get; set; } = 60;
    public List<string> PriorityCategories { get; set; } = new()
    {
        "AI Tools", "AI for Business", "AI Tutorials", "AI News"
    };
}

public class CacheSettings
{
    public int DefaultCacheDurationMinutes { get; set; } = 60;
    public int PopularArticleCacheDurationMinutes { get; set; } = 120;
    public int TopicPageCacheDurationMinutes { get; set; } = 30;
    public bool EnableCaching { get; set; } = true;
}

public class LegalComplianceSettings
{
    public bool EnforceStrictCompliance { get; set; } = true;

    public bool RequireAIDisclosure { get; set; } = true;

    public bool RequireDisclaimerForMedical { get; set; } = true;
    public bool RequireDisclaimerForFinancial { get; set; } = true;
    public bool RequireDisclaimerForLegal { get; set; } = true;

    public bool RequireAffiliateDisclosure { get; set; } = true;
    public bool RequireSponsorshipDisclosure { get; set; } = true;

    public bool BlockMedicalClaimsWithoutReview { get; set; } = true;
    public bool BlockFinancialPromisesWithoutReview { get; set; } = true;
    public bool BlockGuaranteesWithoutReview { get; set; } = true;

    public int MinimumHumanReviewDelayHours { get; set; } = 24;

    public List<string> RequireLegalReviewKeywords { get; set; } = new()
    {
        "guaranteed", "cure", "treat", "diagnose",
        "investment opportunity", "risk-free", "guaranteed returns",
        "legal advice", "you should sue", "your rights"
    };
}
