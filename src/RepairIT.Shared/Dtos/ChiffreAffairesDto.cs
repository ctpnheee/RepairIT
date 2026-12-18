namespace RepairIT.Shared.Dtos;

public record ChiffreAffairesDto(
    decimal Total,
    List<ChiffreAffairesMoisDto> ParMois);