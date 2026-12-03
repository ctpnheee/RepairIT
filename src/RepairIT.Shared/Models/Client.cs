namespace RepairIT.Shared.Models;

public class Client
{
    public int Id { get; set; }

    public string Nom { get; set; } = "";

    public string Prenom { get; set; } = "";

    public string Telephone { get; set; } = "";

    public string? Email { get; set; }

    public string? AdressePostale { get; set; }

    public DateTime DateCreation { get; set; } = DateTime.UtcNow;
}