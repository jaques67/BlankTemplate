using BlankTemplate.Core.Features.Users;
using BlankTemplate.Core.Models;
using Microsoft.AspNetCore.Identity;

namespace BlankTemplate.Infrastructure.Identity;

public class UserService : IUserService
{
    private readonly UserManager<AppUser> _userManager;

    public UserService(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public Task<AppUser?> FindByEmail(string email)
    {
        return _userManager.FindByEmailAsync(email);
    }

    public async Task<AppUser?> Login(string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user == null)
        {
            return null;
        }

        var passwordMatch = await _userManager.CheckPasswordAsync(user, password);

        return passwordMatch ? user : null;
    }

    public async Task<Result<string>> Register(AppUser user, string password)
    {
        var result = await _userManager.CreateAsync(user, password);

        if (result.Succeeded)
        {
            return user.Id;
        }

        return Result.Failure(ErrorType.DataError,
            result.Errors.FirstOrDefault()?.Description ?? "User creation failed.");
    }
}