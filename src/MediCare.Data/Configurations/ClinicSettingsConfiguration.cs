using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="ClinicSettings"/> to the ClinicSettings table.
/// </summary>
public class ClinicSettingsConfiguration : IEntityTypeConfiguration<ClinicSettings>
{
    public void Configure(EntityTypeBuilder<ClinicSettings> builder)
    {
        builder.ToTable("ClinicSettings");

        builder.Property(settings => settings.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(settings => settings.Address)
            .HasMaxLength(500);

        builder.Property(settings => settings.Phone)
            .HasMaxLength(50);

        builder.Property(settings => settings.Email)
            .HasMaxLength(200);

        builder.Property(settings => settings.DefaultSlotLengthMinutes)
            .IsRequired();
    }
}
