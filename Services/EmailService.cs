namespace Kinshe.AIContentFactory.Services;

public interface IEmailService
{
    Task<bool> SendEmailAsync(string to, string subject, string htmlBody);
    Task<bool> SendBulkEmailAsync(List<string> recipients, string subject, string htmlBody);
}

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;
    private readonly HttpClient _httpClient;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger, HttpClient httpClient)
    {
        _configuration = configuration;
        _logger = logger;
        _httpClient = httpClient;
    }

    public async Task<bool> SendEmailAsync(string to, string subject, string htmlBody)
    {
        // TODO: Implement with SendGrid, Brevo, or SMTP
        // For now, just log
        _logger.LogInformation("MOCK: Sending email to {To} with subject: {Subject}", to, subject);
        
        // When ready to implement with SendGrid (FREE 100 emails/day):
        // var apiKey = _configuration["SendGrid:ApiKey"];
        // var client = new SendGridClient(apiKey);
        // var from = new EmailAddress("noreply@kinsheai.com", "Kinshe AI Hub");
        // var toAddress = new EmailAddress(to);
        // var msg = MailHelper.CreateSingleEmail(from, toAddress, subject, htmlBody, htmlBody);
        // var response = await client.SendEmailAsync(msg);
        // return response.IsSuccessStatusCode;

        await Task.Delay(10); // Simulate send
        return true;
    }

    public async Task<bool> SendBulkEmailAsync(List<string> recipients, string subject, string htmlBody)
    {
        foreach (var recipient in recipients)
        {
            await SendEmailAsync(recipient, subject, htmlBody);
        }
        return true;
    }
}
