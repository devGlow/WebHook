using Webhooks.api.Models;

namespace Webhooks.api.Repositories
{
    internal sealed class InMemoryWebhookSubscriptionRepository
    {
        private readonly List<WebhookSubscription> _subscriptions = [];

        public void Add(WebhookSubscription facture)
        {
            _subscriptions.Add(facture);
        }

        public IReadOnlyList<WebhookSubscription> GetbyEventType(string eventType)
        {
            return _subscriptions.Where(s => s.EventType==eventType).ToList().AsReadOnly();
        }
    }
}
