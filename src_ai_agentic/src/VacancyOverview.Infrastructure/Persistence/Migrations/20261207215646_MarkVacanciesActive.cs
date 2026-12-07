using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VacancyOverview.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MarkVacanciesActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "Vacancies",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            // Existing data follows the Active Vacancy rule: a Vacancy linked to a Company was a
            // current opening and stays public, an unlinked one cannot be active.
            migrationBuilder.Sql("UPDATE Vacancies SET IsActive = 1 WHERE CompanyId IS NOT NULL;");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "Vacancies");
        }
    }
}
