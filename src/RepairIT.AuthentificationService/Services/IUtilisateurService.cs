using RepairIT.Shared.Dtos;

namespace RepairIT.AuthentificationService.Services;

// Ce que le contrôleur peut demander au service utilisateur.
public interface IUtilisateurService
{
    Task<List<UtilisateurDto>> ListerAsync();

    // null si l'id n'existe pas
    Task<UtilisateurDto?> TrouverParIdAsync(int id);

    Task<UtilisateurDto> AjouterAsync(CreerUtilisateurDto dto);
}