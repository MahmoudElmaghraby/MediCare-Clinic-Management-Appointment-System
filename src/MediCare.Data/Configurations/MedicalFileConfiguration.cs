using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="MedicalFile"/> to the MedicalFiles table.
/// </summary>
public class MedicalFileConfiguration : IEntityTypeConfiguration<MedicalFile>
{
    public void Configure(EntityTypeBuilder<MedicalFile> builder)
    {
        builder.ToTable("MedicalFiles");

        builder.Property(file => file.OriginalFileName)
            .IsRequired()
            .HasMaxLength(260);

        builder.Property(file => file.StoredPath)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(file => file.ContentType)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(file => file.SizeBytes)
            .IsRequired();

        builder.HasOne(file => file.MedicalRecord)
            .WithMany(record => record.Files)
            .HasForeignKey(file => file.MedicalRecordId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
