using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Data;

public static class RepairInitializer
{
    public static void Initialiser(RepairDbContext context)
    {
        if (context.Reparations.Any())
            return;

        var maintenant = DateTime.UtcNow;

        context.Reparations.AddRange(
            new Reparation
            {
                TypeReparation = TypeReparation.Diagnostic,
                Description = "Ordinateur qui ne démarre plus",
                DateDepot = maintenant.AddDays(-1),
                Statut = StatutReparation.EnAttente,
                ClientId = 1,
                OrdinateurId = 1,
                UtilisateurId = 1
            },
            new Reparation
            {
                TypeReparation = TypeReparation.ChangementSsd,
                Description = "Remplacement du disque SSD",
                DateDepot = maintenant.AddDays(-2),
                Statut = StatutReparation.EnCours,
                ClientId = 2,
                OrdinateurId = 2,
                UtilisateurId = 2
            },
            new Reparation
            {
                TypeReparation = TypeReparation.NettoyageComplet,
                Description = "Nettoyage et remplacement de la pâte thermique",
                DateDepot = maintenant.AddDays(-5),
                DateCloture = maintenant.AddDays(-1),
                Statut = StatutReparation.Termine,
                Montant = 69.90m,
                ClientId = 3,
                OrdinateurId = 3,
                UtilisateurId = 1
            });

        context.SaveChanges();
    }
}