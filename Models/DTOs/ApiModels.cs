namespace CurrencyConverter.Models.DTOs;

public record LatestRatesResponse(string Base, DateTime Date, Dictionary<string, decimal> Rates);

public record ConversionRequest(decimal Amount, string From, string To);

public record ConversionResponse(decimal Amount, string From, string To, decimal Result, decimal Rate, DateTime Date);

public record HistoricalRatesRequest(string BaseCurrency, DateTime StartDate, DateTime EndDate, int Page = 1, int PageSize = 10);

public record HistoricalRatesResponse(string BaseCurrency, DateTime StartDate, DateTime EndDate, List<DailyRate> Rates, int Page, int PageSize, int TotalCount);

public record DailyRate(DateTime Date, Dictionary<string, decimal> Rates);

public record ErrorResponse(string Message, int StatusCode, string? Details = null);

public record LoginRequest(string Username, string Password);

public record LoginResponse(string Token, string Username, string Role);
