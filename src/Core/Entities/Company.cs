using System;

namespace Core.Entities;

public class Company
{
    private readonly List<Vacancy> _vacancies = [];

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public IReadOnlyCollection<Vacancy> Vacancies => _vacancies;

    private Company() { }

    public Company(string name, string address)
    {
        Name = name;
        Address = address;
    }

    public void Update(string name, string address)
    {
        Name = name;
        Address = address;
    }
}
