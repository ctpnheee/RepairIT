using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.AuthentificationService.Data;

// Le lien entre les utilisateurs C# et la base PostgreSQL des utilisateurs.
public class UsersDbContext : DbContext
{
    public UsersDbContext(DbContextOptions<UsersDbContext> options)
        : base(options)
    {
    }

    public DbSet<Utilisateur> Utilisateurs { get; set; }
}