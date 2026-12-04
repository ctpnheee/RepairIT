using RepairIT.Shared.Dtos;

namespace RepairIT.RepairService.Services;

public interface IReparationService
{
    Task<List<ReparationDto>> ListerAsync();

    Task<ReparationDto?> TrouverParIdAsync(int id);

    Task<ReparationDto> AjouterAsync(CreerReparationDto dto);

    Task<ReparationDto?> ChangerStatutAsync(
        int id,
        ChangerStatutDto dto);

    Task<ReparationDto?> CloturerAsync(
        int id,
        CloturerReparationDto dto);
}