using CurrencyConverter.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyConverter.Infrastructure.DBConfigs;

public class CurrencyValueConfiguration : IEntityTypeConfiguration<ConversionRequest>
{
    public void Configure(EntityTypeBuilder<ConversionRequest> builder)
    {
        builder.Property(x => x.OriginalAmount).HasColumnType("decimal(18,4)");
    }
}
