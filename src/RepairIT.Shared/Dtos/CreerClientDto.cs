using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

public record CreerClientDto
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    public string Nom { get; init; } = "";

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    public string Prenom { get; init; } = "";

    [Required(ErrorMessage = "Le téléphone est obligatoire.")]
    [Phone(ErrorMessage = "Le téléphone n'est pas valide.")]
    public string Telephone { get; init; } = "";

    [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
    public string? Email { get; init; }

    public string? AdressePostale { get; init; }
}