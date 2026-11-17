using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

/// <summary>
/// Données envoyées pour créer un utilisateur.
/// Pas de mot de passe : il sera géré par Keycloak.
/// </summary>
public record CreerUtilisateurDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(50)]
    public string Nom { get; init; } = "";

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(50)]
    public string Prenom { get; init; } = "";

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
    public string Email { get; init; } = "";

    [EnumDataType(typeof(Role))]
    public Role Role { get; init; } = Role.Gestionnaire;
}
