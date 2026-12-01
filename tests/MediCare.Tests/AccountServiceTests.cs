using MediCare.Data;
using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Implementations;
using MediCare.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MediCare.Tests;

/// <summary>
/// Auth tests for the account service. Uses the real Identity stack over an
/// EF Core InMemory database, so SQL Server is not required. A DefaultHttpContext
/// is wired into the accessor because SignInManager signs in through it.
/// </summary>
public class AccountServiceTests
{
    [Fact]
    public async Task RegisterAsync_assigns_patient_role()
    {
        var provider = CreateProvider();
        var service = provider.GetRequiredService<IAccountService>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        var result = await service.RegisterAsync("Sara Patient", "sara@example.com", "Patient123!", "Patient");

        Assert.True(result.Succeeded);
        var user = await userManager.FindByEmailAsync("sara@example.com");
        Assert.NotNull(user);
        Assert.True(await userManager.IsInRoleAsync(user, "Patient"));
    }

    [Fact]
    public async Task RegisterAsync_rejects_invalid_role()
    {
        var provider = CreateProvider();
        var service = provider.GetRequiredService<IAccountService>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        var result = await service.RegisterAsync("Mallory", "mallory@example.com", "Mallory123!", "Admin");

        Assert.False(result.Succeeded);
        Assert.Null(await userManager.FindByEmailAsync("mallory@example.com"));
    }

    [Fact]
    public async Task LoginAsync_succeeds_with_correct_password()
    {
        var provider = CreateProvider();
        var service = provider.GetRequiredService<IAccountService>();

        await service.RegisterAsync("Omar Patient", "omar@example.com", "Omar123!", "Patient");
        await service.LogoutAsync();

        var result = await service.LoginAsync("omar@example.com", "Omar123!", rememberMe: false);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task LoginAsync_fails_with_wrong_password()
    {
        var provider = CreateProvider();
        var service = provider.GetRequiredService<IAccountService>();

        await service.RegisterAsync("Lina Patient", "lina@example.com", "Lina123!", "Patient");
        await service.LogoutAsync();

        var result = await service.LoginAsync("lina@example.com", "Wrong123!", rememberMe: false);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task LogoutAsync_clears_the_application_cookie()
    {
        var provider = CreateProvider();
        var service = provider.GetRequiredService<IAccountService>();
        var httpContext = provider.GetRequiredService<IHttpContextAccessor>().HttpContext!;

        await service.RegisterAsync("Karim Doctor", "karim@example.com", "Karim123!", "Doctor");

        await service.LogoutAsync();

        var setCookie = httpContext.Response.Headers["Set-Cookie"].ToString();
        Assert.Contains(".AspNetCore.Identity.Application", setCookie);
    }

    private static ServiceProvider CreateProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddHttpContextAccessor();
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAccountService, AccountService>();

        var provider = services.BuildServiceProvider();

        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Patient", "Doctor", "Admin" })
        {
            roleManager.CreateAsync(new IdentityRole(role)).GetAwaiter().GetResult();
        }

        var httpContext = new DefaultHttpContext { RequestServices = provider };
        provider.GetRequiredService<IHttpContextAccessor>().HttpContext = httpContext;

        return provider;
    }
}
