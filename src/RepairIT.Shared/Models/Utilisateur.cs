using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Models;

/// <summary>
/// Utilisateur de l'application (gestionnaire ou administrateur).
/// Aucun mot de passe n'est stocké : l'authentification sera gérée par Keycloak.
/// </summary>
public class Utilisateur
{
    /// <summary>
    /// Valeur utilisée tant que l'utilisateur n'est pas relié à un compte Keycloak.
    /// </summary>
    public const string KeycloakNonAssigne = "non-assigne";

    public int Id { get; set; }

    /// <summary>
    /// Identifiant du compte Keycloak associé.
    /// </summary>
    public string UserKeycloak { get; set; } = KeycloakNonAssigne;

    public string Nom { get; set; } = "";

    public string Prenom { get; set; } = "";

    public string Email { get; set; } = "";

    public Role Role { get; set; } = Role.Gestionnaire;

    /// <summary>
    /// Un utilisateur désactivé ne peut plus se connecter.
    /// </summary>
    public bool EstActif { get; set; } = true;

    public DateTime DateCreation { get; set; } = DateTime.Now;
}
