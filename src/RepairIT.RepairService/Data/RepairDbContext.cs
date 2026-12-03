using Microsoft.EntityFrameworkCore;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Data;

public class RepairDbContext : DbContext
{
    public RepairDbContext(DbContextOptions<RepairDbContext> options)
        : base(options)
    {
    }

    public DbSet<Reparation> Reparations => Set<Reparation>();
}