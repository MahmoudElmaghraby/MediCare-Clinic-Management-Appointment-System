using Microsoft.AspNetCore.Identity;

namespace MediCare.Data.Entities;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public NotificationPreference NotificationPreference { get; set; } = NotificationPreference.Both;
}
