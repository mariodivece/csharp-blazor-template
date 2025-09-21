using CsharpBlazorTemplate.Shared;

namespace CsharpBlazorTemplate.Api;

public static class ContactApi
{
    public static void MapContactEndpoints(this WebApplication app)
    {
        app.MapPost("/api/contact/send", async (
            ContactFormDto request,
            IEmailService emailService,
            ILogger<ContactFormDto> logger) =>
        {
            try
            {
                // Convert DTO to model for email service
                var contactForm = new ContactForm
                {
                    Name = request.Name,
                    Email = request.Email,
                    Subject = request.Subject,
                    Message = request.Message
                };

                await emailService.SendContactEmailAsync(contactForm);
                
                logger.LogInformation("Contact form submitted by: {Email}", request.Email);
                
                return Results.Ok(new ContactFormResponse
                {
                    Success = true,
                    Message = "Thank you for your message! We'll get back to you soon."
                });
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error sending contact form from: {Email}", request.Email);
                return Results.Ok(new ContactFormResponse
                {
                    Success = false,
                    Message = "Failed to send message. Please try again later."
                });
            }
        })
        .WithName("SendContactForm")
        .WithTags("Contact")
        .Produces<ContactFormResponse>();
    }
}
