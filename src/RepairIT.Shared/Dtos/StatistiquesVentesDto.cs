namespace RepairIT.Shared.Dtos;

public record StatistiquesVentesDto(
    int NombreVentes,
    decimal ChiffreAffairesTotal,
    decimal PanierMoyen,
    int VentesDuMois,
    decimal ChiffreAffairesDuMois);
