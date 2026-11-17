using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Tests;

public class DtosTests
{
    /// <summary>
    /// Valide un objet avec ses attributs ([Required], [Range]...) et renvoie les erreurs trouvées.
    /// </summary>
    private static List<ValidationResult> Valider(object dto)
    {
        var erreurs = new List<ValidationResult>();
        Validator.TryValidateObject(dto, new ValidationContext(dto), erreurs, true);
        return erreurs;
    }

    private static CreerOrdinateurDto CreerOrdinateurValide()
    {
        return new CreerOrdinateurDto
        {
            Nom = "PC Bureau",
            Marque = "Dell",
            Modele = "OptiPlex 7010",
            NumeroSerie = "DL-001",
            Processeur = "Intel Core i5",
            Ram = 16,
            StockageGo = 512,
            TypeStockage = TypeStockage.SSD,
            Prix = 799.99m,
            QuantiteEnStock = 5,
            Etat = EtatOrdinateur.Neuf
        };
    }

    [Fact]
    public void CreerOrdinateurDto_DonneesValides_AucuneErreur()
    {
        // Arrange
        var dto = CreerOrdinateurValide();

        // Act
        var erreurs = Valider(dto);

        // Assert
        Assert.Empty(erreurs);
    }

    [Fact]
    public void CreerOrdinateurDto_NomVide_Erreur()
    {
        // Arrange
        var dto = CreerOrdinateurValide() with { Nom = "" };

        // Act
        var erreurs = Valider(dto);

        // Assert
        Assert.Single(erreurs);
    }

    [Fact]
    public void CreerOrdinateurDto_PrixNegatif_Erreur()
    {
        // Arrange
        var dto = CreerOrdinateurValide() with { Prix = -10 };

        // Act
        var erreurs = Valider(dto);

        // Assert
        Assert.Single(erreurs);
    }

    [Fact]
    public void ModifierOrdinateurDto_ChampsVides_Erreurs()
    {
        // Arrange
        var dto = new ModifierOrdinateurDto();

        // Act
        var erreurs = Valider(dto);

        // Assert
        Assert.NotEmpty(erreurs);
    }

    [Fact]
    public void CreerUtilisateurDto_EmailInvalide_Erreur()
    {
        // Arrange
        var dto = new CreerUtilisateurDto { Nom = "Dupont", Prenom = "Jean", Email = "pas-un-email" };

        // Act
        var erreurs = Valider(dto);

        // Assert
        Assert.Single(erreurs);
    }

    [Fact]
    public void CreerUtilisateurDto_DonneesValides_AucuneErreurEtRoleGestionnaire()
    {
        // Arrange
        var dto = new CreerUtilisateurDto { Nom = "Dupont", Prenom = "Jean", Email = "jean.dupont@repairit.fr" };

        // Act
        var erreurs = Valider(dto);

        // Assert
        Assert.Empty(erreurs);
        Assert.Equal(Role.Gestionnaire, dto.Role);
    }

    [Fact]
    public void OrdinateurDto_Creation_GardeLesValeurs()
    {
        // Arrange & Act
        var dto = new OrdinateurDto(1, "PC", "HP", "ProBook", "HP-01", "i7", 8, 256,
            TypeStockage.NVMe, 650m, 2, EtatOrdinateur.Occasion, new DateTime(2026, 11, 1));

        // Assert
        Assert.Equal(1, dto.Id);
        Assert.Equal("HP", dto.Marque);
        Assert.Equal(TypeStockage.NVMe, dto.TypeStockage);
    }

    [Fact]
    public void UtilisateurDto_Creation_GardeLesValeurs()
    {
        // Arrange & Act
        var dto = new UtilisateurDto(1, "non-assigne", "Martin", "Lea", "lea.martin@repairit.fr",
            Role.Administrateur, true, new DateTime(2026, 11, 1));

        // Assert
        Assert.Equal("Martin", dto.Nom);
        Assert.Equal(Role.Administrateur, dto.Role);
    }
}
