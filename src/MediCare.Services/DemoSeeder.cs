using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace MediCare.Services;

/// <summary>
/// Demo data so a fresh checkout looks live: approved doctors with
/// working hours, patients, and a mix of upcoming / past appointments.
/// Development only, idempotent (skips users that already exist), and
/// never runs in Production. All demo accounts use the same password,
/// documented in docs/setup-guide.md.
/// </summary>
public static class DemoSeeder
{
    public const string DemoPassword = "Demo123!";

    private static readonly (string FullName, string Email, string Specialization, string Bio, string Location, decimal Fee)[] Doctors =
    [
        ("Dr. Ahmed Hassan", "doctor.ahmed@medicare.local", "Cardiology", "Consultant cardiologist, 12 years of experience in heart disease and hypertension.", "Nasr City, Cairo", 400),
        ("Dr. Sara Mohamed", "doctor.sara@medicare.local", "Dermatology", "Dermatologist specialised in acne, eczema and skin care.", "Maadi, Cairo", 350),
        ("Dr. Omar Khaled", "doctor.omar@medicare.local", "Pediatrics", "Pediatrician caring for newborns and children up to 14 years.", "Dokki, Giza", 300),
        ("Dr. Mona Ali", "doctor.mona@medicare.local", "General Medicine", "General practitioner for check-ups, diabetes and follow-up care.", "Heliopolis, Cairo", 250),
        ("Dr. Karim Adel", "doctor.karim@medicare.local", "Orthopedics", "Orthopedic surgeon for fractures, joints and sports injuries.", "Smouha, Alexandria", 450),
        ("Dr. Laila Ibrahim", "doctor.laila@medicare.local", "Neurology", "Neurologist for headaches, epilepsy and movement disorders.", "Zamalek, Cairo", 500),
    ];

    private const string PendingDoctorEmail = "doctor.youssef@medicare.local";

    private static readonly (string FullName, string Email, string Gender, string Address, int AgeYears)[] Patients =
    [
        ("Mostafa Ahmed", "patient.mostafa@medicare.local", "Male", "Nasr City, Cairo", 34),
        ("Nour Hassan", "patient.nour@medicare.local", "Female", "Maadi, Cairo", 28),
        ("Karim Mohamed", "patient.karim@medicare.local", "Male", "Dokki, Giza", 41),
        ("Salma Ali", "patient.salma@medicare.local", "Female", "Heliopolis, Cairo", 25),
        ("Omar Youssef", "patient.omar@medicare.local", "Male", "Zamalek, Cairo", 52),
        ("Habiba Mahmoud", "patient.habiba@medicare.local", "Female", "6th of October City, Giza", 31),
        ("Ahmed Samir", "patient.ahmed@medicare.local", "Male", "Smouha, Alexandria", 45),
        ("Mariam Khaled", "patient.mariam@medicare.local", "Female", "Nasr City, Cairo", 29),
    ];

    public static async Task SeedDemoDataAsync(IServiceProvider services, bool isDevelopment, bool demoInProduction = false)
    {
        // Demo data is Development-only by default. On a hosted demo it
        // can be enabled explicitly with Seed:DemoData=true in app settings.
        if (!isDevelopment && !demoInProduction)
        {
            return;
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var unitOfWork = services.GetRequiredService<IUnitOfWork>();

        var specializations = await unitOfWork.Specializations.ListAsync();
        var specByName = specializations.ToDictionary(s => s.Name, s => s.Id);

        var doctors = new List<Doctor>();
        foreach (var (fullName, email, specialization, bio, location, fee) in Doctors)
        {
            var doctor = await EnsureDoctorAsync(userManager, unitOfWork, fullName, email, "Doctor",
                specByName.GetValueOrDefault(specialization), bio, location, fee, isApproved: true);
            if (doctor is not null)
            {
                doctors.Add(doctor);
            }
        }

        // One doctor still waiting for admin approval, so the Admin
        // approve flow has something to show on a fresh database.
        await EnsureDoctorAsync(userManager, unitOfWork, "Dr. Youssef Samy", PendingDoctorEmail, "Doctor",
            specByName.GetValueOrDefault("Cardiology"), "Cardiologist, recently registered.", "New Cairo, Cairo", 380, isApproved: false);

        var patients = new List<Patient>();
        foreach (var (fullName, email, gender, address, ageYears) in Patients)
        {
            var patient = await EnsurePatientAsync(userManager, unitOfWork, fullName, email, gender, address, ageYears);
            if (patient is not null)
            {
                patients.Add(patient);
            }
        }

        await unitOfWork.SaveChangesAsync();

        // Working hours for every approved doctor: Sunday to Thursday,
        // 09:00 to 17:00 Cairo time, 30 minute slots.
        foreach (var doctor in doctors)
        {
            var existing = await unitOfWork.Schedules.ListForDoctorAsync(doctor.Id);
            if (existing.Count == 0)
            {
                foreach (var day in new[] { DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday })
                {
                    await unitOfWork.Schedules.AddAsync(new DoctorSchedule
                    {
                        DoctorId = doctor.Id,
                        DayOfWeek = day,
                        StartTime = new TimeOnly(9, 0),
                        EndTime = new TimeOnly(17, 0),
                        SlotDurationMinutes = 30
                    });
                }
            }
        }

        await unitOfWork.SaveChangesAsync();

        // Sample appointments, relative to today in Cairo time.
        var existingAppointments = await unitOfWork.Appointments.ListAllAsync();
        if (existingAppointments.Count == 0 && doctors.Count >= 6 && patients.Count >= 8)
        {
            var todayCairo = CairoTime.ToCairo(DateTime.UtcNow).Date;
            DateTime At(int daysFromToday, int hourCairo, int minuteCairo = 0)
            {
                return CairoTime.ToUtc(todayCairo.AddDays(daysFromToday).AddHours(hourCairo).AddMinutes(minuteCairo));
            }

            var samples = new (int DoctorIndex, int PatientIndex, DateTime Start, AppointmentStatus Status, string? Note)[]
            {
                (0, 0, At(1, 10), AppointmentStatus.Confirmed, "Follow-up on blood pressure."),
                (1, 1, At(1, 11), AppointmentStatus.Confirmed, null),
                (0, 2, At(2, 10, 30), AppointmentStatus.Pending, "First visit."),
                (2, 3, At(2, 12), AppointmentStatus.Confirmed, null),
                (3, 4, At(3, 10), AppointmentStatus.Pending, null),
                (5, 7, At(1, 14), AppointmentStatus.Confirmed, null),
                (0, 0, At(-1, 10), AppointmentStatus.Completed, "Check-up done."),
                (1, 5, At(-2, 11), AppointmentStatus.Completed, "Skin treatment follow-up."),
                (2, 1, At(-3, 10), AppointmentStatus.NoShow, null),
                (4, 6, At(4, 10), AppointmentStatus.Cancelled, null),
            };

            foreach (var (doctorIndex, patientIndex, start, status, note) in samples)
            {
                var appointment = new Appointment
                {
                    DoctorId = doctors[doctorIndex].Id,
                    PatientId = patients[patientIndex].Id,
                    StartAt = start,
                    EndAt = start.AddMinutes(30),
                    Status = status,
                    Notes = note,
                    CashFee = doctors[doctorIndex].ConsultationFee,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                if (status == AppointmentStatus.Cancelled)
                {
                    appointment.CancelledAt = DateTime.UtcNow;
                    appointment.CancellationReason = "Patient asked to cancel by phone.";
                }
                await unitOfWork.Appointments.AddAsync(appointment);
            }

            await unitOfWork.SaveChangesAsync();
        }
    }

    private static async Task<Doctor?> EnsureDoctorAsync(
        UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork,
        string fullName, string email, string role,
        int? specializationId, string bio, string location, decimal fee, bool isApproved)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser { UserName = email, Email = email, FullName = fullName };
            var result = await userManager.CreateAsync(user, DemoPassword);
            if (!result.Succeeded)
            {
                return null;
            }
            await userManager.AddToRoleAsync(user, role);
        }

        var existing = await unitOfWork.Doctors.GetByUserIdAsync(user.Id);
        if (existing is not null)
        {
            return existing;
        }

        var doctor = new Doctor
        {
            UserId = user.Id,
            SpecializationId = specializationId,
            Bio = bio,
            Location = location,
            ConsultationFee = fee,
            IsApproved = isApproved,
            IsActive = true
        };
        await unitOfWork.Doctors.AddAsync(doctor);
        await unitOfWork.SaveChangesAsync();
        return doctor;
    }

    private static async Task<Patient?> EnsurePatientAsync(
        UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork,
        string fullName, string email, string gender, string address, int ageYears)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FullName = fullName,
                DateOfBirth = DateTime.UtcNow.Date.AddYears(-ageYears)
            };
            var result = await userManager.CreateAsync(user, DemoPassword);
            if (!result.Succeeded)
            {
                return null;
            }
            await userManager.AddToRoleAsync(user, "Patient");
        }

        var existing = await unitOfWork.Patients.GetByUserIdAsync(user.Id);
        if (existing is not null)
        {
            return existing;
        }

        var patient = new Patient { UserId = user.Id, Address = address, Gender = gender, IsActive = true };
        await unitOfWork.Patients.AddAsync(patient);
        await unitOfWork.SaveChangesAsync();
        return patient;
    }
}
