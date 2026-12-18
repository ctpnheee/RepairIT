using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Services;

public interface IVenteService
{
    Task<List<VenteDto>> ListerAsync();

    Task<VenteDto?> TrouverParIdAsync(int id);

    Task<VenteDto> AjouterAsync(CreerVenteDto dto);

    Task<ChiffreAffairesDto> CalculerChiffreAffairesAsync();

    Task<List<TopProduitDto>> ObtenirTopProduitsAsync(int nombre = 5);

    Task<StatistiquesVentesDto> ObtenirStatistiquesAsync();
}
