namespace VacancyOverview.Domain.Companies;

/// <summary>The location of a Company in the Netherlands. Immutable and compared by value.</summary>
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

    public static Address Create(string? street, string? houseNumber, string? postalCode, string? city) =>
        new(street!, houseNumber!, postalCode!, city!);
}
