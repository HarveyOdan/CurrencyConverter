using CurrencyConverter.Application.DTOs;
using CurrencyConverter.Application.Interface;
using CurrencyConverter.Application.Services;
using CurrencyConverter.Core.Interfaces;
using CurrencyConverter.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CurrencyConverter.API.Controllers;

[Controller]
[Route("api/")]
public class CurrencyController : ControllerBase
{

    private readonly ICurrencyConverterService _service;

    public CurrencyController(ICurrencyConverterService service) => _service = service;

    [HttpPost("convert")]
    public async Task<IActionResult> Convert([FromBody] ConvertCurrencyDto dto)
    {
        var result = await _service.ConvertCurrencyAsync(dto);
        return Ok(result);
    }

    [HttpGet("logs")]
    public async Task<IActionResult> Logs([FromServices] IConversionRepository repo)
    {
        var logs = await repo.GetAllAsync();
        return Ok(logs);
    }



}
