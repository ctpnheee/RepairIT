using System.Text;
using Microsoft.AspNetCore.Mvc;
using Moq;
using RepairIT.CustomerService.Controllers;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.CustomerService.Tests;

public class ClientsControllerTests
{
    private readonly Mock<IClientService> _serviceMock = new();
    private readonly ClientsController _controller;

    public ClientsControllerTests()
    {
        _controller = new ClientsController(_serviceMock.Object);
    }

    private static ClientDto UnClient(int id = 1) => new(
        id,
        "Dupont",
        "Alice",
        "0612345678",
        "alice@example.test",
        "12 rue des Lilas",
        new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));

    [Fact]
    public async Task Lister_Appel_RetourneOkAvecLesClients()
    {
        var clients = new List<ClientDto> { UnClient() };

        _serviceMock.Setup(s => s.ListerAsync())
            .ReturnsAsync(clients);

        var resultat = await _controller.Lister();

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Same(clients, ok.Value);
    }

    [Fact]
    public async Task TrouverParId_IdExistant_RetourneOkAvecLeClient()
    {
        var client = UnClient();

        _serviceMock.Setup(s => s.TrouverParIdAsync(1))
            .ReturnsAsync(client);

        var resultat = await _controller.TrouverParId(1);

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Equal(client, ok.Value);
    }

    [Fact]
    public async Task TrouverParId_IdInexistant_RetourneNotFound()
    {
        _serviceMock.Setup(s => s.TrouverParIdAsync(99))
            .ReturnsAsync((ClientDto?)null);

        var resultat = await _controller.TrouverParId(99);

        Assert.IsType<NotFoundResult>(resultat.Result);
    }

    [Fact]
    public async Task Ajouter_ClientValide_RetourneCreatedEtLaRouteDuClient()
    {
        var dto = new CreerClientDto
        {
            Nom = "Dupont",
            Prenom = "Alice",
            Telephone = "0612345678"
        };

        var client = UnClient(5);

        _serviceMock.Setup(s => s.AjouterAsync(dto))
            .ReturnsAsync(client);

        var resultat = await _controller.Ajouter(dto);

        var cree = Assert.IsType<CreatedAtActionResult>(resultat.Result);

        Assert.Equal(201, cree.StatusCode);
        Assert.Equal(nameof(ClientsController.TrouverParId), cree.ActionName);
        Assert.Equal(5, cree.RouteValues!["id"]);
        Assert.Equal(client, cree.Value);
    }

    [Fact]
    public async Task Modifier_IdExistant_RetourneOkAvecLeClientModifie()
    {
        var dto = new ModifierClientDto
        {
            Nom = "Dupont",
            Prenom = "Alice",
            Telephone = "0612345678"
        };

        var client = UnClient();

        _serviceMock.Setup(s => s.ModifierAsync(1, dto))
            .ReturnsAsync(client);

        var resultat = await _controller.Modifier(1, dto);

        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Equal(client, ok.Value);
    }

    [Fact]
    public async Task Modifier_IdInexistant_RetourneNotFound()
    {
        var dto = new ModifierClientDto
        {
            Nom = "Dupont",
            Prenom = "Alice",
            Telephone = "0612345678"
        };

        _serviceMock.Setup(s => s.ModifierAsync(99, dto))
            .ReturnsAsync((ClientDto?)null);

        var resultat = await _controller.Modifier(99, dto);

        Assert.IsType<NotFoundResult>(resultat.Result);
    }

    [Fact]
    public async Task Exporter_ClientsAvecCaracteresSpeciaux_ProduitUnCsvUtf8Valide()
    {
        var date = new DateTime(
            2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

        var clients = new List<ClientDto>
        {
            new(
                1,
                "Durand; Dupont",
                "Élodie \"Lili\"",
                "0612345678",
                null,
                "12; rue \"Bleue\"\r\nétage 2",
                date),

            new(
                2,
                "Martin",
                "Nina",
                "0698765432",
                "nina@example.test",
                null,
                date)
        };

        _serviceMock.Setup(s => s.ListerAsync())
            .ReturnsAsync(clients);

        var resultat = await _controller.Exporter();

        var fichier = Assert.IsType<FileContentResult>(resultat);

        Assert.Equal("clients.csv", fichier.FileDownloadName);
        Assert.Equal("text/csv; charset=utf-8", fichier.ContentType);

        Assert.True(fichier.FileContents.Length >= 3);

        Assert.Equal(
            new byte[] { 0xEF, 0xBB, 0xBF },
            fichier.FileContents[..3]);

        var csv = Encoding.UTF8.GetString(fichier.FileContents[3..]);

        var lignes = csv.Split(
            new[] { "\r\n", "\r", "\n" },
            StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(3, lignes.Length);

        Assert.Contains("Nom", lignes[0]);
        Assert.Contains("\"Durand; Dupont\"", lignes[1]);
        Assert.Contains("\"Élodie \"\"Lili\"\"\"", lignes[1]);
        Assert.Contains("\"12; rue \"\"Bleue\"\" étage 2\"", lignes[1]);
        Assert.Contains("nina@example.test", lignes[2]);

        Assert.Contains(";\"\";", lignes[1]);
        Assert.Contains(";\"\";", lignes[2]);
    }

    [Fact]
    public async Task Exporter_AucunClient_RetourneUnCsvAvecSeulementLEntete()
    {
        _serviceMock.Setup(s => s.ListerAsync())
            .ReturnsAsync(new List<ClientDto>());

        var resultat = await _controller.Exporter();

        var fichier = Assert.IsType<FileContentResult>(resultat);

        var csv = Encoding.UTF8.GetString(fichier.FileContents)
            .TrimStart('\uFEFF');

        var lignes = csv.Split(
            new[] { "\r\n", "\r", "\n" },
            StringSplitOptions.RemoveEmptyEntries);

        Assert.Single(lignes);
        Assert.Contains("Nom", lignes[0]);
    }
}