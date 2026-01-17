using System.Reflection;
using BlankTemplate.Api.modules;

namespace BlankTemplate.Api.Extensions;

public static class ApiEndpointsExtension
{
    public static IApplicationBuilder UseMinimalApiEndpoints(this IApplicationBuilder app)
    {
        var moduleTypes = Assembly.GetExecutingAssembly().GetTypes()
            .Where(t => typeof(IModule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .ToList();

        if (app is not WebApplication webApp)
        {
            throw new InvalidOperationException("UseMinimalApiEndpoints can only be used with WebApplication");
        }

        foreach (var moduleType in moduleTypes)
        {
            var module = Activator.CreateInstance(moduleType) as IModule;
            var group = webApp.MapGroup("/api");
            module?.MapEndpoints(group);
        }

        return webApp;
    }
}