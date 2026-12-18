using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.SalesService.Controllers;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Tests;

public class VentesControllerTests
{
    private readonly Mock<IVenteService> _serviceMock = new();
    private readonly VentesController _controller;

    public VentesControllerTests()
    {
        _controller = new VentesController(_serviceMock.Object);
    }

    private static VenteDto UneVente(int id = 1) => new(
        id,
        new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
        799.99m,
        1,
        2,
        3);

    [Fact]
    public async Task Lister_Appel_RetourneOkAvecLesVentes()
    {
        var ventes = new List<VenteDto> { UneVente() };

        _serviceMock.Setup(s => s.ListerAsync())
            .ReturnsAsync(ventes);

        var resultat = await _controller.Lister();

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Same(ventes, ok.Value);
    }

    [Fact]
    public async Task TrouverParId_IdExistant_RetourneOkAvecLaVente()
    {
        var vente = UneVente();

        _serviceMock.Setup(s => s.TrouverParIdAsync(1))
            .ReturnsAsync(vente);

        var resultat = await _controller.TrouverParId(1);

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Same(vente, ok.Value);
    }

    [Fact]
    public async Task TrouverParId_IdInconnu_RetourneNotFound()
    {
        _serviceMock.Setup(s => s.TrouverParIdAsync(999))
            .ReturnsAsync((VenteDto?)null);

        var resultat = await _controller.TrouverParId(999);

        Assert.IsType<NotFoundResult>(resultat.Result);
    }

    [Fact]
    public async Task Ajouter_DtoValide_RetourneCreatedAvecLaVente()
    {
        var dto = new CreerVenteDto
        {
            Montant = 799.99m,
            ClientId = 1,
            UtilisateurId = 2,
            OrdinateurId = 3
        };
        var vente = UneVente(5);

        _serviceMock.Setup(s => s.AjouterAsync(dto))
            .ReturnsAsync(vente);

        var resultat = await _controller.Ajouter(dto);

        var created = Assert.IsType<CreatedAtActionResult>(resultat.Result);
        Assert.Equal(nameof(VentesController.TrouverParId), created.ActionName);
        Assert.Equal(5, created.RouteValues!["id"]);
        Assert.Same(vente, created.Value);
    }
}
