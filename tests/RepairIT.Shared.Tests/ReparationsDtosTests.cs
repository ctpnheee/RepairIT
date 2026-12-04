using System.ComponentModel.DataAnnotations;
using System.Globalization;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Tests;

public class ReparationsDtosTests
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

    private static CreerReparationDto ReparationValide() => new()
    {
        TypeReparation = TypeReparation.Diagnostic,
        Description = "Le PC ne démarre plus.",
        ClientId = 1,
        OrdinateurId = 2,
        UtilisateurId = 3
    };

    [Fact]
    public void CreerReparation_DonneesValides_AucuneErreur()
    {
        Assert.Empty(Valider(ReparationValide()));
    }

    [Theory]
    [InlineData(null)]
    [InlineData((TypeReparation)999)]
    public void CreerReparation_TypeAbsentOuInvalide_Erreur(
        TypeReparation? type)
    {
        var dto = ReparationValide() with
        {
            TypeReparation = type
        };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains("TypeReparation"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void CreerReparation_DescriptionManquante_Erreur(
        string? description)
    {
        var dto = ReparationValide() with
        {
            Description = description!
        };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains("Description"));
    }

    [Theory]
    [InlineData("ClientId", 0)]
    [InlineData("ClientId", -1)]
    [InlineData("OrdinateurId", 0)]
    [InlineData("OrdinateurId", -1)]
    [InlineData("UtilisateurId", 0)]
    [InlineData("UtilisateurId", -1)]
    public void CreerReparation_IdentifiantNonPositif_Erreur(
        string champ,
        int valeur)
    {
        var valide = ReparationValide();

        var dto = champ switch
        {
            "ClientId" => valide with { ClientId = valeur },
            "OrdinateurId" => valide with { OrdinateurId = valeur },
            "UtilisateurId" => valide with { UtilisateurId = valeur },
            _ => throw new ArgumentException(
                "Champ inconnu.",
                nameof(champ))
        };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains(champ));
    }

    [Theory]
    [InlineData(null)]
    [InlineData((StatutReparation)999)]
    public void ChangerStatut_StatutAbsentOuInvalide_Erreur(
        StatutReparation? statut)
    {
        var dto = new ChangerStatutDto
        {
            Statut = statut
        };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains("Statut"));
    }

    [Fact]
    public void ChangerStatut_ChaqueStatutDeclareEstAccepte()
    {
        foreach (var statut in Enum.GetValues<StatutReparation>())
        {
            var dto = new ChangerStatutDto
            {
                Statut = statut
            };

            Assert.Empty(Valider(dto));
        }
    }

    [Theory]
    [InlineData("0", false)]
    [InlineData("-1", false)]
    [InlineData("0.001", true)]
    [InlineData("125.50", true)]
    [InlineData("79228162514264337593543950335", true)]
    public void CloturerReparation_MontantDoitEtreStrictementPositif(
        string texte,
        bool valide)
    {
        var dto = new CloturerReparationDto
        {
            Montant = decimal.Parse(
                texte,
                CultureInfo.InvariantCulture)
        };

        var erreurs = Valider(dto);

        if (valide)
        {
            Assert.Empty(erreurs);
        }
        else
        {
            Assert.Contains(
                erreurs,
                erreur => erreur.MemberNames.Contains("Montant"));
        }
    }
}