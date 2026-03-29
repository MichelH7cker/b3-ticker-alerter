using B3Monitor.Models;

public static class ArgumentParser {
    public static bool TryParseInputs(string[] args, out List<MonitorSettings> monitorList) {
        monitorList = new List<MonitorSettings>();

        if (args.Length == 0 || args.Length % 3 != 0) {
            Console.WriteLine("Usage: dotnet run <ticker1> <sell1> <buy1> [<ticker2> <sell2> <buy2> ...]");
            return false;
        }

        for (int i = 0; i < args.Length; i += 3) {
            if (!decimal.TryParse(args[i + 1], out decimal sell) || 
                !decimal.TryParse(args[i + 2], out decimal buy)) {
                Console.WriteLine($"❌ Error: Invalid prices for {args[i]}");
                return false;
            }

            monitorList.Add(new MonitorSettings {
                Ticker = args[i].ToUpper(),
                SellPrice = sell,
                BuyPrice = buy
            });
        }

        return true;
    }
}
