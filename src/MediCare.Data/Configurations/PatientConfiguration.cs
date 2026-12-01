using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="Patient"/> to the Patients table.
/// </summary>
public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");

        builder.Property(patient => patient.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.HasIndex(patient => patient.UserId)
            .IsUnique();

        builder.Property(patient => patient.Address)
            .HasMaxLength(500);

        builder.Property(patient => patient.Gender)
            .HasMaxLength(20);

        builder.Property(patient => patient.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(patient => patient.User)
            .WithMany()
            .HasForeignKey(patient => patient.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
