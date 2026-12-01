using MediCare.Data.Entities;
using MediCare.Data.Interfaces;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediCare.Data;

/// <summary>
/// Registers the database context and the unit of work.
/// SQL Server is the default. Set Database:Provider=Sqlite to use
/// a SQLite file database instead (free hosting without SQL Server).
/// MediCare.Services calls this. MediCare.Web does not reference this project.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddMediCareData(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var provider = configuration["Database:Provider"];

        if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
        {
            // Free-hosting mode (Render free tier): a file database, no
            // SQL Server needed. The SQL Server connection string in
            // appsettings.json is ignored here; use a Data Source value
            // or the default file under App_Data.
            if (string.IsNullOrWhiteSpace(connectionString)
                || connectionString.Contains("Server=", StringComparison.OrdinalIgnoreCase))
            {
                connectionString = "Data Source=App_Data/medicare.db";
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(connectionString));

            services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found.");
        }

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
        
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
