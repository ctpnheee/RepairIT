using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

public record CreerReparationDto
{
    [Required(ErrorMessage = "Le type de réparation est obligatoire.")]
    [EnumDataType(
        typeof(TypeReparation),
        ErrorMessage = "Le type de réparation n'est pas valide.")]
    public TypeReparation? TypeReparation { get; init; }

    [Required(ErrorMessage = "La description est obligatoire.")]
    public string Description { get; init; } = "";

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "L'identifiant du client doit être positif.")]
    public int ClientId { get; init; }

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "L'identifiant de l'ordinateur doit être positif.")]
    public int OrdinateurId { get; init; }

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "L'identifiant de l'utilisateur doit être positif.")]
    public int UtilisateurId { get; init; }
}