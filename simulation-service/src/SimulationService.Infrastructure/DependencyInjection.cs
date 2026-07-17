using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SimulationService.Application.Abstractions;
using SimulationService.Infrastructure.Email;
using SimulationService.Infrastructure.Management;
using SimulationService.Infrastructure.Options;

namespace SimulationService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));
        services.Configure<ManagementOptions>(configuration.GetSection(ManagementOptions.SectionName));

        services.AddScoped<IEmailSender, SmtpEmailSender>();

        services.AddHttpClient<IManagementNotifier, ManagementApiClient>((sp, client) =>
        {
            var management = sp.GetRequiredService<IOptions<ManagementOptions>>().Value;

            var baseUrl = management.BaseUrl.TrimEnd('/') + "/";
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Add("x-internal-token", management.InternalToken);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}
