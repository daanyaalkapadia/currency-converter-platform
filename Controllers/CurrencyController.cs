using CurrencyConverter.Models.DTOs;
using CurrencyConverter.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Authorize]
public class CurrencyController : ControllerBase
{
    private readonly CurrencyService _currencyService;
    private readonly ILogger<CurrencyController> _logger;

    public CurrencyController(CurrencyService currencyService, ILogger<CurrencyController> logger)
    {
        _currencyService = currencyService;
        _logger = logger;
    }

    [HttpGet("latest")]
    [ProducesResponseType(typeof(LatestRatesResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLatestRates([FromQuery] string baseCurrency = "EUR")
    {
        var result = await _currencyService.GetLatestRatesAsync(baseCurrency);
        return Ok(result);
    }

    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Convert([FromBody] ConversionRequest request)
    {
        var result = await _currencyService.ConvertCurrencyAsync(request);
        return Ok(result);
    }

    [HttpGet("historical")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(HistoricalRatesResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetHistoricalRates(
        [FromQuery] string baseCurrency,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var request = new HistoricalRatesRequest(baseCurrency, startDate, endDate, page, pageSize);
        var result = await _currencyService.GetHistoricalRatesAsync(request);
        return Ok(result);
    }
}
