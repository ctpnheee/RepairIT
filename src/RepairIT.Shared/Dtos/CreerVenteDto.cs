using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

public record CreerVenteDto
{
    [Range(
        typeof(decimal),
        "0",
        "79228162514264337593543950335",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Le montant doit être strictement supérieur à 0.")]
    public decimal Montant { get; init; }

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "L'identifiant du client doit être positif.")]
    public int ClientId { get; init; }

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "L'identifiant de l'utilisateur doit être positif.")]
    public int UtilisateurId { get; init; }

    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "L'identifiant de l'ordinateur doit être positif.")]
    public int OrdinateurId { get; init; }
}
