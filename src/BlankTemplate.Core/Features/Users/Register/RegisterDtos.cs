namespace BlankTemplate.Core.Features.Users.Register;

public record RegisterRequest(
    string Email,
    string FirstName,
    string LastName,
    string Password);

public record RegisterResponse(string UserId, string Token);