using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Data;

public static class SalesInitializer
{
    public static void Initialiser(SalesDbContext context)
    {
        if (context.Ventes.Any())
            return;

        var maintenant = DateTime.UtcNow;

        // Des ventes sur plusieurs mois pour que le tableau de bord ait des chiffres
        context.Ventes.AddRange(
            NouvelleVente(maintenant.AddMonths(-3), 799.99m, 1, 1, 1),
            NouvelleVente(maintenant.AddMonths(-3).AddDays(4), 1299.00m, 2, 2, 2),
            NouvelleVente(maintenant.AddMonths(-2), 549.90m, 3, 1, 3),
            NouvelleVente(maintenant.AddMonths(-2).AddDays(6), 799.99m, 1, 2, 1),
            NouvelleVente(maintenant.AddMonths(-1), 1899.00m, 2, 1, 4),
            NouvelleVente(maintenant.AddMonths(-1).AddDays(3), 649.00m, 3, 2, 5),
            NouvelleVente(maintenant.AddMonths(-1).AddDays(9), 799.99m, 2, 1, 1),
            NouvelleVente(maintenant.AddDays(-5), 1299.00m, 1, 2, 2),
            NouvelleVente(maintenant.AddDays(-2), 449.00m, 3, 1, 6),
            NouvelleVente(maintenant.AddDays(-1), 799.99m, 2, 2, 1));

        context.SaveChanges();
    }

    private static Vente NouvelleVente(
        DateTime date,
        decimal montant,
        int clientId,
        int utilisateurId,
        int ordinateurId) => new()
    {
        DateVente = date,
        Montant = montant,
        ClientId = clientId,
        UtilisateurId = utilisateurId,
        OrdinateurId = ordinateurId
    };
}
