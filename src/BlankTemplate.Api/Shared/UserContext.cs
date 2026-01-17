using System.Security.Claims;
using BlankTemplate.Core.Shared;

namespace BlankTemplate.Api.Shared;

public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
{
    public bool IsAuthenticated()
    {
        return httpContextAccessor
                   .HttpContext?
                   .User
                   .Identity?
                   .IsAuthenticated ??
               throw new ApplicationException("User context is unavailable");
    }

    public string? GetUserId()
    {
        var claimsPrincipal = httpContextAccessor
                                  .HttpContext?
                                  .User ??
                              throw new ApplicationException("User context is unavailable");

        return claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}