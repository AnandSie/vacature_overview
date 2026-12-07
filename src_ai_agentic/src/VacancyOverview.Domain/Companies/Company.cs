namespace VacancyOverview.Domain.Companies;

/// <summary>An organisation that offers jobs; Vacancies can be linked to it.</summary>
public sealed class Company
{
    private Company(Guid id, string name, Address address)
    {
        Id = id;
        Name = name;
        Address = address;
    }

    // Used only when the persistence layer materialises a stored Company.
    private Company()
    {
        Name = null!;
        Address = null!;
    }

    public Guid Id { get; }
    public string Name { get; private set; }
    public Address Address { get; private set; }

    public static Company Create(string? name, string? street, string? houseNumber, string? postalCode, string? city) =>
        new(Guid.NewGuid(), name!, Address.Create(street, houseNumber, postalCode, city));
}
