using Kinshe.AIContentFactory.Services;
using Kinshe.AIContentFactory.Models.Security;
using System.Net;

namespace Kinshe.AIContentFactory.Middleware;

/// <summary>
/// Validates and sanitizes all incoming requests for security threats
/// </summary>
public class SecurityValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SecurityValidationMiddleware> _logger;

    public SecurityValidationMiddleware(RequestDelegate next, ILogger<SecurityValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ISecurityService securityService)
    {
        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

        try
        {
            // 1. Check if IP is banned
            if (await securityService.IsIpBannedAsync(ipAddress))
            {
                _logger.LogWarning("Blocked request from banned IP: {IpAddress}", ipAddress);
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                await context.Response.WriteAsync("Access denied. Your IP has been banned.");
                return;
            }

            // 2. Validate request path for suspicious patterns
            var path = context.Request.Path.ToString();
            if (!ValidateRequestPath(path))
            {
                _logger.LogWarning("Suspicious request path detected: {Path} from {IpAddress}", path, ipAddress);
                
                await securityService.LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = SecurityEventType.SuspiciousActivity,
                    IpAddress = ipAddress,
                    RequestPath = path,
                    Description = "Suspicious request path detected",
                    Severity = SecuritySeverity.Medium
                });

                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                return;
            }

            // 3. Validate query string parameters
            foreach (var param in context.Request.Query)
            {
                if (!securityService.ValidateInput(param.Value.ToString(), InputValidationType.NoScriptTags) ||
                    !securityService.ValidateInput(param.Value.ToString(), InputValidationType.NoSqlInjection))
                {
                    _logger.LogWarning("Malicious query parameter detected: {Param} from {IpAddress}", 
                        param.Key, ipAddress);
                    
                    await securityService.LogSecurityEventAsync(new SecurityEvent
                    {
                        EventType = SecurityEventType.SqlInjectionAttempt,
                        IpAddress = ipAddress,
                        RequestPath = path,
                        Description = $"Malicious query parameter: {param.Key}",
                        Severity = SecuritySeverity.High
                    });

                    // Consider banning after multiple attempts
                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                    return;
                }
            }

            // 4. Validate request headers
            var userAgent = context.Request.Headers["User-Agent"].ToString();
            if (string.IsNullOrWhiteSpace(userAgent) || IsSuspiciousUserAgent(userAgent))
            {
                _logger.LogWarning("Suspicious User-Agent: {UserAgent} from {IpAddress}", userAgent, ipAddress);
                
                await securityService.LogSecurityEventAsync(new SecurityEvent
                {
                    EventType = SecurityEventType.SuspiciousActivity,
                    IpAddress = ipAddress,
                    UserAgent = userAgent,
                    Description = "Suspicious or missing User-Agent",
                    Severity = SecuritySeverity.Low
                });
            }

            // 5. Check content length (prevent large payload attacks)
            if (context.Request.ContentLength > 10_000_000) // 10 MB
            {
                _logger.LogWarning("Excessively large request from {IpAddress}: {ContentLength} bytes", 
                    ipAddress, context.Request.ContentLength);
                
                context.Response.StatusCode = (int)HttpStatusCode.RequestEntityTooLarge;
                return;
            }

            // Continue to next middleware
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in SecurityValidationMiddleware for {IpAddress}", ipAddress);
            
            await securityService.LogSecurityEventAsync(new SecurityEvent
            {
                EventType = SecurityEventType.SystemCompromise,
                IpAddress = ipAddress,
                Description = $"Middleware error: {ex.Message}",
                Severity = SecuritySeverity.High
            });

            throw;
        }
    }

    private bool ValidateRequestPath(string path)
    {
        // Block common attack patterns
        var suspiciousPatterns = new[]
        {
            "../", "..\\",           // Directory traversal
            "eval(", "exec(",        // Code execution
            "/admin", "/wp-admin",   // Common admin paths (if not yours)
            ".env", ".git",          // Sensitive files
            "phpinfo", ".php",       // PHP attacks on .NET site
            "<script",               // XSS attempts
            "union select",          // SQL injection
            "cmd.exe", "powershell"  // Command injection
        };

        return !suspiciousPatterns.Any(pattern => 
            path.Contains(pattern, StringComparison.OrdinalIgnoreCase));
    }

    private bool IsSuspiciousUserAgent(string userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent))
            return true;

        var suspiciousAgents = new[]
        {
            "bot", "crawler", "spider", "scraper",
            "curl", "wget", "python", "requests",
            "scanner", "sqlmap", "nikto"
        };

        // Allow known good bots (Google, Bing, etc.)
        var allowedBots = new[] { "Googlebot", "Bingbot", "DuckDuckBot" };
        if (allowedBots.Any(bot => userAgent.Contains(bot, StringComparison.OrdinalIgnoreCase)))
            return false;

        return suspiciousAgents.Any(agent => 
            userAgent.Contains(agent, StringComparison.OrdinalIgnoreCase));
    }
}

/// <summary>
/// Rate limiting middleware to prevent abuse and DDoS
/// </summary>
public class RateLimitingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RateLimitingMiddleware> _logger;

    public RateLimitingMiddleware(RequestDelegate next, ILogger<RateLimitingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ISecurityService securityService)
    {
        var ipAddress = context.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        var path = context.Request.Path.ToString();

        // Different rate limits for different endpoints
        var (maxRequests, window) = GetRateLimitForEndpoint(path);
        var identifier = $"{ipAddress}:{path}";

        if (await securityService.IsRateLimitExceededAsync(identifier, maxRequests, window))
        {
            _logger.LogWarning("Rate limit exceeded for {IpAddress} on {Path}", ipAddress, path);

            // Auto-ban after excessive rate limit violations
            var recentViolations = await CountRecentRateLimitViolations(securityService, ipAddress);
            if (recentViolations >= 5)
            {
                await securityService.BanIpAsync(ipAddress, TimeSpan.FromHours(24), 
                    "Excessive rate limit violations");
            }

            context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
            context.Response.Headers.Add("Retry-After", window.TotalSeconds.ToString());
            await context.Response.WriteAsync("Rate limit exceeded. Please try again later.");
            return;
        }

        await _next(context);
    }

    private (int maxRequests, TimeSpan window) GetRateLimitForEndpoint(string path)
    {
        // API endpoints - strict limits
        if (path.StartsWith("/api/ai/", StringComparison.OrdinalIgnoreCase))
            return (10, TimeSpan.FromMinutes(1)); // 10 AI requests per minute

        if (path.StartsWith("/api/", StringComparison.OrdinalIgnoreCase))
            return (60, TimeSpan.FromMinutes(1)); // 60 API requests per minute

        // Login endpoints - very strict
        if (path.Contains("/login", StringComparison.OrdinalIgnoreCase))
            return (5, TimeSpan.FromMinutes(5)); // 5 login attempts per 5 minutes

        // Admin endpoints - moderate
        if (path.StartsWith("/admin", StringComparison.OrdinalIgnoreCase) || 
            path.StartsWith("/dashboard", StringComparison.OrdinalIgnoreCase))
            return (120, TimeSpan.FromMinutes(1)); // 120 requests per minute

        // Public pages - relaxed
        return (200, TimeSpan.FromMinutes(1)); // 200 requests per minute
    }

    private async Task<int> CountRecentRateLimitViolations(ISecurityService securityService, string ipAddress)
    {
        // This would query the database for recent rate limit events
        // Simplified here - in production, implement actual count
        return 0;
    }
}

/// <summary>
/// Security headers middleware to prevent various attacks
/// </summary>
public class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Content Security Policy - prevents XSS
        context.Response.Headers.Add("Content-Security-Policy",
            "default-src 'self'; " +
            "script-src 'self' 'unsafe-inline' 'unsafe-eval'; " +
            "style-src 'self' 'unsafe-inline'; " +
            "img-src 'self' data: https:; " +
            "font-src 'self' data:; " +
            "connect-src 'self'; " +
            "frame-ancestors 'none';");

        // Prevent clickjacking
        context.Response.Headers.Add("X-Frame-Options", "DENY");

        // Prevent MIME sniffing
        context.Response.Headers.Add("X-Content-Type-Options", "nosniff");

        // Enable XSS protection
        context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");

        // Enforce HTTPS
        context.Response.Headers.Add("Strict-Transport-Security", 
            "max-age=31536000; includeSubDomains; preload");

        // Referrer policy
        context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");

        // Permissions policy (feature policy)
        context.Response.Headers.Add("Permissions-Policy",
            "geolocation=(), microphone=(), camera=()");

        // Remove server header (don't advertise ASP.NET)
        context.Response.Headers.Remove("Server");
        context.Response.Headers.Remove("X-Powered-By");

        await _next(context);
    }
}

/// <summary>
/// API key validation middleware
/// </summary>
public class ApiKeyValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ApiKeyValidationMiddleware> _logger;

    public ApiKeyValidationMiddleware(RequestDelegate next, ILogger<ApiKeyValidationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ISecurityService securityService)
    {
        // Only validate API endpoints
        if (!context.Request.Path.StartsWithSegments("/api"))
        {
            await _next(context);
            return;
        }

        // Skip validation for public endpoints
        if (IsPublicEndpoint(context.Request.Path))
        {
            await _next(context);
            return;
        }

        // Extract API key from header
        if (!context.Request.Headers.TryGetValue("X-API-Key", out var apiKey))
        {
            _logger.LogWarning("Missing API key for {Path}", context.Request.Path);
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await context.Response.WriteAsync("API key required");
            return;
        }

        // Validate API key
        if (!await securityService.ValidateApiKeyAsync(apiKey.ToString()))
        {
            _logger.LogWarning("Invalid API key attempted for {Path}", context.Request.Path);
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await context.Response.WriteAsync("Invalid API key");
            return;
        }

        await _next(context);
    }

    private bool IsPublicEndpoint(PathString path)
    {
        var publicEndpoints = new[] { "/api/health", "/api/status" };
        return publicEndpoints.Any(endpoint => 
            path.StartsWithSegments(endpoint, StringComparison.OrdinalIgnoreCase));
    }
}

/// <summary>
/// Request/Response logging for security audit
/// </summary>
public class SecurityAuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<SecurityAuditMiddleware> _logger;

    public SecurityAuditMiddleware(RequestDelegate next, ILogger<SecurityAuditMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var ipAddress = context.Connection.RemoteIpAddress?.ToString();
        var path = context.Request.Path;
        var method = context.Request.Method;
        var userAgent = context.Request.Headers["User-Agent"].ToString();
        var startTime = DateTime.UtcNow;

        try
        {
            await _next(context);

            var duration = DateTime.UtcNow - startTime;
            var statusCode = context.Response.StatusCode;

            // Log suspicious status codes or long durations
            if (statusCode >= 400 || duration.TotalSeconds > 30)
            {
                _logger.LogWarning(
                    "Request: {Method} {Path} from {IpAddress} returned {StatusCode} in {Duration}ms",
                    method, path, ipAddress, statusCode, duration.TotalMilliseconds);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Request failed: {Method} {Path} from {IpAddress}",
                method, path, ipAddress);
            throw;
        }
    }
}
