using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

/// <summary>
/// Ordinateur renvoyé par l'API.
/// </summary>
public record OrdinateurDto(
    int Id,
    string Nom,
    string Marque,
    string Modele,
    string NumeroSerie,
    string Processeur,
    int Ram,
    int StockageGo,
    TypeStockage TypeStockage,
    decimal Prix,
    int QuantiteEnStock,
    EtatOrdinateur Etat,
    DateTime DateAjout);
