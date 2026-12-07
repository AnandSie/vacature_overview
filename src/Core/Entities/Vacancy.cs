using System;

namespace Core.Entities;

public class Vacancy
{
    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;

    public int CompanyId { get; private set; }
    public Company Company { get; private set; } = null!;

    private Vacancy() { }

    public Vacancy(string title, string description)
    {
        Title = title;
        Description = description;
    }

}
