using Microsoft.EntityFrameworkCore;
using VacatureOverview.Api.Domain;

namespace VacatureOverview.Api.Data;

public class VacatureDbContext(DbContextOptions<VacatureDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Vacancy> Vacancies => Set<Vacancy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>(company =>
        {
            company.Property(c => c.Name).IsRequired().HasMaxLength(Company.NameMaxLength);
            company.Property(c => c.Address).IsRequired().HasMaxLength(Company.AddressMaxLength);
            company.HasMany(c => c.Vacancies)
                .WithOne(v => v.Company)
                .HasForeignKey(v => v.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Vacancy>(vacancy =>
        {
            vacancy.Property(v => v.Title).IsRequired().HasMaxLength(Vacancy.TitleMaxLength);
            vacancy.Property(v => v.Description).HasMaxLength(Vacancy.DescriptionMaxLength);
            vacancy.HasIndex(v => new { v.CompanyId, v.IsActive });
        });
    }
}
