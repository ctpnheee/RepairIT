using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Dtos;

public record ReparationDto(
    int Id,
    TypeReparation TypeReparation,
    string Description,
    DateTime DateDepot,
    DateTime? DateCloture,
    StatutReparation Statut,
    decimal Montant,
    int ClientId,
    int OrdinateurId,
    int UtilisateurId);