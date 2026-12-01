using MediCare.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MediCare.Data.Configurations;

/// <summary>
/// Maps <see cref="NotificationReceipt"/> to the NotificationReceipts table.
/// </summary>
public class NotificationReceiptConfiguration : IEntityTypeConfiguration<NotificationReceipt>
{
    public void Configure(EntityTypeBuilder<NotificationReceipt> builder)
    {
        builder.ToTable("NotificationReceipts");

        builder.Property(receipt => receipt.AppointmentId)
            .IsRequired();

        builder.Property(receipt => receipt.Type)
            .IsRequired();

        builder.Property(receipt => receipt.Channel)
            .IsRequired();

        builder.Property(receipt => receipt.SentAt)
            .IsRequired();

        builder.Property(receipt => receipt.Error)
            .HasMaxLength(1000);

        builder.HasIndex(receipt => new { receipt.AppointmentId, receipt.Type, receipt.Channel });

        builder.HasOne(receipt => receipt.Appointment)
            .WithMany()
            .HasForeignKey(receipt => receipt.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
