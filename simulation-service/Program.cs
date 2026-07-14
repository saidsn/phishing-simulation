using SimulationService.Options;
using SimulationService.Services;

var builder = WebApplication.CreateBuilder(args);

// ---- Configuration (bound from appsettings.json + environment variables) ----
builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection(SmtpOptions.SectionName));
builder.Services.Configure<TrackingOptions>(builder.Configuration.GetSection(TrackingOptions.SectionName));
builder.Services.Configure<ManagementOptions>(builder.Configuration.GetSection(ManagementOptions.SectionName));

// ---- Application services ----
builder.Services.AddSingleton<PhishingEmailBuilder>();
builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

// Typed HttpClient used to call back into the management service on a click.
builder.Services.AddHttpClient<IManagementClient, ManagementClient>((sp, client) =>
{
    var management = builder.Configuration
        .GetSection(ManagementOptions.SectionName)
        .Get<ManagementOptions>() ?? new ManagementOptions();

    // Trailing slash matters so relative request paths resolve correctly.
    var baseUrl = management.BaseUrl.TrimEnd('/') + "/";
    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Add("x-internal-token", management.InternalToken);
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Lightweight health check, handy for Docker and manual smoke tests.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
