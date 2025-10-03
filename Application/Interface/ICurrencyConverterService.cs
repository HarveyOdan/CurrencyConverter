using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Application.Interface;

public interface ICurrencyConverterService
{
    Task<ConversionResultDto> ConvertCurrencyAsync(IConversionRequestQueryParams queryParams);
}
