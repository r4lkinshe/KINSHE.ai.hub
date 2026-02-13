using Kinshe.AIContentFactory.Models;

namespace Kinshe.AIContentFactory.Services;

public interface IFactCheckService
{
    Task<List<FactCheckResult>> PerformFactCheckAsync(int articleId, string articleContent);
    Task<bool> RequiresHumanReviewAsync(int articleId);
    Task<FactCheckResult> VerifyClaimAsync(string claim, string context);
}

public interface IPlagiarismCheckService
{
    Task<PlagiarismCheckResult> CheckArticleAsync(int articleId, string content);
    Task<bool> PassesCopyrightCheckAsync(string content);
    Task<string> SuggestRewriteAsync(string content, List<string> matchedSources);
}

public interface IContentPolicyService
{
    Task<List<ContentPolicyViolation>> ScanForViolationsAsync(int articleId, string content);
    Task<bool> RequiresDisclaimerAsync(string content, string category);
    Task<string> GenerateDisclaimerAsync(ViolationType type);
    Task<bool> IsHighRiskCategoryAsync(string category);
}

public interface ISEOService
{
    Task<SEOMetadata> GenerateSEOMetadataAsync(int articleId, string content);
    Task<int> CalculateKeywordDifficultyAsync(string keyword);
    Task<int> GetSearchVolumeAsync(string keyword);
    Task<string> DetermineSearchIntentAsync(string keyword);
    Task<List<string>> SuggestRelatedKeywordsAsync(string primaryKeyword);
}

public interface IContentAuditService
{
    Task LogActionAsync(string action, string performedBy, int? articleId = null, string? details = null);
    Task<List<ContentAuditLog>> GetRecentActivityAsync(int count = 50);
    Task<List<ContentAuditLog>> GetArticleHistoryAsync(int articleId);
}

public interface IAIOperationLogger
{
    Task LogOperationAsync(string operationType, string model, string prompt, string response, 
        int tokens, decimal cost, int? articleId = null, int executionTimeMs = 0, bool success = true, string? error = null);
    Task<decimal> GetTotalCostForPeriodAsync(DateTime start, DateTime end);
    Task<Dictionary<string, decimal>> GetCostByModelAsync(DateTime start, DateTime end);
}
