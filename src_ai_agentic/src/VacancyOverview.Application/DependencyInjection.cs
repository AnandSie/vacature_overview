using Microsoft.Extensions.DependencyInjection;
using VacancyOverview.Application.Companies;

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
        return services;
    }
}
