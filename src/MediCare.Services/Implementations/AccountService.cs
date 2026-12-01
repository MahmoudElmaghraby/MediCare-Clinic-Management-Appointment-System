
using MediCare.Data.Entities;
using MediCare.Data.Interfaces;
using MediCare.Services.Interfaces;

using Microsoft.AspNetCore.Identity;

namespace MediCare.Services.Implementations;

public class AccountService : IAccountService
{

    private readonly UserManager<ApplicationUser> _userManager;

    private readonly SignInManager<ApplicationUser> _signInManager;

    private readonly IUnitOfWork _unitOfWork;

    public AccountService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<IdentityResult> RegisterAsync(string fullName, string email, string password, string role)
    {
        ApplicationUser applicationUser = new()
        {
            UserName = email,
            Email = email,
            FullName = fullName
        };

        if (role != "Patient" && role != "Doctor")
        {
            return IdentityResult.Failed(new IdentityError { Description = "Invalid role" });
        }
        var result = await _userManager.CreateAsync(applicationUser, password);

        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(applicationUser, role);

            // A profile row is created with the account. A doctor stays
            // unapproved until an admin approves them; the listing and the
            // dashboard both hide unapproved doctors.
            if (role == "Patient")
            {
                await _unitOfWork.Patients.AddAsync(new Patient { UserId = applicationUser.Id });
            }
            else
            {
                await _unitOfWork.Doctors.AddAsync(new Doctor
                {
                    UserId = applicationUser.Id,
                    IsApproved = false
                });
            }

            await _unitOfWork.SaveChangesAsync();
            await _signInManager.SignInAsync(applicationUser, isPersistent: false);
        }

        return result;
    }

    public Task<SignInResult> LoginAsync(string email, string password, bool rememberMe)
    {
        return _signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: false);
    }

    public Task LogoutAsync()
    {
        return _signInManager.SignOutAsync();
    }

}
