using Microsoft.EntityFrameworkCore;
using VacancyOverview.Domain.Companies;
using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Infrastructure.Persistence;

public sealed class VacancyOverviewDbContext(DbContextOptions<VacancyOverviewDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies => Set<Company>();

    public DbSet<Vacancy> Vacancies => Set<Vacancy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(VacancyOverviewDbContext).Assembly);
}
