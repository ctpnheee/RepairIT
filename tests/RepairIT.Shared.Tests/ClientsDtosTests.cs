using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Dtos;

namespace RepairIT.Shared.Tests;

public class ClientsDtosTests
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

    private static CreerClientDto ClientValide() => new()
    {
        Nom = "Martin",
        Prenom = "Lea",
        Telephone = "0612345678"
    };

    [Theory]
    [InlineData(null)]
    [InlineData("lea.martin@example.com")]
    public void CreerClient_EmailAbsentOuValide_AucuneErreur(string? email)
    {
        var dto = ClientValide() with { Email = email };

        Assert.Empty(Valider(dto));
    }

    [Theory]
    [InlineData("Nom", "")]
    [InlineData("Nom", " ")]
    [InlineData("Nom", null)]
    [InlineData("Prenom", "")]
    [InlineData("Prenom", " ")]
    [InlineData("Prenom", null)]
    [InlineData("Telephone", "")]
    [InlineData("Telephone", " ")]
    [InlineData("Telephone", null)]
    public void CreerClient_ChampObligatoireManquant_Erreur(
        string champ,
        string? valeur)
    {
        var valide = ClientValide();

        // "!" permet de tester volontairement un null reçu de l'extérieur.
        var dto = champ switch
        {
            "Nom" => valide with { Nom = valeur! },
            "Prenom" => valide with { Prenom = valeur! },
            "Telephone" => valide with { Telephone = valeur! },
            _ => throw new ArgumentException(
                "Champ inconnu.",
                nameof(champ))
        };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains(champ));
    }

    [Fact]
    public void CreerClient_TelephoneInvalide_Erreur()
    {
        var dto = ClientValide() with
        {
            Telephone = "abc"
        };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains("Telephone"));
    }

    [Fact]
    public void CreerClient_EmailInvalide_Erreur()
    {
        var dto = ClientValide() with
        {
            Email = "adresse-invalide"
        };

        Assert.Contains(
            Valider(dto),
            erreur => erreur.MemberNames.Contains("Email"));
    }

    [Fact]
    public void ModifierClient_ReglesDeValidationHeritees()
    {
        var valide = new ModifierClientDto
        {
            Nom = "Martin",
            Prenom = "Lea",
            Telephone = "0612345678"
        };

        Assert.Empty(Valider(valide));

        var invalide = valide with
        {
            Nom = "",
            Telephone = "abc",
            Email = "invalide"
        };

        var erreurs = Valider(invalide);

        Assert.Contains(
            erreurs,
            erreur => erreur.MemberNames.Contains("Nom"));

        Assert.Contains(
            erreurs,
            erreur => erreur.MemberNames.Contains("Telephone"));

        Assert.Contains(
            erreurs,
            erreur => erreur.MemberNames.Contains("Email"));
    }
}