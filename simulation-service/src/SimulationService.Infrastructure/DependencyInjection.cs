using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Refit;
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

        var refitSettings = new RefitSettings
        {
            ContentSerializer = new SystemTextJsonContentSerializer(
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }),
        };

        services
            .AddRefitClient<IManagementApi>(refitSettings)
            .ConfigureHttpClient((sp, client) =>
            {
                var management = sp.GetRequiredService<IOptions<ManagementOptions>>().Value;
                client.BaseAddress = new Uri(management.BaseUrl.TrimEnd('/'));
                client.DefaultRequestHeaders.Add("x-internal-token", management.InternalToken);
                client.Timeout = TimeSpan.FromSeconds(10);
            });

        services.AddScoped<IManagementNotifier, ManagementApiClient>();

        return services;
    }
}
