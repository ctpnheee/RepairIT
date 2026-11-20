using RepairIT.Shared.Dtos;

namespace RepairIT.CatalogService.Services;

// Ce que le contrôleur peut demander au service (et qu'on peut remplacer par un mock dans les tests).
public interface IOrdinateurService
{
    Task<List<OrdinateurDto>> ListerAsync();

    // null si l'id n'existe pas
    Task<OrdinateurDto?> TrouverParIdAsync(int id);

    Task<OrdinateurDto> AjouterAsync(CreerOrdinateurDto dto);

    // null si l'id n'existe pas
    Task<OrdinateurDto?> ModifierAsync(int id, ModifierOrdinateurDto dto);

    // false si l'id n'existe pas
    Task<bool> SupprimerAsync(int id);
}
