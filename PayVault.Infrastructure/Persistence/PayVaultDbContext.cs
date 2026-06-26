using Microsoft.EntityFrameworkCore;
using PayVault.Domain.Entities;

namespace PayVault.Infrastructure.Persistence;

public class PayVaultDbContext : DbContext
{
    public PayVaultDbContext(DbContextOptions<PayVaultDbContext> options) : base(options)
    {
        
    }
    public DbSet<User> Users => Set<User>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PayVaultDbContext).Assembly);
    }
}