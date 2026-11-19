using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.AuthentificationService.Data;

// Quelques utilisateurs pour ne pas démarrer avec une base vide.
public static class UsersInitializer
{
    public static void Initialiser(UsersDbContext context)
    {
        if (context.Utilisateurs.Any())
        {
            return;
        }

        context.Utilisateurs.AddRange(UtilisateursDeDepart());
        context.SaveChanges();
    }

    private static List<Utilisateur> UtilisateursDeDepart()
    {
        return new List<Utilisateur>
        {
            new Utilisateur
            {
                Nom = "Martin",
                Prenom = "Lea",
                Email = "lea.martin@repairit.fr",
                Role = Role.Administrateur
            },

            new Utilisateur
            {
                Nom = "Dupont",
                Prenom = "Jean",
                Email = "jean.dupont@repairit.fr",
                Role = Role.Gestionnaire
            },

            new Utilisateur
            {
                Nom = "Bernard",
                Prenom = "Alice",
                Email = "alice.bernard@repairit.fr",
                Role = Role.Gestionnaire
            }
        };
    }
}