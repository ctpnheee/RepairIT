namespace RepairIT.Shared.Dtos;

// Chiffre d'affaires d'un mois pour le tableau de bord
public record ChiffreAffairesMoisDto(
    int Annee,
    int Mois,
    int NombreVentes,
    decimal Total);
