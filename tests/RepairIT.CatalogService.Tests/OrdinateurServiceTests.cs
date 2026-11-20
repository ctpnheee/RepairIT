using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RepairIT.CatalogService.Data;
using RepairIT.CatalogService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;

namespace RepairIT.CatalogService.Tests;

public class OrdinateurServiceTests
{
    private readonly CatalogDbContext _context;
    private readonly OrdinateurService _service;

    // Une nouvelle base en mémoire pour chaque test, comme ça les tests ne se marchent pas dessus.
    public OrdinateurServiceTests()
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        _context = new CatalogDbContext(options);
        var logger = new Mock<ILogger<OrdinateurService>>();
        _service = new OrdinateurService(_context, logger.Object);
    }

    private static CreerOrdinateurDto NouvelOrdinateur(string nom = "PC Test")
    {
        return new CreerOrdinateurDto
        {
            Nom = nom,
            Marque = "Dell",
            Modele = "OptiPlex",
            NumeroSerie = "SN-001",
            Processeur = "Intel Core i5",
            Ram = 16,
            StockageGo = 512,
            TypeStockage = TypeStockage.SSD,
            Prix = 799m,
            QuantiteEnStock = 3,
            Etat = EtatOrdinateur.Neuf
        };
    }

    [Fact]
    public async Task Ajouter_OrdinateurValide_EstEnregistreAvecUnId()
    {
        // Arrange
        var dto = NouvelOrdinateur();

        // Act
        var resultat = await _service.AjouterAsync(dto);

        // Assert
        Assert.True(resultat.Id > 0);
        Assert.Equal("PC Test", resultat.Nom);
        Assert.Equal(1, await _context.Ordinateurs.CountAsync());
    }

    [Fact]
    public async Task Lister_DeuxOrdinateurs_RetourneDeuxTriesParNom()
    {
        // Arrange
        await _service.AjouterAsync(NouvelOrdinateur("Zenbook"));
        await _service.AjouterAsync(NouvelOrdinateur("Aspire"));

        // Act
        var liste = await _service.ListerAsync();

        // Assert
        Assert.Equal(2, liste.Count);
        Assert.Equal("Aspire", liste[0].Nom);
    }

    [Fact]
    public async Task TrouverParId_IdExistant_RetourneOrdinateur()
    {
        // Arrange
        var ajoute = await _service.AjouterAsync(NouvelOrdinateur());

        // Act
        var trouve = await _service.TrouverParIdAsync(ajoute.Id);

        // Assert
        Assert.NotNull(trouve);
        Assert.Equal(ajoute.Id, trouve.Id);
    }

    [Fact]
    public async Task TrouverParId_IdInexistant_RetourneNull()
    {
        // Act
        var trouve = await _service.TrouverParIdAsync(999);

        // Assert
        Assert.Null(trouve);
    }

    [Fact]
    public async Task Modifier_IdExistant_ChangeLesDonnees()
    {
        // Arrange
        var ajoute = await _service.AjouterAsync(NouvelOrdinateur());
        var modification = new ModifierOrdinateurDto
        {
            Nom = "PC Modifié",
            Marque = "HP",
            Modele = "EliteBook",
            NumeroSerie = "SN-002",
            Processeur = "Intel Core i7",
            Ram = 32,
            StockageGo = 1000,
            TypeStockage = TypeStockage.NVMe,
            Prix = 1200m,
            QuantiteEnStock = 1,
            Etat = EtatOrdinateur.Reconditionne
        };

        // Act
        var resultat = await _service.ModifierAsync(ajoute.Id, modification);

        // Assert
        Assert.NotNull(resultat);
        Assert.Equal("PC Modifié", resultat.Nom);
        Assert.Equal(32, resultat.Ram);
        Assert.Equal(EtatOrdinateur.Reconditionne, resultat.Etat);
    }

    [Fact]
    public async Task Modifier_IdInexistant_RetourneNull()
    {
        // Act
        var resultat = await _service.ModifierAsync(999, new ModifierOrdinateurDto());

        // Assert
        Assert.Null(resultat);
    }

    [Fact]
    public async Task Supprimer_IdExistant_RetourneTrueEtVideLaBase()
    {
        // Arrange
        var ajoute = await _service.AjouterAsync(NouvelOrdinateur());

        // Act
        var supprime = await _service.SupprimerAsync(ajoute.Id);

        // Assert
        Assert.True(supprime);
        Assert.Equal(0, await _context.Ordinateurs.CountAsync());
    }

    [Fact]
    public async Task Supprimer_IdInexistant_RetourneFalse()
    {
        // Act
        var supprime = await _service.SupprimerAsync(999);

        // Assert
        Assert.False(supprime);
    }
}
