using System.Net.Http.Json;
using B3Monitor.Models;

namespace B3Monitor.Services;

public class StockApiService {
    private readonly HttpClient _httpClient;

    public StockApiService(HttpClient httpClient) {
        _httpClient = httpClient;
    }

    public async Task<decimal?> GetPriceAsync(string ticker) {
        try {
            var url = $"https://brapi.dev/api/quote/{ticker}";
            
            // GetFromJsonAsync function make the API request
            var response = await _httpClient.GetFromJsonAsync<BrapiResponse>(url);

            return response?.Results?[0]?.RegularMarketPrice;
        }
        catch (Exception) {
            return null;
        }
    }
}
