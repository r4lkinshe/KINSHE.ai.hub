namespace Kinshe.AIContentFactory.Models;

public class Subscriber
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime DateSubscribed { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;
    public bool IsVerified { get; set; } = false;
    public string? VerificationToken { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string? UnsubscribeToken { get; set; }
    public DateTime? UnsubscribedAt { get; set; }
    public string SubscriptionSource { get; set; } = "Website";
    public string PreferredCategories { get; set; } = string.Empty;
    public DateTime? LastEmailSent { get; set; }
    public int EmailsSent { get; set; }
    public int EmailsOpened { get; set; }
    public int LinksClicked { get; set; }
}
