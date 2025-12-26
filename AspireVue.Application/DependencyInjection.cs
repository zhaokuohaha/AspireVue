using AspireVue.Application.Interfaces;
using AspireVue.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AspireVue.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IMemoService, MemoService>();
        return services;
    }
}
