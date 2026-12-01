using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="Prescription"/> to the Prescriptions table.
/// </summary>
public class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.ToTable("Prescriptions");

        builder.Property(prescription => prescription.AppointmentId)
            .IsRequired();

        builder.HasIndex(prescription => prescription.AppointmentId)
            .IsUnique();

        builder.Property(prescription => prescription.IssuedAt)
            .IsRequired();

        builder.Property(prescription => prescription.Notes)
            .HasMaxLength(1000);

        builder.HasOne(prescription => prescription.Appointment)
            .WithOne(appointment => appointment.Prescription)
            .HasForeignKey<Prescription>(prescription => prescription.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(prescription => prescription.Doctor)
            .WithMany()
            .HasForeignKey(prescription => prescription.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(prescription => prescription.Patient)
            .WithMany(patient => patient.Prescriptions)
            .HasForeignKey(prescription => prescription.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
