using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using B3Monitor.Services;
using B3Monitor.Builders;
using B3Monitor.Models;

if (!ArgumentParser.TryParseInputs(args, out List<MonitorSettings> monitorList)) {
    return;
}

var builder = Host.CreateApplicationBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("System", LogLevel.Warning);
builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);

builder.Services.AddSingleton(monitorList);

builder.Services.AddHttpClient<StockApiService>();

builder.Services.AddSingleton<EmailService>(sp => {
    var config = sp.GetRequiredService<IConfiguration>();
    return new EmailBuilder()
        .WithSmtpServer(config["EmailSettings:SmtpServer"])
        .WithPort(int.Parse(config["EmailSettings:Port"] ?? "587"))
        .WithCredentials(config["EmailSettings:Username"], config["EmailSettings:Password"])
        .WithDefaultRecipient(config["EmailSettings:RecipientEmail"])
        .Build();
});

builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
