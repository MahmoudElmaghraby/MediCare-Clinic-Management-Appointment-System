using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="DoctorSchedule"/> to the DoctorSchedules table.
/// </summary>
public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        builder.ToTable("DoctorSchedules");

        builder.Property(schedule => schedule.DayOfWeek)
            .IsRequired();

        builder.Property(schedule => schedule.StartTime)
            .IsRequired();

        builder.Property(schedule => schedule.EndTime)
            .IsRequired();

        builder.Property(schedule => schedule.SlotDurationMinutes)
            .IsRequired();

        builder.HasIndex(schedule => new { schedule.DoctorId, schedule.DayOfWeek });

        builder.ToTable(table => table.HasCheckConstraint(
            "CK_DoctorSchedule_EndAfterStart", "[EndTime] > [StartTime]"));

        builder.HasOne(schedule => schedule.Doctor)
            .WithMany(doctor => doctor.Schedules)
            .HasForeignKey(schedule => schedule.DoctorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
