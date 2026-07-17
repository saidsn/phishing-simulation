using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SimulationService.Application.Options;
using SimulationService.Application.RecordClick;
using SimulationService.Application.SendPhishingEmail;

namespace SimulationService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TrackingOptions>(configuration.GetSection(TrackingOptions.SectionName));

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<SendPhishingEmailHandler>();
        services.AddScoped<RecordClickHandler>();

        return services;
    }
}
