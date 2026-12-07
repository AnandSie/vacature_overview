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
}
