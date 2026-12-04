using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Models;

public class Reparation
{
    public int Id { get; set; }

    public TypeReparation TypeReparation { get; set; }

    public string Description { get; set; } = "";

    public DateTime DateDepot { get; set; } = DateTime.UtcNow;

    public DateTime? DateCloture { get; set; }

    public StatutReparation Statut { get; set; }
        = StatutReparation.EnAttente;

    public decimal Montant { get; set; }

    public int ClientId { get; set; }

    public int OrdinateurId { get; set; }

    public int UtilisateurId { get; set; }
}