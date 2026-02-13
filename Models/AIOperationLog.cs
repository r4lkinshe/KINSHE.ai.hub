namespace Kinshe.AIContentFactory.Models;

public class AIOperationLog
{
    public int Id { get; set; }
    public string OperationType { get; set; } = string.Empty;
    public string ModelUsed { get; set; } = string.Empty;
    public string Prompt { get; set; } = string.Empty;
    public string Response { get; set; } = string.Empty;
    public int TokensUsed { get; set; }
    public decimal Cost { get; set; }
    public int? ArticleId { get; set; }
    public Article? Article { get; set; }
    public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    public int ExecutionTimeMs { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}
