using BlankTemplate.Core.Models;

namespace BlankTemplate.Core.Features.Users.Register;

public class RegisterUseCase(IUserService userService, ITokenService tokenService)
{
    private readonly IUserService _userService = userService;
    private readonly ITokenService _tokenService = tokenService;

    public async Task<Result<RegisterResponse>> Execute(RegisterRequest request)
    {
        var existingUser = await _userService.FindByEmail(request.Email);
        if (existingUser is not null)
        {
            return Result.Failure(ErrorType.ValidationError, "User with this email already exists");
        }

        var user = new AppUser(request.Email, request.FirstName, request.LastName);

        var result = await _userService.Register(user, request.Password);
        if (result.IsFailure)
        {
            return Result.Failure(result.ErrorType.Value, result.ErrorMessage);
        }

        var token = await _tokenService.GenerateToken(user);

        return new RegisterResponse(user.Id, token);
    }
}