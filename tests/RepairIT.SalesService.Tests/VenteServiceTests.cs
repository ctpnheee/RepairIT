using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Tests;

public class VenteServiceTests : IDisposable
{
    private readonly SalesDbContext _context;
    private readonly VenteService _service;

    public VenteServiceTests()
    {
        var options = new DbContextOptionsBuilder<SalesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new SalesDbContext(options);

        _service = new VenteService(
            _context,
            new Mock<ILogger<VenteService>>().Object);
    }

    private static CreerVenteDto NouvelleVente() => new()
    {
        Montant = 799.99m,
        ClientId = 1,
        UtilisateurId = 2,
        OrdinateurId = 3
    };

    [Fact]
    public async Task Ajouter_DtoValide_EnregistreLaVenteAvecLaDateDuJour()
    {
        var dto = NouvelleVente();
        var avant = DateTime.UtcNow;

        var resultat = await _service.AjouterAsync(dto);

        Assert.True(resultat.Id > 0);
        Assert.Equal(dto.Montant, resultat.Montant);
        Assert.Equal(dto.ClientId, resultat.ClientId);
        Assert.Equal(dto.UtilisateurId, resultat.UtilisateurId);
        Assert.Equal(dto.OrdinateurId, resultat.OrdinateurId);
        Assert.Equal(DateTimeKind.Utc, resultat.DateVente.Kind);
        Assert.InRange(resultat.DateVente, avant, DateTime.UtcNow);

        _context.ChangeTracker.Clear();

        var enregistree = await _context.Ventes.SingleAsync();
        Assert.Equal(resultat.Id, enregistree.Id);
        Assert.Equal(resultat.Montant, enregistree.Montant);
    }

    [Fact]
    public async Task Ajouter_MontantNul_LeveUneValidationException()
    {
        var dto = NouvelleVente() with { Montant = 0m };

        await Assert.ThrowsAsync<ValidationException>(
            () => _service.AjouterAsync(dto));

        Assert.Empty(_context.Ventes);
    }

    [Fact]
    public async Task Ajouter_ClientIdNul_LeveUneValidationException()
    {
        var dto = NouvelleVente() with { ClientId = 0 };

        await Assert.ThrowsAsync<ValidationException>(
            () => _service.AjouterAsync(dto));

        Assert.Empty(_context.Ventes);
    }

    [Fact]
    public async Task Lister_PlusieursVentes_RetourneLaPlusRecenteEnPremier()
    {
        var maintenant = DateTime.UtcNow;

        _context.Ventes.AddRange(
            new Vente { DateVente = maintenant.AddDays(-10), Montant = 100m, ClientId = 1, UtilisateurId = 1, OrdinateurId = 1 },
            new Vente { DateVente = maintenant, Montant = 300m, ClientId = 1, UtilisateurId = 1, OrdinateurId = 1 },
            new Vente { DateVente = maintenant.AddDays(-2), Montant = 200m, ClientId = 1, UtilisateurId = 1, OrdinateurId = 1 });
        await _context.SaveChangesAsync();

        var resultat = await _service.ListerAsync();

        Assert.Equal(
            new[] { 300m, 200m, 100m },
            resultat.Select(v => v.Montant));
    }

    [Fact]
    public async Task Lister_BaseVide_RetourneUneListeVide()
    {
        var resultat = await _service.ListerAsync();

        Assert.Empty(resultat);
    }

    [Fact]
    public async Task TrouverParId_IdExistant_RetourneLaVente()
    {
        var ajoutee = await _service.AjouterAsync(NouvelleVente());

        var resultat = await _service.TrouverParIdAsync(ajoutee.Id);

        Assert.Equal(ajoutee, resultat);
    }

    [Fact]
    public async Task TrouverParId_IdInconnu_RetourneNull()
    {
        var resultat = await _service.TrouverParIdAsync(999);

        Assert.Null(resultat);
    }

    public void Dispose() => _context.Dispose();
}
