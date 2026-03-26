using Microsoft.Extensions.DependencyInjection;
using OnionArch.Infrastructure.Services;

namespace OnionArch.Infrastructure;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IEmailService, EmailService>();
        return services;
    }
}
