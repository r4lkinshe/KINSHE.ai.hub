namespace Kinshe.AIContentFactory.Models;

public class SEOMetadata
{
    public int Id { get; set; }
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;
    public string TargetKeyword { get; set; } = string.Empty;
    public int KeywordDifficulty { get; set; }
    public int SearchVolume { get; set; }
    public string SearchIntent { get; set; } = string.Empty;
    public string CanonicalUrl { get; set; } = string.Empty;
    public string OpenGraphTitle { get; set; } = string.Empty;
    public string OpenGraphDescription { get; set; } = string.Empty;
    public string OpenGraphImage { get; set; } = string.Empty;
    public string TwitterCardType { get; set; } = "summary_large_image";
    public string StructuredDataSchema { get; set; } = string.Empty;
    public int WordCount { get; set; }
    public decimal ReadabilityScore { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastOptimizedAt { get; set; }
}
