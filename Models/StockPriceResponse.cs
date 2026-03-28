using System.Text.Json.Serialization;

namespace B3Monitor.Models;

/// <summary>
/// Represents the root structure of the JSON returned by the Brapi API.
/// The [JsonPropertyName] attribute on the properties below searches for the exact key in the JSON 
/// and inserts the data into the corresponding C# variable.
/// </summary>
public class BrapiResponse 
{
    [JsonPropertyName("results")]
    public List<StockResult> Results { get; set; } = new();
}

/// <summary>
/// Represents the individual data of a stock extracted from the JSON list.
/// The 'symbol' and 'regularMarketPrice' keys are automatically converted 
/// to string and decimal by C#.
/// </summary>
public class StockResult 
{
    [JsonPropertyName("symbol")]
    public string Symbol { get; set; } = string.Empty;

    [JsonPropertyName("regularMarketPrice")]
    public decimal RegularMarketPrice { get; set; }
}
