using VacancyOverview.Domain.Companies;
using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Domain.Tests;

/// <summary>
/// Valid Companies and Vacancies. A test passes only the fields it is about and every other field gets a valid
/// value, so a new required field is added here once instead of in every test.
/// </summary>
internal static class Valid
{
    public static Company Company(
        string? name = "Acme",
        string? street = "Coolsingel",
        string? houseNumber = "40",
        string? postalCode = "3011 AD",
        string? city = "Rotterdam") =>
        global::VacancyOverview.Domain.Companies.Company.Create(name, street, houseNumber, postalCode, city);

    /// <summary>Replaces the Company's fields; every field not passed gets the same valid value as <see cref="Company"/>.</summary>
    public static void UpdateWith(
        this Company company,
        string? name = "Acme",
        string? street = "Coolsingel",
        string? houseNumber = "40",
        string? postalCode = "3011 AD",
        string? city = "Rotterdam") =>
        company.Update(name, street, houseNumber, postalCode, city);

    public static Vacancy Vacancy(
        string? title = "Backend developer",
        string? description = "Builds the API.",
        Guid? companyId = null,
        bool? isActive = false) =>
        global::VacancyOverview.Domain.Vacancies.Vacancy.Create(title, description, companyId, isActive);

    /// <summary>A Vacancy as a Visitor creates it; by default linked to an arbitrary Company id.</summary>
    public static Vacancy VisitorVacancy(
        string? title = "Backend developer",
        string? description = "Builds the API.",
        Guid? companyId = null) =>
        global::VacancyOverview.Domain.Vacancies.Vacancy.CreateForVisitor(
            title, description, companyId ?? Guid.Parse("6f1c2a4e-0000-4000-8000-0000000000ff"));

    /// <summary>A Vacancy as a Visitor submits it without choosing a Company; every other field gets a valid value.</summary>
    public static Vacancy VisitorVacancyWithoutCompany(
        string? title = "Backend developer",
        string? description = "Builds the API.") =>
        global::VacancyOverview.Domain.Vacancies.Vacancy.CreateForVisitor(title, description, companyId: null);

    /// <summary>Replaces the Vacancy's fields; every field not passed gets the same valid value as <see cref="Vacancy"/>.</summary>
    public static void UpdateWith(
        this Vacancy vacancy,
        string? title = "Backend developer",
        string? description = "Builds the API.",
        Guid? companyId = null,
        bool? isActive = false) =>
        vacancy.Update(title, description, companyId, isActive);
}
