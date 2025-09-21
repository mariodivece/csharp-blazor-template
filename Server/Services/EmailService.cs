namespace CsharpBlazorTemplate.Services;

public class EmailService : IEmailService
{
    private readonly SmtpSettings _smtpSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<SmtpSettings> smtpSettings, ILogger<EmailService> logger)
    {
        _smtpSettings = smtpSettings.Value;
        _logger = logger;
    }

    public async Task SendContactEmailAsync(ContactForm contactForm)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_smtpSettings.FromName, _smtpSettings.FromEmail));
            message.To.Add(new MailboxAddress(_smtpSettings.FromName, _smtpSettings.FromEmail));
            message.Subject = $"Contact Form: {contactForm.Subject}";

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $@"
                    <h2>New Contact Form Submission</h2>
                    <p><strong>Name:</strong> {contactForm.Name}</p>
                    <p><strong>Email:</strong> {contactForm.Email}</p>
                    <p><strong>Subject:</strong> {contactForm.Subject}</p>
                    <p><strong>Message:</strong></p>
                    <div style='border: 1px solid #ccc; padding: 10px; background-color: #f9f9f9;'>
                        {contactForm.Message.Replace("\n", "<br>")}
                    </div>
                "
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_smtpSettings.Host, _smtpSettings.Port, _smtpSettings.EnableSsl);
            await client.AuthenticateAsync(_smtpSettings.Username, _smtpSettings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            _logger.LogInformation("Contact email sent successfully from {Email}", contactForm.Email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send contact email from {Email}", contactForm.Email);
            throw;
        }
    }
}
