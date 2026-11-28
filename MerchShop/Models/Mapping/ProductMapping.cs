using AutoMapper;
using MerchShop.Models;
using MerchShop.Models.DTO;

namespace MerchShop.Models.Mapping;

public class ProductMapping: Profile
{
    public ProductMapping()
    {
        CreateMap<Product, ProductDTO>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price));
           
    }
}
