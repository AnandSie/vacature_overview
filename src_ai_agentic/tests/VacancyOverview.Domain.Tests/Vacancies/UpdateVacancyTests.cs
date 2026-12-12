using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests.Vacancies;

public sealed class UpdateVacancyTests
{
    private static Vacancy ExistingVacancy() => Valid.Vacancy();

    [Fact]
    public void Updating_a_vacancy_replaces_its_title_and_description_and_keeps_its_id()
    {
        var vacancy = ExistingVacancy();
        var id = vacancy.Id;

        vacancy.UpdateWith(title: "Frontend developer", description: "Builds the user interface.");

        Assert.Equal(id, vacancy.Id);
        Assert.Equal("Frontend developer", vacancy.Title);
        Assert.Equal("Builds the user interface.", vacancy.Description);
    }

    [Fact]
    public void Updating_a_vacancy_trims_every_field()
    {
        var vacancy = ExistingVacancy();

        vacancy.UpdateWith(title: "  Frontend developer ", description: "\tBuilds the user interface.\n");

        Assert.Equal("Frontend developer", vacancy.Title);
        Assert.Equal("Builds the user interface.", vacancy.Description);
    }

    public static TheoryData<string?> BlankValues => new() { null, "", "   ", "\t\n" };

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_title_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => ExistingVacancy().UpdateWith(title: blank));

        Assert.Equal(["title"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_missing_or_blank_description_replaces_the_description_with_empty(string? blank)
    {
        var vacancy = Valid.Vacancy(description: "Builds the API.");

        vacancy.UpdateWith(description: blank);

        Assert.Equal("", vacancy.Description);
    }

    [Theory]
    [InlineData("title", 200)]
    [InlineData("description", 4000)]
    public void A_field_at_its_maximum_length_after_trimming_is_accepted(string field, int maximum)
    {
        var vacancy = ExistingVacancy();
        var value = $"  {new string('x', maximum)}  ";

        UpdateField(vacancy, field, value);

        Assert.Equal(maximum, field == "title" ? vacancy.Title.Length : vacancy.Description.Length);
    }

    [Theory]
    [InlineData("title", 201)]
    [InlineData("description", 4001)]
    public void A_field_one_over_its_maximum_length_is_rejected(string field, int length)
    {
        var tooLong = new string('x', length);

        var exception = Assert.Throws<DomainValidationException>(() => UpdateField(ExistingVacancy(), field, tooLong));

        Assert.Equal([field], exception.Errors.Keys);
    }

    private static void UpdateField(Vacancy vacancy, string field, string value)
    {
        if (field == "title")
        {
            vacancy.UpdateWith(title: value);
        }
        else
        {
            vacancy.UpdateWith(description: value);
        }
    }

    [Fact]
    public void Every_failed_field_is_reported_together()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => ExistingVacancy().UpdateWith(title: " ", description: new string('x', 4001)));

        Assert.Equal(["description", "title"], exception.Errors.Keys.Order());
    }

    [Fact]
    public void A_rejected_update_leaves_the_vacancy_unchanged()
    {
        var vacancy = Valid.Vacancy(title: "Backend developer", description: "Builds the API.");

        Assert.Throws<DomainValidationException>(() => vacancy.UpdateWith(title: "Frontend developer", description: new string('x', 4001)));

        Assert.Equal("Backend developer", vacancy.Title);
        Assert.Equal("Builds the API.", vacancy.Description);
    }
}
