using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SimulationService.Application.Abstractions;
using SimulationService.Infrastructure.Email;
using SimulationService.Infrastructure.Management;
using SimulationService.Infrastructure.Options;

namespace SimulationService.Infrastructure;

/// <summary>
/// Registers the infrastructure adapters that satisfy the application ports:
/// the SMTP email sender and the typed HTTP client for the management callback.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SmtpOptions>(configuration.GetSection(SmtpOptions.SectionName));
        services.Configure<ManagementOptions>(configuration.GetSection(ManagementOptions.SectionName));

        services.AddScoped<IEmailSender, SmtpEmailSender>();

        // Typed HttpClient used to call back into the management service on a click.
        services.AddHttpClient<IManagementNotifier, ManagementApiClient>((sp, client) =>
        {
            var management = sp.GetRequiredService<IOptions<ManagementOptions>>().Value;

            // Trailing slash matters so relative request paths resolve correctly.
            var baseUrl = management.BaseUrl.TrimEnd('/') + "/";
            client.BaseAddress = new Uri(baseUrl);
            client.DefaultRequestHeaders.Add("x-internal-token", management.InternalToken);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}
