using Microsoft.EntityFrameworkCore;
using RepairIT.AuthentificationService.Data;
using RepairIT.Shared.Models;

namespace RepairIT.AuthentificationService.Tests;

public class UsersInitializerTests
{
    private static UsersDbContext NouvelleBase()
    {
        var options =
            new DbContextOptionsBuilder<UsersDbContext>()
                .UseInMemoryDatabase(
                    Guid.NewGuid().ToString())
                .Options;

        return new UsersDbContext(options);
    }

    [Fact]
    public void Initialiser_BaseVide_AjouteTroisUtilisateurs()
    {
        // Arrange
        var context = NouvelleBase();

        // Act
        UsersInitializer.Initialiser(context);

        // Assert
        Assert.Equal(
            3,
            context.Utilisateurs.Count());

        Assert.All(
            context.Utilisateurs,
            utilisateur =>
                Assert.Equal(
                    Utilisateur.KeycloakNonAssigne,
                    utilisateur.UserKeycloak));
    }

    [Fact]
    public void Initialiser_BaseDejaRemplie_NAjouteRien()
    {
        // Arrange
        var context = NouvelleBase();

        context.Utilisateurs.Add(
            new Utilisateur
            {
                Nom = "Existant",
                Prenom = "Utilisateur",
                Email = "existant@repairit.fr"
            });

        context.SaveChanges();

        // Act
        UsersInitializer.Initialiser(context);

        // Assert
        Assert.Equal(
            1,
            context.Utilisateurs.Count());
    }
}