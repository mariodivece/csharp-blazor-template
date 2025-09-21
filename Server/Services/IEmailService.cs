namespace CsharpBlazorTemplate.Services;

public interface IEmailService
{
    Task SendContactEmailAsync(ContactForm contactForm);
}
