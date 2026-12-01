using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Models;

// Un gestionnaire ou un administrateur de la boutique.
// On ne garde pas de mot de passe ici : c'est Keycloak qui s'en occupera.
public class Utilisateur
{
    // Tant que Keycloak n'est pas branché, on met cette valeur par défaut.
    public const string KeycloakNonAssigne = "non-assigne";

    public int Id { get; set; }

    public string UserKeycloak { get; set; } = KeycloakNonAssigne;

    public string Nom { get; set; } = "";

    public string Prenom { get; set; } = "";

    public string Email { get; set; } = "";

    public Role Role { get; set; } = Role.Gestionnaire;

    // Si l'admin le désactive, il ne peut plus se connecter.
    public bool EstActif { get; set; } = true;

    // PostgreSQL veut les dates en UTC, sinon l'enregistrement plante
    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}
