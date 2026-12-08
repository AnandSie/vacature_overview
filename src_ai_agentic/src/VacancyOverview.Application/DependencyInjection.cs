using Microsoft.Extensions.DependencyInjection;
using VacancyOverview.Application.ActiveVacancies;
using VacancyOverview.Application.Companies;
using VacancyOverview.Application.Vacancies;

namespace VacancyOverview.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateCompanyHandler>();
        services.AddScoped<GetCompanyHandler>();
        services.AddScoped<ListCompaniesHandler>();
        services.AddScoped<UpdateCompanyHandler>();
        services.AddScoped<DeleteCompanyHandler>();

        services.AddScoped<CreateVacancyHandler>();
        services.AddScoped<GetVacancyHandler>();
        services.AddScoped<ListVacanciesHandler>();
        services.AddScoped<UpdateVacancyHandler>();
        services.AddScoped<DeleteVacancyHandler>();
        services.AddScoped<CreateVisitorVacancyHandler>();

        services.AddScoped<ListCompaniesWithActiveVacanciesHandler>();
        return services;
    }
}
