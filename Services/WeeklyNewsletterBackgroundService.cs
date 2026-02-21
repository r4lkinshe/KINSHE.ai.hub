namespace Kinshe.AIContentFactory.Services;

public class WeeklyNewsletterBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<WeeklyNewsletterBackgroundService> _logger;

    public WeeklyNewsletterBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<WeeklyNewsletterBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Weekly Newsletter Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            var now = DateTime.UtcNow;
            var nextFriday = GetNextFriday(now);
            var delay = nextFriday - now;

            _logger.LogInformation("Next newsletter scheduled for: {NextFriday} (in {Hours} hours)", 
                nextFriday, delay.TotalHours);

            try
            {
                await Task.Delay(delay, stoppingToken);

                if (!stoppingToken.IsCancellationRequested)
                {
                    await GenerateAndSendNewsletterAsync();
                }
            }
            catch (TaskCanceledException)
            {
                _logger.LogInformation("Newsletter service cancelled");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in newsletter generation cycle");
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }

    private async Task GenerateAndSendNewsletterAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var newsletterService = scope.ServiceProvider.GetRequiredService<INewsletterService>();

        try
        {
            _logger.LogInformation("Generating weekly newsletter...");

            var campaign = await newsletterService.GenerateWeeklyNewsletterAsync();

            _logger.LogInformation("Newsletter generated: {CampaignId}", campaign.Id);

            await Task.Delay(TimeSpan.FromSeconds(30)); // Brief delay

            _logger.LogInformation("Sending newsletter to subscribers...");

            var success = await newsletterService.SendNewsletterAsync(campaign.Id);

            if (success)
            {
                _logger.LogInformation("Weekly newsletter sent successfully!");
            }
            else
            {
                _logger.LogWarning("Newsletter send failed or no subscribers");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating/sending weekly newsletter");
        }
    }

    private DateTime GetNextFriday(DateTime from)
    {
        // Send every Friday at 10 AM UTC (adjust to your timezone)
        var sendHour = 10;
        var sendMinute = 0;

        var daysUntilFriday = ((int)DayOfWeek.Friday - (int)from.DayOfWeek + 7) % 7;
        
        if (daysUntilFriday == 0)
        {
            // Today is Friday - check if we already passed the send time
            if (from.Hour >= sendHour)
            {
                daysUntilFriday = 7; // Send next Friday
            }
        }

        var nextFriday = from.AddDays(daysUntilFriday).Date
            .AddHours(sendHour)
            .AddMinutes(sendMinute);

        return nextFriday;
    }
}
