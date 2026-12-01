using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace MediCare.Services.Implementations;

/// <summary>
/// Patient profile use cases. Talks to the database only through
/// <see cref="IUnitOfWork"/>; account fields go through UserManager.
/// </summary>
public class ProfileService : IProfileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
    }

    public async Task<ProfileData?> GetProfileAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return null;
        }

        var patient = await _unitOfWork.Patients.GetByUserIdAsync(userId);
        var profile = new PatientProfile(
            user.FullName,
            user.DateOfBirth,
            user.PhoneNumber,
            user.NotificationPreference,
            patient?.Address,
            patient?.Gender);

        if (patient is null)
        {
            return new ProfileData(profile, new(), new(), new());
        }

        var appointments = await _unitOfWork.Appointments.ListForPatientAsync(patient.Id);
        var records = await _unitOfWork.MedicalRecords.ListForPatientAsync(patient.Id);
        var prescriptions = await _unitOfWork.Prescriptions.ListForPatientAsync(patient.Id);

        return new ProfileData(profile, appointments, records, prescriptions);
    }

    public async Task UpdateProfileAsync(string userId, PatientProfile profile)
    {
        if (string.IsNullOrWhiteSpace(profile.FullName))
        {
            throw new ArgumentException("A full name is required.", nameof(profile));
        }

        var user = await _userManager.FindByIdAsync(userId)
            ?? throw new InvalidOperationException("User not found.");

        user.FullName = profile.FullName.Trim();
        user.DateOfBirth = profile.DateOfBirth;
        user.PhoneNumber = profile.Phone;
        user.NotificationPreference = profile.NotificationPreference;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        var patient = await _unitOfWork.Patients.GetByUserIdAsync(userId);
        if (patient is null)
        {
            await _unitOfWork.Patients.AddAsync(new Patient
            {
                UserId = userId,
                Address = profile.Address,
                Gender = profile.Gender
            });
        }
        else
        {
            patient.Address = profile.Address;
            patient.Gender = profile.Gender;
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
