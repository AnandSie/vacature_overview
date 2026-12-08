using VacancyOverview.Domain.Companies;

namespace VacancyOverview.Domain.Tests.Companies;

public sealed class CompanyTests
{
    [Fact]
    public void Creating_a_company_gives_it_a_new_id()
    {
        var first = Valid.Company();
        var second = Valid.Company();

        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Creating_a_company_trims_every_field()
    {
        var company = Valid.Company(name: "  Acme ", street: " Coolsingel ", houseNumber: " 40 ", postalCode: " 3011 AD ", city: " Rotterdam\t");

        Assert.Equal("Acme", company.Name);
        Assert.Equal("Coolsingel", company.Address.Street);
        Assert.Equal("40", company.Address.HouseNumber);
        Assert.Equal("3011 AD", company.Address.PostalCode);
        Assert.Equal("Rotterdam", company.Address.City);
    }

    public static TheoryData<string?> BlankValues => new() { null, "", "   ", "\t\n" };

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_name_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Valid.Company(name: blank));

        Assert.Equal(["name"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_street_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Valid.Company(street: blank));

        Assert.Equal(["address.street"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_house_number_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Valid.Company(houseNumber: blank));

        Assert.Equal(["address.houseNumber"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_postal_code_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Valid.Company(postalCode: blank));

        Assert.Equal(["address.postalCode"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_city_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Valid.Company(city: blank));

        Assert.Equal(["address.city"], exception.Errors.Keys);
    }

    private static Company CreateWith(string field, string value) => field switch
    {
        "name" => Valid.Company(name: value),
        "address.street" => Valid.Company(street: value),
        "address.houseNumber" => Valid.Company(houseNumber: value),
        "address.postalCode" => Valid.Company(postalCode: value),
        "address.city" => Valid.Company(city: value),
        _ => throw new ArgumentOutOfRangeException(nameof(field), field, null),
    };

    [Theory]
    [InlineData("name", 200)]
    [InlineData("address.street", 200)]
    [InlineData("address.houseNumber", 10)]
    [InlineData("address.postalCode", 10)]
    [InlineData("address.city", 100)]
    public void A_field_at_its_maximum_length_is_accepted(string field, int maximum)
    {
        var company = CreateWith(field, new string('x', maximum));

        Assert.NotNull(company);
    }

    [Theory]
    [InlineData("name", 200)]
    [InlineData("address.street", 200)]
    [InlineData("address.houseNumber", 10)]
    [InlineData("address.postalCode", 10)]
    [InlineData("address.city", 100)]
    public void A_field_one_over_its_maximum_length_is_rejected(string field, int maximum)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => CreateWith(field, new string('x', maximum + 1)));

        Assert.Equal([field], exception.Errors.Keys);
    }

    [Theory]
    [InlineData("name", 200)]
    [InlineData("address.street", 200)]
    [InlineData("address.houseNumber", 10)]
    [InlineData("address.postalCode", 10)]
    [InlineData("address.city", 100)]
    public void The_maximum_length_applies_after_trimming(string field, int maximum)
    {
        var company = CreateWith(field, $"  {new string('x', maximum)}  ");

        Assert.NotNull(company);
    }

    [Fact]
    public void Updating_a_company_replaces_its_name_and_address_and_keeps_its_id()
    {
        var company = Valid.Company();
        var id = company.Id;

        company.UpdateWith(name: " Acme Holding ", street: " Damrak ", houseNumber: " 1 ", postalCode: " 1012 LG ", city: " Amsterdam ");

        Assert.Equal(id, company.Id);
        Assert.Equal("Acme Holding", company.Name);
        Assert.Equal(Address.Create("Damrak", "1", "1012 LG", "Amsterdam"), company.Address);
    }

    [Fact]
    public void An_update_reports_every_failed_field_at_once()
    {
        var company = Valid.Company();

        var exception = Assert.Throws<DomainValidationException>(
            () => company.UpdateWith(name: " ", street: null, houseNumber: new string('x', 11), postalCode: "", city: new string('x', 101)));

        Assert.Equal(
            ["address.city", "address.houseNumber", "address.postalCode", "address.street", "name"],
            exception.Errors.Keys.Order());
    }

    [Fact]
    public void A_rejected_update_leaves_the_company_unchanged()
    {
        var company = Valid.Company(name: "Acme", street: "Coolsingel", houseNumber: "40", postalCode: "3011 AD", city: "Rotterdam");

        Assert.Throws<DomainValidationException>(
            () => company.UpdateWith(name: "Acme Holding", street: "Damrak", houseNumber: "1", postalCode: "1012 LG", city: " "));

        Assert.Equal("Acme", company.Name);
        Assert.Equal(Address.Create("Coolsingel", "40", "3011 AD", "Rotterdam"), company.Address);
    }

    [Fact]
    public void Every_failed_field_is_reported_at_once()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Valid.Company(name: " ", street: null, houseNumber: new string('x', 11), postalCode: "", city: new string('x', 101)));

        Assert.Equal(
            ["address.city", "address.houseNumber", "address.postalCode", "address.street", "name"],
            exception.Errors.Keys.Order());
    }
}
