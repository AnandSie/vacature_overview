namespace VacancyOverview.Domain.Companies;

/// <summary>An organisation that offers jobs; Vacancies can be linked to it.</summary>
public sealed class Company
{
    public const int NameMaximumLength = 200;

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

    /// <summary>
    /// Creates a Company with a new id. Every field is trimmed and checked; all failures are
    /// reported together in one <see cref="DomainValidationException"/>.
    /// </summary>
    public static Company Create(string? name, string? street, string? houseNumber, string? postalCode, string? city)
    {
        var errors = new ValidationErrors();
        var validName = errors.RequiredText(name, "name", NameMaximumLength);
        var address = Address.Validate(errors, street, houseNumber, postalCode, city);
        errors.ThrowIfAny();

        return new Company(Guid.NewGuid(), validName, address);
    }
}
