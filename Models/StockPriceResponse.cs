using System.Text.Json.Serialization;

namespace B3Monitor.Models;

public class BrapiResponse
{
    [JsonPropertyName("results")]
    public List<StockResult> Results { get; set; } = new();
}

public class StockResult
{
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    [JsonPropertyName("regularMarketPrice")]
    public decimal RegularMarketPrice { get; set; }
}
