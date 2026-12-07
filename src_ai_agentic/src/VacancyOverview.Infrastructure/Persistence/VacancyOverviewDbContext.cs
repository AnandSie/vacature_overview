using Microsoft.EntityFrameworkCore;
using VacancyOverview.Domain.Companies;

namespace VacancyOverview.Infrastructure.Persistence;

public sealed class VacancyOverviewDbContext(DbContextOptions<VacancyOverviewDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies => Set<Company>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VacancyOverviewDbContext).Assembly);
}
