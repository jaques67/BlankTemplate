using BlankTemplate.Core.Models;

namespace BlankTemplate.Core.Features.Users.Login;

public class LoginUseCase(IUserService userService, ITokenService tokenService)
{
    private readonly ITokenService _tokenService = tokenService;
    private readonly IUserService _userService = userService;

    public async Task<Result<LoginResponse>> Execute(LoginRequest request)
    {
        var user = await _userService.Login(request.Email, request.Password);
        if (user is null)
        {
            return Result.Failure(ErrorType.ValidationError, "Invalid email or password");
        }

        var token = await _tokenService.GenerateToken(user);

        return new LoginResponse(user.Id, token);
    }
}