using System.Net.Http;
using B3Monitor.Services;

Console.WriteLine("Test started (Manual Version)...");

using HttpClient httpClient = new HttpClient();

StockApiService stockService = new StockApiService(httpClient);

string ticker = "PETR4";
Console.WriteLine($"Search {ticker} price on Brapi...");

var price = await stockService.GetPriceAsync(ticker);

if (price != null) {
    Console.WriteLine($"\nCommunication with brapi was made!");
    Console.WriteLine($"Current price of {ticker} is: R$ {price}");
} else {
    Console.WriteLine($"Failed: {ticker}.");
}
