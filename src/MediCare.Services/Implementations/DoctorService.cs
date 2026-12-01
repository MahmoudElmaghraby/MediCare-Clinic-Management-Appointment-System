using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Interfaces;

namespace MediCare.Services.Implementations;

/// <summary>
/// Doctor listing. Talks to the database only through <see cref="IUnitOfWork"/>.
/// </summary>
public class DoctorService : IDoctorService
{
    private readonly IUnitOfWork _unitOfWork;

    public DoctorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<Doctor>> ListApprovedAsync(
        int? specializationId = null,
        string? location = null,
        DayOfWeek? availabilityDay = null)
    {
        var doctors = await _unitOfWork.Doctors.ListApprovedAsync();

        if (specializationId.HasValue)
        {
            doctors = doctors
                .Where(doctor => doctor.SpecializationId == specializationId.Value)
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(location))
        {
            var wanted = location.Trim();
            doctors = doctors
                .Where(doctor => doctor.Location is not null
                    && doctor.Location.Contains(wanted, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (availabilityDay.HasValue)
        {
            var scheduled = await _unitOfWork.Schedules.FindAsync(
                schedule => schedule.DayOfWeek == availabilityDay.Value);
            var doctorIds = scheduled.Select(schedule => schedule.DoctorId).ToHashSet();
            doctors = doctors
                .Where(doctor => doctorIds.Contains(doctor.Id))
                .ToList();
        }

        return doctors;
    }

    public async Task<Doctor?> GetApprovedByIdAsync(int id)
    {
        var doctor = await _unitOfWork.Doctors.GetByIdAsync(id);
        if (doctor is null || !doctor.IsApproved || !doctor.IsActive)
        {
            return null;
        }

        return doctor;
    }

    public Task<Doctor?> GetByUserIdAsync(string userId)
    {
        return _unitOfWork.Doctors.GetByUserIdAsync(userId);
    }
}
