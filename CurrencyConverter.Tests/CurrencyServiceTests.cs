
using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Application.Services;
using CurrencyConverter.Core.Entities;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Infrastructure.ApiClients.ExchangeRate;
using Microsoft.Extensions.Configuration;
using Moq;

public class CurrencyServiceTests
{
    private readonly Mock<IExchangeRateClientApi> _exchangeRateApiMock;
    private readonly Mock<IConversionRepository> _conversionRepoMock;
    private readonly Mock<IConfiguration> _config;
    private readonly CurrencyService _currencyService;

    public CurrencyServiceTests()
    {
        _exchangeRateApiMock = new Mock<IExchangeRateClientApi>();
        _conversionRepoMock = new Mock<IConversionRepository>();
        _config = new Mock<IConfiguration>();

        _currencyService = new CurrencyService(
            _exchangeRateApiMock.Object,
            _conversionRepoMock.Object,
            _config.Object
        );
    }

    [Fact]
    public async Task ConvertCurrencyAsync_ShouldReturnCorrectResult()
    {
        // Arrange
        var dto = new ConvertCurrencyDto
        {
            FromCurrency = "USD",
            ToCurrency = "PHP",
            Amount = 100
        };

        var mockRates = new CurrencyExchangeRateResponse
        {
            Base = "USD",
            Rates = new Dictionary<string, decimal>
            {
                { "PHP", 56.25m },
                { "USD", 1.00m }
            }
        };

        _exchangeRateApiMock
            .Setup(api => api.GetLatestRatesAsync(It.IsAny<string>())).ReturnsAsync(mockRates);

        // Act
        var result = await _currencyService.ConvertCurrencyAsync(dto);

        // Assert
        Assert.Equal("USD", result.FromCurrency);
        Assert.Equal("PHP", result.ToCurrency);
        Assert.Equal(100, result.OriginalAmount);
        Assert.Equal(5625, result.ConvertedAmount);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_ShouldThrow_WhenRateMissing()
    {
        // Arrange
        var dto = new ConvertCurrencyDto
        {
            FromCurrency = "USD",
            ToCurrency = "XYZ",
            Amount = 100
        };

        var mockRates = new CurrencyExchangeRateResponse
        {
            Base = "USD",
            Rates = new Dictionary<string, decimal>() // no "XYZ"
        };

        _exchangeRateApiMock
            .Setup(api => api.GetLatestRatesAsync(It.IsAny<string>()))
            .ReturnsAsync(mockRates);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _currencyService.ConvertCurrencyAsync(dto));
    }
}
