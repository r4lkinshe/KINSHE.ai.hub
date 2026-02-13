using Kinshe.AIContentFactory.Data;
using Kinshe.AIContentFactory.Models;
using Kinshe.AIContentFactory.Models.Dashboard;
using Microsoft.EntityFrameworkCore;

namespace Kinshe.AIContentFactory.Services;

public class ManagerDashboardService : IManagerDashboardService
{
    private readonly ContentFactoryContext _context;

    public ManagerDashboardService(ContentFactoryContext context)
    {
        _context = context;
    }

    public async Task<ManagerDashboardViewModel> GetDashboardDataAsync()
    {
        var model = new ManagerDashboardViewModel
        {
            Stats = await GetDashboardStatsAsync(),
            ArticlesRequiringReview = await GetArticlesRequiringReviewAsync(),
            PendingFactChecks = await GetPendingFactChecksAsync(),
            ActiveViolations = await GetActiveViolationsAsync(),
            RevenueOverview = await GetRevenueOverviewAsync(
                DateTime.Now.AddMonths(-1), 
                DateTime.Now
            ),
            TopPerformingContent = await GetTopPerformersAsync(10),
            AISpending = await GetAISpendingAsync(
                new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1),
                DateTime.Now
            )
        };

        return model;
    }

    public async Task<List<ArticleRiskSummary>> GetArticlesRequiringReviewAsync()
    {
        var articles = await _context.Articles
            .Where(a => a.RequiresHumanReview || 
                       a.Status == ArticleStatus.PendingApproval ||
                       a.RiskLevel >= ContentRiskLevel.High)
            .OrderByDescending(a => a.RiskLevel)
            .ThenByDescending(a => a.CreatedAt)
            .Select(a => new ArticleRiskSummary
            {
                ArticleId = a.Id,
                Title = a.Title,
                RiskLevel = a.RiskLevel,
                Status = a.Status,
                CreatedAt = a.CreatedAt,
                FailedFactChecks = a.FactCheckResults.Count(f => 
                    f.Status == VerificationStatus.Contradicted || 
                    f.Status == VerificationStatus.Unclear),
                PolicyViolations = a.PolicyViolations.Count(p => !p.IsResolved),
                PlagiarismScore = 0 // Will be calculated from PlagiarismCheckResult
            })
            .ToListAsync();

        // Get plagiarism scores separately
        foreach (var article in articles)
        {
            var plagCheck = await _context.PlagiarismCheckResults
                .Where(p => p.ArticleId == article.ArticleId)
                .OrderByDescending(p => p.CheckedAt)
                .FirstOrDefaultAsync();

            if (plagCheck != null)
            {
                article.PlagiarismScore = (decimal)(plagCheck.SimilarityPercentage * 100);
            }
        }

        return articles;
    }

    public async Task<List<PolicyViolationAlert>> GetActiveViolationsAsync()
    {
        return await _context.ContentPolicyViolations
            .Where(v => !v.IsResolved && v.Severity >= SeverityLevel.Medium)
            .OrderByDescending(v => v.Severity)
            .ThenByDescending(v => v.DetectedAt)
            .Select(v => new PolicyViolationAlert
            {
                ViolationId = v.Id,
                ArticleId = v.ArticleId,
                ArticleTitle = v.Article.Title,
                Type = v.Type,
                Severity = v.Severity,
                Description = v.Description,
                DetectedAt = v.DetectedAt
            })
            .ToListAsync();
    }

    public async Task<RevenueOverview> GetRevenueOverviewAsync(DateTime start, DateTime end)
    {
        var metrics = await _context.RevenueMetrics
            .Where(r => r.Date >= start && r.Date <= end)
            .ToListAsync();

        var totalAICost = await _context.AIOperationLogs
            .Where(l => l.ExecutedAt >= start && l.ExecutedAt <= end)
            .SumAsync(l => l.Cost);

        var totalRevenue = metrics.Sum(m => m.AdRevenue + m.AffiliateRevenue);

        return new RevenueOverview
        {
            TotalRevenue = totalRevenue,
            AdRevenue = metrics.Sum(m => m.AdRevenue),
            AffiliateRevenue = metrics.Sum(m => m.AffiliateRevenue),
            RevenueVsAICost = totalRevenue - totalAICost,
            TotalViews = metrics.Sum(m => m.TotalViews),
            TotalClicks = metrics.Sum(m => m.TotalClicks)
        };
    }

    public async Task<List<ContentPerformanceSummary>> GetTopPerformersAsync(int count = 10)
    {
        var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        var topPerformers = await _context.ContentPerformance
            .Where(p => p.Date >= startOfMonth)
            .GroupBy(p => new { p.ArticleId, p.Article.Title })
            .Select(g => new ContentPerformanceSummary
            {
                ArticleId = g.Key.ArticleId,
                Title = g.Key.Title,
                Views = g.Sum(p => p.PageViews),
                RevenueGenerated = g.Sum(p => p.RevenueGenerated),
                ConversionRate = g.Average(p => p.AffiliateConversionRate),
                GoogleSearchPosition = g.Average(p => p.GoogleSearchAvgPosition)
            })
            .OrderByDescending(s => s.RevenueGenerated)
            .Take(count)
            .ToListAsync();

        return topPerformers;
    }

    public async Task<List<AIOperationCostSummary>> GetAISpendingAsync(DateTime start, DateTime end)
    {
        var spending = await _context.AIOperationLogs
            .Where(l => l.ExecutedAt >= start && l.ExecutedAt <= end)
            .GroupBy(l => l.ModelUsed)
            .Select(g => new AIOperationCostSummary
            {
                ModelUsed = g.Key,
                OperationCount = g.Count(),
                TotalTokens = g.Sum(l => l.TokensUsed),
                TotalCost = g.Sum(l => l.Cost),
                Period = start
            })
            .OrderByDescending(s => s.TotalCost)
            .ToListAsync();

        return spending;
    }

    private async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var now = DateTime.Now;
        var startOfMonth = new DateTime(now.Year, now.Month, 1);

        var stats = new DashboardStats
        {
            TotalArticles = await _context.Articles.CountAsync(),
            ArticlesPendingApproval = await _context.Articles
                .CountAsync(a => a.Status == ArticleStatus.PendingApproval),
            ArticlesRequiringHumanReview = await _context.Articles
                .CountAsync(a => a.RequiresHumanReview && a.Status != ArticleStatus.Published),
            PublishedArticlesThisMonth = await _context.Articles
                .CountAsync(a => a.PublishedAt >= startOfMonth && a.Status == ArticleStatus.Published),
            HighRiskArticles = await _context.Articles
                .CountAsync(a => a.RiskLevel >= ContentRiskLevel.High && a.Status != ArticleStatus.Published),
            ActiveTopics = await _context.ContentTopics
                .CountAsync(t => !t.IsProcessed)
        };

        // Revenue this month
        var monthlyRevenue = await _context.RevenueMetrics
            .Where(r => r.Date >= startOfMonth)
            .SumAsync(r => r.AdRevenue + r.AffiliateRevenue);

        stats.TotalRevenueThisMonth = monthlyRevenue;

        // AI cost this month
        var monthlyCost = await _context.AIOperationLogs
            .Where(l => l.ExecutedAt >= startOfMonth)
            .SumAsync(l => l.Cost);

        stats.TotalAICostThisMonth = monthlyCost;

        return stats;
    }

    private async Task<List<FactCheckAlert>> GetPendingFactChecksAsync()
    {
        var pendingArticles = await _context.Articles
            .Where(a => a.Status == ArticleStatus.PendingApproval)
            .Include(a => a.FactCheckResults)
            .Select(a => new FactCheckAlert
            {
                ArticleId = a.Id,
                ArticleTitle = a.Title,
                TotalClaims = a.FactCheckResults.Count,
                VerifiedClaims = a.FactCheckResults.Count(f => f.Status == VerificationStatus.Verified),
                UnclearClaims = a.FactCheckResults.Count(f => f.Status == VerificationStatus.Unclear),
                ContradictedClaims = a.FactCheckResults.Count(f => f.Status == VerificationStatus.Contradicted),
                CheckedAt = a.FactCheckResults.Max(f => f.CheckedAt)
            })
            .Where(a => a.UnclearClaims > 0 || a.ContradictedClaims > 0)
            .OrderByDescending(a => a.CheckedAt)
            .ToListAsync();

        return pendingArticles;
    }
}
