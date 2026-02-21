using Kinshe.AIContentFactory.Data;
using Kinshe.AIContentFactory.Models;
using Microsoft.EntityFrameworkCore;

namespace Kinshe.AIContentFactory.Services;

public interface ITargetedAdService
{
    Task<AdCampaign?> GetTargetedAdForUserAsync(string sessionId);
    Task TrackArticleViewAsync(string sessionId, int articleId, string userAgent, string ipAddress);
    Task TrackAffiliateClickAsync(string sessionId, string affiliateUrl);
}

public class TargetedAdService : ITargetedAdService
{
    private readonly ContentFactoryContext _context;
    private readonly ILogger<TargetedAdService> _logger;

    public TargetedAdService(ContentFactoryContext context, ILogger<TargetedAdService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<AdCampaign?> GetTargetedAdForUserAsync(string sessionId)
    {
        try
        {
            // Get user's reading history
            var userViews = await _context.UserReadingProfiles
                .Where(u => u.SessionId == sessionId)
                .Include(u => u.Article)
                .OrderByDescending(u => u.ViewedAt)
                .Take(10)
                .ToListAsync();

            if (userViews.Any())
            {
                // Determine their favorite category
                var categoryPreference = userViews
                    .GroupBy(v => v.Article.Category)
                    .OrderByDescending(g => g.Count())
                    .First()
                    .Key;

                // Try to find an ad matching their interest
                var categoryId = await _context.Categories
                    .Where(c => c.Name == categoryPreference)
                    .Select(c => (int?)c.Id)
                    .FirstOrDefaultAsync();

                if (categoryId.HasValue)
                {
                    var targetedAd = await _context.AdCampaigns
                        .Where(a => a.IsActive 
                                 && a.CategoryId == categoryId
                                 && (a.EndDate == null || a.EndDate > DateTime.UtcNow))
                        .OrderByDescending(a => a.Priority)
                        .ThenBy(a => Guid.NewGuid()) // Randomize within same priority
                        .FirstOrDefaultAsync();

                    if (targetedAd != null)
                    {
                        targetedAd.Impressions++;
                        await _context.SaveChangesAsync();
                        _logger.LogDebug("Serving targeted ad {AdId} for category {Category}", 
                            targetedAd.Id, categoryPreference);
                        return targetedAd;
                    }
                }
            }

            // Fallback: serve a random active ad
            var fallbackAd = await _context.AdCampaigns
                .Where(a => a.IsActive && (a.EndDate == null || a.EndDate > DateTime.UtcNow))
                .OrderByDescending(a => a.Priority)
                .ThenBy(a => Guid.NewGuid())
                .FirstOrDefaultAsync();

            if (fallbackAd != null)
            {
                fallbackAd.Impressions++;
                await _context.SaveChangesAsync();
            }

            return fallbackAd;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting targeted ad for session {SessionId}", sessionId);
            return null;
        }
    }

    public async Task TrackArticleViewAsync(string sessionId, int articleId, string userAgent, string ipAddress)
    {
        try
        {
            var profile = new UserReadingProfile
            {
                SessionId = sessionId,
                ArticleId = articleId,
                ViewedAt = DateTime.UtcNow,
                UserAgent = userAgent,
                IpAddress = ipAddress
            };

            _context.UserReadingProfiles.Add(profile);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error tracking article view");
        }
    }

    public async Task TrackAffiliateClickAsync(string sessionId, string affiliateUrl)
    {
        try
        {
            var recentView = await _context.UserReadingProfiles
                .Where(u => u.SessionId == sessionId)
                .OrderByDescending(u => u.ViewedAt)
                .FirstOrDefaultAsync();

            if (recentView != null)
            {
                recentView.ClickedAffiliate = true;
                recentView.ClickedAffiliateUrl = affiliateUrl;
                await _context.SaveChangesAsync();

                _logger.LogInformation("Affiliate click tracked: {Url}", affiliateUrl);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error tracking affiliate click");
        }
    }
}
