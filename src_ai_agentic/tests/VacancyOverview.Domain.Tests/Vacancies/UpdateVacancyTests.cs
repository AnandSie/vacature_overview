using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests.Vacancies;

public sealed class UpdateVacancyTests
{
    private static Vacancy ExistingVacancy() => Vacancy.Create("Backend developer", "Builds the API.", companyId: null, isActive: false);

    [Fact]
    public void Updating_a_vacancy_replaces_its_title_and_description_and_keeps_its_id()
    {
        var vacancy = ExistingVacancy();
        var id = vacancy.Id;

        vacancy.Update("Frontend developer", "Builds the user interface.", companyId: null, isActive: false);

        Assert.Equal(id, vacancy.Id);
        Assert.Equal("Frontend developer", vacancy.Title);
        Assert.Equal("Builds the user interface.", vacancy.Description);
    }

    [Fact]
    public void Updating_a_vacancy_trims_every_field()
    {
        var vacancy = ExistingVacancy();

        vacancy.Update("  Frontend developer ", "\tBuilds the user interface.\n", companyId: null, isActive: false);

        Assert.Equal("Frontend developer", vacancy.Title);
        Assert.Equal("Builds the user interface.", vacancy.Description);
    }

    public static TheoryData<string?> BlankValues => new() { null, "", "   ", "\t\n" };

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_title_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => ExistingVacancy().Update(blank, "Builds the user interface.", companyId: null, isActive: false));

        Assert.Equal(["title"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_description_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => ExistingVacancy().Update("Frontend developer", blank, companyId: null, isActive: false));

        Assert.Equal(["description"], exception.Errors.Keys);
    }

    [Theory]
    [InlineData("title", 200)]
    [InlineData("description", 4000)]
    public void A_field_at_its_maximum_length_after_trimming_is_accepted(string field, int maximum)
    {
        var vacancy = ExistingVacancy();
        var value = $"  {new string('x', maximum)}  ";

        vacancy.Update(
            field == "title" ? value : "Frontend developer",
            field == "description" ? value : "Builds the user interface.", companyId: null, isActive: false);

        Assert.Equal(maximum, field == "title" ? vacancy.Title.Length : vacancy.Description.Length);
    }

    [Theory]
    [InlineData("title", 201)]
    [InlineData("description", 4001)]
    public void A_field_one_over_its_maximum_length_is_rejected(string field, int length)
    {
        var tooLong = new string('x', length);

        var exception = Assert.Throws<DomainValidationException>(() => ExistingVacancy().Update(
            field == "title" ? tooLong : "Frontend developer",
            field == "description" ? tooLong : "Builds the user interface.", companyId: null, isActive: false));

        Assert.Equal([field], exception.Errors.Keys);
    }

    [Fact]
    public void Every_failed_field_is_reported_together()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => ExistingVacancy().Update(" ", new string('x', 4001), companyId: null, isActive: false));

        Assert.Equal(["description", "title"], exception.Errors.Keys.Order());
    }

    [Fact]
    public void A_rejected_update_leaves_the_vacancy_unchanged()
    {
        var vacancy = ExistingVacancy();

        Assert.Throws<DomainValidationException>(() => vacancy.Update("Frontend developer", " ", companyId: null, isActive: false));

        Assert.Equal("Backend developer", vacancy.Title);
        Assert.Equal("Builds the API.", vacancy.Description);
    }
}
