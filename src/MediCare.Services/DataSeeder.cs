using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace MediCare.Services;

/// <summary>
/// Seeds the clinic catalogue: sample specializations and the single
/// ClinicSettings row. Runs on startup; never duplicates existing rows.
/// </summary>
public static class DataSeeder
{
    private static readonly string[] SpecializationNames =
    [
        "General Medicine",
        "Cardiology",
        "Dermatology",
        "Pediatrics",
        "Orthopedics",
        "Neurology"
    ];

    public static async Task SeedCatalogAsync(IServiceProvider services)
    {
        var unitOfWork = services.GetRequiredService<IUnitOfWork>();

        var existing = await unitOfWork.Specializations.ListAsync();
        if (existing.Count == 0)
        {
            foreach (var name in SpecializationNames)
            {
                await unitOfWork.Specializations.AddAsync(new Specialization { Name = name });
            }
        }

        var settings = await unitOfWork.ClinicSettings.ListAsync();
        if (settings.Count == 0)
        {
            await unitOfWork.ClinicSettings.AddAsync(new ClinicSettings
            {
                Name = "MediCare Clinic",
                DefaultSlotLengthMinutes = 30
            });
        }

        await unitOfWork.SaveChangesAsync();
    }
}
