using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RepairIT.CustomerService.Data;
using RepairIT.CustomerService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.CustomerService.Tests;

public class ClientServiceTests : IDisposable
{
    private readonly CustomerDbContext _context;
    private readonly ClientService _service;

    public ClientServiceTests()
    {
        var options = new DbContextOptionsBuilder<CustomerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new CustomerDbContext(options);

        _service = new ClientService(
            _context,
            new Mock<ILogger<ClientService>>().Object);
    }

    private static CreerClientDto NouveauClient(
        string nom = "Dupont",
        string prenom = "Alice") => new()
    {
        Nom = nom,
        Prenom = prenom,
        Telephone = "0612345678",
        Email = "alice@example.test",
        AdressePostale = "12 rue des Lilas"
    };

    [Fact]
    public async Task Ajouter_ClientValide_EnregistreTousLesChampsEtUneDateUtc()
    {
        var dto = NouveauClient();
        var avant = DateTime.UtcNow;

        var resultat = await _service.AjouterAsync(dto);

        Assert.True(resultat.Id > 0);
        Assert.Equal(DateTimeKind.Utc, resultat.DateCreation.Kind);
        Assert.InRange(resultat.DateCreation, avant, DateTime.UtcNow);

        Assert.Equal(dto.Nom, resultat.Nom);
        Assert.Equal(dto.Prenom, resultat.Prenom);
        Assert.Equal(dto.Telephone, resultat.Telephone);
        Assert.Equal(dto.Email, resultat.Email);
        Assert.Equal(dto.AdressePostale, resultat.AdressePostale);

        _context.ChangeTracker.Clear();

        var enregistre = await _context.Clients.SingleAsync();

        Assert.Equal(resultat.Id, enregistre.Id);
        Assert.Equal(dto.Email, enregistre.Email);
        Assert.Equal(dto.AdressePostale, enregistre.AdressePostale);
        Assert.Equal(resultat.DateCreation, enregistre.DateCreation);
    }

    [Fact]
    public async Task Lister_ClientsDesordonnes_TrieParNomPuisPrenom()
    {
        await _service.AjouterAsync(NouveauClient("Dupont", "Zoe"));
        await _service.AjouterAsync(NouveauClient("Bernard", "Paul"));
        await _service.AjouterAsync(NouveauClient("Dupont", "Alice"));

        var resultat = await _service.ListerAsync();

        Assert.Equal(
            new[] { "Bernard Paul", "Dupont Alice", "Dupont Zoe" },
            resultat.Select(c => $"{c.Nom} {c.Prenom}"));
    }

    [Fact]
    public async Task TrouverParId_IdExistant_RetourneLeClient()
    {
        var ajoute = await _service.AjouterAsync(NouveauClient());

        var resultat = await _service.TrouverParIdAsync(ajoute.Id);

        Assert.Equal(ajoute, resultat);
    }

    [Fact]
    public async Task TrouverParId_IdInexistant_RetourneNull()
    {
        var resultat = await _service.TrouverParIdAsync(999);

        Assert.Null(resultat);
    }

    [Fact]
    public async Task Modifier_IdExistant_EnregistreLesChampsEtConserveLaDate()
    {
        var ajoute = await _service.AjouterAsync(NouveauClient());

        var dto = new ModifierClientDto
        {
            Nom = "Martin",
            Prenom = "Nina",
            Telephone = "0698765432",
            Email = "nina@example.test",
            AdressePostale = "5 avenue Victor Hugo"
        };

        var resultat = await _service.ModifierAsync(ajoute.Id, dto);

        Assert.NotNull(resultat);
        Assert.Equal(ajoute.Id, resultat.Id);
        Assert.Equal(ajoute.DateCreation, resultat.DateCreation);

        Assert.Equal(dto.Nom, resultat.Nom);
        Assert.Equal(dto.Prenom, resultat.Prenom);
        Assert.Equal(dto.Telephone, resultat.Telephone);
        Assert.Equal(dto.Email, resultat.Email);
        Assert.Equal(dto.AdressePostale, resultat.AdressePostale);

        _context.ChangeTracker.Clear();

        var enregistre = await _context.Clients.SingleAsync();

        Assert.Equal(dto.Nom, enregistre.Nom);
        Assert.Equal(dto.Prenom, enregistre.Prenom);
        Assert.Equal(dto.Telephone, enregistre.Telephone);
        Assert.Equal(dto.Email, enregistre.Email);
        Assert.Equal(dto.AdressePostale, enregistre.AdressePostale);
        Assert.Equal(ajoute.DateCreation, enregistre.DateCreation);
    }

    [Fact]
    public async Task Modifier_IdInexistant_RetourneNullSansCreerDeClient()
    {
        var dto = new ModifierClientDto
        {
            Nom = "Martin",
            Prenom = "Nina",
            Telephone = "0698765432"
        };

        var resultat = await _service.ModifierAsync(999, dto);

        Assert.Null(resultat);
        Assert.Empty(await _context.Clients.ToListAsync());
    }

    [Fact]
    public async Task Modifier_ChampsFacultatifsNull_EffaceLesAnciennesValeurs()
    {
        var ajoute = await _service.AjouterAsync(NouveauClient());

        var dto = new ModifierClientDto
        {
            Nom = ajoute.Nom,
            Prenom = ajoute.Prenom,
            Telephone = ajoute.Telephone,
            Email = null,
            AdressePostale = null
        };

        var resultat = await _service.ModifierAsync(ajoute.Id, dto);

        Assert.NotNull(resultat);
        Assert.Null(resultat.Email);
        Assert.Null(resultat.AdressePostale);

        _context.ChangeTracker.Clear();

        var enregistre = await _context.Clients.SingleAsync();

        Assert.Null(enregistre.Email);
        Assert.Null(enregistre.AdressePostale);
    }

    public void Dispose() => _context.Dispose();
}