using Kinshe.AIContentFactory.Components;
using Kinshe.AIContentFactory.Data;
using Kinshe.AIContentFactory.Services;
using Kinshe.AIContentFactory.Middleware;
using Kinshe.AIContentFactory.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Azure.Identity;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// SECURITY: Azure Key Vault (Production)
// ============================================
// Commented out until Azure Key Vault package is installed
/*
if (!builder.Environment.IsDevelopment())
{
    var keyVaultUrl = builder.Configuration["KeyVault:Url"];
    if (!string.IsNullOrEmpty(keyVaultUrl))
    {
        builder.Configuration.AddAzureKeyVault(
            new Uri(keyVaultUrl),
            new DefaultAzureCredential());
    }
}
*/

// ============================================
// DATABASE
// ============================================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=(localdb)\\mssqllocaldb;Database=KinsheAI;Trusted_Connection=true;MultipleActiveResultSets=true";

builder.Services.AddDbContext<ContentFactoryContext>(options =>
    options.UseSqlServer(connectionString));

// ============================================
// IDENTITY & AUTHENTICATION
// ============================================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // SECURITY: Strong password requirements
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 12;
    options.Password.RequiredUniqueChars = 4;

    // SECURITY: Account lockout
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(30);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = true;
})
.AddEntityFrameworkStores<ContentFactoryContext>()
.AddDefaultTokenProviders();

// SECURITY: Secure cookie configuration
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
    options.SlidingExpiration = true;
});

// ============================================
// SERVICES
// ============================================
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.AddMemoryCache(); // Required for SecurityService

// Kinshe AI Services
builder.Services.AddScoped<ISecurityService, SecurityService>();

// NEW MONETIZATION SERVICES
builder.Services.AddHttpClient<IRssFeedService, RssFeedService>();
builder.Services.AddHttpClient<IGeminiService, GeminiService>();
builder.Services.AddHttpClient<IEmailService, EmailService>();
builder.Services.AddScoped<INewsletterService, NewsletterService>();
builder.Services.AddScoped<ITargetedAdService, TargetedAdService>();

// BACKGROUND AUTOMATION SERVICES
builder.Services.AddHostedService<AutomatedNewsAggregatorService>();
builder.Services.AddHostedService<WeeklyNewsletterBackgroundService>();

// TODO: Uncomment these after implementing the services
// builder.Services.AddScoped<IAIContentService, AIContentService>();
// builder.Services.AddScoped<IManagerDashboardService, ManagerDashboardService>();
// builder.Services.AddScoped<IComplianceService, ComplianceService>();
// builder.Services.AddScoped<IContentRiskService, ContentRiskService>();
// builder.Services.AddHostedService<ContentGenerationBackgroundService>();

// TODO: Uncomment configuration sections after creating settings classes
// Configuration sections
// builder.Services.Configure<ContentPolicySettings>(
//     builder.Configuration.GetSection("ContentPolicySettings"));
// builder.Services.Configure<AIServiceSettings>(
//     builder.Configuration.GetSection("AIServiceSettings"));
// builder.Services.Configure<LegalComplianceSettings>(
//     builder.Configuration.GetSection("LegalComplianceSettings"));

// ============================================
// SECURITY: Rate Limiting
// ============================================
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
    {
        var endpoint = context.Request.Path.ToString();

        // AI endpoints - strict limit
        if (endpoint.StartsWith("/api/ai", StringComparison.OrdinalIgnoreCase))
        {
            return RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1)
                });
        }

        // Login endpoints - very strict
        if (endpoint.Contains("/login", StringComparison.OrdinalIgnoreCase))
        {
            return RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 5,
                    Window = TimeSpan.FromMinutes(5)
                });
        }

        // Default - moderate limit
        return RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 200,
                Window = TimeSpan.FromMinutes(1)
            });
    });

    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsync("Rate limit exceeded. Please try again later.", cancellationToken);
    };
});

// ============================================
// SECURITY: Request Size Limits
// ============================================
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 10_000_000; // 10 MB
    options.Limits.MaxRequestHeaderCount = 100;
    options.Limits.MaxRequestHeadersTotalSize = 32768;
});

var app = builder.Build();

// ============================================
// MIDDLEWARE PIPELINE (ORDER IS CRITICAL!)
// ============================================

// 1. Exception handling
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

// 2. HTTPS enforcement
app.UseHttpsRedirection();

// 3. Static files
app.UseStaticFiles();

// 4. Routing
app.UseRouting();

// 5. Rate limiting
app.UseRateLimiter();

// ============================================
// SECURITY MIDDLEWARE (CUSTOM)
// ============================================

// 6. Security headers
app.UseMiddleware<SecurityHeadersMiddleware>();

// 7. Request validation
app.UseMiddleware<SecurityValidationMiddleware>();

// 8. Rate limiting (per-endpoint)
app.UseMiddleware<RateLimitingMiddleware>();

// 9. API key validation
app.UseMiddleware<ApiKeyValidationMiddleware>();

// 10. Security audit logging
app.UseMiddleware<SecurityAuditMiddleware>();

// ============================================
// AUTHENTICATION & AUTHORIZATION
// ============================================

// 11. Authentication
app.UseAuthentication();

// 12. Authorization
app.UseAuthorization();

// 13. Antiforgery
app.UseAntiforgery();

// ============================================
// ENDPOINTS
// ============================================

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapRazorPages();
app.MapControllers();

// Health check endpoint
app.MapGet("/api/health", () => Results.Ok(new 
{ 
    Status = "Healthy", 
    Timestamp = DateTime.UtcNow,
    Version = "1.0.0"
}));

app.Run();
