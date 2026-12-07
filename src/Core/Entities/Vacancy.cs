using System;
using System.Text.Json.Serialization;

namespace Core.Entities;

public class Vacancy
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public int CompanyId { get; private set; }
    [JsonIgnore]
    public Company? Company { get; private set; }

    private Vacancy() { }

    public Vacancy(string title, string description)
    {
        Title = title;
        Description = description;
    }

    public void AssignToCompany(Company company)
    {
        Company = company;
        CompanyId = company.Id;
    }

    public void Update(string title, string description)
    {
        Title = title;
        Description = description;
    }
}
