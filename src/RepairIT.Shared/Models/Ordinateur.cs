using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Models;

/// <summary>
/// Ordinateur du catalogue RepairIT.
/// </summary>
public class Ordinateur
{
    public int Id { get; set; }

    public string Nom { get; set; } = "";

    public string Marque { get; set; } = "";

    public string Modele { get; set; } = "";

    public string NumeroSerie { get; set; } = "";

    public string Processeur { get; set; } = "";

    /// <summary>
    /// Mémoire vive en Go.
    /// </summary>
    public int Ram { get; set; }

    /// <summary>
    /// Capacité de stockage en Go.
    /// </summary>
    public int StockageGo { get; set; }

    public TypeStockage TypeStockage { get; set; }

    public decimal Prix { get; set; }

    public int QuantiteEnStock { get; set; }

    public EtatOrdinateur Etat { get; set; }

    public DateTime DateAjout { get; set; } = DateTime.Now;
}
