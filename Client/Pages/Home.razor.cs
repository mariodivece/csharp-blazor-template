using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Net.Http.Json;
using CsharpBlazorTemplate.Shared;

namespace CsharpBlazorTemplate.Client.Pages;

public partial class HomeBase : ComponentBase
{
    [Inject] protected HttpClient Http { get; set; } = default!;
    [Inject] protected IJSRuntime JSRuntime { get; set; } = default!;

    protected NewsletterSubscriptionDto NewsletterModel = new();
    protected ContactFormDto ContactModel = new();
    protected string NewsletterMessage = string.Empty;
    protected string ContactMessage = string.Empty;
    protected bool NewsletterSuccess = false;
    protected bool ContactSuccess = false;
    protected bool IsNewsletterSubmitting = false;
    protected bool IsContactSubmitting = false;

    protected async Task HandleNewsletterSubmit()
    {
        IsNewsletterSubmitting = true;
        NewsletterMessage = string.Empty;
        
        try
        {
            var response = await Http.PostAsJsonAsync("/api/newsletter/subscribe", NewsletterModel);
            var result = await response.Content.ReadFromJsonAsync<NewsletterSubscriptionResponse>();
            
            if (result != null)
            {
                NewsletterSuccess = result.Success;
                NewsletterMessage = result.Message;
                
                if (result.Success)
                {
                    NewsletterModel = new();
                }
            }
        }
        catch (Exception)
        {
            NewsletterSuccess = false;
            NewsletterMessage = "An error occurred. Please try again later.";
        }
        finally
        {
            IsNewsletterSubmitting = false;
        }
    }

    protected async Task HandleContactSubmit()
    {
        IsContactSubmitting = true;
        ContactMessage = string.Empty;
        
        try
        {
            var response = await Http.PostAsJsonAsync("/api/contact/send", ContactModel);
            var result = await response.Content.ReadFromJsonAsync<ContactFormResponse>();
            
            if (result != null)
            {
                ContactSuccess = result.Success;
                ContactMessage = result.Message;
                
                if (result.Success)
                {
                    ContactModel = new();
                }
            }
        }
        catch (Exception)
        {
            ContactSuccess = false;
            ContactMessage = "Failed to send message. Please try again later.";
        }
        finally
        {
            IsContactSubmitting = false;
        }
    }
}
