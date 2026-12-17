using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Tests;

public class SalesInitializerTests : IDisposable
{
    private readonly SalesDbContext _context;

    public SalesInitializerTests()
    {
        var options = new DbContextOptionsBuilder<SalesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new SalesDbContext(options);
    }

    [Fact]
    public void Initialiser_BaseVide_CreeDixVentesSurPlusieursMois()
    {
        SalesInitializer.Initialiser(_context);

        var ventes = _context.Ventes.ToList();

        Assert.Equal(10, ventes.Count);

        Assert.All(ventes, vente =>
        {
            Assert.True(vente.Montant > 0m);
            Assert.Equal(DateTimeKind.Utc, vente.DateVente.Kind);
            Assert.True(vente.ClientId > 0);
            Assert.True(vente.UtilisateurId > 0);
            Assert.True(vente.OrdinateurId > 0);
        });

        // Le tableau de bord a besoin de ventes sur plusieurs mois
        var mois = ventes
            .Select(v => (v.DateVente.Year, v.DateVente.Month))
            .Distinct()
            .Count();

        Assert.True(mois >= 3);
    }

    [Fact]
    public void Initialiser_DeuxAppels_NeCreePasDeDoublons()
    {
        SalesInitializer.Initialiser(_context);
        _context.ChangeTracker.Clear();

        SalesInitializer.Initialiser(_context);

        Assert.Equal(10, _context.Ventes.Count());
    }

    [Fact]
    public void Initialiser_BaseDejaRemplie_ConserveLaVenteExistante()
    {
        var existante = new Vente
        {
            Montant = 50m,
            ClientId = 7,
            UtilisateurId = 8,
            OrdinateurId = 9
        };

        _context.Ventes.Add(existante);
        _context.SaveChanges();
        _context.ChangeTracker.Clear();

        SalesInitializer.Initialiser(_context);

        var resultat = Assert.Single(_context.Ventes.ToList());
        Assert.Equal(existante.Id, resultat.Id);
    }

    public void Dispose() => _context.Dispose();
}
