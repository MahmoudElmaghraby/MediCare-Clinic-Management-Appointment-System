using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="Appointment"/> to the Appointments table. The filtered
/// unique index is the database half of double-booking prevention: two
/// non-cancelled appointments for the same doctor cannot share a start
/// time. The service overlap check is the other half.
/// </summary>
public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.Property(appointment => appointment.StartAt)
            .IsRequired();

        builder.Property(appointment => appointment.EndAt)
            .IsRequired();

        builder.Property(appointment => appointment.Status)
            .IsRequired();

        builder.Property(appointment => appointment.Notes)
            .HasMaxLength(1000);

        builder.Property(appointment => appointment.CancellationReason)
            .HasMaxLength(500);

        builder.Property(appointment => appointment.CashFee)
            .HasColumnType("decimal(18,2)");

        builder.HasIndex(appointment => new { appointment.DoctorId, appointment.StartAt })
            .IsUnique()
            .HasFilter("[Status] <> 3");

        builder.HasIndex(appointment => new { appointment.PatientId, appointment.StartAt });

        builder.HasOne(appointment => appointment.Doctor)
            .WithMany(doctor => doctor.Appointments)
            .HasForeignKey(appointment => appointment.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(appointment => appointment.Patient)
            .WithMany(patient => patient.Appointments)
            .HasForeignKey(appointment => appointment.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
