using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using B3Monitor.Services;
using B3Monitor.Models;

public class Worker : BackgroundService {
    private readonly StockApiService _stockService;
    private readonly EmailService _emailService;
    private readonly IConfiguration _config;
    private MonitorState _currentState = MonitorState.None;

    public Worker(StockApiService stockService, EmailService emailService, IConfiguration config) {
        _stockService = stockService;
        _emailService = emailService;
        _config = config;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
        var ticker = _config["StockSettings:Ticker"] ?? "PETR4";
        var sell = decimal.Parse(_config["StockSettings:SellPrice"] ?? "0");
        var buy = decimal.Parse(_config["StockSettings:BuyPrice"] ?? "0");
        var interval = int.Parse(_config["StockSettings:IntervalInMinutes"] ?? "1");

        Console.WriteLine($"🚀 Worker started for {ticker}...");

        while (!stoppingToken.IsCancellationRequested) {
            // DECLARE 'time' HERE - Now it exists for the whole loop cycle
            string time = DateTime.Now.ToString("HH:mm:ss");

            try {
                var price = await _stockService.GetPriceAsync(ticker);

                if (price != null) {
                    Console.WriteLine($"[{time}] {ticker}: R$ {price:F2} | State: {_currentState}");

                    if (price >= sell) {
                        if (_currentState != MonitorState.SellAlertSent) {
                            _emailService.SendAlert(ticker, (decimal)price, "SELL");
                            _currentState = MonitorState.SellAlertSent;
                        } else {
                            Console.WriteLine($"[{time}] ⏳ Price is still high, but alert was already sent.");
                        }
                    } else if (price <= buy) {
                        if (_currentState != MonitorState.BuyAlertSent) {
                            _emailService.SendAlert(ticker, (decimal)price, "BUY");
                            _currentState = MonitorState.BuyAlertSent;
                        } else {
                            Console.WriteLine($"[{time}] ⏳ Price is still low, but alert was already sent.");
                        }
                    } else {
                        if (_currentState != MonitorState.None) {
                            Console.WriteLine($"[{time}] ✅ Price returned to neutral zone. Monitor reset.");
                            _currentState = MonitorState.None;
                        }
                        Console.WriteLine($"[{time}] ⏳ Monitoring... no action needed.");
                    }
                }
            } catch (Exception ex) {
                Console.WriteLine($"[{time}] ❌ Worker Error: {ex.Message}");
            }

            await Task.Delay(TimeSpan.FromMinutes(interval), stoppingToken);
        }
    }
}
