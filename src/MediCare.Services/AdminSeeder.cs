using MediCare.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediCare.Services;

/// <summary>
/// Creates the admin account. In Development the password comes from
/// user secrets under Seed:AdminPassword, or the documented default
/// when nothing is configured. In Production the seed only runs when
/// Seed:AdminPassword is explicitly configured in App Service app
/// settings (never the default) -- otherwise a hosted site would
/// have no admin account at all.
/// </summary>
public static class AdminSeeder
{
    public const string AdminEmail = "admin@medicare.local";

    public const string DefaultAdminPassword = "Admin123!";

    public static async Task SeedAdminAsync(
        IServiceProvider services,
        IConfiguration configuration,
        bool isDevelopment)
    {
        var password = configuration["Seed:AdminPassword"];

        if (!isDevelopment && string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            password = DefaultAdminPassword;
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        var existing = await userManager.FindByEmailAsync(AdminEmail);
        if (existing is not null)
        {
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = AdminEmail,
            Email = AdminEmail,
            FullName = "Clinic Admin"
        };

        var result = await userManager.CreateAsync(admin, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }
}
