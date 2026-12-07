using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests.Vacancies;

public sealed class LinkVacancyToCompanyTests
{
    private static readonly Guid Acme = Guid.Parse("6f1c2a4e-0000-4000-8000-000000000001");
    private static readonly Guid Mango = Guid.Parse("6f1c2a4e-0000-4000-8000-000000000002");

    [Fact]
    public void A_vacancy_created_without_a_company_is_unlinked()
    {
        var vacancy = Vacancy.Create("Backend developer", "Builds the API.", companyId: null, isActive: false);

        Assert.Null(vacancy.CompanyId);
    }

    [Fact]
    public void A_vacancy_created_with_a_company_is_linked_to_it()
    {
        var vacancy = Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive: false);

        Assert.Equal(Acme, vacancy.CompanyId);
    }

    [Fact]
    public void Updating_an_unlinked_vacancy_with_a_company_links_it()
    {
        var vacancy = Vacancy.Create("Backend developer", "Builds the API.", companyId: null, isActive: false);

        vacancy.Update("Backend developer", "Builds the API.", Acme, isActive: false);

        Assert.Equal(Acme, vacancy.CompanyId);
    }

    [Fact]
    public void Updating_a_linked_vacancy_with_another_company_relinks_it()
    {
        var vacancy = Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive: false);

        vacancy.Update("Backend developer", "Builds the API.", Mango, isActive: false);

        Assert.Equal(Mango, vacancy.CompanyId);
    }

    [Fact]
    public void Updating_a_linked_vacancy_without_a_company_unlinks_it()
    {
        var vacancy = Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive: false);

        vacancy.Update("Backend developer", "Builds the API.", companyId: null, isActive: false);

        Assert.Null(vacancy.CompanyId);
    }

    [Fact]
    public void A_rejected_update_leaves_the_link_unchanged()
    {
        var vacancy = Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive: false);

        Assert.Throws<DomainValidationException>(() => vacancy.Update(" ", "Builds the API.", Mango, isActive: false));

        Assert.Equal(Acme, vacancy.CompanyId);
    }
}
