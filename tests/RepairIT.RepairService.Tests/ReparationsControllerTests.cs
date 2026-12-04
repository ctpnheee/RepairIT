using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.RepairService.Controllers;
using RepairIT.RepairService.Exceptions;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;

namespace RepairIT.RepairService.Tests;

public class ReparationsControllerTests
{
    private readonly Mock<IReparationService> _serviceMock = new();
    private readonly ReparationsController _controller;

    public ReparationsControllerTests()
    {
        _controller = new ReparationsController(_serviceMock.Object);
    }

    private static ReparationDto UneReparation(int id = 1) => new(
        id,
        TypeReparation.ChangementEcran,
        "Écran fissuré à remplacer",
        new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc),
        null,
        StatutReparation.EnAttente,
        0m,
        1,
        2,
        3);

    [Fact]
    public async Task Lister_Appel_RetourneOkAvecLesReparations()
    {
        var reparations = new List<ReparationDto>
        {
            UneReparation()
        };

        _serviceMock.Setup(s => s.ListerAsync())
            .ReturnsAsync(reparations);

        var resultat = await _controller.Lister();

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Same(reparations, ok.Value);
    }

    [Fact]
    public async Task TrouverParId_IdExistant_RetourneOkAvecLaReparation()
    {
        var reparation = UneReparation();

        _serviceMock.Setup(s => s.TrouverParIdAsync(1))
            .ReturnsAsync(reparation);

        var resultat = await _controller.TrouverParId(1);

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Equal(reparation, ok.Value);
    }

    [Fact]
    public async Task TrouverParId_IdInexistant_RetourneNotFound()
    {
        _serviceMock.Setup(s => s.TrouverParIdAsync(99))
            .ReturnsAsync((ReparationDto?)null);

        var resultat = await _controller.TrouverParId(99);

        Assert.IsType<NotFoundResult>(resultat.Result);
    }

    [Fact]
    public async Task Ajouter_DtoValide_RetourneCreatedEtLaRouteDeLaReparation()
    {
        var dto = new CreerReparationDto
        {
            TypeReparation = TypeReparation.ChangementEcran,
            Description = "Écran fissuré à remplacer",
            ClientId = 1,
            OrdinateurId = 2,
            UtilisateurId = 3
        };

        var reparation = UneReparation(5);

        _serviceMock.Setup(s => s.AjouterAsync(dto))
            .ReturnsAsync(reparation);

        var resultat = await _controller.Ajouter(dto);

        var cree = Assert.IsType<CreatedAtActionResult>(resultat.Result);

        Assert.Equal(201, cree.StatusCode);
        Assert.Equal(
            nameof(ReparationsController.TrouverParId),
            cree.ActionName);
        Assert.Equal(5, cree.RouteValues!["id"]);
        Assert.Equal(reparation, cree.Value);
    }

    [Fact]
    public async Task ChangerStatut_IdExistant_RetourneOkAvecLeNouveauStatut()
    {
        var dto = new ChangerStatutDto
        {
            Statut = StatutReparation.EnCours
        };

        var reparation = UneReparation() with
        {
            Statut = StatutReparation.EnCours
        };

        _serviceMock.Setup(s => s.ChangerStatutAsync(1, dto))
            .ReturnsAsync(reparation);

        var resultat = await _controller.ChangerStatut(1, dto);

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Equal(reparation, ok.Value);
    }

    [Fact]
    public async Task ChangerStatut_IdInexistant_RetourneNotFound()
    {
        var dto = new ChangerStatutDto
        {
            Statut = StatutReparation.EnCours
        };

        _serviceMock.Setup(s => s.ChangerStatutAsync(99, dto))
            .ReturnsAsync((ReparationDto?)null);

        var resultat = await _controller.ChangerStatut(99, dto);

        Assert.IsType<NotFoundResult>(resultat.Result);
    }

    [Fact]
    public async Task Cloturer_ReparationOuverte_RetourneOkAvecLaCloture()
    {
        var dto = new CloturerReparationDto { Montant = 149.90m };

        var reparation = UneReparation() with
        {
            Statut = StatutReparation.Termine,
            Montant = dto.Montant,
            DateCloture = new DateTime(
                2026, 12, 2, 10, 0, 0, DateTimeKind.Utc)
        };

        _serviceMock.Setup(s => s.CloturerAsync(1, dto))
            .ReturnsAsync(reparation);

        var resultat = await _controller.Cloturer(1, dto);

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Equal(reparation, ok.Value);
    }

    [Fact]
    public async Task Cloturer_IdInexistant_RetourneNotFound()
    {
        var dto = new CloturerReparationDto { Montant = 50m };

        _serviceMock.Setup(s => s.CloturerAsync(99, dto))
            .ReturnsAsync((ReparationDto?)null);

        var resultat = await _controller.Cloturer(99, dto);

        Assert.IsType<NotFoundResult>(resultat.Result);
    }

    [Fact]
    public async Task Cloturer_DejaCloturee_RetourneBadRequestAvecUnMessage()
    {
        var dto = new CloturerReparationDto { Montant = 50m };
        var exception = new ReparationDejaClotureeException(1);

        _serviceMock.Setup(s => s.CloturerAsync(1, dto))
            .ThrowsAsync(exception);

        var resultat = await _controller.Cloturer(1, dto);

        var erreur = Assert.IsType<BadRequestObjectResult>(
            resultat.Result);

        Assert.Equal(400, erreur.StatusCode);
        Assert.NotNull(erreur.Value);

        var propriete = erreur.Value.GetType().GetProperty("message");

        Assert.NotNull(propriete);
        Assert.Equal(
            exception.Message,
            propriete.GetValue(erreur.Value));
    }
}