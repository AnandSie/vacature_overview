namespace VacatureOverview.Api.Domain;

public class Company
{
    public const int NameMaxLength = 200;
    public const int AddressMaxLength = 500;

    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Address { get; set; }
    public List<Vacancy> Vacancies { get; set; } = [];
}
