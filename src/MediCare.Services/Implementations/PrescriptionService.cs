using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Interfaces;

namespace MediCare.Services.Implementations;

/// <summary>
/// Prescription use cases. Talks to the database only through
/// <see cref="IUnitOfWork"/>.
/// </summary>
public class PrescriptionService : IPrescriptionService
{
    private readonly IUnitOfWork _unitOfWork;

    public PrescriptionService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Prescription> CreateAsync(
        string doctorUserId,
        int appointmentId,
        string? notes,
        List<PrescriptionItemInput> items)
    {
        if (items is null || items.Count == 0)
        {
            throw new ArgumentException("A prescription needs at least one medication.", nameof(items));
        }

        foreach (var item in items)
        {
            if (string.IsNullOrWhiteSpace(item.MedicationName)
                || string.IsNullOrWhiteSpace(item.Dosage)
                || string.IsNullOrWhiteSpace(item.Frequency)
                || string.IsNullOrWhiteSpace(item.Duration))
            {
                throw new ArgumentException("Every medication needs a name, dosage, frequency, and duration.");
            }
        }

        var doctor = await _unitOfWork.Doctors.GetByUserIdAsync(doctorUserId)
            ?? throw new UnauthorizedAccessException("Doctor profile not found.");
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId)
            ?? throw new InvalidOperationException("Appointment not found.");
        if (appointment.DoctorId != doctor.Id)
        {
            throw new UnauthorizedAccessException("Only the treating doctor can issue this prescription.");
        }

        if (appointment.Status != AppointmentStatus.Confirmed
            && appointment.Status != AppointmentStatus.Completed)
        {
            throw new InvalidOperationException(
                "A prescription can only be issued for a confirmed or completed visit.");
        }

        var existing = await _unitOfWork.Prescriptions.GetByAppointmentIdAsync(appointmentId);
        if (existing is not null)
        {
            throw new InvalidOperationException("This appointment already has a prescription.");
        }

        var prescription = new Prescription
        {
            AppointmentId = appointmentId,
            PatientId = appointment.PatientId,
            DoctorId = appointment.DoctorId,
            Notes = notes,
            IssuedAt = DateTime.UtcNow
        };

        await _unitOfWork.Prescriptions.AddAsync(prescription);
        await _unitOfWork.SaveChangesAsync();

        foreach (var item in items)
        {
            await _unitOfWork.PrescriptionItems.AddAsync(new PrescriptionItem
            {
                PrescriptionId = prescription.Id,
                MedicationName = item.MedicationName.Trim(),
                Dosage = item.Dosage.Trim(),
                Frequency = item.Frequency.Trim(),
                Duration = item.Duration.Trim(),
                Instructions = item.Instructions
            });
        }

        await _unitOfWork.SaveChangesAsync();
        return prescription;
    }

    public Task<Prescription?> GetByAppointmentIdAsync(int appointmentId)
    {
        return _unitOfWork.Prescriptions.GetByAppointmentIdAsync(appointmentId);
    }

    public Task<Prescription?> GetByIdAsync(int prescriptionId)
    {
        return _unitOfWork.Prescriptions.GetWithItemsAsync(prescriptionId);
    }

    public async Task<List<Prescription>> ListForPatientUserAsync(string patientUserId)
    {
        var patient = await _unitOfWork.Patients.GetByUserIdAsync(patientUserId);
        if (patient is null)
        {
            return new List<Prescription>();
        }

        return await _unitOfWork.Prescriptions.ListForPatientAsync(patient.Id);
    }

    public async Task<Prescription?> GetForPatientAsync(int prescriptionId, string patientUserId)
    {
        var patient = await _unitOfWork.Patients.GetByUserIdAsync(patientUserId);
        if (patient is null)
        {
            return null;
        }

        var prescription = await _unitOfWork.Prescriptions.GetByIdAsync(prescriptionId);
        if (prescription is null || prescription.PatientId != patient.Id)
        {
            return null;
        }

        return prescription;
    }
}
