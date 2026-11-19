using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.AuthentificationService.Controllers;
using RepairIT.AuthentificationService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;

namespace RepairIT.AuthentificationService.Tests;

public class UtilisateursControllerTests
{
    private readonly Mock<IUtilisateurService> _serviceMock;
    private readonly UtilisateursController _controller;

    public UtilisateursControllerTests()
    {
        _serviceMock =
            new Mock<IUtilisateurService>();

        _controller =
            new UtilisateursController(
                _serviceMock.Object);
    }

    private static UtilisateurDto UnUtilisateur(
        int id = 1)
    {
        return new UtilisateurDto(
            id,
            "non-assigne",
            "Dupont",
            "Jean",
            "jean.dupont@repairit.fr",
            Role.Gestionnaire,
            true,
            DateTime.Now);
    }

    [Fact]
    public async Task Lister_Appel_RetourneOkAvecLaListe()
    {
        // Arrange
        _serviceMock
            .Setup(s => s.ListerAsync())
            .ReturnsAsync(
                new List<UtilisateurDto>
                {
                    UnUtilisateur()
                });

        // Act
        var resultat =
            await _controller.Lister();

        // Assert
        var ok =
            Assert.IsType<OkObjectResult>(
                resultat.Result);

        var liste =
            Assert.IsType<List<UtilisateurDto>>(
                ok.Value);

        Assert.Single(liste);
    }

    [Fact]
    public async Task TrouverParId_IdExistant_RetourneOk()
    {
        // Arrange
        _serviceMock
            .Setup(s => s.TrouverParIdAsync(1))
            .ReturnsAsync(UnUtilisateur());

        // Act
        var resultat =
            await _controller.TrouverParId(1);

        // Assert
        Assert.IsType<OkObjectResult>(
            resultat.Result);
    }

    [Fact]
    public async Task TrouverParId_IdInexistant_RetourneNotFound()
    {
        // Arrange
        _serviceMock
            .Setup(s => s.TrouverParIdAsync(99))
            .ReturnsAsync((UtilisateurDto?)null);

        // Act
        var resultat =
            await _controller.TrouverParId(99);

        // Assert
        Assert.IsType<NotFoundResult>(
            resultat.Result);
    }

    [Fact]
    public async Task Ajouter_UtilisateurValide_RetourneCreated()
    {
        // Arrange
        var dto = new CreerUtilisateurDto
        {
            Nom = "Dupont",
            Prenom = "Jean",
            Email = "jean.dupont@repairit.fr"
        };

        _serviceMock
            .Setup(s => s.AjouterAsync(dto))
            .ReturnsAsync(UnUtilisateur(5));

        // Act
        var resultat =
            await _controller.Ajouter(dto);

        // Assert
        var cree =
            Assert.IsType<CreatedAtActionResult>(
                resultat.Result);

        Assert.Equal(
            5,
            cree.RouteValues!["id"]);
    }
}