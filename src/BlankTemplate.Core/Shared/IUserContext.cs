namespace BlankTemplate.Core.Shared;

public interface IUserContext
{
    bool IsAuthenticated();

    string? GetUserId();
}