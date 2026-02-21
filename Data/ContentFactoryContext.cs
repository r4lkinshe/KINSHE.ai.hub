using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Kinshe.AIContentFactory.Models;

namespace Kinshe.AIContentFactory.Data;

public class ContentFactoryContext : IdentityDbContext<ApplicationUser>
{
    public ContentFactoryContext(DbContextOptions<ContentFactoryContext> options)
        : base(options)
    {
    }

    public DbSet<Article> Articles { get; set; }
    public DbSet<ContentTopic> ContentTopics { get; set; }
    public DbSet<RevenueMetrics> RevenueMetrics { get; set; }
    public DbSet<FactCheckResult> FactCheckResults { get; set; }
    public DbSet<PlagiarismCheckResult> PlagiarismCheckResults { get; set; }
    public DbSet<ContentAuditLog> ContentAuditLogs { get; set; }
    public DbSet<AIOperationLog> AIOperationLogs { get; set; }
    public DbSet<SEOMetadata> SEOMetadata { get; set; }
    public DbSet<ContentPerformance> ContentPerformance { get; set; }
    public DbSet<ContentPolicyViolation> ContentPolicyViolations { get; set; }
    public DbSet<ContentCache> ContentCache { get; set; }

    public DbSet<SourceVerification> SourceVerifications { get; set; }
    public DbSet<ContentRiskAssessment> ContentRiskAssessments { get; set; }
    public DbSet<ArticleReviewMetadata> ArticleReviewMetadata { get; set; }
    public DbSet<LegalComplianceRecord> LegalComplianceRecords { get; set; }

    public DbSet<Category> Categories { get; set; }
    public DbSet<ArticleCategory> ArticleCategories { get; set; }
    public DbSet<Subscriber> Subscribers { get; set; }
    public DbSet<AdCampaign> AdCampaigns { get; set; }
    public DbSet<UserReadingProfile> UserReadingProfiles { get; set; }
    public DbSet<NewsletterCampaign> NewsletterCampaigns { get; set; }
    public DbSet<NewsletterArticle> NewsletterArticles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Article>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.PublishedAt);
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => e.RiskLevel);
            entity.HasIndex(e => new { e.Status, e.RequiresHumanReview });

            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(250);
            entity.Property(e => e.MetaDescription).HasMaxLength(160);
            entity.Property(e => e.ProjectedRevenueScore).HasPrecision(18, 2);

            entity.HasOne(e => e.SEOMetadata)
                .WithOne(s => s.Article)
                .HasForeignKey<SEOMetadata>(s => s.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContentTopic>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.IsProcessed);
            entity.HasIndex(e => e.TrendingScore);
            entity.HasIndex(e => new { e.Category, e.IsProcessed });

            entity.Property(e => e.Topic).IsRequired().HasMaxLength(500);
            entity.Property(e => e.EstimatedTrafficPotential).HasPrecision(18, 2);
            entity.Property(e => e.AffiliateOpportunityScore).HasPrecision(18, 2);
        });

        modelBuilder.Entity<RevenueMetrics>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Date).IsUnique();

            entity.Property(e => e.AdRevenue).HasPrecision(18, 2);
            entity.Property(e => e.AffiliateRevenue).HasPrecision(18, 2);
            entity.Property(e => e.ClickThroughRate).HasPrecision(5, 2);
        });

        modelBuilder.Entity<FactCheckResult>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ArticleId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.RequiresHumanReview);
            entity.HasIndex(e => new { e.ArticleId, e.Status });

            entity.Property(e => e.ConfidenceScore).HasPrecision(5, 2);

            entity.HasOne(e => e.Article)
                .WithMany(a => a.FactCheckResults)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PlagiarismCheckResult>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ArticleId);
            entity.HasIndex(e => e.RiskLevel);
            entity.HasIndex(e => e.PassedCheck);

            entity.Property(e => e.SimilarityPercentage).HasPrecision(5, 2);

            entity.HasOne(e => e.Article)
                .WithMany(a => a.PlagiarismChecks)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContentAuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ArticleId);
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => e.PerformedBy);
            entity.HasIndex(e => new { e.Action, e.Timestamp });

            entity.Property(e => e.Action).IsRequired().HasMaxLength(100);

            entity.HasOne(e => e.Article)
                .WithMany(a => a.AuditLogs)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AIOperationLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ArticleId);
            entity.HasIndex(e => e.ExecutedAt);
            entity.HasIndex(e => e.OperationType);
            entity.HasIndex(e => e.Success);
            entity.HasIndex(e => new { e.ModelUsed, e.ExecutedAt });

            entity.Property(e => e.Cost).HasPrecision(18, 4);

            entity.HasOne(e => e.Article)
                .WithMany(a => a.AIOperations)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SEOMetadata>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ArticleId).IsUnique();
            entity.HasIndex(e => e.TargetKeyword);
            entity.HasIndex(e => new { e.SearchVolume, e.KeywordDifficulty });

            entity.Property(e => e.TargetKeyword).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ReadabilityScore).HasPrecision(5, 2);
        });

        modelBuilder.Entity<ContentPerformance>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ArticleId);
            entity.HasIndex(e => e.Date);
            entity.HasIndex(e => new { e.ArticleId, e.Date }).IsUnique();

            entity.Property(e => e.BounceRate).HasPrecision(5, 2);
            entity.Property(e => e.AffiliateConversionRate).HasPrecision(5, 2);
            entity.Property(e => e.RevenueGenerated).HasPrecision(18, 2);
            entity.Property(e => e.GoogleSearchCTR).HasPrecision(5, 2);
            entity.Property(e => e.GoogleSearchAvgPosition).HasPrecision(5, 2);

            entity.HasOne(e => e.Article)
                .WithMany(a => a.PerformanceMetrics)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContentPolicyViolation>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ArticleId);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.Severity);
            entity.HasIndex(e => e.IsResolved);
            entity.HasIndex(e => new { e.Severity, e.IsResolved });

            entity.HasOne(e => e.Article)
                .WithMany(a => a.PolicyViolations)
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContentCache>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.CacheKey).IsUnique();
            entity.HasIndex(e => e.ArticleId);
            entity.HasIndex(e => e.ExpiresAt);
            entity.HasIndex(e => new { e.ExpiresAt, e.LastAccessedAt });

            entity.Property(e => e.CacheKey).IsRequired().HasMaxLength(500);

            entity.HasOne(e => e.Article)
                .WithMany()
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.LastLoginAt);
        });

        modelBuilder.Entity<SourceVerification>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.FactCheckResultId);
            entity.HasIndex(e => e.SourceDomain);
            entity.HasIndex(e => e.ReliabilityLevel);
            entity.HasIndex(e => e.SupportsClai);

            entity.Property(e => e.SourceUrl).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.SourceDomain).HasMaxLength(500);

            entity.HasOne(e => e.FactCheckResult)
                .WithMany(f => f.SourceVerifications)
                .HasForeignKey(e => e.FactCheckResultId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContentRiskAssessment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ArticleId).IsUnique();
            entity.HasIndex(e => e.OverallRiskLevel);
            entity.HasIndex(e => e.LegalRisk);
            entity.HasIndex(e => e.CanAutoPublish);
            entity.HasIndex(e => new { e.OverallRiskLevel, e.CanAutoPublish });

            entity.Property(e => e.OverallConfidenceScore).HasPrecision(5, 2);

            entity.HasOne(e => e.Article)
                .WithOne()
                .HasForeignKey<ContentRiskAssessment>(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ArticleReviewMetadata>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ArticleId).IsUnique();
            entity.HasIndex(e => e.SimilarityScore);
            entity.HasIndex(e => new { e.ArticleId, e.LastReviewedAt });

            entity.Property(e => e.AverageConfidenceScore).HasPrecision(5, 2);

            entity.HasOne(e => e.Article)
                .WithOne()
                .HasForeignKey<ArticleReviewMetadata>(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LegalComplianceRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.ArticleId).IsUnique();
            entity.HasIndex(e => e.IsAiGenerated);
            entity.HasIndex(e => new { e.ContainsMedicalAdvice, e.HasAppropriateMedicalDisclaimer });
            entity.HasIndex(e => new { e.ContainsFinancialAdvice, e.HasAppropriateFinancialDisclaimer });

            entity.HasOne(e => e.Article)
                .WithOne()
                .HasForeignKey<LegalComplianceRecord>(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.DisplayOrder);

            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(120);
        });

        modelBuilder.Entity<ArticleCategory>(entity =>
        {
            entity.HasKey(e => new { e.ArticleId, e.CategoryId });

            entity.HasOne(e => e.Article)
                .WithMany()
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Category)
                .WithMany(c => c.ArticleCategories)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.IsPrimary);
        });

        modelBuilder.Entity<Subscriber>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.IsVerified);
            entity.HasIndex(e => new { e.IsActive, e.IsVerified });

            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
        });

        modelBuilder.Entity<AdCampaign>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.AdType);
            entity.HasIndex(e => new { e.IsActive, e.Priority });
            entity.HasIndex(e => new { e.StartDate, e.EndDate });

            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CommissionRate).HasPrecision(5, 2);
            entity.Property(e => e.Revenue).HasPrecision(18, 2);

            entity.HasOne(e => e.Category)
                .WithMany(c => c.AdCampaigns)
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<UserReadingProfile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.SessionId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.ArticleId);
            entity.HasIndex(e => e.ViewedAt);
            entity.HasIndex(e => new { e.SessionId, e.ArticleId });

            entity.HasOne(e => e.Article)
                .WithMany()
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<NewsletterCampaign>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ScheduledFor);
            entity.HasIndex(e => e.SentAt);
            entity.HasIndex(e => new { e.Status, e.ScheduledFor });

            entity.Property(e => e.Subject).IsRequired().HasMaxLength(300);
        });

        modelBuilder.Entity<NewsletterArticle>(entity =>
        {
            entity.HasKey(e => new { e.NewsletterCampaignId, e.ArticleId });

            entity.HasOne(e => e.NewsletterCampaign)
                .WithMany(n => n.FeaturedArticles)
                .HasForeignKey(e => e.NewsletterCampaignId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Article)
                .WithMany()
                .HasForeignKey(e => e.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.DisplayOrder);
        });
    }
}
