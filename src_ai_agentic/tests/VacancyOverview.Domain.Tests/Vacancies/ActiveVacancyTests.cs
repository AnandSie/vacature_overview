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
        var vacancy = Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive);

        Assert.Equal(isActive, vacancy.IsActive);
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void Updating_a_linked_vacancy_replaces_its_active_state(bool before, bool after)
    {
        var vacancy = Vacancy.Create("Backend developer", "Builds the API.", Acme, before);

        vacancy.Update("Backend developer", "Builds the API.", Acme, after);

        Assert.Equal(after, vacancy.IsActive);
    }

    [Fact]
    public void A_missing_active_state_is_rejected_on_create()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive: null));

        Assert.Equal(["isActive"], exception.Errors.Keys);
    }

    [Fact]
    public void A_missing_active_state_is_reported_together_with_the_other_failed_fields()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Vacancy.Create(" ", "Builds the API.", Acme, isActive: null));

        Assert.Equal(["isActive", "title"], exception.Errors.Keys.Order());
    }

    [Fact]
    public void An_update_without_an_active_state_is_rejected_and_changes_nothing()
    {
        var vacancy = Vacancy.Create("Backend developer", "Builds the API.", Acme, isActive: true);

        var exception = Assert.Throws<DomainValidationException>(
            () => vacancy.Update("Frontend developer", "Builds the API.", Acme, isActive: null));

        Assert.Equal(["isActive"], exception.Errors.Keys);
        Assert.Equal("Backend developer", vacancy.Title);
        Assert.True(vacancy.IsActive);
    }
}
