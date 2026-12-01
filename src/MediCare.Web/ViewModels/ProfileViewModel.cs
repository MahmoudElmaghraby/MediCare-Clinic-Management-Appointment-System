using System.ComponentModel.DataAnnotations;

using MediCare.Data.Entities;
using MediCare.Services.Interfaces;

namespace MediCare.Web.ViewModels;

public class ProfileViewModel
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    [Display(Name = "Full name")]
    public string FullName { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateTime? DateOfBirth { get; set; }

    [Phone]
    public string? Phone { get; set; }

    [Display(Name = "Notification preference")]
    public NotificationPreference NotificationPreference { get; set; } = NotificationPreference.Both;

    public string? Address { get; set; }

    public string? Gender { get; set; }

    public static ProfileViewModel FromProfile(PatientProfile profile)
    {
        return new ProfileViewModel
        {
            FullName = profile.FullName,
            DateOfBirth = profile.DateOfBirth,
            Phone = profile.Phone,
            NotificationPreference = profile.NotificationPreference,
            Address = profile.Address,
            Gender = profile.Gender
        };
    }

    public PatientProfile ToProfile()
    {
        return new PatientProfile(FullName, DateOfBirth, Phone, NotificationPreference, Address, Gender);
    }
}
