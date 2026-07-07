using AutoMapper;
using PharmacyManagement.DTO;
using PharmacyManagement.Models;

namespace PharmacyManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Order, ReadOrderDTO>()
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.PlacedAt))
                .ForMember(dest => dest.DrugName, opt => opt.MapFrom(src => src.Drug.Name))
                .ForMember(dest => dest.DrugPrice, opt => opt.MapFrom(src => src.Drug.Price))
                .ForMember(dest => dest.DrugManufacturer, opt => opt.MapFrom(src => src.Drug.Manufacturer));

            CreateMap<Inventory, ReadInventoryDTO>()
                .ForMember(dest => dest.DrugName, opt => opt.MapFrom(src => src.Drug.Name))
                .ForMember(dest => dest.DrugPrice, opt => opt.MapFrom(src => src.Drug.Price))
                .ForMember(dest => dest.DrugManufacturer, opt => opt.MapFrom(src => src.Drug.Manufacturer))
                .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name));
        }
    }
}