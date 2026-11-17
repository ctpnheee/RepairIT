using Microsoft.EntityFrameworkCore;
using RepairIT.CatalogService.Data;
using RepairIT.Shared.Models;

namespace RepairIT.CatalogService.Tests;

public class CatalogInitializerTests
{
    private static CatalogDbContext NouvelleBase()
    {
        var options = new DbContextOptionsBuilder<CatalogDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new CatalogDbContext(options);
    }

    [Fact]
    public void Initialiser_BaseVide_AjouteDixOrdinateurs()
    {
        // Arrange
        var context = NouvelleBase();

        // Act
        CatalogInitializer.Initialiser(context);

        // Assert
        Assert.Equal(10, context.Ordinateurs.Count());
    }

    [Fact]
    public void Initialiser_BaseDejaRemplie_NAjouteRien()
    {
        // Arrange
        var context = NouvelleBase();
        context.Ordinateurs.Add(new Ordinateur { Nom = "PC existant" });
        context.SaveChanges();

        // Act
        CatalogInitializer.Initialiser(context);

        // Assert
        Assert.Equal(1, context.Ordinateurs.Count());
    }
}
