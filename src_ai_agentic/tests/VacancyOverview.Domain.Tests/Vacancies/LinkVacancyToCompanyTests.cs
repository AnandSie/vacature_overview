using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests.Vacancies;

public sealed class LinkVacancyToCompanyTests
{
    private static readonly Guid Acme = Guid.Parse("6f1c2a4e-0000-4000-8000-000000000001");
    private static readonly Guid Mango = Guid.Parse("6f1c2a4e-0000-4000-8000-000000000002");

    [Fact]
    public void A_vacancy_created_without_a_company_is_unlinked()
    {
        var vacancy = Valid.Vacancy(companyId: null);

        Assert.Null(vacancy.CompanyId);
    }

    [Fact]
    public void A_vacancy_created_with_a_company_is_linked_to_it()
    {
        var vacancy = Valid.Vacancy(companyId: Acme);

        Assert.Equal(Acme, vacancy.CompanyId);
    }

    [Fact]
    public void Updating_an_unlinked_vacancy_with_a_company_links_it()
    {
        var vacancy = Valid.Vacancy(companyId: null);

        vacancy.UpdateWith(companyId: Acme);

        Assert.Equal(Acme, vacancy.CompanyId);
    }

    [Fact]
    public void Updating_a_linked_vacancy_with_another_company_relinks_it()
    {
        var vacancy = Valid.Vacancy(companyId: Acme);

        vacancy.UpdateWith(companyId: Mango);

        Assert.Equal(Mango, vacancy.CompanyId);
    }

    [Fact]
    public void Updating_a_linked_vacancy_without_a_company_unlinks_it()
    {
        var vacancy = Valid.Vacancy(companyId: Acme);

        vacancy.UpdateWith(companyId: null);

        Assert.Null(vacancy.CompanyId);
    }

    [Fact]
    public void A_rejected_update_leaves_the_link_unchanged()
    {
        var vacancy = Valid.Vacancy(companyId: Acme);

        Assert.Throws<DomainValidationException>(() => vacancy.UpdateWith(title: " ", companyId: Mango));

        Assert.Equal(Acme, vacancy.CompanyId);
    }
}
