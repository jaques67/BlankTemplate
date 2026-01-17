using BlankTemplate.Api.Shared;
using BlankTemplate.Core.Features.Users;
using BlankTemplate.Core.Features.Users.Login;
using BlankTemplate.Core.Features.Users.Register;
using BlankTemplate.Core.Shared;
using BlankTemplate.Infrastructure.Database;
using BlankTemplate.Infrastructure.Identity;
using FluentValidation;

namespace BlankTemplate.Api.Extensions;

public static class DependencyExtentions
{
    public static IServiceCollection AddDependencyInjection(this IServiceCollection services)
    {
        services.AddScoped<IDbContext, AppDbContext>();
        services.AddTransient<RegisterUseCase>();
        services.AddTransient<LoginUseCase>();
        services.AddTransient<ITokenService, TokenService>();
        services.AddTransient<IUserService, UserService>();
        services.AddTransient<IUserContext, UserContext>();

        services.AddScoped<IValidator<RegisterRequest>, RegisterValidator>();
        services.AddScoped<IValidator<LoginRequest>, LoginValidator>();

        return services;
    }
}