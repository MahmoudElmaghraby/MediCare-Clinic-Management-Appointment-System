using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="PrescriptionItem"/> to the PrescriptionItems table.
/// </summary>
public class PrescriptionItemConfiguration : IEntityTypeConfiguration<PrescriptionItem>
{
    public void Configure(EntityTypeBuilder<PrescriptionItem> builder)
    {
        builder.ToTable("PrescriptionItems");

        builder.Property(item => item.MedicationName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(item => item.Dosage)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(item => item.Frequency)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(item => item.Duration)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(item => item.Instructions)
            .HasMaxLength(500);

        builder.HasOne(item => item.Prescription)
            .WithMany(prescription => prescription.Items)
            .HasForeignKey(item => item.PrescriptionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
