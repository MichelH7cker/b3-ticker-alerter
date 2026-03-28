using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using B3Monitor.Services;
using B3Monitor.Builders;

if (!ArgumentParser.TryParseInputs(args, out string ticker, out decimal sell, out decimal buy)) {
    Console.WriteLine("Usage: dotnet run <ticker> <sell> <buy>");
    return;
}

IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

using HttpClient httpClient = new HttpClient();
StockApiService stockService = new StockApiService(httpClient);

var emailService = new EmailBuilder()
    .WithSmtpServer(config["EmailSettings:SmtpServer"])
    .WithPort(int.Parse(config["EmailSettings:Port"] ?? "587"))
    .WithCredentials(config["EmailSettings:Username"], config["EmailSettings:Password"])
    .WithDefaultRecipient(config["EmailSettings:RecipientEmail"])
    .Build();

MonitorState currentState = MonitorState.None;
int interval = int.Parse(config["StockSettings:IntervalInMinutes"] ?? "1");
TimeSpan delay = TimeSpan.FromMinutes(interval);

Console.WriteLine($"\n🚀 Monitoring {ticker}... [Ctrl+C to Stop]\n");

while (true) {
    string time = DateTime.Now.ToString("HH:mm:ss");

    try {
        var price = await stockService.GetPriceAsync(ticker);

        if (price != null) {
            Console.WriteLine($"[{time}] {ticker}: R$ {price:F2} | State: {currentState}");

            if (price >= sell && currentState != MonitorState.SellAlertSent) {
                emailService.SendAlert(ticker, (decimal)price, "SELL");
                currentState = MonitorState.SellAlertSent;
            } else if (price <= buy && currentState != MonitorState.BuyAlertSent) {
                emailService.SendAlert(ticker, (decimal)price, "BUY");
                currentState = MonitorState.BuyAlertSent;
            } else if (price > buy && price < sell && currentState != MonitorState.None) {
                Console.WriteLine("✅ Price stabilized. Resetting monitor.");
                currentState = MonitorState.None;
            }
        }
    } catch (Exception ex) {
        Console.WriteLine($"\n[{time}] ❌ ERROR: {ex.Message}");
    }

    await Task.Delay(delay);
}
