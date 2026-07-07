using AutoMapper;
using PharmacyManagement.DTO;
using PharmacyManagement.Models;

namespace PharmaAPI.Mapping
{
    public class SalesProfile : Profile
    {
        public SalesProfile()
        {
            CreateMap<Sales, SaleDTO>().ReverseMap();
            CreateMap<CreateSaleDTO, Sales>().ForMember(dest => dest.SalesId, opt => opt.Ignore());
            CreateMap<UpdateSaleDTO, Sales>().ForMember(dest => dest.SalesId, opt => opt.Ignore());
        }
    }
}