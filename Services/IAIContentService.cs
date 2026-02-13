using Kinshe.AIContentFactory.Models;

namespace Kinshe.AIContentFactory.Services;

public interface IAIContentService
{
    Task<List<ContentTopic>> DiscoverTrendingTopicsAsync();
    Task<Article> GenerateArticleAsync(ContentTopic topic);
    Task<string> OptimizeForSEOAsync(string content, string keyword);
    Task<List<string>> GenerateAffiliateRecommendationsAsync(string category);
}
