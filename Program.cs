using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using B3Monitor.Services;

if (!ArgumentParser.TryParseInputs(
            args, 
            out string ticker, 
            out decimal sellPrice, 
            out decimal buyPrice
    )){
    Console.WriteLine("Usage: dotnet run <ticker> <sellPrice> <buyPrice>");
    Console.WriteLine("Example: dotnet run PETR4 32.15 30.00");
    return;
}

IConfiguration config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory()) 
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

string host = config["EmailSettings:SmtpServer"] ?? "";
int port = int.Parse(config["EmailSettings:Port"] ?? "587");
string user = config["EmailSettings:Username"] ?? "";
string pass = config["EmailSettings:Password"] ?? "";
string recipient = config["EmailSettings:RecipientEmail"] ?? "";

using HttpClient httpClient = new HttpClient();
StockApiService stockService = new StockApiService(httpClient);
var emailService = new EmailService(host, port, user, pass);

if (!int.TryParse(config["StockSettings:IntervalMinutes"], out int intervalMinutes)) {
    intervalMinutes = 1; 
}
TimeSpan delay = TimeSpan.FromMinutes(intervalMinutes);

Console.WriteLine($"\nStarting B3 Monitor for {ticker}...");
Console.WriteLine($"Monitoring every {intervalMinutes} minute(s). Press Ctrl+C to stop.\n");

while (true)
{
    string timestamp = DateTime.Now.ToString("HH:mm:ss");

    try 
    {
        var price = await stockService.GetPriceAsync(ticker);

        if (price != null) {
            Console.WriteLine($"[{timestamp}] {ticker}: R$ {price:F2}");

            if (price >= sellPrice) {
                Console.WriteLine("📈 Sell condition reached!");
                emailService.SendAlert(recipient, ticker, (decimal)price, "SELL");
            }
            else if (price <= buyPrice) {
                Console.WriteLine("📉 Buy condition reached!");
                emailService.SendAlert(recipient, ticker, (decimal)price, "BUY");
            }
            else {
                Console.WriteLine("⏳ No action needed.");
            }
        }
        else {
            Console.WriteLine($"[{timestamp}] ⚠️ Failed to fetch price for {ticker}.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n[{timestamp}] ❌ ERROR: {ex.Message}");
        Console.WriteLine("Retrying in the next cycle...\n");
    }

    Console.WriteLine("");

    await Task.Delay(delay);
}
