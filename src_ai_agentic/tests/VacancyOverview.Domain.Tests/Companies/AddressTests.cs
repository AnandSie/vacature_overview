using VacancyOverview.Domain.Companies;

namespace VacancyOverview.Domain.Tests.Companies;

public sealed class AddressTests
{
    [Fact]
    public void Addresses_with_the_same_values_are_equal()
    {
        var first = Address.Create("Coolsingel", "40", "3011 AD", "Rotterdam");
        var second = Address.Create(" Coolsingel", "40 ", "3011 AD", "Rotterdam");

        Assert.Equal(first, second);
    }

    [Fact]
    public void Addresses_with_different_values_are_not_equal()
    {
        var first = Address.Create("Coolsingel", "40", "3011 AD", "Rotterdam");
        var second = Address.Create("Coolsingel", "42", "3011 AD", "Rotterdam");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void An_address_reports_every_failed_field_at_once()
    {
        var exception = Assert.Throws<DomainValidationException>(
            () => Address.Create(null, "", new string('x', 11), "Rotterdam"));

        Assert.Equal(
            ["address.houseNumber", "address.postalCode", "address.street"],
            exception.Errors.Keys.Order());
    }
}
