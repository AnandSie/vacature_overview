namespace VacancyOverview.Api.Tests.Migrations;

public sealed class MarkVacanciesActiveTests : IDisposable
{
    private readonly MigrationDatabase _database = new();

    public void Dispose() => _database.Dispose();

    [Fact]
    public void Existing_linked_vacancies_become_active_and_unlinked_ones_inactive()
    {
        _database.MigrateTo("LinkVacanciesToCompanies");
        _database.Execute("""
            INSERT INTO Companies (Id, Name, Street, HouseNumber, PostalCode, City)
                VALUES ('11111111-1111-1111-1111-111111111111', 'Acme', 'Coolsingel', '40', '3011 AD', 'Rotterdam');
            INSERT INTO Vacancies (Id, Title, Description, CompanyId)
                VALUES ('22222222-2222-2222-2222-222222222222', 'Linked', 'Has a Company.', '11111111-1111-1111-1111-111111111111'),
                       ('33333333-3333-3333-3333-333333333333', 'Unlinked', 'Has no Company.', NULL);
            """);

        _database.MigrateToLatest();

        Assert.Equal(1L, IsActiveOf("Linked"));
        Assert.Equal(0L, IsActiveOf("Unlinked"));
    }

    private object? IsActiveOf(string title) =>
        _database.Scalar($"SELECT IsActive FROM Vacancies WHERE Title = '{title}'");
}
