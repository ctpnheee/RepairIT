using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RepairIT.AuthentificationService.Data;
using RepairIT.AuthentificationService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.AuthentificationService.Tests;

public class UtilisateurServiceTests
{
    private readonly UsersDbContext _context;
    private readonly UtilisateurService _service;

    // Une base différente pour chaque test.
    public UtilisateurServiceTests()
    {
        var options =
            new DbContextOptionsBuilder<UsersDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        _context = new UsersDbContext(options);

        var logger =
            new Mock<ILogger<UtilisateurService>>();

        _service =
            new UtilisateurService(
                _context,
                logger.Object);
    }

    private static CreerUtilisateurDto NouvelUtilisateur(
        string nom = "Dupont",
        string prenom = "Jean",
        string email = "jean.dupont@repairit.fr",
        Role role = Role.Gestionnaire)
    {
        return new CreerUtilisateurDto
        {
            Nom = nom,
            Prenom = prenom,
            Email = email,
            Role = role
        };
    }

    [Fact]
    public async Task Ajouter_UtilisateurValide_EstEnregistreAvecLesValeursParDefaut()
    {
        // Arrange
        var dto =
            NouvelUtilisateur(
                role: Role.Administrateur);

        // Act
        var resultat =
            await _service.AjouterAsync(dto);

        // Assert
        Assert.True(resultat.Id > 0);
        Assert.Equal("Dupont", resultat.Nom);
        Assert.Equal(Role.Administrateur, resultat.Role);
        Assert.Equal(
            Utilisateur.KeycloakNonAssigne,
            resultat.UserKeycloak);
        Assert.True(resultat.EstActif);
        Assert.Equal(
            1,
            await _context.Utilisateurs.CountAsync());
    }

    [Fact]
    public async Task Lister_DeuxUtilisateurs_RetourneDeuxTriesParNom()
    {
        // Arrange
        await _service.AjouterAsync(
            NouvelUtilisateur(
                "Zimmer",
                "Zoe",
                "zoe.zimmer@repairit.fr"));

        await _service.AjouterAsync(
            NouvelUtilisateur(
                "Bernard",
                "Alice",
                "alice.bernard@repairit.fr"));

        // Act
        var liste =
            await _service.ListerAsync();

        // Assert
        Assert.Equal(2, liste.Count);
        Assert.Equal("Bernard", liste[0].Nom);
        Assert.Equal("Zimmer", liste[1].Nom);
    }

    [Fact]
    public async Task TrouverParId_IdExistant_RetourneUtilisateur()
    {
        // Arrange
        var ajoute =
            await _service.AjouterAsync(
                NouvelUtilisateur());

        // Act
        var trouve =
            await _service.TrouverParIdAsync(
                ajoute.Id);

        // Assert
        Assert.NotNull(trouve);
        Assert.Equal(ajoute.Id, trouve.Id);
        Assert.Equal("jean.dupont@repairit.fr", trouve.Email);
    }

    [Fact]
    public async Task TrouverParId_IdInexistant_RetourneNull()
    {
        // Act
        var trouve =
            await _service.TrouverParIdAsync(999);

        // Assert
        Assert.Null(trouve);
    }
}