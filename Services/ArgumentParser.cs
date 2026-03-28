namespace B3Monitor.Services;

using System.Globalization;

public static class ArgumentParser {
    public static bool TryParseInputs(
            string[] args, 
            out string ticker, 
            out decimal sell, 
            out decimal buy
        ) {
        ticker = "";
        sell = buy = 0;

        if (args.Length != 3)
            return false;

        ticker = args[0];

        return decimal.TryParse(args[1], NumberStyles.Any, CultureInfo.InvariantCulture, out sell) &&
            decimal.TryParse(args[2], NumberStyles.Any, CultureInfo.InvariantCulture, out buy);
    }
}
