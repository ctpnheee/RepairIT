using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

// Ce que l'API renvoie quand on demande un utilisateur.
public record UtilisateurDto(
    int Id,
    string UserKeycloak,
    string Nom,
    string Prenom,
    string Email,
    Role Role,
    bool EstActif,
    DateTime DateCreation);
