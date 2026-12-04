using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Exceptions;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Tests;

public class ReparationServiceTests : IDisposable
{
    private readonly RepairDbContext _context;
    private readonly ReparationService _service;

    public ReparationServiceTests()
    {
        var options = new DbContextOptionsBuilder<RepairDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new RepairDbContext(options);

        _service = new ReparationService(
            _context,
            new Mock<ILogger<ReparationService>>().Object);
    }

    private static CreerReparationDto NouvelleReparation() => new()
    {
        TypeReparation = TypeReparation.ChangementEcran,
        Description = "Écran fissuré à remplacer",
        ClientId = 1,
        OrdinateurId = 2,
        UtilisateurId = 3
    };

    [Fact]
    public async Task Ajouter_DtoValide_EnregistreLesChampsEtLesValeursParDefaut()
    {
        var dto = NouvelleReparation();
        var avant = DateTime.UtcNow;

        var resultat = await _service.AjouterAsync(dto);

        Assert.True(resultat.Id > 0);
        Assert.Equal(dto.TypeReparation!.Value, resultat.TypeReparation);
        Assert.Equal(dto.Description, resultat.Description);
        Assert.Equal(dto.ClientId, resultat.ClientId);
        Assert.Equal(dto.OrdinateurId, resultat.OrdinateurId);
        Assert.Equal(dto.UtilisateurId, resultat.UtilisateurId);
        Assert.Equal(StatutReparation.EnAttente, resultat.Statut);
        Assert.Equal(0m, resultat.Montant);
        Assert.Null(resultat.DateCloture);
        Assert.Equal(DateTimeKind.Utc, resultat.DateDepot.Kind);
        Assert.InRange(resultat.DateDepot, avant, DateTime.UtcNow);

        _context.ChangeTracker.Clear();

        var enregistre = await _context.Reparations.SingleAsync();

        Assert.Equal(resultat.Id, enregistre.Id);
        Assert.Equal(resultat.Description, enregistre.Description);
        Assert.Equal(resultat.DateDepot, enregistre.DateDepot);
        Assert.Equal(
            resultat,
            await _service.TrouverParIdAsync(resultat.Id));
    }

    [Fact]
    public async Task Ajouter_DescriptionVide_RefuseSansEnregistrer()
    {
        var dto = NouvelleReparation() with { Description = "" };

        await Assert.ThrowsAsync<ValidationException>(
            () => _service.AjouterAsync(dto));

        Assert.Empty(await _context.Reparations.ToListAsync());
    }

    [Fact]
    public async Task Lister_DatesDesordonnees_TrieDeLaPlusRecenteALaPlusAncienne()
    {
        var date = new DateTime(
            2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

        _context.Reparations.AddRange(
            new Reparation { Id = 1, DateDepot = date },
            new Reparation { Id = 2, DateDepot = date.AddDays(2) },
            new Reparation { Id = 3, DateDepot = date.AddDays(1) });

        await _context.SaveChangesAsync();

        var resultat = await _service.ListerAsync();

        Assert.Equal(
            new[] { 2, 3, 1 },
            resultat.Select(r => r.Id));
    }

    [Fact]
    public async Task TrouverParId_IdExistant_RetourneLaReparation()
    {
        var ajoutee = await _service.AjouterAsync(NouvelleReparation());

        var resultat = await _service.TrouverParIdAsync(ajoutee.Id);

        Assert.Equal(ajoutee, resultat);
    }

    [Fact]
    public async Task TrouverParId_IdInexistant_RetourneNull()
    {
        Assert.Null(await _service.TrouverParIdAsync(999));
    }

    [Fact]
    public async Task ChangerStatut_IdExistant_ModifieSeulementLeStatut()
    {
        var ajoutee = await _service.AjouterAsync(NouvelleReparation());
        var dto = new ChangerStatutDto
        {
            Statut = StatutReparation.EnCours
        };

        var resultat = await _service.ChangerStatutAsync(ajoutee.Id, dto);

        var attendu = ajoutee with
        {
            Statut = StatutReparation.EnCours
        };

        Assert.Equal(attendu, resultat);

        _context.ChangeTracker.Clear();

        Assert.Equal(
            attendu,
            await _service.TrouverParIdAsync(ajoutee.Id));
    }

    [Fact]
    public async Task ChangerStatut_IdInexistant_RetourneNullSansCreerDeReparation()
    {
        var dto = new ChangerStatutDto
        {
            Statut = StatutReparation.EnCours
        };

        var resultat = await _service.ChangerStatutAsync(999, dto);

        Assert.Null(resultat);
        Assert.Empty(await _context.Reparations.ToListAsync());
    }

    [Fact]
    public async Task Cloturer_ReparationOuverte_EnregistreLeMontantEtUneDateUtc()
    {
        var ajoutee = await _service.AjouterAsync(NouvelleReparation());
        var dto = new CloturerReparationDto { Montant = 149.90m };
        var avant = DateTime.UtcNow;

        var resultat = await _service.CloturerAsync(ajoutee.Id, dto);

        Assert.NotNull(resultat);
        Assert.True(resultat.DateCloture.HasValue);
        Assert.Equal(
            DateTimeKind.Utc,
            resultat.DateCloture.Value.Kind);
        Assert.InRange(
            resultat.DateCloture.Value,
            avant,
            DateTime.UtcNow);

        var attendu = ajoutee with
        {
            Montant = dto.Montant,
            Statut = StatutReparation.Termine,
            DateCloture = resultat.DateCloture
        };

        Assert.Equal(attendu, resultat);

        _context.ChangeTracker.Clear();

        Assert.Equal(
            attendu,
            await _service.TrouverParIdAsync(ajoutee.Id));
    }

    [Fact]
    public async Task Cloturer_IdInexistant_RetourneNullSansCreerDeReparation()
    {
        var dto = new CloturerReparationDto { Montant = 50m };

        var resultat = await _service.CloturerAsync(999, dto);

        Assert.Null(resultat);
        Assert.Empty(await _context.Reparations.ToListAsync());
    }

    [Fact]
    public async Task Cloturer_DejaCloturee_RefuseEtConserveLaPremiereCloture()
    {
        var ajoutee = await _service.AjouterAsync(NouvelleReparation());

        var cloturee = await _service.CloturerAsync(
            ajoutee.Id,
            new CloturerReparationDto { Montant = 50m });

        await Assert.ThrowsAsync<ReparationDejaClotureeException>(() =>
            _service.CloturerAsync(
                ajoutee.Id,
                new CloturerReparationDto { Montant = 200m }));

        _context.ChangeTracker.Clear();

        Assert.Equal(
            cloturee,
            await _service.TrouverParIdAsync(ajoutee.Id));
    }

    [Fact]
    public async Task Cloturer_DejaClotureePuisLivree_RefuseEncoreLaCloture()
    {
        var ajoutee = await _service.AjouterAsync(NouvelleReparation());

        var cloturee = await _service.CloturerAsync(
            ajoutee.Id,
            new CloturerReparationDto { Montant = 50m });

        Assert.NotNull(cloturee);

        var livree = await _service.ChangerStatutAsync(
            ajoutee.Id,
            new ChangerStatutDto { Statut = StatutReparation.Livre });

        var attendu = cloturee with
        {
            Statut = StatutReparation.Livre
        };

        Assert.Equal(attendu, livree);

        await Assert.ThrowsAsync<ReparationDejaClotureeException>(() =>
            _service.CloturerAsync(
                ajoutee.Id,
                new CloturerReparationDto { Montant = 200m }));

        _context.ChangeTracker.Clear();

        Assert.Equal(
            attendu,
            await _service.TrouverParIdAsync(ajoutee.Id));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task Cloturer_MontantNonPositif_RefuseSansModifierLaReparation(
        int montant)
    {
        var ajoutee = await _service.AjouterAsync(NouvelleReparation());
        var dto = new CloturerReparationDto { Montant = montant };

        await Assert.ThrowsAsync<ValidationException>(
            () => _service.CloturerAsync(ajoutee.Id, dto));

        _context.ChangeTracker.Clear();

        Assert.Equal(
            ajoutee,
            await _service.TrouverParIdAsync(ajoutee.Id));
    }

    public void Dispose() => _context.Dispose();
}