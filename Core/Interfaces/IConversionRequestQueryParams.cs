using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Core.Interfaces;

public interface IConversionRequestQueryParams
{
    public decimal Amount { get; set; }
    public string FromCurrency { get; set; }
    public string ToCurrency { get; set; }
}
