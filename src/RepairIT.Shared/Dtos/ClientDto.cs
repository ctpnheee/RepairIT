namespace RepairIT.Shared.Dtos;

public record ClientDto(
    int Id,
    string Nom,
    string Prenom,
    string Telephone,
    string? Email,
    string? AdressePostale,
    DateTime DateCreation);