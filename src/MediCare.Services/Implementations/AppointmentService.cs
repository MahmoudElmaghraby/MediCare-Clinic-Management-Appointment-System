using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Factories;
using MediCare.Services.Interfaces;

namespace MediCare.Services.Implementations;

/// <summary>
/// Appointment use cases. Talks to the database only through
/// <see cref="IUnitOfWork"/>. Double booking is prevented twice: the
/// overlap check here, and the filtered unique index on
/// (DoctorId, StartAt) for non-cancelled appointments. Booking runs in a
/// serializable transaction on SQL Server so two simultaneous posts cannot
/// both pass the check; on the InMemory provider the check still runs.
/// </summary>
public class AppointmentService : IAppointmentService
{
    private const int CancelWindowHours = 2;
    private const int DefaultSlotMinutes = 30;

    private readonly IUnitOfWork _unitOfWork;
    private readonly AppointmentFactory _factory;
    private readonly INotificationService? _notifications;

    public AppointmentService(
        IUnitOfWork unitOfWork,
        AppointmentFactory factory,
        INotificationService? notifications = null)
    {
        _unitOfWork = unitOfWork;
        _factory = factory;
        _notifications = notifications;
    }

    public async Task<Appointment> BookAsync(
        string patientUserId,
        int doctorId,
        DateTime startAtUtc,
        string? notes = null)
    {
        var patient = await _unitOfWork.Patients.GetByUserIdAsync(patientUserId)
            ?? throw new InvalidOperationException("Patient profile not found.");
        var doctor = await GetApprovedDoctorAsync(doctorId);

        var appointment = await _unitOfWork.ExecuteInSerializableTransactionAsync(async () =>
        {
            var slotMinutes = await ValidateSlotAsync(doctor, startAtUtc, excludeAppointmentId: null);
            var created = _factory.Create(doctor.Id, patient.Id, startAtUtc, slotMinutes, notes);
            await _unitOfWork.Appointments.AddAsync(created);
            await _unitOfWork.SaveChangesAsync();
            return created;
        });

        if (_notifications is not null)
        {
            var patientName = patient.User?.FullName ?? "A patient";
            await _notifications.NotifyAsync(
                appointment.Id,
                NotificationType.Booking,
                doctor.UserId,
                $"New appointment request from {patientName} on {CairoTime.ToCairo(startAtUtc):yyyy-MM-dd HH:mm}.");
        }

        return appointment;
    }

    public async Task CancelAsync(int appointmentId, string userId, string? reason = null, bool isAdmin = false)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId)
            ?? throw new InvalidOperationException("Appointment not found.");

        if (!isAdmin)
        {
            var patient = await _unitOfWork.Patients.GetByUserIdAsync(userId)
                ?? throw new UnauthorizedAccessException("Only the owning patient can cancel this appointment.");
            if (appointment.PatientId != patient.Id)
            {
                throw new UnauthorizedAccessException("Only the owning patient can cancel this appointment.");
            }
        }

        EnsureCancellable(appointment);

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancelledAt = DateTime.UtcNow;
        appointment.CancellationReason = reason;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();

        if (_notifications is not null)
        {
            var doctor = await _unitOfWork.Doctors.GetByIdAsync(appointment.DoctorId);
            if (doctor is not null)
            {
                await _notifications.NotifyAsync(
                    appointment.Id,
                    NotificationType.Cancellation,
                    doctor.UserId,
                    $"An appointment on {CairoTime.ToCairo(appointment.StartAt):yyyy-MM-dd HH:mm} was cancelled.");
            }
        }
    }

    public async Task RescheduleAsync(int appointmentId, string userId, DateTime newStartAtUtc)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId)
            ?? throw new InvalidOperationException("Appointment not found.");

        var patient = await _unitOfWork.Patients.GetByUserIdAsync(userId)
            ?? throw new UnauthorizedAccessException("Only the owning patient can reschedule this appointment.");
        if (appointment.PatientId != patient.Id)
        {
            throw new UnauthorizedAccessException("Only the owning patient can reschedule this appointment.");
        }

        EnsureCancellable(appointment);
        var doctor = await GetApprovedDoctorAsync(appointment.DoctorId);

        await _unitOfWork.ExecuteInSerializableTransactionAsync(async () =>
        {
            var slotMinutes = await ValidateSlotAsync(doctor, newStartAtUtc, appointment.Id);
            appointment.StartAt = newStartAtUtc;
            appointment.EndAt = newStartAtUtc.AddMinutes(slotMinutes);
            appointment.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();
            return 0;
        });

        if (_notifications is not null)
        {
            await _notifications.NotifyAsync(
                appointment.Id,
                NotificationType.Cancellation,
                doctor.UserId,
                $"An appointment was rescheduled to {CairoTime.ToCairo(newStartAtUtc):yyyy-MM-dd HH:mm}.");
        }
    }

    public async Task ConfirmAsync(int appointmentId, string doctorUserId)
    {
        var appointment = await GetOwnedAppointmentAsync(appointmentId, doctorUserId);

        if (appointment.Status != AppointmentStatus.Pending)
        {
            throw new InvalidOperationException("Only a pending appointment can be confirmed.");
        }

        appointment.Status = AppointmentStatus.Confirmed;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
        await NotifyPatientAsync(appointment, NotificationType.Confirmation,
            $"Your appointment on {CairoTime.ToCairo(appointment.StartAt):yyyy-MM-dd HH:mm} was confirmed.");
    }

    public async Task RejectAsync(int appointmentId, string doctorUserId, string? reason = null)
    {
        var appointment = await GetOwnedAppointmentAsync(appointmentId, doctorUserId);

        if (appointment.Status != AppointmentStatus.Pending)
        {
            throw new InvalidOperationException("Only a pending appointment can be rejected.");
        }

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancelledAt = DateTime.UtcNow;
        appointment.CancellationReason = reason;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync();
        await NotifyPatientAsync(appointment, NotificationType.Rejection,
            $"Your appointment on {CairoTime.ToCairo(appointment.StartAt):yyyy-MM-dd HH:mm} was rejected.");
    }

    public Task<List<Appointment>> ListForDoctorAsync(int doctorId)
    {
        return _unitOfWork.Appointments.ListForDoctorAsync(doctorId);
    }

    public Task<List<Appointment>> ListForPatientAsync(int patientId)
    {
        return _unitOfWork.Appointments.ListForPatientAsync(patientId);
    }

    public async Task<List<Appointment>> ListForPatientUserAsync(string patientUserId)
    {
        var patient = await _unitOfWork.Patients.GetByUserIdAsync(patientUserId);
        if (patient is null)
        {
            return new List<Appointment>();
        }

        return await _unitOfWork.Appointments.ListForPatientAsync(patient.Id);
    }

    public async Task<bool> IsDoctorAvailable(int doctorId, DateTime startAtUtc, int? slotDurationMinutes = null)
    {
        var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId);
        if (doctor is null || !doctor.IsApproved || !doctor.IsActive)
        {
            return false;
        }

        try
        {
            var minutes = slotDurationMinutes ?? await SlotMinutesForAsync(doctor, startAtUtc);
            var overlapping = await _unitOfWork.Appointments.FindOverlappingAsync(
                doctorId, startAtUtc, startAtUtc.AddMinutes(minutes));
            return overlapping.Count == 0;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
    }

    public async Task<List<TimeSlot>> GetAvailableSlotsAsync(int doctorId, DateTime fromUtc, DateTime toUtc)
    {
        var slots = new List<TimeSlot>();

        if (toUtc <= fromUtc || (toUtc - fromUtc).TotalDays > 31)
        {
            return slots;
        }

        var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId);
        if (doctor is null || !doctor.IsApproved || !doctor.IsActive)
        {
            return slots;
        }

        var fromCairo = CairoTime.ToCairo(fromUtc).Date;
        var toCairo = CairoTime.ToCairo(toUtc).Date;
        var booked = (await _unitOfWork.Appointments.ListForDoctorAsync(doctorId))
            .Where(a => a.Status != AppointmentStatus.Cancelled
                && a.StartAt < toUtc && a.EndAt > fromUtc)
            .ToList();

        for (var date = fromCairo; date <= toCairo; date = date.AddDays(1))
        {
            if (await _unitOfWork.Vacations.IsOnVacationAsync(doctorId, DateOnly.FromDateTime(date)))
            {
                continue;
            }

            var entries = await _unitOfWork.Schedules.GetForDayAsync(doctorId, date.DayOfWeek);
            foreach (var entry in entries)
            {
                var slotStart = entry.StartTime;
                while (slotStart.AddMinutes(entry.SlotDurationMinutes) <= entry.EndTime)
                {
                    var localStart = date.Add(slotStart.ToTimeSpan());
                    var startUtc = CairoTime.ToUtc(localStart);
                    var endUtc = startUtc.AddMinutes(entry.SlotDurationMinutes);

                    if (startUtc >= fromUtc && startUtc < toUtc && startUtc > DateTime.UtcNow
                        && !booked.Any(a => a.StartAt < endUtc && a.EndAt > startUtc))
                    {
                        slots.Add(new TimeSlot(startUtc, endUtc));
                    }

                    slotStart = slotStart.AddMinutes(entry.SlotDurationMinutes);
                }
            }
        }

        return slots;
    }

    private async Task<Doctor> GetApprovedDoctorAsync(int doctorId)
    {
        var doctor = await _unitOfWork.Doctors.GetByIdAsync(doctorId);
        if (doctor is null || !doctor.IsApproved || !doctor.IsActive)
        {
            throw new InvalidOperationException("The doctor is not available for booking.");
        }

        return doctor;
    }

    private async Task<Appointment> GetOwnedAppointmentAsync(int appointmentId, string doctorUserId)
    {
        var doctor = await _unitOfWork.Doctors.GetByUserIdAsync(doctorUserId)
            ?? throw new UnauthorizedAccessException("Doctor profile not found.");
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId)
            ?? throw new InvalidOperationException("Appointment not found.");
        if (appointment.DoctorId != doctor.Id)
        {
            throw new UnauthorizedAccessException("Only the owning doctor can change this appointment.");
        }

        return appointment;
    }

    private static void EnsureCancellable(Appointment appointment)
    {
        if (appointment.Status != AppointmentStatus.Pending
            && appointment.Status != AppointmentStatus.Confirmed)
        {
            throw new InvalidOperationException("Only a pending or confirmed appointment can be changed.");
        }

        if (appointment.StartAt - DateTime.UtcNow < TimeSpan.FromHours(CancelWindowHours))
        {
            throw new InvalidOperationException(
                "Appointments can only be cancelled or rescheduled at least 2 hours before the start time.");
        }
    }

    private async Task<int> SlotMinutesForAsync(Doctor doctor, DateTime startAtUtc)
    {
        var localStart = CairoTime.ToCairo(startAtUtc);
        var entries = await _unitOfWork.Schedules.GetForDayAsync(doctor.Id, localStart.DayOfWeek);
        var start = TimeOnly.FromDateTime(localStart);
        var entry = entries.FirstOrDefault(e =>
            e.StartTime <= start && e.EndTime >= start.AddMinutes(e.SlotDurationMinutes));
        return entry?.SlotDurationMinutes ?? DefaultSlotMinutes;
    }

    /// <summary>
    /// Checks future start, vacation, working hours, and overlap. Returns
    /// the slot length that applies, from the matching schedule entry.
    /// </summary>
    private async Task<int> ValidateSlotAsync(Doctor doctor, DateTime startAtUtc, int? excludeAppointmentId)
    {
        if (startAtUtc <= DateTime.UtcNow)
        {
            throw new InvalidOperationException("The slot must be in the future.");
        }

        var localStart = CairoTime.ToCairo(startAtUtc);
        var localDate = DateOnly.FromDateTime(localStart);

        if (await _unitOfWork.Vacations.IsOnVacationAsync(doctor.Id, localDate))
        {
            throw new InvalidOperationException("The doctor is on vacation on that day.");
        }

        var entries = await _unitOfWork.Schedules.GetForDayAsync(doctor.Id, localStart.DayOfWeek);
        var start = TimeOnly.FromDateTime(localStart);
        var entry = entries.FirstOrDefault(e =>
            e.StartTime <= start && e.EndTime >= start.AddMinutes(e.SlotDurationMinutes));
        if (entry is null)
        {
            throw new InvalidOperationException("The slot is outside the doctor's working hours.");
        }

        var endAtUtc = startAtUtc.AddMinutes(entry.SlotDurationMinutes);
        var overlapping = await _unitOfWork.Appointments.FindOverlappingAsync(doctor.Id, startAtUtc, endAtUtc);
        if (overlapping.Any(a => a.Id != excludeAppointmentId))
        {
            throw new InvalidOperationException("That slot is already booked.");
        }

        return entry.SlotDurationMinutes;
    }

    private async Task NotifyPatientAsync(Appointment appointment, NotificationType type, string message)
    {
        if (_notifications is null)
        {
            return;
        }

        var patient = await _unitOfWork.Patients.GetByIdAsync(appointment.PatientId);
        if (patient is not null)
        {
            await _notifications.NotifyAsync(appointment.Id, type, patient.UserId, message);
        }
    }
}
