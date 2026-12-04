using System.ComponentModel.DataAnnotations;
using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

public record ChangerStatutDto
{
    [Required(ErrorMessage = "Le statut est obligatoire.")]
    [EnumDataType(
        typeof(StatutReparation),
        ErrorMessage = "Le statut n'est pas valide.")]
    public StatutReparation? Statut { get; init; }
}