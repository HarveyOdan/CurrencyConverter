using CurrencyConverter.Core.Entities;
using CurrencyConverter.Infrastructure.DBConfigs;
using Microsoft.EntityFrameworkCore;

namespace CurrencyConverter.Infrastructure.Data;

public class CurrencyContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<ConversionRequest> ConversionRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CurrencyValueConfiguration).Assembly);
    }
}
