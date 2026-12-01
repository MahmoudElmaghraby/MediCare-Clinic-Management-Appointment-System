using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="MedicalRecord"/> to the MedicalRecords table.
/// </summary>
public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        builder.ToTable("MedicalRecords");

        builder.Property(record => record.AppointmentId)
            .IsRequired();

        builder.HasIndex(record => record.AppointmentId)
            .IsUnique();

        builder.Property(record => record.Diagnosis)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(record => record.Symptoms)
            .HasMaxLength(2000);

        builder.Property(record => record.Treatment)
            .HasMaxLength(2000);

        builder.Property(record => record.Notes)
            .HasMaxLength(2000);

        builder.HasOne(record => record.Appointment)
            .WithOne(appointment => appointment.MedicalRecord)
            .HasForeignKey<MedicalRecord>(record => record.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(record => record.Doctor)
            .WithMany()
            .HasForeignKey(record => record.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(record => record.Patient)
            .WithMany(patient => patient.MedicalRecords)
            .HasForeignKey(record => record.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
