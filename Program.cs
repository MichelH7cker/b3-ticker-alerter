using System;
using System.IO;
using System.Net.Http;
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

Console.WriteLine($"Searching {ticker} price on Brapi...\n");

var price = await stockService.GetPriceAsync(ticker);

if (price != null) {
    Console.WriteLine($"Current price of {ticker} is: R$ {price:F2}");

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
    Console.WriteLine($"Failed to fetch price for {ticker}.");
}
