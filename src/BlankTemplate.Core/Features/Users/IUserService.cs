using BlankTemplate.Core.Models;

namespace BlankTemplate.Core.Features.Users;

public interface IUserService
{
    Task<AppUser?> FindByEmail(string email);

    Task<Result<string>> Register(AppUser user, string password);

    Task<AppUser?> Login(string email, string password);
}