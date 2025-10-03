using CurrencyConverter.Application.DTOs;
using AutoMapper;
using CurrencyConverter.Core.Entities;

namespace CurrencyConverter.API.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ConvertCurrencyDto, ConversionRequest>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.FromCurrency, opt => opt.MapFrom(s => s.FromCurrency))
            .ForMember(d => d.ToCurrency, opt => opt.MapFrom(s => s.ToCurrency))
            .ForMember(d => d.Timestamp, opt => opt.Ignore())
            .ForMember(d => d.OriginalAmount, opt => opt.Ignore())
            .ForMember(d => d.ConvertedAmount, opt => opt.MapFrom(s => s.Amount));

        CreateMap<ConversionRequest, ConversionResultDto>()
            .ForMember(d => d.FromCurrency, opt => opt.MapFrom(s => s.FromCurrency))
            .ForMember(d => d.ToCurrency, opt => opt.MapFrom(s => s.ToCurrency))
            .ForMember(d => d.OriginalAmount, opt => opt.MapFrom(s => s.OriginalAmount))
            .ForMember(d => d.ConvertedAmount, opt => opt.MapFrom(s => s.ConvertedAmount));

        

    }

}
