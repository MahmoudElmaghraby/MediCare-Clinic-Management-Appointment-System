using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Interfaces;

namespace MediCare.Services.Implementations;

/// <summary>
/// Admin use cases. Talks to the database only through
/// <see cref="IUnitOfWork"/>.
/// </summary>
public class AdminService : IAdminService
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public Task<List<Doctor>> ListDoctorsAsync()
    {
        return _unitOfWork.Doctors.ListAllAsync();
    }

    public async Task ApproveDoctorAsync(int doctorId)
    {
        var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId)
            ?? throw new InvalidOperationException("Doctor not found.");
        doctor.IsApproved = true;
        doctor.IsActive = true;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task RejectDoctorAsync(int doctorId)
    {
        var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId)
            ?? throw new InvalidOperationException("Doctor not found.");
        doctor.IsApproved = false;
        doctor.IsActive = false;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<List<Patient>> ListPatientsAsync(string? search = null)
    {
        var patients = await _unitOfWork.Patients.ListAllAsync();

        if (string.IsNullOrWhiteSpace(search))
        {
            return patients;
        }

        var wanted = search.Trim();
        return patients
            .Where(patient => patient.User is not null
                && (patient.User.FullName.Contains(wanted, StringComparison.OrdinalIgnoreCase)
                    || (patient.User.Email ?? "").Contains(wanted, StringComparison.OrdinalIgnoreCase)))
            .ToList();
    }

    public async Task SetPatientActiveAsync(int patientId, bool isActive)
    {
        var patient = await _unitOfWork.Patients.GetByIdAsync(patientId)
            ?? throw new InvalidOperationException("Patient not found.");
        patient.IsActive = isActive;
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<PagedResult<Appointment>> ListAppointmentsAsync(AdminAppointmentFilter filter)
    {
        var all = await _unitOfWork.Appointments.ListAllAsync();

        if (filter.DoctorId.HasValue)
        {
            all = all.Where(a => a.DoctorId == filter.DoctorId.Value).ToList();
        }

        if (filter.Status.HasValue)
        {
            all = all.Where(a => a.Status == filter.Status.Value).ToList();
        }

        if (filter.FromUtc.HasValue)
        {
            all = all.Where(a => a.StartAt >= filter.FromUtc.Value).ToList();
        }

        if (filter.ToUtc.HasValue)
        {
            all = all.Where(a => a.StartAt < filter.ToUtc.Value).ToList();
        }

        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 100);
        var items = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PagedResult<Appointment>(items, all.Count, page, pageSize);
    }

    public async Task<ClinicSettings> GetClinicSettingsAsync()
    {
        var settings = await _unitOfWork.ClinicSettings.ListAsync();
        if (settings.Count > 0)
        {
            return settings[0];
        }

        var created = new ClinicSettings { Name = "MediCare Clinic", DefaultSlotLengthMinutes = 30 };
        await _unitOfWork.ClinicSettings.AddAsync(created);
        await _unitOfWork.SaveChangesAsync();
        return created;
    }

    public async Task UpdateClinicSettingsAsync(ClinicSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Name))
        {
            throw new ArgumentException("The clinic name is required.", nameof(settings));
        }

        if (settings.DefaultSlotLengthMinutes <= 0)
        {
            throw new ArgumentException("The default slot length must be positive.", nameof(settings));
        }

        var current = await GetClinicSettingsAsync();
        current.Name = settings.Name.Trim();
        current.Address = settings.Address;
        current.DefaultSlotLengthMinutes = settings.DefaultSlotLengthMinutes;
        current.Phone = settings.Phone;
        current.Email = settings.Email;
        await _unitOfWork.SaveChangesAsync();
    }
}
