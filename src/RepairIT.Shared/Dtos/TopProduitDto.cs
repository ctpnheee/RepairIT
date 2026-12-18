namespace RepairIT.Shared.Dtos;

// Un ordinateur du classement des produits les plus vendus
public record TopProduitDto(
    int OrdinateurId,
    int NombreVentes,
    decimal Total);
