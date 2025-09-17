using Microsoft.EntityFrameworkCore;
using Webhooks.api.Data;
using Webhooks.api.Models;
using Webhooks.api.Repositories;

namespace Webhooks.api.Services;

internal sealed class WebhookDispatcher(
    HttpClient httpClient,
    //InMemoryWebhookSubscriptionRepository subscriptionRepository
    WebhooksDbContext dbContext
    )
{
    public async Task DispatchAsync(string eventType, object payload)
    {
        var subscriptions = await dbContext.WebhookSubscriptions
            .AsNoTracking()
            .Where( s => s.EventType == eventType )
            .ToListAsync()
            ;
        foreach (WebhookSubscription webhookSubscription in subscriptions) 
        {
            var request = new WebhookPayload(
                Guid.NewGuid(),
                webhookSubscription.EventType,
                webhookSubscription.Id,
                DateTime.UtcNow,
                payload

            );

            var response= await httpClient.PostAsJsonAsync(webhookSubscription.WebhookUrl, request);
        }
}
}

internal record WebhookPayload(Guid Id, string EventType, Guid SubscriptionId, DateTime Timestamp, object Data);
