using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Core.Entities;

public class ConversionRequest : BaseEntity
{
    public required string FromCurrency { get; set; }
    public required string ToCurrency { get; set; }
    public decimal OriginalAmount { get; set; }
    public decimal ConvertedAmount { get; set; }
    public DateTime Timestamp { get; set; }

}
