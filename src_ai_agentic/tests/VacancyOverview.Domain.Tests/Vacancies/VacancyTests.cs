using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests.Vacancies;

public sealed class VacancyTests
{
    [Fact]
    public void Creating_a_vacancy_gives_it_a_new_id()
    {
        var first = Vacancy.Create("Backend developer", "Builds the API.", companyId: null, isActive: false);
        var second = Vacancy.Create("Backend developer", "Builds the API.", companyId: null, isActive: false);

        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Creating_a_vacancy_trims_every_field()
    {
        var vacancy = Vacancy.Create("  Backend developer ", "\tBuilds the API.\n", companyId: null, isActive: false);

        Assert.Equal("Backend developer", vacancy.Title);
        Assert.Equal("Builds the API.", vacancy.Description);
    }

    public static TheoryData<string?> BlankValues => new() { null, "", "   ", "\t\n" };

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_title_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Vacancy.Create(blank, "Builds the API.", companyId: null, isActive: false));

        Assert.Equal(["title"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_description_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Vacancy.Create("Backend developer", blank, companyId: null, isActive: false));

        Assert.Equal(["description"], exception.Errors.Keys);
    }

    private static Vacancy CreateWith(string field, string value) => Vacancy.Create(
        field == "title" ? value : "Backend developer",
        field == "description" ? value : "Builds the API.", companyId: null, isActive: false);

    [Theory]
    [InlineData("title", 200)]
    [InlineData("description", 4000)]
    public void A_field_at_its_maximum_length_is_accepted(string field, int maximum)
    {
        var vacancy = CreateWith(field, new string('x', maximum));

        Assert.NotNull(vacancy);
    }

    [Theory]
    [InlineData("title", 200)]
    [InlineData("description", 4000)]
    public void A_field_one_over_its_maximum_length_is_rejected(string field, int maximum)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => CreateWith(field, new string('x', maximum + 1)));

        Assert.Equal([field], exception.Errors.Keys);
    }

    [Theory]
    [InlineData("title", 200)]
    [InlineData("description", 4000)]
    public void The_maximum_length_applies_after_trimming(string field, int maximum)
    {
        var vacancy = CreateWith(field, $"  {new string('x', maximum)}  ");

        Assert.NotNull(vacancy);
    }

    [Fact]
    public void Every_failed_field_is_reported_together()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Vacancy.Create(" ", new string('x', 4001), companyId: null, isActive: false));

        Assert.Equal(["description", "title"], exception.Errors.Keys.Order());
    }
}
