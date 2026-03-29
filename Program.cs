using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging; // This is the crucial one
using B3Monitor.Services;
using B3Monitor.Builders;

if (!ArgumentParser.TryParseInputs(args, out string ticker, out decimal sell, out decimal buy)) {
    return;
}

var builder = Host.CreateApplicationBuilder(args);

// Filter the noisy .NET system logs
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("System", LogLevel.Warning);
builder.Logging.AddFilter("System.Net.Http.HttpClient", LogLevel.Warning);

builder.Configuration["StockSettings:Ticker"] = ticker;
builder.Configuration["StockSettings:SellPrice"] = sell.ToString();
builder.Configuration["StockSettings:BuyPrice"] = buy.ToString();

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
