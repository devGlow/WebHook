using Webhooks.api.Models;

namespace Webhooks.api.Repositories
{
    internal sealed class InMemoryFactureRepository
    {
        private readonly List<Facture> _facture = [];

        public void Add(Facture facture)
        {
            _facture.Add(facture);
        }

        public IReadOnlyList<Facture> GetAll()
        {
            return _facture.AsReadOnly();
        }
    }
}
