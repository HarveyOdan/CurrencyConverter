using AutoMapper;
using CurrencyConverter.API.Profiles;
using CurrencyConverter.Application.CurrencyConverter;
using CurrencyConverter.Application.Interface;
using CurrencyConverter.Application.Services;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Infrastructure.ApiClients;
using CurrencyConverter.Infrastructure.ApiClients.ExchangeRate;
using CurrencyConverter.Infrastructure.Data;
using CurrencyConverter.Infrastructure.DBConfigs;
using CurrencyConverter.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using System;




var builder = WebApplication.CreateBuilder(args);

var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<CurrencyContext>(options =>
    options.UseSqlServer(connStr));

// Add services to the container.

builder.Services.AddScoped<IConversionRepository, ConversionRepository>();


builder.Services.AddScoped<ICurrencyService, CurrencyService>();
builder.Services.AddScoped<ICurrencyConverterService, CurrencyConverterService>();

// Add this using directive at the top of the file
builder.Services.AddRefitClient<IExchangeRateClientApi>()
    .ConfigureHttpClient(c =>
    {
        c.BaseAddress = new Uri("https://openexchangerates.org/api");
    });



builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAutoMapper(typeof(MappingProfile));



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Currency Converter");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
