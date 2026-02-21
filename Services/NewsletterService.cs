using Kinshe.AIContentFactory.Data;
using Kinshe.AIContentFactory.Models;
using Microsoft.EntityFrameworkCore;

namespace Kinshe.AIContentFactory.Services;

public interface INewsletterService
{
    Task<bool> SubscribeAsync(string email, string? firstName = null);
    Task<bool> UnsubscribeAsync(string token);
    Task<NewsletterCampaign> GenerateWeeklyNewsletterAsync();
    Task<bool> SendNewsletterAsync(int campaignId);
}

public class NewsletterService : INewsletterService
{
    private readonly ContentFactoryContext _context;
    private readonly IGeminiService _geminiService;
    private readonly IEmailService _emailService;
    private readonly ILogger<NewsletterService> _logger;

    public NewsletterService(
        ContentFactoryContext context,
        IGeminiService geminiService,
        IEmailService emailService,
        ILogger<NewsletterService> logger)
    {
        _context = context;
        _geminiService = geminiService;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<bool> SubscribeAsync(string email, string? firstName = null)
    {
        try
        {
            var existing = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.Email.ToLower() == email.ToLower());

            if (existing != null)
            {
                if (!existing.IsActive)
                {
                    existing.IsActive = true;
                    existing.DateSubscribed = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                    _logger.LogInformation("Reactivated subscriber: {Email}", email);
                }
                return true;
            }

            var subscriber = new Subscriber
            {
                Email = email,
                FirstName = firstName,
                IsActive = true,
                VerificationToken = Guid.NewGuid().ToString(),
                UnsubscribeToken = Guid.NewGuid().ToString(),
                SubscriptionSource = "Website"
            };

            _context.Subscribers.Add(subscriber);
            await _context.SaveChangesAsync();

            _logger.LogInformation("New subscriber added: {Email}", email);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error subscribing email: {Email}", email);
            return false;
        }
    }

    public async Task<bool> UnsubscribeAsync(string token)
    {
        try
        {
            var subscriber = await _context.Subscribers
                .FirstOrDefaultAsync(s => s.UnsubscribeToken == token);

            if (subscriber == null)
                return false;

            subscriber.IsActive = false;
            subscriber.UnsubscribedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Unsubscribed: {Email}", subscriber.Email);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error unsubscribing token: {Token}", token);
            return false;
        }
    }

    public async Task<NewsletterCampaign> GenerateWeeklyNewsletterAsync()
    {
        var oneWeekAgo = DateTime.UtcNow.AddDays(-7);
        
        var topArticles = await _context.Articles
            .Where(a => a.Status == ArticleStatus.Published 
                     && a.PublishedAt >= oneWeekAgo)
            .OrderByDescending(a => a.ViewCount)
            .Take(3)
            .ToListAsync();

        if (topArticles.Count == 0)
        {
            _logger.LogWarning("No articles found for newsletter generation");
            throw new InvalidOperationException("No articles available for newsletter");
        }

        var summaries = topArticles.Select(a => $"**{a.Title}**\n\n{a.MetaDescription}").ToList();
        var freshTake = await _geminiService.GenerateWeeklyNewsletterAsync(summaries);

        var subject = $"Fresh Take: {DateTime.Now:MMMM dd} - AI & Tech This Week";
        
        var htmlContent = BuildNewsletterHtml(subject, freshTake, topArticles);

        var campaign = new NewsletterCampaign
        {
            Subject = subject,
            HtmlContent = htmlContent,
            PlainTextContent = freshTake,
            Status = NewsletterStatus.Draft,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = "System"
        };

        _context.NewsletterCampaigns.Add(campaign);
        await _context.SaveChangesAsync();

        foreach (var (article, index) in topArticles.Select((a, i) => (a, i)))
        {
            _context.NewsletterArticles.Add(new NewsletterArticle
            {
                NewsletterCampaignId = campaign.Id,
                ArticleId = article.Id,
                DisplayOrder = index + 1
            });
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Generated newsletter campaign: {CampaignId}", campaign.Id);
        return campaign;
    }

    public async Task<bool> SendNewsletterAsync(int campaignId)
    {
        try
        {
            var campaign = await _context.NewsletterCampaigns
                .FirstOrDefaultAsync(c => c.Id == campaignId);

            if (campaign == null || campaign.Status == NewsletterStatus.Sent)
                return false;

            var subscribers = await _context.Subscribers
                .Where(s => s.IsActive && s.IsVerified)
                .ToListAsync();

            if (subscribers.Count == 0)
            {
                _logger.LogWarning("No active subscribers to send newsletter to");
                return false;
            }

            campaign.Status = NewsletterStatus.Sending;
            campaign.TotalRecipients = subscribers.Count;
            await _context.SaveChangesAsync();

            var successCount = 0;
            foreach (var subscriber in subscribers)
            {
                var personalizedHtml = campaign.HtmlContent
                    .Replace("{{FirstName}}", subscriber.FirstName ?? "Friend")
                    .Replace("{{UnsubscribeUrl}}", $"https://kinsheai.com/unsubscribe?token={subscriber.UnsubscribeToken}");

                var sent = await _emailService.SendEmailAsync(
                    subscriber.Email,
                    campaign.Subject,
                    personalizedHtml
                );

                if (sent)
                {
                    successCount++;
                    subscriber.LastEmailSent = DateTime.UtcNow;
                    subscriber.EmailsSent++;
                }

                await Task.Delay(100);
            }

            campaign.Status = NewsletterStatus.Sent;
            campaign.SentAt = DateTime.UtcNow;
            campaign.DeliveredCount = successCount;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Sent newsletter {CampaignId} to {Count} subscribers", campaignId, successCount);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending newsletter: {CampaignId}", campaignId);
            return false;
        }
    }

    private string BuildNewsletterHtml(string subject, string content, List<Article> articles)
    {
        var articlesHtml = string.Join("", articles.Select(a => $@"
            <div style='margin-bottom: 30px; padding-bottom: 20px; border-bottom: 1px solid #eee;'>
                <h3 style='color: #2563eb; margin-bottom: 10px;'>
                    <a href='https://kinsheai.com/article/{a.Slug}' style='color: #2563eb; text-decoration: none;'>{a.Title}</a>
                </h3>
                <p style='color: #666; line-height: 1.6;'>{a.MetaDescription}</p>
                <a href='https://kinsheai.com/article/{a.Slug}' style='color: #2563eb; text-decoration: none; font-weight: 500;'>Read More →</a>
            </div>
        "));

        return $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
</head>
<body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px;'>
    <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); padding: 40px 20px; text-align: center; border-radius: 10px 10px 0 0;'>
        <h1 style='color: white; margin: 0; font-size: 28px;'>Kinshe AI Hub</h1>
        <p style='color: #f0f0f0; margin-top: 10px;'>Fresh Take on AI & Tech</p>
    </div>
    
    <div style='background: white; padding: 40px 30px;'>
        <h2 style='color: #1f2937; margin-bottom: 20px;'>{subject}</h2>
        
        <div style='background: #f9fafb; padding: 20px; border-left: 4px solid #2563eb; margin-bottom: 30px;'>
            <p style='color: #374151; line-height: 1.8; white-space: pre-line;'>{content}</p>
        </div>

        <h3 style='color: #1f2937; margin-bottom: 20px;'>📰 This Week's Top Stories</h3>
        {articlesHtml}

        <div style='margin-top: 40px; padding-top: 20px; border-top: 2px solid #eee; text-align: center;'>
            <p style='color: #666; font-size: 14px;'>
                You're receiving this because you subscribed to Kinshe AI Hub.<br>
                <a href='{{{{UnsubscribeUrl}}}}' style='color: #666;'>Unsubscribe</a>
            </p>
        </div>
    </div>
</body>
</html>";
    }
}
