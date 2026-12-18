using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Tests;

public class VenteStatistiquesTests : IDisposable
{
    private readonly SalesDbContext _context;
    private readonly VenteService _service;

    public VenteStatistiquesTests()
    {
        var options = new DbContextOptionsBuilder<SalesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new SalesDbContext(options);

        _service = CreerService(new DateTimeOffset(
            2027, 1, 15, 12, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public async Task ChiffreAffaires_PlusieursAnnees_CalculeLeTotalEtTrieLesMois()
    {
        // Arrange
        await ChargerVentesDeReferenceAsync();

        // Act
        var resultat = await _service.CalculerChiffreAffairesAsync();

        // Assert
        Assert.Equal(1800m, resultat.Total);

        Assert.Equal(
            new[]
            {
                new ChiffreAffairesMoisDto(2025, 1, 1, 980m),
                new ChiffreAffairesMoisDto(2026, 1, 1, 25.25m),
                new ChiffreAffairesMoisDto(2026, 12, 2, 300.30m),
                new ChiffreAffairesMoisDto(2027, 1, 7, 194.45m),
                new ChiffreAffairesMoisDto(2027, 2, 1, 300m)
            },
            resultat.ParMois);
    }

    [Fact]
    public async Task ChiffreAffaires_BaseVide_RetourneZeroEtAucunMois()
    {
        // Act
        var resultat = await _service.CalculerChiffreAffairesAsync();

        // Assert
        Assert.Equal(0m, resultat.Total);
        Assert.Empty(resultat.ParMois);
    }

    [Fact]
    public async Task TopProduits_GrandeLimite_ClasseParNombrePuisTotalPuisIdentifiant()
    {
        // Arrange
        await ChargerVentesDeReferenceAsync();

        // Act
        var resultat = await _service.ObtenirTopProduitsAsync(int.MaxValue);

        // Assert
        Assert.Equal(
            new[]
            {
                new TopProduitDto(20, 3, 210m),
                new TopProduitDto(10, 3, 110m),
                new TopProduitDto(30, 2, 100m),
                new TopProduitDto(35, 2, 100m),
                new TopProduitDto(50, 1, 980m),
                new TopProduitDto(40, 1, 300m)
            },
            resultat);
    }

    [Fact]
    public async Task TopProduits_NombreDemande_LimiteLeClassementApresRegroupement()
    {
        // Arrange
        await ChargerVentesDeReferenceAsync();

        // Act
        var resultat = await _service.ObtenirTopProduitsAsync(2);

        // Assert
        Assert.Equal(
            new[]
            {
                new TopProduitDto(20, 3, 210m),
                new TopProduitDto(10, 3, 110m)
            },
            resultat);
    }

    [Fact]
    public async Task TopProduits_SansNombre_RetourneLesCinqPremiers()
    {
        // Arrange
        await ChargerVentesDeReferenceAsync();

        // Act
        var resultat = await _service.ObtenirTopProduitsAsync();

        // Assert
        Assert.Equal(
            new[] { 20, 10, 30, 35, 50 },
            resultat.Select(p => p.OrdinateurId));
    }

    [Fact]
    public async Task TopProduits_BaseVide_RetourneUneListeVide()
    {
        // Act
        var resultat = await _service.ObtenirTopProduitsAsync();

        // Assert
        Assert.Empty(resultat);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task TopProduits_NombreNonPositif_LeveUneArgumentOutOfRangeException(
        int nombre)
    {
        // Act / Assert
        var erreur = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => _service.ObtenirTopProduitsAsync(nombre));

        Assert.Equal("nombre", erreur.ParamName);
    }

    [Fact]
    public async Task Statistiques_PlusieursAnnees_CalculeLesTotauxEtLeMoisCourant()
    {
        // Arrange
        await ChargerVentesDeReferenceAsync();

        // Act
        var resultat = await _service.ObtenirStatistiquesAsync();

        // Assert
        Assert.Equal(
            new StatistiquesVentesDto(12, 1800m, 150m, 7, 194.45m),
            resultat);
    }

    [Theory]
    [InlineData(2026, 12)]
    [InlineData(2027, 1)]
    public async Task Statistiques_MoisUtc_InclutLeDebutEtExclutLeMoisSuivant(
        int annee,
        int mois)
    {
        // Arrange
        var debut = DateUtc(annee, mois, 1);
        var fin = debut.AddMonths(1);

        var service = CreerService(
            new DateTimeOffset(fin.AddMinutes(-30)));

        // L'horloge locale est déjà dans le mois suivant (UTC+02).
        // Les dates restent à la précision de la microseconde de PostgreSQL.
        await EnregistrerAsync(
            NouvelleVente(debut.AddTicks(-10), 10m),
            NouvelleVente(debut, 20m),
            NouvelleVente(fin.AddTicks(-10), 30m),
            NouvelleVente(fin, 40m));

        // Act
        var resultat = await service.ObtenirStatistiquesAsync();

        // Assert
        Assert.Equal(
            new StatistiquesVentesDto(4, 100m, 25m, 2, 50m),
            resultat);
    }

    [Fact]
    public async Task Statistiques_MoisSansVente_ConserveLeTotalEtLePanierNonArrondi()
    {
        // Arrange
        await EnregistrerAsync(
            NouvelleVente(DateUtc(2026, 1, 12), 0.01m),
            NouvelleVente(DateUtc(2026, 1, 14), 0.02m));

        // Act
        var resultat = await _service.ObtenirStatistiquesAsync();

        // Assert
        Assert.Equal(
            new StatistiquesVentesDto(2, 0.03m, 0.015m, 0, 0m),
            resultat);
    }

    [Fact]
    public async Task Statistiques_BaseVide_RetourneTousLesIndicateursAZero()
    {
        // Act
        var resultat = await _service.ObtenirStatistiquesAsync();

        // Assert
        Assert.Equal(
            new StatistiquesVentesDto(0, 0m, 0m, 0, 0m),
            resultat);
    }

    private VenteService CreerService(DateTimeOffset maintenant)
    {
        return new VenteService(
            _context,
            new Mock<ILogger<VenteService>>().Object,
            new HorlogeFixe(maintenant));
    }

    private async Task ChargerVentesDeReferenceAsync()
    {
        // L'ordre d'insertion ne correspond ni aux mois
        // ni au classement attendu.
        await EnregistrerAsync(
            NouvelleVente(DateUtc(2027, 1, 12), 25.25m, 35),
            NouvelleVente(DateUtc(2027, 2, 1), 300m, 40),
            NouvelleVente(DateUtc(2027, 1, 1).AddTicks(-10), 100.10m, 10),
            NouvelleVente(DateUtc(2025, 1, 5), 980m, 50),
            NouvelleVente(DateUtc(2027, 1, 15), 0.20m, 20),
            NouvelleVente(DateUtc(2026, 1, 1), 25.25m, 30),
            NouvelleVente(DateUtc(2027, 1, 1), 0.10m, 10),
            NouvelleVente(DateUtc(2027, 2, 1).AddTicks(-10), 74.75m, 30),
            NouvelleVente(DateUtc(2026, 12, 1), 200.20m, 20),
            NouvelleVente(DateUtc(2027, 1, 10), 9.80m, 10),
            NouvelleVente(DateUtc(2027, 1, 13), 74.75m, 35),
            NouvelleVente(DateUtc(2027, 1, 11), 9.60m, 20));
    }

    private async Task EnregistrerAsync(params Vente[] ventes)
    {
        _context.Ventes.AddRange(ventes);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();
    }

    private static Vente NouvelleVente(
        DateTime date,
        decimal montant,
        int ordinateurId = 1)
    {
        return new Vente
        {
            DateVente = date,
            Montant = montant,
            ClientId = 1,
            UtilisateurId = 1,
            OrdinateurId = ordinateurId
        };
    }

    private static DateTime DateUtc(
        int annee,
        int mois,
        int jour)
    {
        return new DateTime(
            annee,
            mois,
            jour,
            0,
            0,
            0,
            DateTimeKind.Utc);
    }

    public void Dispose() => _context.Dispose();

    private sealed class HorlogeFixe : TimeProvider
    {
        private static readonly TimeZoneInfo FuseauLocal =
            TimeZoneInfo.CreateCustomTimeZone(
                "UTC+02",
                TimeSpan.FromHours(2),
                "UTC+02",
                "UTC+02");

        private readonly DateTimeOffset _maintenant;

        public HorlogeFixe(DateTimeOffset maintenant)
        {
            _maintenant = maintenant;
        }

        public override DateTimeOffset GetUtcNow() => _maintenant;

        public override TimeZoneInfo LocalTimeZone => FuseauLocal;
    }
}