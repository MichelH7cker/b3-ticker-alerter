using B3Monitor.Models;

public static class ArgumentParser {
    public static bool TryParseInputs(string[] args, out List<MonitorSettings> monitorList) {
        monitorList = new List<MonitorSettings>();

        if (args.Length == 0 || args.Length % 3 != 0) {
            Console.WriteLine("Usage: dotnet run <ticker1> <sell1> <buy1> [...]");
            return false;
        }

        for (int i = 0; i < args.Length; i += 3) {
            string ticker = args[i].ToUpper().Trim();

            if (string.IsNullOrWhiteSpace(ticker)) {
                Console.WriteLine("Error: Ticker symbol cannot be empty.");
                return false;
            }

            if (!decimal.TryParse(args[i + 1], out decimal sell) || 
                !decimal.TryParse(args[i + 2], out decimal buy)) {
                Console.WriteLine($"Error: Invalid prices for {ticker}.");
                return false;
            }

            if (buy <= 0 || sell <= 0) {
                Console.WriteLine($"Error for {ticker}: Prices must be greater than zero.");
                return false;
            }

            if (sell <= buy) {
                Console.WriteLine($"Error for {ticker}: Sell price (R$ {sell}) must be higher than Buy price (R$ {buy}).");
                return false;
            }

            Console.WriteLine($"Parsed: {ticker} | Sell: R$ {sell:F2} | Buy: R$ {buy:F2}");

            monitorList.Add(new MonitorSettings {
                Ticker = ticker,
                SellPrice = sell,
                BuyPrice = buy
            });
        }

        return true;
    }
}
