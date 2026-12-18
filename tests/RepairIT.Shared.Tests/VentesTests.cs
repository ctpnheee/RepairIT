using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.Shared.Tests;

public class VentesTests
{
    private static List<ValidationResult> Valider(object dto)
    {
        var erreurs = new List<ValidationResult>();

        Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            erreurs,
            validateAllProperties: true);

        return erreurs;
    }

    private static CreerVenteDto VenteValide() => new()
    {
        Montant = 799.99m,
        ClientId = 1,
        UtilisateurId = 2,
        OrdinateurId = 3
    };

    [Fact]
    public void Vente_Nouvelle_DateActuelleEnUtc()
    {
        var avant = DateTime.UtcNow;
        var vente = new Vente();
        var apres = DateTime.UtcNow;

        Assert.Equal(DateTimeKind.Utc, vente.DateVente.Kind);
        Assert.InRange(vente.DateVente, avant, apres);
        Assert.Equal(0m, vente.Montant);
    }

    [Fact]
    public void CreerVente_DonneesValides_AucuneErreur()
    {
        Assert.Empty(Valider(VenteValide()));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void CreerVente_MontantNulOuNegatif_Erreur(decimal montant)
    {
        var dto = VenteValide() with { Montant = montant };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains("Montant"));
    }

    [Fact]
    public void CreerVente_ClientIdNul_Erreur()
    {
        var dto = VenteValide() with { ClientId = 0 };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains("ClientId"));
    }

    [Fact]
    public void CreerVente_UtilisateurIdNul_Erreur()
    {
        var dto = VenteValide() with { UtilisateurId = 0 };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains("UtilisateurId"));
    }

    [Fact]
    public void CreerVente_OrdinateurIdNul_Erreur()
    {
        var dto = VenteValide() with { OrdinateurId = 0 };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains("OrdinateurId"));
    }

    [Fact]
    public void Records_MemesValeurs_SontEgaux()
    {
        // Deux records avec les mêmes valeurs sont égaux
        Assert.Equal(
            new TopProduitDto(3, 2, 1599.98m),
            new TopProduitDto(3, 2, 1599.98m));

        Assert.Equal(
            new ChiffreAffairesMoisDto(2026, 12, 4, 3000m),
            new ChiffreAffairesMoisDto(2026, 12, 4, 3000m));

        Assert.Equal(
            new StatistiquesVentesDto(10, 9000m, 900m, 3, 2500m),
            new StatistiquesVentesDto(10, 9000m, 900m, 3, 2500m));
    }
}
