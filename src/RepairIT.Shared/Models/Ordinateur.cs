using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Models;

// Un ordinateur du catalogue, tel qu'on le garde en base.
public class Ordinateur
{
    public int Id { get; set; }

    public string Nom { get; set; } = "";

    public string Marque { get; set; } = "";

    public string Modele { get; set; } = "";

    public string NumeroSerie { get; set; } = "";

    public string Processeur { get; set; } = "";

    // Quantité de RAM, en Go
    public int Ram { get; set; }

    // Taille du disque, en Go
    public int StockageGo { get; set; }

    public TypeStockage TypeStockage { get; set; }

    public decimal Prix { get; set; }

    public int QuantiteEnStock { get; set; }

    public EtatOrdinateur Etat { get; set; }

    // PostgreSQL veut les dates en UTC, sinon l'enregistrement plante
    public DateTime DateAjout { get; set; } = DateTime.UtcNow;
}
