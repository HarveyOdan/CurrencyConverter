using CurrencyConverter.Core.Entities;
using CurrencyConverter.Infrastructure.ApiClients.ExchangeRate.Models;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Infrastructure.ApiClients.ExchangeRate;

public interface IExchangeRateClientApi
{
    [Get("/latest.json")]
    Task<CurrencyExchangeRateResponse> GetLatestRatesAsync([Query] string app_id);
}

