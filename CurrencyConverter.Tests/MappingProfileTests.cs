using AutoMapper;
using CurrencyConverter.API.Profiles;
using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Core.Entities;

public class MappingProfileTests
{
    private readonly IMapper _mapper;

    public MappingProfileTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });

        config.AssertConfigurationIsValid(); // catches misconfigurations

        _mapper = config.CreateMapper();
    }

    [Fact]
    public void ConvertCurrencyDto_To_ConversionRequest_ShouldMapCorrectly()
    {
        // Arrange
        var dto = new ConvertCurrencyDto
        {
            FromCurrency = "USD",
            ToCurrency = "PHP",
            Amount = 100
        };

        // Act
        var result = _mapper.Map<ConversionRequest>(dto);

        // Assert
        Assert.Equal("USD", result.FromCurrency);
        Assert.Equal("PHP", result.ToCurrency);
        Assert.Equal(100, result.ConvertedAmount);
        Assert.Equal(0, result.OriginalAmount); // Ignored
    }

    [Fact]
    public void ConversionRequest_To_ConversionResultDto_ShouldMapCorrectly()
    {
        // Arrange
        var request = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "EUR",
            OriginalAmount = 200,
            ConvertedAmount = 185.5m
        };

        // Act
        var result = _mapper.Map<ConversionResultDto>(request);

        // Assert
        Assert.Equal("USD", result.FromCurrency);
        Assert.Equal("EUR", result.ToCurrency);
        Assert.Equal(200, result.OriginalAmount);
        Assert.Equal(185.5m, result.ConvertedAmount);
    }
}
