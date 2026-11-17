using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.Shared.Tests;

public class ModelesTests
{
    [Fact]
    public void Utilisateur_Nouveau_UserKeycloakVautNonAssigne()
    {
        // Arrange & Act
        var utilisateur = new Utilisateur();

        // Assert
        Assert.Equal("non-assigne", utilisateur.UserKeycloak);
    }

    [Fact]
    public void Utilisateur_Nouveau_EstActifEtGestionnaire()
    {
        // Arrange & Act
        var utilisateur = new Utilisateur();

        // Assert
        Assert.True(utilisateur.EstActif);
        Assert.Equal(Role.Gestionnaire, utilisateur.Role);
    }

    [Fact]
    public void Ordinateur_Nouveau_TextesVidesEtDateRemplie()
    {
        // Arrange & Act
        var ordinateur = new Ordinateur();

        // Assert
        Assert.Equal("", ordinateur.Nom);
        Assert.Equal("", ordinateur.Marque);
        Assert.NotEqual(default, ordinateur.DateAjout);
    }
}
