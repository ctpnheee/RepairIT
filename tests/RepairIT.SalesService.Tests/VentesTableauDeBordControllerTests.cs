using System.Globalization;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.SalesService.Controllers;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Tests;

public class VentesTableauDeBordControllerTests
{
    private readonly Mock<IVenteService> _serviceMock =
        new(MockBehavior.Strict);

    private readonly VentesController _controller;

    public VentesTableauDeBordControllerTests()
    {
        _controller = new VentesController(_serviceMock.Object);
    }

    [Fact]
    public async Task ChiffreAffaires_Appel_RetourneOkAvecLeTotalEtLesMois()
    {
        // Arrange
        var chiffres = new ChiffreAffairesDto(
            899.99m,
            new List<ChiffreAffairesMoisDto>
            {
                new(2026, 12, 2, 899.99m)
            });

        _serviceMock.Setup(s => s.CalculerChiffreAffairesAsync())
            .ReturnsAsync(chiffres);

        // Act
        var resultat = await _controller.ChiffreAffaires();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);

        Assert.Equal(200, ok.StatusCode);
        Assert.Same(chiffres, ok.Value);

        _serviceMock.Verify(
            s => s.CalculerChiffreAffairesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task TopProduits_NombreDemande_LeTransmetEtRetourneOk()
    {
        // Arrange
        var produits = new List<TopProduitDto>
        {
            new(3, 2, 899.99m),
            new(8, 1, 125m)
        };

        _serviceMock.Setup(s => s.ObtenirTopProduitsAsync(2))
            .ReturnsAsync(produits);

        // Act
        var resultat = await _controller.TopProduits(2);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);

        Assert.Equal(200, ok.StatusCode);
        Assert.Same(produits, ok.Value);

        _serviceMock.Verify(
            s => s.ObtenirTopProduitsAsync(2),
            Times.Once);
    }

    [Fact]
    public async Task Statistiques_Appel_RetourneOkAvecTousLesIndicateurs()
    {
        // Arrange
        var statistiques = new StatistiquesVentesDto(
            12,
            1800m,
            150m,
            7,
            194.45m);

        _serviceMock.Setup(s => s.ObtenirStatistiquesAsync())
            .ReturnsAsync(statistiques);

        // Act
        var resultat = await _controller.Statistiques();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);

        Assert.Equal(200, ok.StatusCode);
        Assert.Same(statistiques, ok.Value);

        _serviceMock.Verify(
            s => s.ObtenirStatistiquesAsync(),
            Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task TopProduits_NombreNonPositif_RetourneBadRequestSansAppelerLeService(
        int nombre)
    {
        // Act
        var resultat = await _controller.TopProduits(nombre);

        // Assert
        var erreur = Assert.IsType<BadRequestObjectResult>(
            resultat.Result);

        Assert.Equal(400, erreur.StatusCode);
        _serviceMock.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task ExporterTopProduits_NombreNonPositif_RetourneBadRequestSansAppelerLeService(
        int nombre)
    {
        // Act
        var resultat = await _controller.ExporterTopProduits(nombre);

        // Assert
        var erreur = Assert.IsType<BadRequestObjectResult>(resultat);

        Assert.Equal(400, erreur.StatusCode);
        _serviceMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ExporterChiffreAffaires_CultureAnglaise_ProduitUnCsvFrancaisSansArrondi()
    {
        // Arrange
        using var culture = new CultureTemporaire("en-US");

        var chiffres = new ChiffreAffairesDto(
            899.991m,
            new List<ChiffreAffairesMoisDto>
            {
                new(2026, 12, 2, 899.99m),
                new(2027, 1, 1, 0.001m)
            });

        _serviceMock.Setup(s => s.CalculerChiffreAffairesAsync())
            .ReturnsAsync(chiffres);

        // Act
        var resultat = await _controller.ExporterChiffreAffaires();

        // Assert
        VerifierCsv(
            resultat,
            "chiffre-affaires.csv",
            "Annee;Mois;NombreVentes;Total\r\n" +
            "2026;12;2;899,99\r\n" +
            "2027;1;1;0,001\r\n" +
            "TOTAL;;3;899,991\r\n");

        _serviceMock.Verify(
            s => s.CalculerChiffreAffairesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task ExporterTopProduits_CultureAnglaise_ProduitUnCsvFrancaisSansArrondi()
    {
        // Arrange
        using var culture = new CultureTemporaire("en-US");

        var produits = new List<TopProduitDto>
        {
            new(3, 2, 899.99m),
            new(8, 1, 0.001m)
        };

        _serviceMock.Setup(s => s.ObtenirTopProduitsAsync(2))
            .ReturnsAsync(produits);

        // Act
        var resultat = await _controller.ExporterTopProduits(2);

        // Assert
        VerifierCsv(
            resultat,
            "top-produits.csv",
            "OrdinateurId;NombreVentes;Total\r\n" +
            "3;2;899,99\r\n" +
            "8;1;0,001\r\n");

        _serviceMock.Verify(
            s => s.ObtenirTopProduitsAsync(2),
            Times.Once);
    }

    [Fact]
    public async Task ExporterChiffreAffaires_BaseVide_ConserveLEnteteEtLeTotalNul()
    {
        // Arrange
        _serviceMock.Setup(s => s.CalculerChiffreAffairesAsync())
            .ReturnsAsync(new ChiffreAffairesDto(
                0m,
                new List<ChiffreAffairesMoisDto>()));

        // Act
        var resultat = await _controller.ExporterChiffreAffaires();

        // Assert
        VerifierCsv(
            resultat,
            "chiffre-affaires.csv",
            "Annee;Mois;NombreVentes;Total\r\nTOTAL;;0;0\r\n");

        _serviceMock.Verify(
            s => s.CalculerChiffreAffairesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task ExporterTopProduits_BaseVide_UtiliseCinqEtConserveUniquementLEntete()
    {
        // Arrange
        _serviceMock.Setup(s => s.ObtenirTopProduitsAsync(5))
            .ReturnsAsync(new List<TopProduitDto>());

        // Act
        var resultat = await _controller.ExporterTopProduits();

        // Assert
        VerifierCsv(
            resultat,
            "top-produits.csv",
            "OrdinateurId;NombreVentes;Total\r\n");

        _serviceMock.Verify(
            s => s.ObtenirTopProduitsAsync(5),
            Times.Once);
    }

    private static void VerifierCsv(
        IActionResult resultat,
        string nomFichier,
        string contenuAttendu)
    {
        var fichier = Assert.IsType<FileContentResult>(resultat);

        Assert.Equal(nomFichier, fichier.FileDownloadName);
        Assert.Equal("text/csv; charset=utf-8", fichier.ContentType);

        Assert.True(fichier.FileContents.Length >= 3);

        Assert.Equal(
            new byte[] { 0xEF, 0xBB, 0xBF },
            fichier.FileContents[..3]);

        var encodage = new UTF8Encoding(
            encoderShouldEmitUTF8Identifier: false,
            throwOnInvalidBytes: true);

        Assert.Equal(
            contenuAttendu,
            encodage.GetString(fichier.FileContents[3..]));
    }

    private sealed class CultureTemporaire : IDisposable
    {
        private readonly CultureInfo _culturePrecedente;
        private readonly CultureInfo _cultureUiPrecedente;

        public CultureTemporaire(string nomCulture)
        {
            _culturePrecedente = CultureInfo.CurrentCulture;
            _cultureUiPrecedente = CultureInfo.CurrentUICulture;

            CultureInfo.CurrentCulture =
                CultureInfo.GetCultureInfo(nomCulture);

            CultureInfo.CurrentUICulture =
                CultureInfo.GetCultureInfo(nomCulture);
        }

        public void Dispose()
        {
            CultureInfo.CurrentCulture = _culturePrecedente;
            CultureInfo.CurrentUICulture = _cultureUiPrecedente;
        }
    }
}