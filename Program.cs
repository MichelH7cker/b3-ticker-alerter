using System;
using System.Net.Http;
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

using HttpClient httpClient = new HttpClient();
StockApiService stockService = new StockApiService(httpClient);

Console.WriteLine($"Searching {ticker} price on Brapi...\n");

var price = await stockService.GetPriceAsync(ticker);

if (price != null) {
    Console.WriteLine($"Current price of {ticker} is: R$ {price:F2}");

    if (price >= sellPrice) {
        Console.WriteLine("📈 Sell condition reached!");
    }
    else if (price <= buyPrice) {
        Console.WriteLine("📉 Buy condition reached!");
    }
    else {
        Console.WriteLine("⏳ No action needed.");
    }
}
else {
    Console.WriteLine($"Failed to fetch price for {ticker}.");
}
