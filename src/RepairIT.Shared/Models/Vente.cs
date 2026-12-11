namespace RepairIT.Shared.Models;

public class Vente
{
    public int Id { get; set; }

    public DateTime DateVente { get; set; } = DateTime.UtcNow;

    public decimal Montant { get; set; }

    public int ClientId { get; set; }

    public int UtilisateurId { get; set; }

    public int OrdinateurId { get; set; }
}
