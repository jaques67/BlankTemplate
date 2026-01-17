namespace BlankTemplate.Core.Features.Users.Login;

public record LoginRequest(string Email, string Password);

public record LoginResponse(string UserId, string Token);
