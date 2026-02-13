using Kinshe.AIContentFactory.Models.Dashboard;

namespace Kinshe.AIContentFactory.Services;

public interface IManagerDashboardService
{
    Task<ManagerDashboardViewModel> GetDashboardDataAsync();
    Task<List<ArticleRiskSummary>> GetArticlesRequiringReviewAsync();
    Task<List<PolicyViolationAlert>> GetActiveViolationsAsync();
    Task<RevenueOverview> GetRevenueOverviewAsync(DateTime start, DateTime end);
    Task<List<ContentPerformanceSummary>> GetTopPerformersAsync(int count = 10);
    Task<List<AIOperationCostSummary>> GetAISpendingAsync(DateTime start, DateTime end);
}
