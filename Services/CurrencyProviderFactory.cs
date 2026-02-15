using CurrencyConverter.Services.Interfaces;

namespace CurrencyConverter.Services;

public class CurrencyProviderFactory : ICurrencyProviderFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IConfiguration _configuration;

    public CurrencyProviderFactory(IServiceProvider serviceProvider, IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _configuration = configuration;
    }

    public ICurrencyProvider GetProvider(string? providerName = null)
    {
        var provider = providerName ?? _configuration["CurrencyProvider:Default"] ?? "Frankfurter";
        
        return provider.ToLower() switch
        {
            "frankfurter" => _serviceProvider.GetRequiredService<FrankfurterProvider>(),
            _ => throw new NotSupportedException($"Provider '{provider}' is not supported")
        };
    }
}
