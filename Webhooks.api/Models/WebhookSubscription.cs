namespace Webhooks.api.Models
{
    public sealed record WebhookSubscription(Guid Id, string EventType, string WebhookUrl, DateTime CreatedOnUTC);

    public sealed record CreateWebhookSubscriptionRequest(string EventType, string WebhookUrl);


}
