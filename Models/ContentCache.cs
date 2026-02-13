namespace Kinshe.AIContentFactory.Models;

public class ContentCache
{
    public int Id { get; set; }
    public string CacheKey { get; set; } = string.Empty;
    public int? ArticleId { get; set; }
    public Article? Article { get; set; }
    public string CachedContent { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public int HitCount { get; set; }
    public DateTime? LastAccessedAt { get; set; }
}
