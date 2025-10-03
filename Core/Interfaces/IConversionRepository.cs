using CurrencyConverter.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Core.Interfaces;

public interface IConversionRepository
{
    Task AddAsync(ConversionRequest request);
    Task<List<ConversionRequest>> GetAllAsync();

}
