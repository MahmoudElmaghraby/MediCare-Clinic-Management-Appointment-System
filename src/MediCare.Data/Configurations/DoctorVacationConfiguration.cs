using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="DoctorVacation"/> to the DoctorVacations table.
/// </summary>
public class DoctorVacationConfiguration : IEntityTypeConfiguration<DoctorVacation>
{
    public void Configure(EntityTypeBuilder<DoctorVacation> builder)
    {
        builder.ToTable("DoctorVacations");

        builder.Property(vacation => vacation.StartDate)
            .IsRequired();

        builder.Property(vacation => vacation.EndDate)
            .IsRequired();

        builder.Property(vacation => vacation.Reason)
            .HasMaxLength(500);

        builder.HasIndex(vacation => new { vacation.DoctorId, vacation.StartDate });

        builder.ToTable(table => table.HasCheckConstraint(
            "CK_DoctorVacation_EndOnOrAfterStart", "[EndDate] >= [StartDate]"));

        builder.HasOne(vacation => vacation.Doctor)
            .WithMany(doctor => doctor.Vacations)
            .HasForeignKey(vacation => vacation.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
