namespace RepairIT.Shared.Dtos;

public record VenteDto(
    int Id,
    DateTime DateVente,
    decimal Montant,
    int ClientId,
    int UtilisateurId,
    int OrdinateurId);
