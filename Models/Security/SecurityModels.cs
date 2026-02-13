namespace Kinshe.AIContentFactory.Models.Security;

// Enums
public enum SecurityEventType
{
    FailedLogin,
    SuccessfulLogin,
    IpBanned,
    RateLimitExceeded,
    InvalidInput,
    SqlInjectionAttempt,
    XssAttempt,
    PromptInjectionAttempt,
    UnauthorizedAccess,
    SuspiciousActivity,
    ApiCall,
    InvalidApiKey,
    DataBreach,
    SystemCompromise
}

public enum SecuritySeverity
{
    Low,
    Medium,
    High,
    Critical
}

public enum InputValidationType
{
    AlphanumericWithSpaces,
    Email,
    Url,
    NoScriptTags,
    NoSqlInjection,
    SafeFilename,
    NoPromptInjection
}

public class SecurityEvent
{
    public int Id { get; set; }
    public SecurityEventType EventType { get; set; }
    public SecuritySeverity Severity { get; set; }
    public string? UserId { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? RequestPath { get; set; }
    public string? RequestMethod { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? AdditionalData { get; set; }
    public bool IsResolved { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public string? ResolvedBy { get; set; }
    public string? Resolution { get; set; }
}

public class BannedIp
{
    public int Id { get; set; }
    public string IpAddress { get; set; } = string.Empty;
    public DateTime BannedAt { get; set; } = DateTime.UtcNow;
    public DateTime BannedUntil { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public string? BannedBy { get; set; }
    public int ViolationCount { get; set; }
    public string? Notes { get; set; }
}

public class ApiKey
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string HashedKey { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }
    public DateTime? LastUsedAt { get; set; }
    public int UsageCount { get; set; }
    public int RateLimitPerMinute { get; set; } = 60;
    public string? AllowedIpAddresses { get; set; }
    public string? Permissions { get; set; }
    public string? Notes { get; set; }
}

public class SecurityThreat
{
    public string ThreatType { get; set; } = string.Empty;
    public string? IpAddress { get; set; }
    public int Occurrences { get; set; }
    public DateTime LastOccurrence { get; set; }
    public SecuritySeverity Severity { get; set; }
}

public class SecurityAuditLog
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string? IpAddress { get; set; }
    public string? EntityType { get; set; }
    public int? EntityId { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public bool IsSuccessful { get; set; } = true;
    public string? ErrorMessage { get; set; }
}

public class RequestValidationResult
{
    public bool IsValid { get; set; }
    public List<string> Errors { get; set; } = new();
    public SecuritySeverity? ThreatLevel { get; set; }
    public string? BlockReason { get; set; }
}

public class IpThreatInfo
{
    public string IpAddress { get; set; } = string.Empty;
    public bool IsBanned { get; set; }
    public bool IsSuspicious { get; set; }
    public int FailedLoginCount { get; set; }
    public int InvalidRequestCount { get; set; }
    public DateTime? LastSuspiciousActivity { get; set; }
    public string? Country { get; set; }
    public bool IsProxy { get; set; }
    public bool IsBot { get; set; }
}
