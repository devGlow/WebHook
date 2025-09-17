namespace Webhooks.api.Models
{
    public sealed record Facture(Guid Id, string NomFournisseur, decimal Montant, DateTime DateFacture, DateTime CreatedOn);

    public sealed record CreateFactureRequest(string NomFournisseur, decimal Montant, DateTime DateFacture);

}
