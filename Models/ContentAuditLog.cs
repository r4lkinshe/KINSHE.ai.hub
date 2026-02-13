namespace Kinshe.AIContentFactory.Models;

public class ContentAuditLog
{
    public int Id { get; set; }
    public int? ArticleId { get; set; }
    public Article? Article { get; set; }
    public string Action { get; set; } = string.Empty;
    public string PerformedBy { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? IPAddress { get; set; }
    public string? UserAgent { get; set; }
    public string? PreviousState { get; set; }
    public string? NewState { get; set; }
}
