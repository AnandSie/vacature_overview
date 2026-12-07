using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VacancyOverview.Application.ActiveVacancies;
using VacancyOverview.Application.Companies;
using VacancyOverview.Application.Vacancies;
using VacancyOverview.Infrastructure.Persistence;

namespace VacancyOverview.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "VacancyOverview";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // The connection string is resolved when the DbContext is built, so hosts
        // (and tests) can override it through configuration.
        services.AddDbContext<VacancyOverviewDbContext>((serviceProvider, options) =>
        {
            var connectionString = serviceProvider.GetRequiredService<IConfiguration>()
                .GetConnectionString(ConnectionStringName)
                ?? throw new InvalidOperationException(
                    $"Connection string '{ConnectionStringName}' is not configured.");
            options.UseSqlite(connectionString);
        });

        services.AddScoped<ICompanyRepository, CompanyRepository>();

        services.AddScoped<IVacancyRepository, VacancyRepository>();

        services.AddScoped<ICompaniesWithActiveVacanciesReader, CompaniesWithActiveVacanciesReader>();
        return services;
    }

    /// <summary>Creates the database if needed and applies all pending migrations.</summary>
    public static void MigrateDatabase(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        scope.ServiceProvider.GetRequiredService<VacancyOverviewDbContext>().Database.Migrate();
    }
}
