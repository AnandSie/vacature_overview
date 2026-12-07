namespace VacancyOverview.Domain.Companies;

/// <summary>
/// The location of a Company in the Netherlands. Immutable, compared by value and
/// always replaced as a whole.
/// </summary>
public sealed record Address
{
    private Address(string street, string houseNumber, string postalCode, string city)
    {
        Street = street;
        HouseNumber = houseNumber;
        PostalCode = postalCode;
        City = city;
    }

    public string Street { get; }
    public string HouseNumber { get; }
    public string PostalCode { get; }
    public string City { get; }

    public static Address Create(string? street, string? houseNumber, string? postalCode, string? city)
    {
        var errors = new ValidationErrors();
        var address = Validate(errors, street, houseNumber, postalCode, city);
        errors.ThrowIfAny();
        return address;
    }

    /// <summary>
    /// Applies the Address rules, recording failures in <paramref name="errors"/> under the
    /// Address's API field names, so an owner can report them together with its own.
    /// </summary>
    internal static Address Validate(
        ValidationErrors errors, string? street, string? houseNumber, string? postalCode, string? city) =>
        new(
            errors.RequiredText(street, "address.street"),
            errors.RequiredText(houseNumber, "address.houseNumber"),
            errors.RequiredText(postalCode, "address.postalCode"),
            errors.RequiredText(city, "address.city"));
}
