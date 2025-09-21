using System.ComponentModel.DataAnnotations;

namespace CsharpBlazorTemplate.Shared;

public class ContactFormDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string Subject { get; set; } = string.Empty;
    
    [Required]
    [MinLength(10)]
    public string Message { get; set; } = string.Empty;
}

public class ContactFormResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
}
