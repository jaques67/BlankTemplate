using BlankTemplate.Api.Extensions;
using BlankTemplate.Core.Features.Users.Login;
using BlankTemplate.Core.Features.Users.Register;
using BlankTemplate.Core.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BlankTemplate.Api.modules;

public class UserModule : IModule
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        app.MapPost("/register", Register)
            .WithTags("Users")
            .WithOpenApi()
            .Validator<RegisterRequest>();

        app.MapPost("/login", Login)
            .WithTags("Users")
            .WithOpenApi()
            .Validator<LoginRequest>();
    }

    private static async Task<IResult> Login(LoginRequest request, LoginUseCase useCase)
    {
        var result = await useCase.Execute(request);

        return result.IsSuccess
            ? TypedResults.Ok(result.Value)
            : Results.Json(new { Error = result.ErrorMessage, Code = "UNAUTHORIZED_ACCESS" }, statusCode: 401);
    }

    private static async Task<Results<
        Ok<RegisterResponse>,
        BadRequest<string>,
        UnprocessableEntity<string>>> Register(RegisterRequest request, RegisterUseCase useCase)
    {
        var result = await useCase.Execute(request);

        return result switch
        {
            { IsSuccess: true } => TypedResults.Ok(result.Value),
            { IsFailure: true, ErrorType: ErrorType.ValidationError } => TypedResults.BadRequest(result.ErrorMessage),
            { IsFailure: true, ErrorType: ErrorType.DataError } =>
                TypedResults.UnprocessableEntity(result.ErrorMessage),
            _ => throw new NotImplementedException()
        };
    }
}