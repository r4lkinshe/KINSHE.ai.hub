using Kinshe.AIContentFactory.Models;

namespace Kinshe.AIContentFactory.Services;

public interface IContentRiskService
{
    Task<ContentRiskAssessment> AssessArticleRiskAsync(int articleId);
    Task<ContentCategory> ClassifyContentAsync(string title, string body);
    Task<bool> CanAutoPublishAsync(ContentRiskAssessment assessment);
    Task<List<RiskFactor>> IdentifyRiskFactorsAsync(int articleId);
    Task<string> GenerateRequiredDisclaimerAsync(ContentCategory category, List<RiskFactor> risks);
}

public interface ILegalComplianceService
{
    Task<LegalComplianceRecord> AssessComplianceAsync(int articleId);
    Task<bool> AddRequiredDisclaimersAsync(int articleId);
    Task<string> GenerateMedicalDisclaimerAsync();
    Task<string> GenerateFinancialDisclaimerAsync();
    Task<string> GenerateLegalDisclaimerAsync();
    Task<string> GenerateAIDisclosureAsync();
    Task<bool> ValidateBeforePublishAsync(int articleId);
}

public interface ICopyrightComplianceService
{
    Task<double> CalculateSimilarityScoreAsync(string content);
    Task<bool> PassesCopyrightCheckAsync(int articleId);
    Task<string> SuggestRewriteAsync(string content, double similarityScore);
    Task<List<string>> FindMatchingSourcesAsync(string content);
}

public interface IContentReviewService
{
    Task<ArticleReviewMetadata> GetReviewMetadataAsync(int articleId);
    Task<bool> IsSafeToPublishAsync(int articleId);
    Task<PublishDecision> ReviewAndDecideAsync(int articleId, string reviewedBy, string notes);
    Task<List<string>> GetBlockingIssuesAsync(int articleId);
}
