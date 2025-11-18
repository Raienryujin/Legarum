using Legarum.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Legarum.Infrastructure.Persistence;

public class LegarumDbContext : DbContext
{
    public DbSet<Document> Documents { get; set; }
    public DbSet<DocumentVersion> DocumentVersions { get; set; }
    public DbSet<DocumentAnalysis> DocumentAnalyses { get; set; }
    public DbSet<RiskItem> RiskItems { get; set; }
    public DbSet<ObligationItem> ObligationItems { get; set; }
    public DbSet<User> Users { get; set; }

    public LegarumDbContext(DbContextOptions<LegarumDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Apply all configurations from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LegarumDbContext).Assembly);
    }
}