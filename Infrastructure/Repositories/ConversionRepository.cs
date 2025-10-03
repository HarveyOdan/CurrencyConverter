using CurrencyConverter.Core.Entities;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Infrastructure.Data;
using CurrencyConverter.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CurrencyConverter.Infrastructure.Repositories;

public class ConversionRepository(CurrencyContext context) : IConversionRepository
{
    public async Task AddAsync(ConversionRequest request)
    {
        context.ConversionRequests.Add(request);
        await context.SaveChangesAsync();

    }

    public async Task<List<ConversionRequest>> GetAllAsync()
    {
        return await context.ConversionRequests.ToListAsync();
    }
}
