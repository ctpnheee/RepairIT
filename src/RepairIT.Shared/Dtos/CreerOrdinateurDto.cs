using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

// Ce qu'on reçoit pour ajouter un ordinateur. Les règles de validation sont juste au-dessus de chaque champ.
public record CreerOrdinateurDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    public string Nom { get; init; } = "";

    [Required(ErrorMessage = "La marque est obligatoire.")]
    [StringLength(50)]
    public string Marque { get; init; } = "";

    [Required(ErrorMessage = "Le modèle est obligatoire.")]
    [StringLength(50)]
    public string Modele { get; init; } = "";

    [Required(ErrorMessage = "Le numéro de série est obligatoire.")]
    [StringLength(50)]
    public string NumeroSerie { get; init; } = "";

    [Required(ErrorMessage = "Le processeur est obligatoire.")]
    [StringLength(100)]
    public string Processeur { get; init; } = "";

    [Range(1, 512, ErrorMessage = "La RAM doit être comprise entre 1 et 512 Go.")]
    public int Ram { get; init; }

    [Range(1, 16000, ErrorMessage = "Le stockage doit être compris entre 1 et 16000 Go.")]
    public int StockageGo { get; init; }

    [EnumDataType(typeof(TypeStockage))]
    public TypeStockage TypeStockage { get; init; }

    [Range(0.01, 100000, ErrorMessage = "Le prix doit être compris entre 0,01 et 100000 €.")]
    public decimal Prix { get; init; }

    [Range(0, 10000, ErrorMessage = "La quantité en stock ne peut pas être négative.")]
    public int QuantiteEnStock { get; init; }

    [EnumDataType(typeof(EtatOrdinateur))]
    public EtatOrdinateur Etat { get; init; }
}
