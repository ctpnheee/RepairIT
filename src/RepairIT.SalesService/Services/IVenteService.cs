using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Services;

public interface IVenteService
{
    Task<List<VenteDto>> ListerAsync();

    Task<VenteDto?> TrouverParIdAsync(int id);

    Task<VenteDto> AjouterAsync(CreerVenteDto dto);
}
