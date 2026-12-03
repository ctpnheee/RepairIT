using RepairIT.Shared.Models;

namespace RepairIT.CustomerService.Data;

public static class CustomerInitializer
{
    public static void Initialiser(CustomerDbContext context)
    {
        if (context.Clients.Any())
            return;

        context.Clients.AddRange(
            new Client
            {
                Nom = "Dupont",
                Prenom = "Alice",
                Telephone = "0601020304",
                Email = "alice.dupont@example.com",
                AdressePostale = "10 rue des Lilas, Paris"
            },
            new Client
            {
                Nom = "Martin",
                Prenom = "Hugo",
                Telephone = "0611223344",
                Email = "hugo.martin@example.com",
                AdressePostale = "5 avenue Victor Hugo, Lyon"
            },
            new Client
            {
                Nom = "Bernard",
                Prenom = "Léa",
                Telephone = "0622334455",
                Email = null,
                AdressePostale = null
            });

        context.SaveChanges();
    }
}