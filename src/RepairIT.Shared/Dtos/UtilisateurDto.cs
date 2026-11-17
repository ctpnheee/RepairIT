using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

/// <summary>
/// Utilisateur renvoyé par l'API.
/// </summary>
public record UtilisateurDto(
    int Id,
    string UserKeycloak,
    string Nom,
    string Prenom,
    string Email,
    Role Role,
    bool EstActif,
    DateTime DateCreation);
