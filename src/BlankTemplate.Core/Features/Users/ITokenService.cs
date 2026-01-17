using BlankTemplate.Core.Models;

namespace BlankTemplate.Core.Features.Users;

public interface ITokenService
{
    Task<string> GenerateToken(AppUser user);
}