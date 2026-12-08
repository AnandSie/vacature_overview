using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests.Vacancies;

public sealed class VisitorVacancyTests
{
    private static readonly Guid Acme = Guid.Parse("6f1c2a4e-0000-4000-8000-000000000001");

    [Fact]
    public void A_vacancy_created_by_a_visitor_is_linked_to_the_chosen_company_and_inactive()
    {
        var vacancy = Valid.VisitorVacancy(title: "Backend developer", description: "Builds the API.", companyId: Acme);

        Assert.NotEqual(Guid.Empty, vacancy.Id);
        Assert.Equal("Backend developer", vacancy.Title);
        Assert.Equal("Builds the API.", vacancy.Description);
        Assert.Equal(Acme, vacancy.CompanyId);
        Assert.False(vacancy.IsActive);
    }

    [Fact]
    public void A_vacancy_created_by_a_visitor_without_a_company_is_rejected_under_companyId()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Vacancy.CreateForVisitor("Backend developer", "Builds the API.", companyId: null));

        Assert.Equal(["companyId"], exception.Errors.Keys);
    }

    [Fact]
    public void A_missing_company_is_reported_together_with_the_other_failed_fields()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Vacancy.CreateForVisitor(" ", new string('x', 4001), companyId: null));

        Assert.Equal(["companyId", "description", "title"], exception.Errors.Keys.Order());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void A_vacancy_created_by_a_visitor_needs_no_description(string? blank)
    {
        var vacancy = Valid.VisitorVacancy(description: blank);

        Assert.Equal("", vacancy.Description);
    }
}
