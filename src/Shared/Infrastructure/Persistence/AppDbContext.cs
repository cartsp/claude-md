using Microsoft.EntityFrameworkCore;
using NearMiss.Reporting.Features.Categories.Domain;
using NearMiss.Reporting.Features.Incidents.Domain;

namespace NearMiss.Reporting.Shared.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<IncidentCategory> Categories => Set<IncidentCategory>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
