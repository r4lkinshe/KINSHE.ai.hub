using Kinshe.AIContentFactory.Data;
using Kinshe.AIContentFactory.Models;
using Microsoft.EntityFrameworkCore;

namespace Kinshe.AIContentFactory.Services;

public class ContentGenerationBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ContentGenerationBackgroundService> _logger;

    public ContentGenerationBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<ContentGenerationBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Content Generation Background Service is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await GenerateDailyContentAsync();
                
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred in Content Generation Background Service");
                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }

    private async Task GenerateDailyContentAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ContentFactoryContext>();
        var aiService = scope.ServiceProvider.GetRequiredService<IAIContentService>();

        _logger.LogInformation("Starting daily content generation cycle...");

        var topics = await aiService.DiscoverTrendingTopicsAsync();
        
        foreach (var topic in topics.Take(3))
        {
            context.ContentTopics.Add(topic);
        }
        await context.SaveChangesAsync();

        var unprocessedTopics = await context.ContentTopics
            .Where(t => !t.IsProcessed)
            .OrderByDescending(t => t.TrendingScore)
            .Take(3)
            .ToListAsync();

        foreach (var topic in unprocessedTopics)
        {
            try
            {
                var article = await aiService.GenerateArticleAsync(topic);
                context.Articles.Add(article);
                
                topic.IsProcessed = true;
                topic.GeneratedArticleId = article.Id;
                
                _logger.LogInformation("Generated article: {Title}", article.Title);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate article for topic: {Topic}", topic.Topic);
            }
        }

        await context.SaveChangesAsync();
        _logger.LogInformation("Daily content generation completed. Articles awaiting approval.");
    }
}
