using AutoMapper;
using PharmacyManagement.DTO;
using PharmacyManagement.Models;

namespace PharmaAPI.Profiles
{
    public class OrderProfileMapper : Profile
    {
        public OrderProfileMapper()
        {
            CreateMap<Order, OrderDTO>().ReverseMap();
            CreateMap<CreateOrderDTO, Order>();
            CreateMap<UpdateOrderDTO, Order>();
            CreateMap<Order, ReadOrderDTO>()
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.PlacedAt))
                .ForMember(dest => dest.DrugName, opt => opt.MapFrom(src => src.Drug.Name))
                .ForMember(dest => dest.DrugPrice, opt => opt.MapFrom(src => src.Drug.Price))
                .ForMember(dest => dest.DrugManufacturer, opt => opt.MapFrom(src => src.Drug.Manufacturer));
        }
    }
}