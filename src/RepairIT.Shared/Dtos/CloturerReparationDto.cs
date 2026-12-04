using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

public record CloturerReparationDto
{
    [Range(
        typeof(decimal),
        "0",
        "79228162514264337593543950335",
        MinimumIsExclusive = true,
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Le montant doit être strictement supérieur à 0.")]
    public decimal Montant { get; init; }
}