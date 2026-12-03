using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Tests;

public class RepairInitializerTests : IDisposable
{
    private readonly RepairDbContext _context;

    public RepairInitializerTests()
    {
        var options = new DbContextOptionsBuilder<RepairDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new RepairDbContext(options);
    }

    [Fact]
    public void Initialiser_BaseVide_CreeTroisReparationsCoherentes()
    {
        RepairInitializer.Initialiser(_context);
        _context.ChangeTracker.Clear();

        var reparations = _context.Reparations.ToList();

        Assert.Equal(3, reparations.Count);

        Assert.All(reparations, reparation =>
        {
            Assert.False(
                string.IsNullOrWhiteSpace(reparation.Description));

            Assert.Equal(
                DateTimeKind.Utc,
                reparation.DateDepot.Kind);

            Assert.True(reparation.ClientId > 0);
            Assert.True(reparation.OrdinateurId > 0);
            Assert.True(reparation.UtilisateurId > 0);
        });

        var cloturee = Assert.Single(
    reparations,
    r => r.DateCloture.HasValue);

        Assert.Equal(StatutReparation.Termine, cloturee.Statut);
        Assert.True(cloturee.Montant > 0m);
        Assert.Equal(
            DateTimeKind.Utc,
            cloturee.DateCloture!.Value.Kind);
        Assert.True(
            cloturee.DateCloture.Value >= cloturee.DateDepot);
    }

    [Fact]
    public void Initialiser_DeuxAppels_NeCreePasDeDoublons()
    {
        RepairInitializer.Initialiser(_context);

        var ids = _context.Reparations
            .OrderBy(r => r.Id)
            .Select(r => r.Id)
            .ToList();

        _context.ChangeTracker.Clear();

        RepairInitializer.Initialiser(_context);

        Assert.Equal(3, _context.Reparations.Count());

        Assert.Equal(
            ids,
            _context.Reparations
                .OrderBy(r => r.Id)
                .Select(r => r.Id)
                .ToList());
    }

    [Fact]
    public void Initialiser_BaseDejaRemplie_ConserveLaReparationExistante()
    {
        var existante = new Reparation
        {
            TypeReparation = TypeReparation.Diagnostic,
            Description = "Réparation déjà enregistrée",
            ClientId = 7,
            OrdinateurId = 8,
            UtilisateurId = 9
        };

        _context.Reparations.Add(existante);
        _context.SaveChanges();
        _context.ChangeTracker.Clear();

        RepairInitializer.Initialiser(_context);

        var resultat = Assert.Single(
            _context.Reparations.ToList());

        Assert.Equal(existante.Id, resultat.Id);
        Assert.Equal(existante.Description, resultat.Description);
        Assert.Equal(existante.DateDepot, resultat.DateDepot);
    }

    public void Dispose() => _context.Dispose();
}