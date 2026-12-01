using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="Doctor"/> to the Doctors table.
/// </summary>
public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctors");

        builder.Property(doctor => doctor.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.HasIndex(doctor => doctor.UserId)
            .IsUnique();

        builder.Property(doctor => doctor.Bio)
            .HasMaxLength(1000);

        builder.Property(doctor => doctor.Location)
            .HasMaxLength(200);

        builder.Property(doctor => doctor.PhotoPath)
            .HasMaxLength(500);

        builder.Property(doctor => doctor.ConsultationFee)
            .HasColumnType("decimal(18,2)");

        builder.Property(doctor => doctor.IsApproved)
            .HasDefaultValue(false);

        builder.Property(doctor => doctor.IsActive)
            .HasDefaultValue(true);

        builder.HasOne(doctor => doctor.User)
            .WithMany()
            .HasForeignKey(doctor => doctor.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(doctor => doctor.Specialization)
            .WithMany()
            .HasForeignKey(doctor => doctor.SpecializationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
