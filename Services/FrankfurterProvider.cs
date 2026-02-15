using CurrencyConverter.Models;
using CurrencyConverter.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace CurrencyConverter.Services;

public class FrankfurterProvider : ICurrencyProvider
{
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly ILogger<FrankfurterProvider> _logger;
    private const string BaseUrl = "https://api.frankfurter.app";

    public string ProviderName => "Frankfurter";

    public FrankfurterProvider(HttpClient httpClient, IMemoryCache cache, ILogger<FrankfurterProvider> logger)
    {
        _httpClient = httpClient;
        _cache = cache;
        _logger = logger;
    }

    public async Task<ExchangeRate> GetLatestRatesAsync(string baseCurrency)
    {
        var cacheKey = $"latest_{baseCurrency}";
        
        if (_cache.TryGetValue(cacheKey, out ExchangeRate? cachedRate) && cachedRate != null)
        {
            _logger.LogInformation("Cache hit for latest rates: {BaseCurrency}", baseCurrency);
            return cachedRate;
        }

        _logger.LogInformation("Fetching latest rates from Frankfurter API for {BaseCurrency}", baseCurrency);
        var response = await _httpClient.GetAsync($"{BaseUrl}/latest?from={baseCurrency}");
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<FrankfurterResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var result = new ExchangeRate
        {
            BaseCurrency = data!.Base,
            Date = data.Date,
            Rates = data.Rates
        };

        _cache.Set(cacheKey, result, TimeSpan.FromMinutes(10));
        return result;
    }

    public async Task<decimal> ConvertAsync(string from, string to, decimal amount)
    {
        var cacheKey = $"convert_{from}_{to}";
        
        if (_cache.TryGetValue(cacheKey, out decimal cachedRate))
        {
            _logger.LogInformation("Cache hit for conversion rate: {From} to {To}", from, to);
            return amount * cachedRate;
        }

        _logger.LogInformation("Fetching conversion rate from Frankfurter API: {From} to {To}", from, to);
        var response = await _httpClient.GetAsync($"{BaseUrl}/latest?from={from}&to={to}");
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<FrankfurterResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var rate = data!.Rates[to];
        _cache.Set(cacheKey, rate, TimeSpan.FromMinutes(10));
        
        return amount * rate;
    }

    public async Task<List<ExchangeRate>> GetHistoricalRatesAsync(string baseCurrency, DateTime startDate, DateTime endDate)
    {
        var cacheKey = $"historical_{baseCurrency}_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}";
        
        if (_cache.TryGetValue(cacheKey, out List<ExchangeRate>? cachedRates) && cachedRates != null)
        {
            _logger.LogInformation("Cache hit for historical rates: {BaseCurrency} from {StartDate} to {EndDate}", baseCurrency, startDate, endDate);
            return cachedRates;
        }

        _logger.LogInformation("Fetching historical rates from Frankfurter API: {BaseCurrency} from {StartDate} to {EndDate}", baseCurrency, startDate, endDate);
        var response = await _httpClient.GetAsync($"{BaseUrl}/{startDate:yyyy-MM-dd}..{endDate:yyyy-MM-dd}?from={baseCurrency}");
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<FrankfurterHistoricalResponse>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var result = data!.Rates.Select(kvp => new ExchangeRate
        {
            BaseCurrency = data.Base,
            Date = kvp.Key,
            Rates = kvp.Value
        }).OrderBy(r => r.Date).ToList();

        _cache.Set(cacheKey, result, TimeSpan.FromHours(1));
        return result;
    }

    private record FrankfurterResponse(string Base, DateTime Date, Dictionary<string, decimal> Rates);
    private record FrankfurterHistoricalResponse(string Base, DateTime StartDate, DateTime EndDate, Dictionary<DateTime, Dictionary<string, decimal>> Rates);
}
