using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VacancyOverview.Domain.Companies;
using VacancyOverview.Domain.Vacancies;

namespace VacancyOverview.Infrastructure.Persistence;

internal sealed class VacancyConfiguration : IEntityTypeConfiguration<Vacancy>
{
    public void Configure(EntityTypeBuilder<Vacancy> builder)
    {
        builder.ToTable("Vacancies");
        builder.HasKey(vacancy => vacancy.Id);
        builder.Property(vacancy => vacancy.Id).ValueGeneratedNever();
        builder.Property(vacancy => vacancy.Title).IsRequired();
        builder.Property(vacancy => vacancy.Description).IsRequired();

        // Vacancy refers to its Company by id only, without a navigation. The database deletes
        // the Vacancies linked to a Company when that Company is deleted.
        builder.HasOne<Company>()
            .WithMany()
            .HasForeignKey(vacancy => vacancy.CompanyId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
