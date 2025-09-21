namespace CsharpBlazorTemplate.Models;

public class NewsletterSubscription
{
    public int Id { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
    
    public bool IsActive { get; set; } = true;
}
