using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.CatalogService.Controllers;
using RepairIT.CatalogService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;

namespace RepairIT.CatalogService.Tests;

public class OrdinateursControllerTests
{
    private readonly Mock<IOrdinateurService> _serviceMock;
    private readonly OrdinateursController _controller;

    public OrdinateursControllerTests()
    {
        _serviceMock = new Mock<IOrdinateurService>();
        _controller = new OrdinateursController(_serviceMock.Object);
    }

    private static OrdinateurDto UnOrdinateur(int id = 1)
    {
        return new OrdinateurDto(id, "PC Test", "Dell", "OptiPlex", "SN-001", "Intel Core i5",
            16, 512, TypeStockage.SSD, 799m, 3, EtatOrdinateur.Neuf, DateTime.Now);
    }

    [Fact]
    public async Task Lister_Appel_RetourneOkAvecLaListe()
    {
        // Arrange
        _serviceMock.Setup(s => s.ListerAsync()).ReturnsAsync(new List<OrdinateurDto> { UnOrdinateur() });

        // Act
        var resultat = await _controller.Lister();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        var liste = Assert.IsType<List<OrdinateurDto>>(ok.Value);
        Assert.Single(liste);
    }

    [Fact]
    public async Task TrouverParId_IdExistant_RetourneOk()
    {
        // Arrange
        _serviceMock.Setup(s => s.TrouverParIdAsync(1)).ReturnsAsync(UnOrdinateur());

        // Act
        var resultat = await _controller.TrouverParId(1);

        // Assert
        Assert.IsType<OkObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task TrouverParId_IdInexistant_RetourneNotFound()
    {
        // Arrange
        _serviceMock.Setup(s => s.TrouverParIdAsync(99)).ReturnsAsync((OrdinateurDto?)null);

        // Act
        var resultat = await _controller.TrouverParId(99);

        // Assert
        Assert.IsType<NotFoundResult>(resultat.Result);
    }

    [Fact]
    public async Task Ajouter_OrdinateurValide_RetourneCreated()
    {
        // Arrange
        var dto = new CreerOrdinateurDto { Nom = "PC Test" };
        _serviceMock.Setup(s => s.AjouterAsync(dto)).ReturnsAsync(UnOrdinateur(5));

        // Act
        var resultat = await _controller.Ajouter(dto);

        // Assert
        var cree = Assert.IsType<CreatedAtActionResult>(resultat.Result);
        Assert.Equal(5, cree.RouteValues!["id"]);
    }

    [Fact]
    public async Task Modifier_IdExistant_RetourneOk()
    {
        // Arrange
        var dto = new ModifierOrdinateurDto { Nom = "PC Modifié" };
        _serviceMock.Setup(s => s.ModifierAsync(1, dto)).ReturnsAsync(UnOrdinateur());

        // Act
        var resultat = await _controller.Modifier(1, dto);

        // Assert
        Assert.IsType<OkObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Modifier_IdInexistant_RetourneNotFound()
    {
        // Arrange
        var dto = new ModifierOrdinateurDto();
        _serviceMock.Setup(s => s.ModifierAsync(99, dto)).ReturnsAsync((OrdinateurDto?)null);

        // Act
        var resultat = await _controller.Modifier(99, dto);

        // Assert
        Assert.IsType<NotFoundResult>(resultat.Result);
    }

    [Fact]
    public async Task Supprimer_IdExistant_RetourneNoContent()
    {
        // Arrange
        _serviceMock.Setup(s => s.SupprimerAsync(1)).ReturnsAsync(true);

        // Act
        var resultat = await _controller.Supprimer(1);

        // Assert
        Assert.IsType<NoContentResult>(resultat);
    }

    [Fact]
    public async Task Supprimer_IdInexistant_RetourneNotFound()
    {
        // Arrange
        _serviceMock.Setup(s => s.SupprimerAsync(99)).ReturnsAsync(false);

        // Act
        var resultat = await _controller.Supprimer(99);

        // Assert
        Assert.IsType<NotFoundResult>(resultat);
    }
}
