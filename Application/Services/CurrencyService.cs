using AutoMapper;
using CurrencyConverter.Application.DTOs;   
using CurrencyConverter.Core.Entities;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Infrastructure.ApiClients.ExchangeRate;
using Microsoft.Extensions.Configuration;

namespace CurrencyConverter.Application.Services;

public class CurrencyService : ICurrencyService
{
    private readonly IExchangeRateClientApi _api;
    private readonly IConversionRepository _repo;

    private readonly IConfiguration _config;

    public CurrencyService(IExchangeRateClientApi api, IConversionRepository repo, IConfiguration config)
    {
        _api = api;
        _repo = repo;
        _config = config;
    }

    public async Task<ConversionRequest> ConvertCurrencyAsync(IConversionRequestQueryParams param)
    {
        var appId = _config["OpenExchangeRates:AppId"];

        var rates = await _api.GetLatestRatesAsync(appId);

        var fromRate = rates.Rates[param.FromCurrency];
        var toRate = rates.Rates[param.ToCurrency];
        var converted = (param.Amount / fromRate) * toRate;

        var entity = new ConversionRequest
        {
            FromCurrency = param.FromCurrency,
            ToCurrency = param.ToCurrency,
            OriginalAmount = param.Amount,
            ConvertedAmount = converted,
            Timestamp = DateTime.UtcNow
        };

        await _repo.AddAsync(entity);

        return entity;

    }

}
