using AutoMapper;
using PharmacyManagement.Models;
using PharmacyManagement.DTO;
namespace PharmacyManagement.Mapping
{
    public class DrugProfile : Profile
    {
        public DrugProfile()
        {
            CreateMap<Drug, DrugDTO>();
            CreateMap<DrugDTO, Drug>();

            CreateMap<CreateDrugDTO, Drug>()
                .ForMember(dest => dest.Stock, opt => opt.Ignore())
                .ForMember(dest => dest.DrugId, opt => opt.Ignore());
            CreateMap<UpdateDrugDTO, Drug>();
            
        }
    }
}