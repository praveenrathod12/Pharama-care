using AutoMapper;
using PharmacyManagement.Models;
using PharmacyManagement.DTO;
namespace PharmacyManagement.Mapping
{
    public class InventoryProfile : Profile
    {
        public InventoryProfile()
        {
            CreateMap<AddInventoryDTO, Inventory>().ReverseMap();
            
            CreateMap<Inventory, ReadInventoryDTO>()
                .ForMember(dest => dest.DrugName, opt => opt.MapFrom(src => src.Drug.Name))
                .ForMember(dest => dest.DrugPrice, opt => opt.MapFrom(src => src.Drug.Price))
                .ForMember(dest => dest.DrugManufacturer, opt => opt.MapFrom(src => src.Drug.Manufacturer))
                .ForMember(dest => dest.SupplierName, opt => opt.MapFrom(src => src.Supplier.Name))
                .ForMember(dest => dest.DrugStorageInstructions, opt => opt.MapFrom(src => src.Drug.StorageInstructions));
                
            CreateMap<UpdateInventoryQuantityDTO, Inventory>().ReverseMap();
        }
        
    }
}