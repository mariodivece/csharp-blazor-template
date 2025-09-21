using CsharpBlazorTemplate.Shared;

namespace CsharpBlazorTemplate.Api;

public static class NewsletterApi
{
    public static void MapNewsletterEndpoints(this WebApplication app)
    {
        app.MapPost("/api/newsletter/subscribe", async (
            NewsletterSubscriptionDto request,
            ApplicationDbContext dbContext,
            ILogger<NewsletterSubscriptionDto> logger) =>
        {
            try
            {
                // Check if email already exists
                var existingSubscription = await dbContext.NewsletterSubscriptions
                    .FirstOrDefaultAsync(n => n.Email == request.Email);
                    
                if (existingSubscription != null)
                {
                    if (existingSubscription.IsActive)
                    {
                        return Results.Ok(new NewsletterSubscriptionResponse
                        {
                            Success = false,
                            Message = "This email is already subscribed to our newsletter."
                        });
                    }
                    else
                    {
                        existingSubscription.IsActive = true;
                        existingSubscription.SubscribedAt = DateTime.UtcNow;
                        await dbContext.SaveChangesAsync();
                        
                        return Results.Ok(new NewsletterSubscriptionResponse
                        {
                            Success = true,
                            Message = "Welcome back! Your subscription has been reactivated."
                        });
                    }
                }
                else
                {
                    var subscription = new NewsletterSubscription
                    {
                        Email = request.Email,
                        SubscribedAt = DateTime.UtcNow,
                        IsActive = true
                    };
                    
                    dbContext.NewsletterSubscriptions.Add(subscription);
                    await dbContext.SaveChangesAsync();
                    
                    logger.LogInformation("New newsletter subscription: {Email}", request.Email);
                    
                    return Results.Ok(new NewsletterSubscriptionResponse
                    {
                        Success = true,
                        Message = "Thank you for subscribing to our newsletter!"
                    });
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error subscribing email: {Email}", request.Email);
                return Results.Ok(new NewsletterSubscriptionResponse
                {
                    Success = false,
                    Message = "An error occurred. Please try again later."
                });
            }
        })
        .WithName("SubscribeToNewsletter")
        .WithTags("Newsletter")
        .Produces<NewsletterSubscriptionResponse>();
    }
}
