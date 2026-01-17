using BlankTemplate.Api.Configuration;
using BlankTemplate.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// Add services to the container.
builder.Services
    .AddEndpointsApiExplorer()
    .AddSwaggerGen()
    .AddHttpContextAccessor()
    .AddCustomConfiguration(builder.Configuration)
    .AddDatabase()
    .AddSecurity(builder.Configuration)
    .AddDependencyInjection();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger()
    .UseSwaggerUI()
    .UseHttpsRedirection()
    .UseCors(Security.CorsPolicy)
    .UseAuthentication()
    .UseAuthorization()
    .UseDatabase()
    .UseMinimalApiEndpoints();


app.Run();