using VacancyOverview.Domain.Companies;

namespace VacancyOverview.Domain.Tests.Companies;

public sealed class CompanyTests
{
    [Fact]
    public void Creating_a_company_gives_it_a_new_id()
    {
        var first = Company.Create("Acme", "Coolsingel", "40", "3011 AD", "Rotterdam");
        var second = Company.Create("Acme", "Coolsingel", "40", "3011 AD", "Rotterdam");

        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void Creating_a_company_trims_every_field()
    {
        var company = Company.Create("  Acme ", " Coolsingel ", " 40 ", " 3011 AD ", " Rotterdam\t");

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
            () => Company.Create(blank, "Coolsingel", "40", "3011 AD", "Rotterdam"));

        Assert.Equal(["name"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_street_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Company.Create("Acme", blank, "40", "3011 AD", "Rotterdam"));

        Assert.Equal(["address.street"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_house_number_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Company.Create("Acme", "Coolsingel", blank, "3011 AD", "Rotterdam"));

        Assert.Equal(["address.houseNumber"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_postal_code_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Company.Create("Acme", "Coolsingel", "40", blank, "Rotterdam"));

        Assert.Equal(["address.postalCode"], exception.Errors.Keys);
    }

    [Theory]
    [MemberData(nameof(BlankValues))]
    public void A_blank_city_is_rejected(string? blank)
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Company.Create("Acme", "Coolsingel", "40", "3011 AD", blank));

        Assert.Equal(["address.city"], exception.Errors.Keys);
    }
}
