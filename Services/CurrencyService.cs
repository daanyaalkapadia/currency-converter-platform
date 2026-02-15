using CurrencyConverter.Models.DTOs;
using CurrencyConverter.Services.Interfaces;

namespace CurrencyConverter.Services;

public class CurrencyService
{
    private readonly ICurrencyProviderFactory _providerFactory;
    private readonly ILogger<CurrencyService> _logger;
    private static readonly HashSet<string> ExcludedCurrencies = new() { "TRY", "PLN", "THB", "MXN" };

    public CurrencyService(ICurrencyProviderFactory providerFactory, ILogger<CurrencyService> logger)
    {
        _providerFactory = providerFactory;
        _logger = logger;
    }

    public async Task<LatestRatesResponse> GetLatestRatesAsync(string baseCurrency)
    {
        var provider = _providerFactory.GetProvider();
        var rates = await provider.GetLatestRatesAsync(baseCurrency);
        return new LatestRatesResponse(rates.BaseCurrency, rates.Date, rates.Rates);
    }

    public async Task<ConversionResponse> ConvertCurrencyAsync(ConversionRequest request)
    {
        ValidateCurrencies(request.From, request.To);

        var provider = _providerFactory.GetProvider();
        var result = await provider.ConvertAsync(request.From, request.To, request.Amount);
        var rate = result / request.Amount;

        return new ConversionResponse(request.Amount, request.From, request.To, result, rate, DateTime.UtcNow);
    }

    public async Task<HistoricalRatesResponse> GetHistoricalRatesAsync(HistoricalRatesRequest request)
    {
        var provider = _providerFactory.GetProvider();
        var allRates = await provider.GetHistoricalRatesAsync(request.BaseCurrency, request.StartDate, request.EndDate);

        var totalCount = allRates.Count;
        var paginatedRates = allRates
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(r => new DailyRate(r.Date, r.Rates))
            .ToList();

        return new HistoricalRatesResponse(
            request.BaseCurrency,
            request.StartDate,
            request.EndDate,
            paginatedRates,
            request.Page,
            request.PageSize,
            totalCount
        );
    }

    private void ValidateCurrencies(string from, string to)
    {
        if (ExcludedCurrencies.Contains(from.ToUpper()))
            throw new BadHttpRequestException($"Currency '{from}' is not supported as source currency");

        if (ExcludedCurrencies.Contains(to.ToUpper()))
            throw new BadHttpRequestException($"Currency '{to}' is not supported as target currency");
    }
}
