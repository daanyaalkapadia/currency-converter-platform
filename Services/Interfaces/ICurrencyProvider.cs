using CurrencyConverter.Models;

namespace CurrencyConverter.Services.Interfaces;

public interface ICurrencyProvider
{
    Task<ExchangeRate> GetLatestRatesAsync(string baseCurrency);
    Task<decimal> ConvertAsync(string from, string to, decimal amount);
    Task<List<ExchangeRate>> GetHistoricalRatesAsync(string baseCurrency, DateTime startDate, DateTime endDate);
    string ProviderName { get; }
}
