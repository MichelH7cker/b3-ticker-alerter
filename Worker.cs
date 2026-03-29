using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using B3Monitor.Services;
using B3Monitor.Models;

public class Worker : BackgroundService {
    private readonly StockApiService _stockService;
    private readonly EmailService _emailService;
    private readonly List<MonitorSettings> _monitors;
    private readonly int _interval;

    public Worker(
        StockApiService stockService, 
        EmailService emailService, 
        IConfiguration config, 
        List<MonitorSettings> monitors) {
        _stockService = stockService;
        _emailService = emailService;
        _monitors = monitors;
        _interval = int.Parse(config["StockSettings:IntervalInMinutes"] ?? "1");
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
        Console.WriteLine($"🚀 Portfolio Monitor started for {_monitors.Count} stocks...");

        while (!stoppingToken.IsCancellationRequested) {
            string time = DateTime.Now.ToString("HH:mm:ss");

            foreach (var stock in _monitors) {
                try {
                    var price = await _stockService.GetPriceAsync(stock.Ticker);

                    if (price != null) {
                        Console.WriteLine($"[{time}] {stock.Ticker}: R$ {price:F2} | State: {stock.CurrentState}");

                        if (price >= stock.SellPrice) {
                            if (stock.CurrentState != MonitorState.SellAlertSent) {
                                _emailService.SendAlert(stock.Ticker, (decimal)price, "SELL");
                                stock.CurrentState = MonitorState.SellAlertSent;
                            } else {
                                Console.WriteLine($"[{time}] ⏳ {stock.Ticker} is still high, but alert was already sent.");
                            }
                        } 
                        else if (price <= stock.BuyPrice) {
                            if (stock.CurrentState != MonitorState.BuyAlertSent) {
                                _emailService.SendAlert(stock.Ticker, (decimal)price, "BUY");
                                stock.CurrentState = MonitorState.BuyAlertSent;
                            } else {
                                Console.WriteLine($"[{time}] ⏳ {stock.Ticker} is still low, but alert was already sent.");
                            }
                        } 
                        else {
                            if (stock.CurrentState != MonitorState.None) {
                                Console.WriteLine($"[{time}] ✅ {stock.Ticker} returned to neutral zone. Monitor reset.");
                                stock.CurrentState = MonitorState.None;
                            }
                        }
                    }
                } catch (Exception ex) {
                    Console.WriteLine($"[{time}] ❌ Error monitoring {stock.Ticker}: {ex.Message}");
                }
            }

            await Task.Delay(TimeSpan.FromMinutes(_interval), stoppingToken);
        }
    }
}
