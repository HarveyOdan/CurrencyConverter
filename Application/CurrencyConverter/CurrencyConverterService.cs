using AutoMapper;
using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Application.Interface;
using CurrencyConverter.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Application.CurrencyConverter;

public class CurrencyConverterService : ICurrencyConverterService
{
    private readonly ICurrencyService _currencyService;
    private readonly IMapper _mapper;
    public CurrencyConverterService(ICurrencyService currencyService, IMapper mapper)
    {
        _currencyService = currencyService;
        _mapper = mapper;
    }

    public async Task<ConversionResultDto> ConvertCurrencyAsync(IConversionRequestQueryParams requestQueryParams)
    {

        var entity = await _currencyService.ConvertCurrencyAsync(requestQueryParams);

        var result = _mapper.Map<ConversionResultDto>(entity);
        return result;


    }
}
