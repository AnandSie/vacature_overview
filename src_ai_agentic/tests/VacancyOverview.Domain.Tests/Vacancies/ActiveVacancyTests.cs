using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests.Vacancies;

public sealed class ActiveVacancyTests
{
    private static readonly Guid Acme = Guid.Parse("6f1c2a4e-0000-4000-8000-000000000001");

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_linked_vacancy_is_created_with_the_given_active_state(bool isActive)
    {
        var vacancy = Valid.Vacancy(companyId: Acme, isActive: isActive);

        Assert.Equal(isActive, vacancy.IsActive);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void Updating_a_linked_vacancy_replaces_its_active_state(bool before, bool after)
    {
        var vacancy = Valid.Vacancy(companyId: Acme, isActive: before);

        vacancy.UpdateWith(companyId: Acme, isActive: after);

        Assert.Equal(after, vacancy.IsActive);
    }

    [Fact]
    public void A_missing_active_state_is_rejected_on_create()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Valid.Vacancy(companyId: Acme, isActive: null));

        Assert.Equal(["isActive"], exception.Errors.Keys);
    }

    [Fact]
    public void A_missing_active_state_is_reported_together_with_the_other_failed_fields()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Valid.Vacancy(title: " ", companyId: Acme, isActive: null));

        Assert.Equal(["isActive", "title"], exception.Errors.Keys.Order());
    }

    [Fact]
    public void An_update_without_an_active_state_is_rejected_and_changes_nothing()
    {
        var vacancy = Valid.Vacancy(title: "Backend developer", companyId: Acme, isActive: true);

        var exception = Assert.Throws<DomainValidationException>(
            () => vacancy.UpdateWith(title: "Frontend developer", companyId: Acme, isActive: null));

        Assert.Equal(["isActive"], exception.Errors.Keys);
        Assert.Equal("Backend developer", vacancy.Title);
        Assert.True(vacancy.IsActive);
    }

    [Fact]
    public void An_unlinked_vacancy_cannot_be_created_active()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Valid.Vacancy(companyId: null, isActive: true));

        Assert.Equal(["isActive"], exception.Errors.Keys);
        Assert.Equal(["An active Vacancy must be linked to a Company."], exception.Errors["isActive"]);
    }

    [Fact]
    public void An_active_vacancy_without_a_company_is_reported_together_with_the_other_failed_fields()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Valid.Vacancy(description: " ", companyId: null, isActive: true));

        Assert.Equal(["description", "isActive"], exception.Errors.Keys.Order());
    }

    [Fact]
    public void An_unlinked_vacancy_can_be_created_inactive()
    {
        var vacancy = Valid.Vacancy(companyId: null, isActive: false);

        Assert.False(vacancy.IsActive);
        Assert.Null(vacancy.CompanyId);
    }

    [Fact]
    public void Unlinking_an_active_vacancy_while_keeping_it_active_is_rejected_and_changes_nothing()
    {
        var vacancy = Valid.Vacancy(title: "Backend developer", companyId: Acme, isActive: true);

        var exception = Assert.Throws<DomainValidationException>(
            () => vacancy.UpdateWith(title: "Frontend developer", companyId: null, isActive: true));

        Assert.Equal(["isActive"], exception.Errors.Keys);
        Assert.Equal("Backend developer", vacancy.Title);
        Assert.Equal(Acme, vacancy.CompanyId);
        Assert.True(vacancy.IsActive);
    }

    [Fact]
    public void Unlinking_an_active_vacancy_together_with_deactivating_it_succeeds()
    {
        var vacancy = Valid.Vacancy(companyId: Acme, isActive: true);

        vacancy.UpdateWith(companyId: null, isActive: false);

        Assert.Null(vacancy.CompanyId);
        Assert.False(vacancy.IsActive);
    }

    [Fact]
    public void An_unlinked_vacancy_cannot_be_updated_to_active()
    {
        var vacancy = Valid.Vacancy(companyId: null, isActive: false);

        var exception = Assert.Throws<DomainValidationException>(
            () => vacancy.UpdateWith(companyId: null, isActive: true));

        Assert.Equal(["isActive"], exception.Errors.Keys);
        Assert.False(vacancy.IsActive);
    }
}
