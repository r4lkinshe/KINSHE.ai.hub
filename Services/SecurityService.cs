using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Caching.Memory;
using Kinshe.AIContentFactory.Data;
using Kinshe.AIContentFactory.Models.Security;
using Microsoft.EntityFrameworkCore;

namespace Kinshe.AIContentFactory.Services;

public interface ISecurityService
{
    Task<bool> IsIpBannedAsync(string ipAddress);
    Task BanIpAsync(string ipAddress, TimeSpan duration, string reason);
    Task<bool> IsRateLimitExceededAsync(string identifier, int maxRequests, TimeSpan window);
    Task LogSecurityEventAsync(SecurityEvent securityEvent);
    Task<List<SecurityThreat>> GetActiveThreatsAsync();
    bool ValidateInput(string input, InputValidationType validationType);
    string SanitizeHtml(string input);
    string EncryptSensitiveData(string data);
    string DecryptSensitiveData(string encryptedData);
    Task<bool> DetectAnomalousActivityAsync(string userId, string action);
    Task<bool> ValidateApiKeyAsync(string apiKey);
    string GenerateSecureToken();
    Task<bool> IsUserSuspiciousAsync(string userId);
}

public class SecurityService : ISecurityService
{
    private readonly ContentFactoryContext _context;
    private readonly IMemoryCache _cache;
    private readonly ILogger<SecurityService> _logger;
    private readonly IConfiguration _configuration;
    
    // Encryption key from configuration (should be in Azure Key Vault)
    private readonly byte[] _encryptionKey;
    
    // IP ban cache
    private const string BannedIpCachePrefix = "banned_ip_";
    
    // Rate limit cache
    private const string RateLimitCachePrefix = "rate_limit_";
    
    // Suspicious activity thresholds
    private const int MaxFailedLoginsPerHour = 5;
    private const int MaxApiCallsPerMinute = 100;
    private const int MaxInvalidInputsPerHour = 10;

    public SecurityService(
        ContentFactoryContext context,
        IMemoryCache cache,
        ILogger<SecurityService> logger,
        IConfiguration configuration)
    {
        _context = context;
        _cache = cache;
        _logger = logger;
        _configuration = configuration;
        
        // Load encryption key (in production, use Azure Key Vault)
        var keyString = configuration["Security:EncryptionKey"] 
            ?? throw new InvalidOperationException("Encryption key not configured");
        _encryptionKey = Convert.FromBase64String(keyString);
    }

    public async Task<bool> IsIpBannedAsync(string ipAddress)
    {
        // Check cache first
        var cacheKey = $"{BannedIpCachePrefix}{ipAddress}";
        if (_cache.TryGetValue(cacheKey, out bool isBanned))
        {
            return isBanned;
        }

        // Check database
        var bannedIp = await _context.Set<BannedIp>()
            .FirstOrDefaultAsync(b => b.IpAddress == ipAddress && b.BannedUntil > DateTime.UtcNow);

        var result = bannedIp != null;
        
        // Cache result for 5 minutes
        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(5));
        
        return result;
    }

    public async Task BanIpAsync(string ipAddress, TimeSpan duration, string reason)
    {
        var bannedIp = new BannedIp
        {
            IpAddress = ipAddress,
            BannedAt = DateTime.UtcNow,
            BannedUntil = DateTime.UtcNow.Add(duration),
            Reason = reason,
            IsActive = true
        };

        _context.Set<BannedIp>().Add(bannedIp);
        await _context.SaveChangesAsync();

        // Update cache
        var cacheKey = $"{BannedIpCachePrefix}{ipAddress}";
        _cache.Set(cacheKey, true, duration);

        // Log security event
        await LogSecurityEventAsync(new SecurityEvent
        {
            EventType = SecurityEventType.IpBanned,
            IpAddress = ipAddress,
            Description = $"IP banned for {duration.TotalHours} hours. Reason: {reason}",
            Severity = SecuritySeverity.High,
            Timestamp = DateTime.UtcNow
        });

        _logger.LogWarning("IP {IpAddress} banned until {BannedUntil}. Reason: {Reason}", 
            ipAddress, bannedIp.BannedUntil, reason);
    }

    public async Task<bool> IsRateLimitExceededAsync(string identifier, int maxRequests, TimeSpan window)
    {
        var cacheKey = $"{RateLimitCachePrefix}{identifier}";
        
        if (!_cache.TryGetValue(cacheKey, out List<DateTime> requestTimes))
        {
            requestTimes = new List<DateTime>();
        }

        // Remove old requests outside the window
        var cutoff = DateTime.UtcNow.Subtract(window);
        requestTimes = requestTimes.Where(t => t > cutoff).ToList();

        // Check if limit exceeded
        if (requestTimes.Count >= maxRequests)
        {
            _logger.LogWarning("Rate limit exceeded for {Identifier}. {Count} requests in {Window}", 
                identifier, requestTimes.Count, window);
            
            await LogSecurityEventAsync(new SecurityEvent
            {
                EventType = SecurityEventType.RateLimitExceeded,
                UserId = identifier,
                Description = $"Rate limit exceeded: {requestTimes.Count} requests in {window.TotalMinutes} minutes",
                Severity = SecuritySeverity.Medium,
                Timestamp = DateTime.UtcNow
            });
            
            return true;
        }

        // Add current request
        requestTimes.Add(DateTime.UtcNow);
        
        // Update cache
        _cache.Set(cacheKey, requestTimes, window);
        
        return false;
    }

    public async Task LogSecurityEventAsync(SecurityEvent securityEvent)
    {
        _context.Set<SecurityEvent>().Add(securityEvent);
        await _context.SaveChangesAsync();

        // If critical, alert immediately
        if (securityEvent.Severity == SecuritySeverity.Critical)
        {
            _logger.LogCritical("SECURITY ALERT: {EventType} - {Description}", 
                securityEvent.EventType, securityEvent.Description);
            
            // TODO: Send email/SMS alert to admin
        }
    }

    public async Task<List<SecurityThreat>> GetActiveThreatsAsync()
    {
        var recentThreshold = DateTime.UtcNow.AddHours(-24);
        
        var threats = await _context.Set<SecurityEvent>()
            .Where(e => e.Timestamp > recentThreshold && e.Severity >= SecuritySeverity.High)
            .GroupBy(e => new { e.EventType, e.IpAddress })
            .Select(g => new SecurityThreat
            {
                ThreatType = g.Key.EventType.ToString(),
                IpAddress = g.Key.IpAddress,
                Occurrences = g.Count(),
                LastOccurrence = g.Max(e => e.Timestamp),
                Severity = g.Max(e => e.Severity)
            })
            .OrderByDescending(t => t.Severity)
            .ThenByDescending(t => t.Occurrences)
            .ToListAsync();

        return threats;
    }

    public bool ValidateInput(string input, InputValidationType validationType)
    {
        if (string.IsNullOrWhiteSpace(input))
            return false;

        switch (validationType)
        {
            case InputValidationType.AlphanumericWithSpaces:
                return Regex.IsMatch(input, @"^[a-zA-Z0-9\s]+$");
            
            case InputValidationType.Email:
                return Regex.IsMatch(input, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            
            case InputValidationType.Url:
                return Uri.TryCreate(input, UriKind.Absolute, out var uri) 
                    && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
            
            case InputValidationType.NoScriptTags:
                return !Regex.IsMatch(input, @"<script[\s\S]*?>[\s\S]*?</script>", RegexOptions.IgnoreCase);
            
            case InputValidationType.NoSqlInjection:
                var sqlKeywords = new[] { "DROP", "DELETE", "INSERT", "UPDATE", "SELECT", "--", ";--", "xp_", "sp_" };
                return !sqlKeywords.Any(keyword => input.Contains(keyword, StringComparison.OrdinalIgnoreCase));
            
            case InputValidationType.SafeFilename:
                return Regex.IsMatch(input, @"^[a-zA-Z0-9_\-\.]+$") && !input.Contains("..");
            
            case InputValidationType.NoPromptInjection:
                var promptInjectionPatterns = new[]
                {
                    "ignore previous instructions",
                    "ignore all previous",
                    "disregard all previous",
                    "you are now",
                    "new instructions:",
                    "system:",
                    "admin:"
                };
                return !promptInjectionPatterns.Any(pattern => 
                    input.Contains(pattern, StringComparison.OrdinalIgnoreCase));
            
            default:
                return true;
        }
    }

    public string SanitizeHtml(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        // HTML encode to prevent XSS
        var sanitized = System.Net.WebUtility.HtmlEncode(input);
        
        // Remove common XSS patterns
        sanitized = Regex.Replace(sanitized, @"javascript:", "", RegexOptions.IgnoreCase);
        sanitized = Regex.Replace(sanitized, @"on\w+\s*=", "", RegexOptions.IgnoreCase); // onclick, onload, etc.
        
        return sanitized;
    }

    public string EncryptSensitiveData(string data)
    {
        if (string.IsNullOrEmpty(data))
            return string.Empty;

        using var aes = Aes.Create();
        aes.Key = _encryptionKey;
        aes.GenerateIV();

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream();
        
        // Prepend IV to encrypted data
        ms.Write(aes.IV, 0, aes.IV.Length);
        
        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
        using (var sw = new StreamWriter(cs))
        {
            sw.Write(data);
        }

        return Convert.ToBase64String(ms.ToArray());
    }

    public string DecryptSensitiveData(string encryptedData)
    {
        if (string.IsNullOrEmpty(encryptedData))
            return string.Empty;

        var buffer = Convert.FromBase64String(encryptedData);
        
        using var aes = Aes.Create();
        aes.Key = _encryptionKey;
        
        // Extract IV from beginning of buffer
        var iv = new byte[aes.IV.Length];
        Array.Copy(buffer, 0, iv, 0, iv.Length);
        aes.IV = iv;

        using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream(buffer, iv.Length, buffer.Length - iv.Length);
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var sr = new StreamReader(cs);
        
        return sr.ReadToEnd();
    }

    public async Task<bool> DetectAnomalousActivityAsync(string userId, string action)
    {
        var recentThreshold = DateTime.UtcNow.AddHours(-1);
        
        // Check for repeated failed logins
        if (action == "FailedLogin")
        {
            var failedLogins = await _context.Set<SecurityEvent>()
                .CountAsync(e => e.UserId == userId 
                    && e.EventType == SecurityEventType.FailedLogin 
                    && e.Timestamp > recentThreshold);

            if (failedLogins >= MaxFailedLoginsPerHour)
            {
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = SecurityEventType.SuspiciousActivity,
                    UserId = userId,
                    Description = $"Anomalous activity detected: {failedLogins} failed logins in 1 hour",
                    Severity = SecuritySeverity.High,
                    Timestamp = DateTime.UtcNow
                });
                
                return true;
            }
        }

        // Check for excessive API calls
        if (action == "ApiCall")
        {
            var recentMinute = DateTime.UtcNow.AddMinutes(-1);
            var apiCalls = await _context.Set<SecurityEvent>()
                .CountAsync(e => e.UserId == userId 
                    && e.EventType == SecurityEventType.ApiCall 
                    && e.Timestamp > recentMinute);

            if (apiCalls >= MaxApiCallsPerMinute)
            {
                await LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = SecurityEventType.SuspiciousActivity,
                    UserId = userId,
                    Description = $"Anomalous activity detected: {apiCalls} API calls in 1 minute",
                    Severity = SecuritySeverity.Medium,
                    Timestamp = DateTime.UtcNow
                });
                
                return true;
            }
        }

        return false;
    }

    public async Task<bool> ValidateApiKeyAsync(string apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
            return false;

        // Hash the API key for comparison
        var hashedKey = HashApiKey(apiKey);

        var validKey = await _context.Set<ApiKey>()
            .FirstOrDefaultAsync(k => k.HashedKey == hashedKey 
                && k.IsActive 
                && k.ExpiresAt > DateTime.UtcNow);

        if (validKey != null)
        {
            // Update last used timestamp
            validKey.LastUsedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // Log failed API key validation
        await LogSecurityEventAsync(new SecurityEvent
        {
            EventType = SecurityEventType.InvalidApiKey,
            Description = "Invalid or expired API key used",
            Severity = SecuritySeverity.Medium,
            Timestamp = DateTime.UtcNow
        });

        return false;
    }

    public string GenerateSecureToken()
    {
        var randomBytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }
        return Convert.ToBase64String(randomBytes);
    }

    public async Task<bool> IsUserSuspiciousAsync(string userId)
    {
        var recentThreshold = DateTime.UtcNow.AddDays(-1);
        
        var suspiciousEvents = await _context.Set<SecurityEvent>()
            .Where(e => e.UserId == userId 
                && e.Timestamp > recentThreshold 
                && (e.EventType == SecurityEventType.FailedLogin 
                    || e.EventType == SecurityEventType.InvalidInput
                    || e.EventType == SecurityEventType.SuspiciousActivity))
            .CountAsync();

        return suspiciousEvents >= 5;
    }

    private string HashApiKey(string apiKey)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(apiKey);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
