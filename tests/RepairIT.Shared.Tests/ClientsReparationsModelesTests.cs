using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.Shared.Tests;

public class ClientsReparationsModelesTests
{
    [Fact]
    public void Client_Nouveau_DateCreationActuelleEnUtc()
    {
        var avant = DateTime.UtcNow;
        var client = new Client();
        var apres = DateTime.UtcNow;

        Assert.Equal(DateTimeKind.Utc, client.DateCreation.Kind);
        Assert.InRange(client.DateCreation, avant, apres);

        Assert.Equal("", client.Nom);
        Assert.Equal("", client.Prenom);
        Assert.Equal("", client.Telephone);
        Assert.Null(client.Email);
    }

    [Fact]
    public void Reparation_Nouvelle_EnAttenteSansClotureEtDateUtc()
    {
        var avant = DateTime.UtcNow;
        var reparation = new Reparation();
        var apres = DateTime.UtcNow;

        Assert.Equal(StatutReparation.EnAttente, reparation.Statut);
        Assert.Null(reparation.DateCloture);
        Assert.Equal(0m, reparation.Montant);

        Assert.Equal(DateTimeKind.Utc, reparation.DateDepot.Kind);
        Assert.InRange(reparation.DateDepot, avant, apres);
    }
}