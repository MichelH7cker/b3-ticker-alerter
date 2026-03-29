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
        Console.WriteLine($"[INFO] Portfolio Monitor started for {_monitors.Count} stocks.");

        try {
            while (!stoppingToken.IsCancellationRequested) {
                string time = DateTime.Now.ToString("HH:mm:ss");

                foreach (var stock in _monitors) {
                    try {
                        var price = await _stockService.GetPriceAsync(stock.Ticker);

                        if (price != null) {
                            Console.WriteLine($"[{time}] {stock.Ticker}: R$ {price:F2} (Targets: Buy < {stock.BuyPrice:F2} | Sell > {stock.SellPrice:F2})");

                            if (price >= stock.SellPrice) {
                                if (stock.CurrentState != MonitorState.SellAlertSent) {
                                    Console.WriteLine($"[TRIGGER] {stock.Ticker} is high (R$ {price:F2}). Sending SELL email.");
                                    _emailService.SendAlert(stock.Ticker, (decimal)price, "SELL");
                                    stock.CurrentState = MonitorState.SellAlertSent;
                                } else {
                                    Console.WriteLine($"[STATUS] {stock.Ticker} is above SELL threshold. Email already sent.");
                                }
                            } else if (price <= stock.BuyPrice) {
                                if (stock.CurrentState != MonitorState.BuyAlertSent) {
                                    Console.WriteLine($"[TRIGGER] {stock.Ticker} is low (R$ {price:F2}). Sending BUY email.");
                                    _emailService.SendAlert(stock.Ticker, (decimal)price, "BUY");
                                    stock.CurrentState = MonitorState.BuyAlertSent;
                                } else {
                                    Console.WriteLine($"[STATUS] {stock.Ticker} is below BUY threshold. Email already sent.");
                                }
                            } else {
                                if (stock.CurrentState != MonitorState.None) {
                                    Console.WriteLine($"[INFO] {stock.Ticker} returned to neutral zone. State Reset.");
                                    stock.CurrentState = MonitorState.None;
                                }
                            }
                        } else {
                            Console.WriteLine($"[WARNING] [{time}] API returned no data for {stock.Ticker}. Check symbol.");
                        }
                    } catch (Exception ex) {
                        Console.WriteLine($"[{time}] [ERROR] Error monitoring {stock.Ticker}: {ex.Message}");
                    }
                }

                await Task.Delay(TimeSpan.FromMinutes(_interval), stoppingToken);
            }
        } catch (OperationCanceledException) {
        
        } finally {
            Console.WriteLine("\n[SHUTDOWN] Signal received. Cleaning up and exiting safely.");
            Console.WriteLine("Goodbye. End of B3 Ticker Alerter session.");
        }
    }
}
