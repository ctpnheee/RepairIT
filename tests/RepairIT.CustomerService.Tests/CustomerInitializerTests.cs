using Microsoft.EntityFrameworkCore;
using RepairIT.CustomerService.Data;
using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Tests;

public class CustomerInitializerTests
{
    private static CustomerDbContext NouvelleBase()
    {
        var options = new DbContextOptionsBuilder<CustomerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new CustomerDbContext(options);
    }

    [Fact]
    public void Initialiser_BaseVide_AjouteTroisClientsAvecDesDatesUtc()
    {
        using var context = NouvelleBase();

        CustomerInitializer.Initialiser(context);

        var clients = context.Clients.ToList();

        Assert.Equal(3, clients.Count);

        Assert.All(
            clients,
            c => Assert.Equal(DateTimeKind.Utc, c.DateCreation.Kind));
    }

    [Fact]
    public void Initialiser_BaseDejaRemplie_ConserveLeClientExistant()
    {
        using var context = NouvelleBase();

        context.Clients.Add(new Client
        {
            Nom = "Existant",
            Prenom = "Alice",
            Telephone = "0612345678"
        });

        context.SaveChanges();

        CustomerInitializer.Initialiser(context);

        var client = Assert.Single(context.Clients.ToList());

        Assert.Equal("Existant", client.Nom);
    }

    [Fact]
    public void Initialiser_DeuxAppels_NeDupliquePasLesClients()
    {
        using var context = NouvelleBase();

        CustomerInitializer.Initialiser(context);
        CustomerInitializer.Initialiser(context);

        Assert.Equal(3, context.Clients.Count());
    }
}