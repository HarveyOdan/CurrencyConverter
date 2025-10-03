using CurrencyConverter.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Application.DTOs;

public class ConvertCurrencyDto : IConversionRequestQueryParams
{
    public decimal Amount { get; set; }
    public required string FromCurrency { get; set; }
    public required string ToCurrency { get; set; }

}

