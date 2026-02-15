namespace CurrencyConverter.Services.Interfaces;

public interface ICurrencyProviderFactory
{
    ICurrencyProvider GetProvider(string? providerName = null);
}
