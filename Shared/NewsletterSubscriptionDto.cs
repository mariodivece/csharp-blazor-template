using System.ComponentModel.DataAnnotations;

namespace CsharpBlazorTemplate.Shared;

public class NewsletterSubscriptionDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}

public class NewsletterSubscriptionResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
